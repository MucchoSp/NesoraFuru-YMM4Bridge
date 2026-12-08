using YukkuriMovieMaker.Plugin.Voice;

namespace NesoraFuruYMM4Bridge
{
    public class NesoraFuruVoicePlugin : IVoicePlugin
    {
        private volatile NesoraFuruVoiceSpeaker[]? voices;

        /// <summary>
        /// プラグインの名前
        /// </summary>
        public string Name => "音諳零号機四型-YMM4ブリッジ";

        /// <summary>
        /// 声質一覧
        /// IVoiceSpeakerのインスタンスは毎回作成しても良い（キャッシュする必要はない）
        /// 呼び出しごとに増減しても良い
        /// </summary>
        public IEnumerable<IVoiceSpeaker> Voices => voices ?? [];

        /// <summary>
        /// VoicesをUpdateVoicesAsync()で更新可能な場合はtrue。固定の場合はfalse。
        /// </summary>
        public bool CanUpdateVoices => true;

        /// <summary>
        /// Voicesのキャッシュが作成されている場合はtrue。作成されていない場合はfalse。
        /// falseの場合、YMM4起動時にUpdateVoicesAsync()が呼ばれる。
        /// </summary>
        public bool IsVoicesCached => voices is not null;

        /// <summary>
        /// マネージャーが登録した場所から話者一覧を再読込する。
        /// </summary>
        public async Task UpdateVoicesAsync()
        {
            voices = await Task.Run(() =>
                NesoraFuruInstallation.Find()?.ReadVoices()
                    .OrderBy(voice => voice.SpeakerName, StringComparer.Ordinal)
                    .ToArray() ?? []);
        }
    }
}
