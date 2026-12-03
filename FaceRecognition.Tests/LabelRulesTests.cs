using System;
using System.IO;
using FaceRecognition.Vision;

namespace FaceRecognition.Tests
{
    public static class LabelRulesTests
    {
        // ---------------------------------------------------------------- Normalize

        [Test]
        public static void TurkceKarakterlerKorunur()
        {
            Assert.Equal("Zübeyir", LabelRules.Normalize("Zübeyir"), "ü");
            Assert.Equal("Şeyma Işık", LabelRules.Normalize("Şeyma Işık"), "Ş/ı/ş");
            Assert.Equal("Zubeyir_Gozluklu", LabelRules.Normalize("Zubeyir_Gozluklu"), "README örneği");
        }

        [Test]
        public static void BastakiVeSondakiBosluklarSilinir()
        {
            Assert.Equal("Ali", LabelRules.Normalize("   Ali \t "), "boşluk");
        }

        [Test]
        public static void BosEtiketNullDoner()
        {
            Assert.Equal(null, LabelRules.Normalize(null), "null");
            Assert.Equal(null, LabelRules.Normalize(""), "boş");
            Assert.Equal(null, LabelRules.Normalize("   "), "yalnızca boşluk");
        }

        [Test]
        public static void YalnizcaNoktaOlanEtiketReddedilir()
        {
            // Eskiden ".." dataset'in üst klasörüne, "." ve "..." dataset köküne yazıyordu.
            foreach (string label in new[] { ".", "..", "...", " .. ", ". . ." })
                Assert.Equal(null, LabelRules.Normalize(label), "'" + label + "'");
        }

        [Test]
        public static void SondakiNoktaVeBoslukSilinir()
        {
            // Windows "Ali." klasörünü "Ali" olarak oluşturur; iki etiket karışmasın.
            Assert.Equal("Ali", LabelRules.Normalize("Ali."), "sonda nokta");
            Assert.Equal("Ali", LabelRules.Normalize("Ali . ."), "sonda nokta+boşluk");
            Assert.Equal(".gizli", LabelRules.Normalize(".gizli"), "baştaki nokta serbest");
            Assert.Equal("A.B", LabelRules.Normalize("A.B"), "ortadaki nokta serbest");
        }

        [Test]
        public static void YasakKarakterlerAltCizgiOlur()
        {
            Assert.Equal("a_b_c_d_e_f_g_h_i_j", LabelRules.Normalize("a/b\\c:d*e?f\"g<h>i|j"), "yasak karakterler");
            Assert.Equal("a_b", LabelRules.Normalize("a\u0001b"), "kontrol karakteri");
        }

        [Test]
        public static void YolAyiriciIleUstKlasoreCikilamaz()
        {
            string name = LabelRules.Normalize("../../Windows");
            Assert.True(name.IndexOf('/') < 0 && name.IndexOf('\\') < 0, "ayırıcı kalmamalı: " + name);
            Assert.Equal(".._.._Windows", name, "../../Windows");
        }

        [Test]
        public static void WindowsAyrilmisAdlariGuvenliHaleGelir()
        {
            Assert.Equal("_CON", LabelRules.Normalize("CON"), "CON");
            Assert.Equal("_nul", LabelRules.Normalize("nul"), "küçük harf nul");
            Assert.Equal("_Com1", LabelRules.Normalize("Com1"), "Com1");
            Assert.Equal("_lpt9.txt", LabelRules.Normalize("lpt9.txt"), "uzantılı ayrılmış ad");
            Assert.Equal("_AUX", LabelRules.Normalize("AUX."), "sondaki nokta silindikten sonra da yakalanır");
            Assert.Equal("_COM¹", LabelRules.Normalize("COM¹"), "üst simge 1");
        }

        [Test]
        public static void AyrilmisAdaBenzeyenNormalAdlarDegismez()
        {
            foreach (string label in new[] { "CONSOLE", "Conrad", "LPT10", "Nuri", "Auxin", "COM" })
                Assert.Equal(label, LabelRules.Normalize(label), label);
        }

        [Test]
        public static void AyrilmisAdKontrolu()
        {
            Assert.True(LabelRules.IsReservedName("PRN"), "PRN");
            Assert.True(LabelRules.IsReservedName("prn.png"), "prn.png");
            Assert.True(LabelRules.IsReservedName("CON .txt"), "stem sonundaki boşluk");
            Assert.True(!LabelRules.IsReservedName("_CON"), "_CON güvenli");
            Assert.True(!LabelRules.IsReservedName(""), "boş");
        }

        [Test]
        public static void UzunEtiketKisaltilir()
        {
            string name = LabelRules.Normalize(new string('a', 200));
            Assert.Equal(LabelRules.MaxLength, name.Length, "uzunluk");
        }

        [Test]
        public static void KisaltmaEmojiyiOrtadanBolmez()
        {
            // 63 harf + emoji (2 UTF-16 karakteri) → 64. karakter emojinin ilk yarısı olurdu.
            string name = LabelRules.Normalize(new string('a', 63) + "\U0001F600" + "bbb");
            Assert.Equal(63, name.Length, "uzunluk");
            Assert.True(!char.IsHighSurrogate(name[name.Length - 1]), "yarım emoji kalmamalı");
        }

        [Test]
        public static void KisaltmaSonrasiSondakiNoktaSilinir()
        {
            string name = LabelRules.Normalize(new string('a', 63) + ".bbb");
            Assert.Equal(new string('a', 63), name, "kesilen yerde kalan nokta");
        }

        [Test]
        public static void NormalizeIdempotenttir()
        {
            foreach (string label in new[] { "Ali", "CON", "a/b", "Ali.", "Şeyma", new string('x', 100), "lpt1.png" })
            {
                string once = LabelRules.Normalize(label);
                Assert.Equal(once, LabelRules.Normalize(once), "iki kez uygulama: " + label);
            }
        }

        // ---------------------------------------------------------------- ResolveLabelFolder

        private static string NewRoot()
        {
            string root = Path.Combine(Path.GetTempPath(), "frtest-" + Guid.NewGuid().ToString("N"), "dataset");
            Directory.CreateDirectory(root);
            return root;
        }

        [Test]
        public static void KlasorDatasetinDogrudanAltKlasorudur()
        {
            string root = NewRoot();
            Assert.Equal(Path.Combine(root, "Ali"), LabelRules.ResolveLabelFolder(root, "Ali"), "Ali");
            Assert.Equal(Path.Combine(root, "Şeyma"), LabelRules.ResolveLabelFolder(root, " Şeyma "), "Şeyma");
        }

        [Test]
        public static void KokSonundaAyiriciOlsaDaCalisir()
        {
            string root = NewRoot();
            Assert.Equal(Path.Combine(root, "Ali"),
                LabelRules.ResolveLabelFolder(root + Path.DirectorySeparatorChar, "Ali"), "sonda ayırıcı");
        }

        [Test]
        public static void UstKlasoreCikanEtiketNullDoner()
        {
            string root = NewRoot();
            Assert.Equal(null, LabelRules.ResolveLabelFolder(root, ".."), "..");
            Assert.Equal(null, LabelRules.ResolveLabelFolder(root, "."), ".");
            Assert.Equal(null, LabelRules.ResolveLabelFolder(root, ""), "boş");
        }

        [Test]
        public static void AyiriciliEtiketDatasetDisinaCikamaz()
        {
            string root = NewRoot();
            string folder = LabelRules.ResolveLabelFolder(root, "../captures");
            Assert.Equal(root, Path.GetDirectoryName(folder), "üst klasör dataset olmalı");
        }

        [Test]
        public static void SilmeSenaryosu_KardesKlasorlerKorunur()
        {
            // Eski DeleteLabel("..") dataset'in üst klasörünü (captures/ dahil) recursive silerdi.
            string root = NewRoot();
            string parent = Path.GetDirectoryName(root);
            string captures = Path.Combine(parent, "captures");
            Directory.CreateDirectory(captures);
            Directory.CreateDirectory(Path.Combine(root, "Ali"));

            foreach (string label in new[] { "..", "../captures", "..\\captures", "Ali" })
            {
                string folder = LabelRules.ResolveLabelFolder(root, label);
                if (folder != null && Directory.Exists(folder)) Directory.Delete(folder, true);
            }

            Assert.True(Directory.Exists(captures), "captures/ silinmemeli");
            Assert.True(Directory.Exists(root), "dataset/ silinmemeli");
            Assert.True(!Directory.Exists(Path.Combine(root, "Ali")), "Ali silinmeli");
            Directory.Delete(parent, true);
        }
    }
}
