using System.IO;
using System.Text.Json;

namespace NesoraFuruYMM4Bridge
{
    internal sealed class NesoraFuruInstallation(string root)
    {
        public string LibraryPath => Path.Combine(root, "nesora", "NesoraFuruLib.dll");
        public string DictionaryPath => Path.Combine(root, "dictionaries", "open_jtalk_dic_utf_8-1.11");
        public string ModelPath => Path.Combine(root, "dictionaries", "MMDAgent_Example-1.8", "Voice", "mei", "mei_normal.htsvoice");

        public static NesoraFuruInstallation? Find()
        {
            var locationPath = Path.Combine(
                Environment.GetEnvironmentVariable("LOCALAPPDATA") ?? Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Nesora", "NesoraFuru", "location.txt");
            string[] lines;
            try
            {
                lines = File.ReadAllLines(locationPath);
            }
            catch (FileNotFoundException)
            {
                return null;
            }
            catch (DirectoryNotFoundException)
            {
                return null;
            }

            if (lines.Length < 2 || lines[0] != "1" || !Path.IsPathFullyQualified(lines[1]))
                throw new InvalidDataException($"音諳の location.txt の形式が正しくありません。{locationPath}");

            return new NesoraFuruInstallation(lines[1]);
        }

        public IEnumerable<NesoraFuruVoiceSpeaker> ReadVoices()
        {
            foreach (var folder in Directory.EnumerateDirectories(Path.Combine(root, "voices")))
            {
                var voicePath = Path.Combine(folder, "voice.json");
                var folderName = Path.GetFileName(folder);
                var name = ReadVoiceName(voicePath, folderName);
                if (name is null)
                    continue;

                yield return new NesoraFuruVoiceSpeaker(this, voicePath, folderName, name, useAquesTalk: false);
                yield return new NesoraFuruVoiceSpeaker(this, voicePath, folderName, name, useAquesTalk: true);
            }
        }

        private static string? ReadVoiceName(string voicePath, string folderName)
        {
            try
            {
                using var json = JsonDocument.Parse(File.ReadAllText(voicePath));
                if (json.RootElement.ValueKind != JsonValueKind.Object)
                    return null;
                if (!json.RootElement.TryGetProperty("name", out var name))
                    return folderName;
                if (name.ValueKind != JsonValueKind.String)
                    return null;

                return name.GetString() is { Length: > 0 } displayName ? displayName : folderName;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                return null;
            }
        }
    }
}
