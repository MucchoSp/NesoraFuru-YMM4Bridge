using System.Runtime.InteropServices;

namespace NesoraFuruYMM4Bridge
{
    internal static class NesoraFuruBridge
    {
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate IntPtr SynthesizeWavNative(
            [MarshalAs(UnmanagedType.LPUTF8Str)] string dictionary,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string model,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string json,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string text,
            [MarshalAs(UnmanagedType.LPUTF8Str)] string wav);

        public static void SynthesizeWav(NesoraFuruInstallation installation, string voicePath,
            string text, string filePath, bool useAquesTalk)
        {
            var library = NativeLibrary.Load(installation.LibraryPath);
            try
            {
                var exportName = useAquesTalk ? "nesora_synthesize_wav_aques" : "nesora_synthesize_wav";
                if (!NativeLibrary.TryGetExport(library, exportName, out var export))
                    throw new EntryPointNotFoundException($"音諳本体のDLLに {exportName} がありません。{installation.LibraryPath}");

                var synthesize = Marshal.GetDelegateForFunctionPointer<SynthesizeWavNative>(export);
                var error = synthesize(installation.DictionaryPath, installation.ModelPath, voicePath, text, filePath);
                if (error != IntPtr.Zero)
                    throw new InvalidOperationException($"音諳ふるの音声合成に失敗しました。{Marshal.PtrToStringUTF8(error)}");
            }
            finally
            {
                NativeLibrary.Free(library);
            }
        }
    }
}
