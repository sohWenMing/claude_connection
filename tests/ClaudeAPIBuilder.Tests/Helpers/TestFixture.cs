using System;
using System.IO;
using System.Reflection;

namespace ClaudeAPIBuilder.Tests.Helpers
{
    public class TestFixture
    {
        public TestFixture()
        {
            var envPath = FindEnvFile();
            if (envPath == null) return;

            try
            {
                DotNetEnv.Env.Load(envPath);
            }
            catch
            {
                FallbackLoadEnv(envPath);
            }
        }

        public string ApiKey => Environment.GetEnvironmentVariable("CLAUDE_API_KEY");

        public bool HasApiKey => !string.IsNullOrEmpty(ApiKey);

        private static string FindEnvFile()
        {
            var startDirs = new[]
            {
                AppContext.BaseDirectory,
                Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location),
                Directory.GetCurrentDirectory()
            };

            foreach (var start in startDirs)
            {
                if (string.IsNullOrEmpty(start)) continue;
                var dir = start;
                while (dir != null)
                {
                    var candidate = Path.Combine(dir, ".env");
                    if (File.Exists(candidate))
                        return candidate;
                    dir = Directory.GetParent(dir)?.FullName;
                }
            }
            return null;
        }

        private static void FallbackLoadEnv(string path)
        {
            try
            {
                foreach (var line in File.ReadAllLines(path))
                {
                    var trimmed = line.Trim();
                    if (string.IsNullOrEmpty(trimmed) || trimmed.StartsWith("#"))
                        continue;

                    var eqIndex = trimmed.IndexOf('=');
                    if (eqIndex <= 0) continue;

                    var key = trimmed.Substring(0, eqIndex).Trim();
                    var value = trimmed.Substring(eqIndex + 1).Trim();

                    if (value.Length >= 2 &&
                        ((value[0] == '"' && value[value.Length - 1] == '"') ||
                         (value[0] == '\'' && value[value.Length - 1] == '\'')))
                    {
                        value = value.Substring(1, value.Length - 2);
                    }
                    else if (value.Length >= 1 && (value[0] == '"' || value[0] == '\''))
                    {
                        value = value.Substring(1);
                    }

                    Environment.SetEnvironmentVariable(key, value);
                }
            }
            catch
            {
            }
        }
    }
}
