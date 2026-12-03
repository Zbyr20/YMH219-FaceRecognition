using System;
using System.Collections.Generic;
using System.Reflection;

namespace FaceRecognition.Tests
{
    /// <summary>
    /// NuGet'siz mini test çalıştırıcı: [Test] işaretli her statik metodu çalıştırır.
    /// Çıkış kodu: hepsi geçerse 0, en az biri düşerse 1.
    /// </summary>
    internal static class Program
    {
        private static int Main()
        {
            int passed = 0, failed = 0;
            foreach (MethodInfo m in SelectTests(typeof(Program).Assembly.GetTypes()))
            {
                try
                {
                    m.Invoke(null, null);
                    passed++;
                    Console.WriteLine("  PASS  " + m.DeclaringType.Name + "." + m.Name);
                }
                catch (TargetInvocationException ex)
                {
                    failed++;
                    Console.WriteLine("  FAIL  " + m.DeclaringType.Name + "." + m.Name);
                    Console.WriteLine("        " + ex.InnerException.GetType().Name + ": " + ex.InnerException.Message);
                }
            }
            Console.WriteLine();
            Console.WriteLine(passed + " passed, " + failed + " failed");
            return failed == 0 ? 0 : 1;
        }

        private static IEnumerable<MethodInfo> SelectTests(Type[] types)
        {
            foreach (Type t in types)
                foreach (MethodInfo m in t.GetMethods(BindingFlags.Public | BindingFlags.Static))
                    if (m.GetCustomAttribute<TestAttribute>() != null) yield return m;
        }
    }

    [AttributeUsage(AttributeTargets.Method)]
    internal sealed class TestAttribute : Attribute { }

    internal static class Assert
    {
        public static void True(bool condition, string message)
        {
            if (!condition) throw new Exception(message);
        }

        public static void Equal<T>(T expected, T actual, string what)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
                throw new Exception(what + ": beklenen <" + expected + ">, gelen <" + actual + ">");
        }
    }
}
