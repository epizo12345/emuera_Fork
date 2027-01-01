# Emuera Web Packager — 更新履歴

## 1.0.15 — 省メモリ化・早送り・テンキー・ZIPセーブ一括移行

- WebAssemblyランタイムのメモリ使用量を削減（`WebZipVirtualFs` のストリーミング読み込み・単一パス `BuildLazyIndex`・`LowMemoryMode` によるPC向けGC抑制・画像16件LRUキャッシュ）。
- `{ ... }` 継続行を含むERB関数の遅延読み込みスライス切り出し不具合を修正。
- タイトル復帰後に画面上半分が描画されない不具合を修正（`display-window.js` の `ResizeObserver` 同期＋`ReturnToTitle` 時の表示領域リセット）。
- タッチ端末・Web版向けUIを追加：ツールバー「早送り」（右クリック／ESC相当）、ON/OFF切替式の大型フローティングテンキー（`0`〜`9`・`Enter`・`BS`・`C`・`-`・左右配置切替・ヘッダー早送り・`ONEINPUT`即送信）、「セーブ管理」のまとめてZIP書き出し／ZIPのまま一括取り込み（iPad向けファイル選択緩和）。
- ダークボタン視認性・タッチドラッグ閾値緩和・`positionLockedButtons` バッチ計測・IndexedDB `durability: 'relaxed'`・`MutationObserver` の `rAF` 集約・汎用PWAマニフェストを本体へ統合。
- `使い方.md` / `README.md` に Cloudflare R2 + Worker による無料公開手順を追記。
- Runtime UX16-08-RC3-Compat114。

## 1.0.14 — BINPUT／BINPUTS

- 新しい命令`BINPUT`／`BINPUTS`に対応（MAIN版から移植）。引数とRESULT／RESULTSは`INPUT`／`INPUTS`と同じで、今押せるボタンの値だけを受け付けます。ShinEraTenseiP 0.6.3が使っており、1.0.13以前のRuntimeでは起動時にエラーになっていました。
- ボタンに無い値や古いボタンの値は、表示もERB実行もせずに弾き、入力待ちのままにします。デフォルト値は通します。マクロの途中で弾かれた場合はマクロを止めます。
- 押せるボタンが1つも無いときは、行番号付きのスクリプトエラーになります。
- Runtime UX16-08-RC3-Compat113。

## 1.0.13 — ARRAYSORTLOCALE

- 新しい命令`ARRAYSORTLOCALE 配列, 言語名, FORWARD|BACK, 開始, 個数`に対応（MAIN版から移植）。eraMegaten／eraTenseiの新しい版がキャラ名の並び替えに使っており、1.0.12以前のRuntimeでは読み込み時にエラーになっていました。
- `ja-JP`（かなの50音順、全角／半角とひらがな／カタカナの違いを無視）と`ko-KR`はデスクトップ版と同じ順になります。ブラウザの言語設定には左右されません（Runtimeは全言語のICUデータを読み込みます。約1.5MB）。
- 制限: `zh-CN`／`zh-TW`など中国語の言語名はエラーにならず文字コード順になります（ブラウザ版.NETのICUデータに中国語の並び規則がないため）。
- Runtime UX16-08-RC3-Compat112。

## 1.0.12 — ボタン内の位置指定DIV

- 文字と`<div xpos=…>`を同じ`<button>`に入れた表示が、行の左端へ飛ぶ不具合を修正（ブラウザ版のみ）。ShinEraの2Dダンジョンでマップクリック移動をONにすると、自キャラのマスが左端へ飛び＠が消えていました。
- 位置指定DIVだけのボタンは従来どおり行の左端基準で配置します。
- Runtime UX16-08-RC3-Compat111。RuntimeのAOTビルドはSDK 10.0.303／wasm-tools 10.0.11で行いました（runtime 10.0.12は維持）。

## 1.0.11 — PNGのWebP圧縮

- 「PNGをWebPに圧縮（名前は.pngのまま・非可逆）」オプションを追加（CLIは`--png-webp`）。package内のPNGを品質90のWebPへ変換し、itch.ioの展開後500MB制限に収めやすくします。ShinEra 0.5.10では画像388MiB→98MiB、Web出力536MB→231MBでした。
- ERBが`.png`名を直書きしていても動くよう、ファイル名は変えず中身だけを置き換えます。WebPのほうが大きい画像、読めない画像は元のまま入れます。入力ゲームフォルダは変更しません。
- 「.br/.gzを出力しない（itch.io向け）」オプションを追加（CLIは`--no-precompressed`）。itch.ioは圧縮版を出し分けないため使われない`.br`／`.gz`（約26MB）を出力とitch ZIPから除きます。
- どちらも既定は無効で、無効時の出力は1.0.10と同じです。Runtimeは1.0.10と同一（UX16-08-RC3-Compat110）です。

## 1.0.10 — フォント代替

- 「ＭＳ ゴシック」「MS Gothic」が使えない環境（Mac／Linux／スマートフォン、Braveのフィンガープリント対策など）で文字幅が崩れる問題を修正。等幅のBIZ UDゴシック（OFL、woff2 約2.2MB）を同梱し、MS Gothicがあればそれを優先します。
- 文字幅計測の前にフォント読込を待ちます。
- 1.0.9の機能を維持。Runtime UX16-08-RC3-Compat110。C#／wasmは1.0.9と同一ソースです。

## 1.0.9 — GETKEY互換性修正

- GETKEYが普通の入力欄からの押下、左右別の修飾キー、マウスボタン状態を参照できるようにし、GETKEY照会では状態を消費しません。
- ゲーム入力DOMの更新では押下状態を維持し、実際のfocus loss／IME開始時には解除します。
- 1.0.8の機能と配布条件を維持。GETKEYTRIGGERED、ブラウザ予約キー、X1/Back競合、VK6の物理操作、全ブラウザ／IME保証は対象外です。
- Runtime UX16-08-RC3-Compat109。.NET 10.0.12／SkiaSharp 4.150.1を維持します。

## 1.0.8 — 2026-10-05（配布候補）

- 冬眠装置向けSAVECHARA／LOADCHARA／FIND_CHARADATA／CHKCHARADATAと、上部「キャラdat」の一覧・メモ・取り込み・書き出し。再読込時にもコミット済みdatを復元。
- CLEARTEXTBOXを入力欄だけの消去へ修正し、表示履歴・Island・LINECOUNTを保持。
- HTML_GETPRINTEDSTR／HTML_POPPRINTINGSTRで検証済みの画像・図形・書式情報を保持。全HTML形式の再構成対応ではありません。
- フォーカス枠をゲーム表示の外側へ配置し、文字上端の薄さを解消。
- 仮想表示する部分をsurface基準で描画し、小数倍率と履歴変化に伴う文字の画素位置・行間の揺れを抑制。履歴閲覧と末尾追従を維持。

Runtime UX16-08-RC3-Compat108、.NET10.0.12／Skia4.150.1を維持。未測定の速度改善や全命令互換性は主張しません。

## 1.0.7 — 2026-10-05（配布候補）

- F1～F12の登録・呼出、Ctrl＋数字のグループ切替と、上部「マクロ操作」の代替UIを追加。ゲーム側のキー入力待ちを優先し、通常入力では呼出だけで実行しない。
- 実機互換macro.txtの検証・確認後の全体置換と、CP932／BOMなし／CRLFのダウンロードに対応。表現できない内容は拒否。
- ブラウザ内自動保存をorigin・gameId・profileIdごとに保持。ブラウザ／公開先移動はmacro.txtで行い、セーブ出力と分離。
- Runtime UX16-08-RC3-Compat107、.NET10.0.12、既存のマクロ停止と保存保護を維持。受入範囲を全ブラウザ・OS IME・itchへ拡大せず、速度改善率を主張しない。

## 1.0.6 — 2026-10-04

- AWAITを非入力待機として実装し、表示の反映後に安全に継続。0／省略に固定待ちを追加せず、正値の待機とRuntime世代・保存ACKの保護を維持。
- GDRAWGの通常／色補正付き画像コピー、切り出し、拡縮、自己コピーに対応。画像更新時にSpriteG表示キャッシュを更新。
- Packager／sealed templateの識別を1.0.6／UX16-08-RC3-Compat106へ更新。.NET10.0.12と既存レイアウトを維持。
- 全命令対応や速度改善を示す更新ではない。GDRAWGWITHMASK等の未実装は残る。

## 1.0.5 — 2026-10-04

- DIV／HTML Islandの不要な折返しによるターンエンド確認の枠外表示を修正。
- 入れ子absolute DIVをゲーム画面基準へ揃え、神格習合のカード位置ずれを修正。
- 論理描画領域1512×864pxを描画・CLIENTHEIGHT・Scale Fit・入力座標で統一。神格習合の決定／戻るを表示・操作可能にした。
- HTML_TAGSPLITをNative互換で実装し、NGOイベントの表示中の未対応例外を解消。
- NGO上端約2行の見切れは許容制約。実ゲームの後続進行全体は未確認。
- Packager EXE、template識別、配布資料、出自情報を1.0.5へ統一。

## 1.0.4 — 既存公開版を保持

- PRINTC／PRINTLCと連結HTMLボタンの物理行配置、nonbutton／Islandのtooltipを改善。
- QUIT後の正常終了案内と、保存成功後のタイトル復帰を追加。

## 1.0.3／1.0.2 — 既存履歴を保持

- マクロ入力・待機互換性、赤いマクロ停止と停止後の通常操作。
- 表示、セーブ入出力後のタイトル復帰、WARNING、Scale Fit、.NET 10.0.12。
