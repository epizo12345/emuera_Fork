# Emuera Web Packager — 開発者向け

現行ソースはversion 1.0.15です。1.0.14の`BINPUT`／`BINPUTS`、1.0.13の`ARRAYSORTLOCALE`、1.0.12の位置指定DIVボタン修正、1.0.11のWebP変換・`.br`/`.gz`除外オプションに加えて、以下のWebランタイム／UI改善を取り込んでいます。利用者の操作やCloudflare R2 + Worker 0円公開手順は[使い方](使い方.md)、package形式は[Web版パッケージ仕様](../../プロジェクト資料/Web版/03_ゲームデータパッケージ仕様.md)を参照してください。

- **省メモリ化と起動・遷移修正**: `WebZipVirtualFs` のストリーミング読み込み（単一パス `BuildLazyIndex`・`LowMemoryMode` によるPC向けGC抑制）、`{ ... }` 継続行を跨ぐ関数スライス切り出しバグ修正、`display-window.js` の `ResizeObserver` 同期＋タイトル復帰時の表示領域リセット修正。
- **操作UI追加**: ツールバー「早送り」（右クリック／ESC相当）、ON/OFF切替式の大型フローティングテンキー（`0`〜`9`・`Enter`・`BS`・`C`・`-`・左右配置切替・ヘッダー早送り・`ONEINPUT`即送信）、および「セーブ管理」のまとめてZIP書き出し／ZIPのまま一括取り込み（iPad向けファイル選択緩和）。
- **フロントエンド最適化の本体統合**: ダークボタン視認性、タッチドラッグ閾値緩和（`4px → 14px`）、`positionLockedButtons` バッチ計測、IndexedDB `durability: 'relaxed'`、`MutationObserver` の `rAF` 集約、汎用PWAマニフェストを `Web/Emuera.Web/wwwroot/` へ統合。

1.0.15はRuntime UX16-08-RC3-Compat114を同梱します。1.0.14はRuntime UX16-08-RC3-Compat113を同梱します。1.0.13はRuntime UX16-08-RC3-Compat112を同梱します。1.0.12はRuntime UX16-08-RC3-Compat111を同梱します。1.0.11は1.0.10と同じRuntime UX16-08-RC3-Compat110を同梱します。1.0.10はRuntime UX16-08-RC3-Compat110を同梱し、1.0.9の機能（GETKEY修正を含む）を維持し、「ＭＳ ゴシック」「MS Gothic」指定をBIZ UDゴシック（OFL）で代替できるようにしました。端末にMS Gothicがある場合はそれを優先します。

- 冬眠装置向けSAVECHARA／LOADCHARA／FIND_CHARADATA／CHKCHARADATAと、上部「キャラdat」の一覧・メモ・取り込み・書き出し。再読込時にもコミット済みdatを復元。
- CLEARTEXTBOXを入力欄だけの消去へ修正し、表示履歴・Island・LINECOUNTを保持。
- HTML_GETPRINTEDSTR／HTML_POPPRINTINGSTRで検証済みの画像・図形・書式情報を保持。全HTML形式の再構成対応ではありません。
- フォーカス枠をゲーム表示の外側へ配置し、文字上端の薄さを解消。
- 仮想表示する部分をsurface基準で描画し、小数倍率と履歴変化に伴う文字の画素位置・行間の揺れを抑制。履歴閲覧と末尾追従を維持。

- 通常セーブ／globalとキャラdatは別の保存対象です。通常セーブの書き出しにdatやmacroは含まれません。必要なものを各パネルから書き出してください。
- 保存先はorigin・gameId・profileIdごと。DB schema2へ更新した同じoriginを、旧schema1のWeb版で開くとVersionErrorになる場合があります。旧版の確認は別origin、または別のブラウザプロファイルで行ってください。URLの ?profile を変えるだけでは、旧版とのIndexedDB形式の互換問題を回避できません。同一originではDB名が共通で、profileIdは保存レコードの区分です。更新前に必要なファイルをバックアップしてください。
- GETKEYは押下中のキー／マウスボタンと左右別の修飾キーを返します。実際のフォーカス喪失やIME開始で状態を解除します。GETKEYTRIGGEREDやブラウザ予約キー等は別契約・未対応です。詳細と環境上の制約はRELEASE_NOTES.mdを参照してください。
- HTML履歴は画像／図形等の検証済み範囲のみ。Group/DIV/Island、特殊寸法などの完全再構成は未対応・保留です。
- surface下端の1px背景帯に微小なRGB差が残ります。文字領域の安定と画面全体の完全一致は区別します。
- ユーザー受入は今回環境の冬眠dat・入力/HTML・文字上端・ダンジョン移動。全ブラウザ・DPR/zoom・長時間動作を保証しません。NGO上端約2行の許容済み見切れ、GDRAWGWITHMASK等の残件も維持。
- キャラdatはNative binary形式。Web資源上限は64MiB/ファイル、256キャラ、起動時4096ファイル/512MiB、portable leaf200文字。同期式関数内のSAVECHARAは安全に中断できないため保存前に拒否します。
- 配布入力には個人macro.txt、セーブ、キャラdat、ログを置かないでください。Packagerがすべて自動除外する保証はありません。利用権のあるクリーンな配布用コピーを用意します。


既存1.0.6はAWAITの非入力待機とGDRAWGの通常／色補正画像コピーを追加し、Runtime UX16-08-RC3-Compat106を同梱します。AWAITは逆引き合体でユーザー確認済み。GDRAWGはブラウザで問題なしとの確認済みですが具体的操作経路は未指定です。他の実ゲーム全経路・全命令への対応や速度改善は主張しません。GDRAWGWITHMASKと添字なし色行列CMの共有処理例外は保守残件です。

既存1.0.5は位置指定DIV／HTML Islandの不要な自動折返し、入れ子absolute DIVの画面基準配置、1512×864の論理描画領域、Native互換HTML_TAGSPLITを含みます。ターンエンド確認、神格習合のカード・決定／戻る・戻る操作、NGOの実ゲーム表示復帰はユーザー確認済みです。NGO上端約2行の見切れは既知の許容制約で、864pxを維持します。NGOの後続進行は実ゲーム受入済みとはしません。短いfixtureでは右クリック後の次入力まで確認しています。正式成果物の出自は生成元の採用commitとソース一覧SHAで識別します。

1.0.4はQUIT後の正常終了・タイトル復帰、連続PRINTC系の物理行配置、通常フローのHTMLボタン折返し、説明付きnonbuttonとHTML Islandのtooltipを改善しています。従来の4実ゲームケースに加え、日記帳の称号一覧／一覧2／一覧3／EXをユーザー受入済みです。ゲームオーバー／エンディング等の未確認経路は別に記録します。

1.0.3は、受入済みマクロ入力・スキップ互換性と上部のマクロ停止UIを含むUX16-08-RC3-MacroStopを使用します。通常操作とスキップなしマクロの強制待機、StopMesskip、保存・ロック待ちは維持します。診断seed・固定時刻・比較policyは含みません。

1.0.2は表示・入力・セーブ取込／キャンセル後のタイトル復帰、WARNING、スケールフィットを含むUX16-08-RC3を使用します。Webの配布ビルド条件はRelease / RunAOTCompilation=true / WasmStripILAfterAOT=false / EnableErbExecutionProfiler=falseです。IL保持はAOTの無効化ではなく、IL削除版とのサイズ・速度差は未測定です。SHA出力領域・root-prefix再利用は割当削減のみ確認済みで、速度改善を保証しません。

GUIを開かず同じ生成処理を実行する場合は、ZIPを展開したフォルダで `EmueraWebPackager.exe --package <game-folder> <new-output-folder> [--png-webp] [--no-precompressed]` を使用できます。`--png-webp`はGUIの「PNGをWebPに圧縮」、`--no-precompressed`は「.br/.gzを出力しない」と同じです。新規出力先のみ受け付け、隣接するsealed runtime-templateを使います。未知の引数・生成失敗は終了コード1となります。

## Fキーとmacro.txt

- ゲームのタブがアクティブでページ／ゲーム入力へフォーカスがある間、F1～F12で選択グループのマクロを入力欄へ呼び出し、Shift＋F1～F12で非空の入力内容を登録します。Ctrl＋0～9で10グループを切り替えます。通常INPUTでは呼出後にEnterで実行します。ONEINPUT／AnyKey、ゲーム側キー入力待ちでは実機の入力契約が優先されます。
- ブラウザがFキーやCtrl＋数字を使う場合は、上部「マクロ操作」からグループ選択・呼出・登録を行えます。設定や編集欄、IME変換中、別タブには誤発火しない設計です。全ブラウザ／OS IME／itchでの動作は保証していません。
- 「macro.txtを読み込む」は全内容の検証とプレビュー後、確認して全10グループ・120スロットを置換します。未指定スロットは空、未指定グループ名は初期名。選択中グループは維持し、取消・不正・保存失敗では既存の登録を維持します。上限1MiB、不正行・重複・範囲外は全体拒否です。
- 「macro.txtを書き出す」は実機形式のCP932／BOMなし／CRLFでダウンロードします。CP932に表現できない内容、往復で別文字になる内容、改行等は拒否し、黙って?に置換しません。読込・書出だけでは実行しません。
- 通常登録はブラウザのlocalStorageへ自動保存し、origin・gameId・profileIdごとに分かれます。失敗時は未保存を表示します。ブラウザ間や公開先の移動にはmacro.txtの書出・読込を使えます。
- **セーブデータの書き出しにはマクロは含まれません。** セーブ管理とは別にmacro.txtを保存してください。個人macro.txt・セーブ・登録内容を配布物へ含めないでください。Packagerの既存入力収集はData/macro.txtを含め得るため、配布用ゲーム入力には個人ファイルを置かないでください。

## Release一式と配信構成

Packagerの配布はGitHub Releasesへruntime-template付きZIPを添付する方針です。EXE単体では起動できないためZIP全体を使います。ShinEra本体やゲームデータは付属せず、利用者が自分のゲームフォルダを別途選択します。公開済み[1.0.4 Release](https://github.com/epizo12345/emuera_Fork/releases/tag/web-packager-v1.0.4)と旧版の配布ZIP・チェックサムを保持します。[1.0.5 Release](https://github.com/epizo12345/emuera_Fork/releases/tag/web-packager-v1.0.5)でゲームなしのツールZIPとチェックサムを配布します。1.0.1の公開履歴は保持します。

大規模ゲーム（AOT `dotnet.native.*.wasm` や `p1b-data/*.zip` が25MiBを超える構成）を無料で配信する場合は、Cloudflare R2へ `rclone sync` し、R2バケットをバインドしたCloudflare Worker 1枚で配信する構成を推奨します（`_framework/` は `immutable`、それ以外の `.html`/`.js`/`.css` は `no-cache` + `ETag`/`304` で更新時のキャッシュ崩れを防止）。具体的な手順と `worker.js` は[使い方](使い方.md)を参照してください。

## 構成

- `Core/Packager.cs`: game root検出、入力snapshot、差分、manifest・ZIP生成/検証、安全なstagingとatomic promotion、前版の保持。
- `Core/PreviewServer.cs`: loopback preview server。GUIが所有するlistenerだけを停止します。
- `Gui/MainForm.cs`: Windows Formsの入力、進捗、build、preview操作。
- `Tests/`: Core package、Runtime extractor、入力保護、失敗時の既存出力保護を確認します。
- `Gui.Tests/`: GUIを表示せず、画面項目とbuildイベントを確認します。

## package作成の境界

1. 選択されたgame rootを解決し、対象ファイルのpath/size/SHAをsnapshotにする。
2. resource参照、case-insensitive path、リンク、save除外などを検証する。
3. 選択したRuntime templateのfile list/SHA sealを検証する。
4. 新しい`.building-*`へ出力し、全packageとitch ZIPを再検証する。
5. 検証後だけ出力を昇格する。未所有の出力を上書きせず、既存owned outputは`.previous-*`へ保全する。

SHAは選択した現在bytesと出力の同一性を確認するための値で、公式release identityの条件ではありません。入力ゲームフォルダは読み取り専用です。

## build / test

`.NET 10 SDK`を用意し、repo rootから名前を一意に指定します。同じ名前の成果が既にあれば上書きせず失敗します。失敗時のログと出力は調査用に残ります。

```powershell
.\tools\EmueraWebPackager\build.ps1 -Mode Test -Name local-check-01
.\tools\EmueraWebPackager\build.ps1 -Mode Publish -Name release-1-0-8-check
```

省略可能な`-OutputDirectory`と`-ArtifactsPath`で試験結果とMSBuild成果物の保存先を分けられます。コミット済みsourceから隔離buildするときは、どちらもsource export外の新しいタスク専用directoryを指定してください。指定しない場合、従来どおり`artifacts/EmueraWebPackager/<name>/`とrepo内`artifacts/`を使います。PublishはWindows `win-x64` self-contained single-file GUIを生成します。公開・uploadはこのscriptでは行いません。

コミット済みsourceからAOT RuntimeとPackager EXEを作成した後は、`New-ReleaseBundle.ps1`でsealed `runtime-template`、利用手順、ライセンスを含むZIPとSHA256SUMS、Release Notesをまとめます。コンパイル入力とビルド条件が一致する受入済み成果物を再利用する場合は、入力ファイルのSHA一覧、元ビルドのsource revision、採用commitとの対応を別途記録します。commitしただけではEXEやWasm内のsource revisionは更新されません。このscriptもローカル生成だけを行い、GitHubへ接続しません。出力directoryは新規とし、ビルド成果物はsource export外へ指定してください。

`PackagerExePath`には`build.ps1 -Mode Publish`の出力、`RuntimeTemplatePath`にはproduction AOT publishの`wwwroot`を指定します。`OutputDirectory`はsource exportの外にある新規directory、`ArtifactsPath`はsource exportの外にある同じビルドの中間・最終出力先、`SourceCommit`は生成元の40桁commit SHAです。Release用ZIP、`SHA256SUMS.txt`、`RELEASE_NOTES.md`が作られます。既存のPackager Core `seal` commandでmanifestを作り、licenseは`license.md`、`licenses/`、runtime-templateのOFL noticeから含めます。

```powershell
.\tools\EmueraWebPackager\New-ReleaseBundle.ps1 `
  -PackagerExePath <isolated-publish>\EmueraWebPackager.exe `
  -RuntimeTemplatePath <isolated-aot-publish>\wwwroot `
  -OutputDirectory <new-release-directory> `
  -ArtifactsPath <isolated-build-artifacts> `
  -SourceCommit <40-digit-commit-sha> `
  -SourceTreeSha256 <64-digit-source-file-table-sha256>
```

検証範囲の恒久的な要約は[Web版の検証済み機能](../../プロジェクト資料/Web版/08_検証済み機能.md)を参照してください。個々の実行ログはローカルの受入記録であり、このソース配布には含めていません。

1.0.2では依存のライセンス通知をsealed runtime-templateへ同梱し、生成Webへ引き継ぎます。AOT=true／WasmStripILAfterAOT=falseはIL保持の配布条件で、AOT無効化ではありません。依存監査は確認日時と対象版に限るため公開直前にも確認し、ゲーム・画像・口上の再配布権は別途確認してください。

Windows Packagerのself-contained NETCore／WindowsDesktopとbrowser-wasm実行資材は10.0.12です。SDK 10.0.112／wasm-tools 10.0.112を使用し、SkiaSharp等の版と採用済みレイアウトを維持します。この10.0.12版はLOADと操作、縮小クリック、セーブ入出力後のタイトル復帰、実ドウマン戦のWARNING点滅をユーザーが確認済みです。全ゲーム・全ブラウザの互換性、長時間プレイ、実OS IME、itch上の動作を保証するものではありません。
