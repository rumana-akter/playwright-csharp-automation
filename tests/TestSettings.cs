using System;
using System.IO;
using NUnit.Framework;

namespace PlaywrightCSharp.Automation.Tests.Base
{
    /// Reads the app URL and login from environment variables, or from a .env file in the project folder.
    /// .env is git-ignored: copy .env.example to .env and fill in your own values.
    public static class TestSettings
    {
        static TestSettings() => LoadDotEnv();

        public static string LoginUrl => Required("APP_LOGIN_URL");
        public static string Username => Required("APP_USERNAME");
        public static string Password => Required("APP_PASSWORD");
        public static string OfficeId => Required("APP_OFFICE_ID");
        public static string OfficeLabel => Required("APP_OFFICE_LABEL");

        private static string Required(string name)
        {
            var value = Environment.GetEnvironmentVariable(name);
            if (string.IsNullOrWhiteSpace(value))
                Assert.Inconclusive($"{name} is not set. Copy .env.example to .env and fill it in.");
            return value!;
        }

        // Walks up from the test output folder to the first .env and sets any variable that is not already set.
        private static void LoadDotEnv()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null && !File.Exists(Path.Combine(dir.FullName, ".env")))
                dir = dir.Parent;
            if (dir == null) return;

            foreach (var raw in File.ReadAllLines(Path.Combine(dir.FullName, ".env")))
            {
                var line = raw.Trim();
                if (line.Length == 0 || line.StartsWith("#")) continue;
                var eq = line.IndexOf('=');
                if (eq <= 0) continue;
                var key = line[..eq].Trim();
                var val = line[(eq + 1)..].Trim().Trim('"');
                if (Environment.GetEnvironmentVariable(key) == null)
                    Environment.SetEnvironmentVariable(key, val);
            }
        }
    }
}
