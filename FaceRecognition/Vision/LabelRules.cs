using System;
using System.IO;

namespace FaceRecognition.Vision
{
    /// <summary>
    /// Etiket (kişi adı) → klasör adı kuralları. OpenCV'ye bağlı değildir; bu yüzden
    /// FaceRecognition.Tests projesinde Windows'suz da test edilebilir.
    ///
    /// Neden gerekli? Etiket doğrudan klasör adı olarak kullanılır. Kontrolsüz bırakılırsa:
    ///   ".."   → örnekler dataset'in DIŞINA (üst klasöre) yazılır, listede hiç görünmez;
    ///   "..."  → Windows sondaki noktaları sildiği için dataset kök klasörüne yazılır;
    ///   "CON", "NUL", "COM1" … → Windows'un ayrılmış aygıt adlarıdır, kayıt başarısız olur;
    ///   "Ali." ve "Ali" → Windows'ta aynı klasördür.
    /// </summary>
    public static class LabelRules
    {
        /// <summary>Klasör adının en fazla uzunluğu (MAX_PATH sınırından uzak durmak için).</summary>
        public const int MaxLength = 64;

        // Windows'ta dosya adında yasak karakterler. Path.GetInvalidFileNameChars() yerine sabit
        // liste kullanılır: Linux'ta o liste yalnızca '/' ve '\0' içerir, testler her yerde aynı sonucu vermeli.
        private const string InvalidChars = "<>:\"/\\|?*";

        private static readonly string[] ReservedNames =
        {
            "CON", "PRN", "AUX", "NUL",
            "COM0", "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
            "LPT0", "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9",
            "COM¹", "COM²", "COM³", "LPT¹", "LPT²", "LPT³"
        };

        /// <summary>
        /// Etiketi güvenli bir klasör adına çevirir. Kullanılamıyorsa (boş, yalnızca nokta vb.) null döner.
        /// </summary>
        public static string Normalize(string label)
        {
            if (string.IsNullOrWhiteSpace(label)) return null;

            char[] chars = label.Trim().ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                if (chars[i] < 32 || InvalidChars.IndexOf(chars[i]) >= 0) chars[i] = '_';
            }
            string name = new string(chars);

            if (name.Length > MaxLength)
            {
                int cut = MaxLength;
                if (char.IsHighSurrogate(name[cut - 1])) cut--;   // emoji gibi çift karakteri ortadan bölme
                name = name.Substring(0, cut);
            }

            // Windows sondaki nokta ve boşlukları sessizce siler ("..." → "", "Ali." → "Ali").
            // Aynı şeyi burada açıkça yaparak "." / ".." ile üst klasöre çıkmayı da engelleriz.
            name = name.TrimEnd('.', ' ');
            if (name.Length == 0) return null;

            // Başa '_' eklenir (sona değil): "com1.txt_" hâlâ ayrılmış addır, "_com1.txt" değildir.
            if (IsReservedName(name)) name = "_" + name;
            return name;
        }

        /// <summary>"CON", "nul.txt", "Com1 .png" gibi Windows'un ayrılmış aygıt adları.</summary>
        public static bool IsReservedName(string name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            int dot = name.IndexOf('.');
            string stem = (dot >= 0 ? name.Substring(0, dot) : name).TrimEnd(' ');
            foreach (string reserved in ReservedNames)
            {
                if (string.Equals(stem, reserved, StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        /// <summary>
        /// Etiketin klasör yolunu döner. Sonuç her zaman <paramref name="rootFolder"/>'ın
        /// DOĞRUDAN alt klasörüdür; değilse (ya da etiket kullanılamazsa) null döner.
        /// Silme gibi geri alınamaz işlemlerden önce ikinci bir güvenlik kontrolüdür.
        /// </summary>
        public static string ResolveLabelFolder(string rootFolder, string label)
        {
            string name = Normalize(label);
            if (name == null) return null;

            string root = Path.GetFullPath(rootFolder).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            string folder = Path.GetFullPath(Path.Combine(root, name));
            string parent = Path.GetDirectoryName(folder);

            bool sameRoot = string.Equals(parent, root,
                Path.DirectorySeparatorChar == '\\' ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
            return sameRoot ? folder : null;
        }
    }
}
