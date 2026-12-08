# Nesora Furu YMM4 Bridge
音諳零号機四型をゆっくりムービーメーカー4から使えるようにするためのプラグインです。
https://github.com/MucchoSp/NesoraFuru

とりあえず何かしらのアプリケーションでしゃべらせたいなって思って作ったものなので、そんなに使い勝手はよくないかもしれない

## 音諳のマネージャーアプリとの連携

音諳のマネージャーを起動して本体の場所を登録してください。<br>
https://github.com/MucchoSp/NesoraFuruVoiceManager <br>
プラグインは `%LOCALAPPDATA%\Nesora\NesoraFuru\location.txt` の形式バージョン `1` を確認し、2行目に書かれた本体フォルダーの `nesora\NesoraFuruLib.dll`、`dictionaries`、`voices\<話者フォルダー>\voice.json` を使います。声を追加した場合は、YMM4の音声一覧を再読込してください。

漢字かな交じりのセリフを読み上げるには通常の話者を選びます。YMM4の「発音」欄で読みやアクセントを編集する場合は、同じ話者の「(AquesTalk記法)」を選びます。たとえば `コ'ンニチワ。` のように入力できます。記法は音諳本体が受け付ける範囲で、現行の本体は一度に一文を処理します。数字読みタグを含むセリフや複数文をまとめて読み上げる場合は通常の話者を選んでください。
