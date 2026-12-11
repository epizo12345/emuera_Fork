# Emuera Web Packager 1.0.14 — Release Notes

1.0.14は、新しい命令`BINPUT`／`BINPUTS`（今押せるボタンの値だけ受け付ける入力）に対応します。1.0.13の`ARRAYSORTLOCALE`、1.0.12の修正、1.0.11の機能（PNGのWebP圧縮、`.br`／`.gz`を出力しないオプション）と既存の保存保護を維持します。

## 対応: BINPUT／BINPUTS

- MAIN版から移植しました。引数とRESULT／RESULTSは`INPUT`／`INPUTS`と同じです。ShinEraTenseiP 0.6.3が使っており、1.0.13以前のRuntimeでは起動時にエラーになっていました。
- ボタンに無い値や古いボタンの値は、表示もERB実行もせずに弾き、入力待ちのままにします。デフォルト値は通します。マクロの途中で弾かれた場合はマクロを止めます。
- 押せるボタンが1つも無いときは、行番号付きのスクリプトエラーになります。

## ビルド条件と出自

- Packager 1.0.14／Runtime UX16-08-RC3-Compat113。Windows／browser-wasm runtime 10.0.12、SkiaSharp 4.150.1を維持。
- RuntimeのAOTビルドは.NET SDK 10.0.303／wasm-tools workload 10.0.11（Emscripten 3.1.56）で行いました。
- Runtimeソースcommit: `{{SOURCE_COMMIT}}`
- Runtimeソース一覧SHA256: `{{SOURCE_TREE_SHA256}}`
- Packager版・資料commit: `{{PACKAGER_COMMIT}}`
- Packagerソース一覧SHA256: `{{PACKAGER_SOURCE_TREE_SHA256}}`

## 利用

EmueraWebPackager-1.0.14-win-x64.zipとSHA256SUMS.txtを照合し、新規フォルダへ展開してください。実EXEでクリーンな配布用ゲーム入力と新しい出力先を指定します。CLIは `--package <game-folder> <new-output-folder> [--png-webp] [--no-precompressed]` です。ツールZIPとゲーム入りitch ZIPは別物です。itchへのアップロードは利用者が行います。技術検証はゲーム素材の再配布許諾を保証しません。

## 既知の制約

- `ARRAYSORTLOCALE`で`zh-CN`（ピンイン順）／`zh-TW`（画数順）など中国語の言語名を使うと、エラーにならず文字コード順になります。ブラウザ版.NETのICUデータに中国語の並び規則がないためです。デスクトップ版では正しく並びます。
- `#DIMS RESIZABLE`（可変長配列）はWeb版に未対応です。
- その他は1.0.13から変わりません。同梱READMEと使い方を参照してください。
