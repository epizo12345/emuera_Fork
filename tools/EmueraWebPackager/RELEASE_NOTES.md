# Emuera Web Packager 1.0.15 — Release Notes

1.0.15は、WebAssemblyランタイムの省メモリ化・不具合修正に加えて、タッチ端末やWeb公開向けの操作UI（早送りボタン・大型テンキー・セーブ一括ZIP書き出し/取り込み）とフロントエンド最適化を本体へ統合しました。1.0.14までの機能（`BINPUT`／`BINPUTS`、`ARRAYSORTLOCALE`、PNGのWebP圧縮、`.br`／`.gz`除外オプション、既存の保存保護）もすべて維持しています。

## 主な変更点

- **省メモリ化・起動高速化**: `WebZipVirtualFs` によるZIP直接ストリーミング読み込み、単一パス `BuildLazyIndex`、`LowMemoryMode` によるPC向けGC抑制、画像16件LRUキャッシュを追加しました。
- **不具合修正**: `{ ... }` 継続行を含むERB関数の遅延読み込みエラー、およびタイトル復帰後に画面上半分が描画されない不具合（`ResizeObserver` 同期・表示領域リセット）を修正しました。
- **Web版UI追加**: ツールバー「早送り」（右クリック／ESC相当）、ツールバーからON/OFFできる大型フローティングテンキー（`0`〜`9`・`Enter`・`BS`・`C`・`-`・左右配置切替・ヘッダー早送り・`ONEINPUT`即送信）、および「セーブ管理」のまとめてZIP書き出し／ZIPのまま一括取り込み（iPad向けファイル選択緩和）を追加しました。
- **フロントエンド最適化の本体統合**: ダークボタン視認性、タッチドラッグ閾値緩和（`4px → 14px`）、`positionLockedButtons` バッチ計測、IndexedDB `durability: 'relaxed'`、`MutationObserver` の `rAF` 集約、汎用PWAマニフェストを同梱しました。
- **公開手順の拡充**: `使い方.md` に Cloudflare R2 + Worker による無料公開手順（`worker.js` サンプル付き）を追記しました。

## ビルド条件と出自

- Packager 1.0.15／Runtime UX16-08-RC3-Compat114。Windows／browser-wasm runtime 10.0.12、SkiaSharp 4.150.1を維持。
- RuntimeのAOTビルドは `Release / RunAOTCompilation=true / EnableErbExecutionProfiler=false` で行いました。
- Runtimeソースcommit: `{{SOURCE_COMMIT}}`
- Runtimeソース一覧SHA256: `{{SOURCE_TREE_SHA256}}`
- Packager版・資料commit: `{{PACKAGER_COMMIT}}`
- Packagerソース一覧SHA256: `{{PACKAGER_SOURCE_TREE_SHA256}}`

## 利用

`EmueraWebPackager-1.0.15-win-x64.zip` と `SHA256SUMS.txt` を照合し、新規フォルダへ展開してください。実EXEでクリーンな配布用ゲーム入力と新しい出力先を指定します。CLIは `--package <game-folder> <new-output-folder> [--png-webp] [--no-precompressed]` です。技術検証はゲーム素材の再配布許諾を保証しません。

## 既知の制約

- PC・タブレット推奨です（スマホは横画面＋高メモリ機種向け、4GB RAM端末はメモリ上限によりリロードが発生する場合があります）。
- `ARRAYSORTLOCALE`で`zh-CN`／`zh-TW`など中国語の言語名を使うと文字コード順になります。
- `#DIMS RESIZABLE`（可変長配列）はWeb版に未対応です。
- その他は1.0.14から変わりません。同梱READMEと使い方を参照してください。
