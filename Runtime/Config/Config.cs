using MinorShift.Emuera.Runtime.Utils;
using MinorShift.Emuera.UI;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using MinorShift.Emuera.UI.Framework;

namespace MinorShift.Emuera.Runtime.Config;


internal static class Config
{

    #region config

    public static Encoding Encode = Encoding.GetEncoding("SHIFT-JIS");
    public static Encoding SaveEncode = Encoding.GetEncoding("SHIFT-JIS");
    private static Dictionary<ConfigCode, string> nameDic;
    public static string GetConfigName(ConfigCode code)
    {
        return nameDic[code];
    }

    public static void SetConfig(ConfigData instance)
    {
        nameDic = instance.GetConfigNameDic();
        IgnoreCase = instance.GetConfigValue<bool>(ConfigCode.IgnoreCase);
        if (IgnoreCase)
        {
            StringComparison = StringComparison.OrdinalIgnoreCase;
            StrComper = StringComparer.OrdinalIgnoreCase;
        }
        else
        {
            StringComparison = StringComparison.Ordinal;
            StrComper = StringComparer.Ordinal;
        }
        UseRenameFile = instance.GetConfigValue<bool>(ConfigCode.UseRenameFile);
        UseReplaceFile = instance.GetConfigValue<bool>(ConfigCode.UseReplaceFile);
        UseMouse = instance.GetConfigValue<bool>(ConfigCode.UseMouse);
        UseMenu = instance.GetConfigValue<bool>(ConfigCode.UseMenu);
        UseDebugCommand = instance.GetConfigValue<bool>(ConfigCode.UseDebugCommand);
        AllowMultipleInstances = instance.GetConfigValue<bool>(ConfigCode.AllowMultipleInstances);
        AutoSave = instance.GetConfigValue<bool>(ConfigCode.AutoSave);
        UseKeyMacro = instance.GetConfigValue<bool>(ConfigCode.UseKeyMacro);
        SizableWindow = instance.GetConfigValue<bool>(ConfigCode.SizableWindow);
        //UseImageBuffer = instance.GetConfigValue<bool>(ConfigCode.UseImageBuffer);
        TextDrawingMode = instance.GetConfigValue<TextDrawingMode>(ConfigCode.TextDrawingMode);
        WindowX = instance.GetConfigValue<int>(ConfigCode.WindowX);
        WindowY = instance.GetConfigValue<int>(ConfigCode.WindowY);
        WindowPosX = instance.GetConfigValue<int>(ConfigCode.WindowPosX);
        WindowPosY = instance.GetConfigValue<int>(ConfigCode.WindowPosY);
        SetWindowPos = instance.GetConfigValue<bool>(ConfigCode.SetWindowPos);
        MaxLog = instance.GetConfigValue<int>(ConfigCode.MaxLog);
        PrintCPerLine = instance.GetConfigValue<int>(ConfigCode.PrintCPerLine);
        PrintCLength = instance.GetConfigValue<int>(ConfigCode.PrintCLength);
        ForeColor = instance.GetConfigValue<Color>(ConfigCode.ForeColor);
        BackColor = instance.GetConfigValue<Color>(ConfigCode.BackColor);
        FocusColor = instance.GetConfigValue<Color>(ConfigCode.FocusColor);
        LogColor = instance.GetConfigValue<Color>(ConfigCode.LogColor);
        FontSize = instance.GetConfigValue<int>(ConfigCode.FontSize);
        FontName = instance.GetConfigValue<string>(ConfigCode.FontName);
        LineHeight = instance.GetConfigValue<int>(ConfigCode.LineHeight);
        FPS = instance.GetConfigValue<int>(ConfigCode.FPS);
        //SkipFrame = instance.GetConfigValue<int>(ConfigCode.SkipFrame);
        ScrollHeight = instance.GetConfigValue<int>(ConfigCode.ScrollHeight);
        InfiniteLoopAlertTime = instance.GetConfigValue<int>(ConfigCode.InfiniteLoopAlertTime);
        SaveDataNos = instance.GetConfigValue<int>(ConfigCode.SaveDataNos);
        WarnBackCompatibility = instance.GetConfigValue<bool>(ConfigCode.WarnBackCompatibility);
        WindowMaximixed = instance.GetConfigValue<bool>(ConfigCode.WindowMaximixed);
        WarnNormalFunctionOverloading = instance.GetConfigValue<bool>(ConfigCode.WarnNormalFunctionOverloading);
        SearchSubdirectory = instance.GetConfigValue<bool>(ConfigCode.SearchSubdirectory);
        SortWithFilename = instance.GetConfigValue<bool>(ConfigCode.SortWithFilename);

        AllowFunctionOverloading = instance.GetConfigValue<bool>(ConfigCode.AllowFunctionOverloading);
        if (!AllowFunctionOverloading)
            WarnFunctionOverloading = true;
        else
            WarnFunctionOverloading = instance.GetConfigValue<bool>(ConfigCode.WarnFunctionOverloading);

        DisplayWarningLevel = instance.GetConfigValue<int>(ConfigCode.DisplayWarningLevel);
        DisplayReport = instance.GetConfigValue<bool>(ConfigCode.DisplayReport);
        ReduceArgumentOnLoad = instance.GetConfigValue<ReduceArgumentOnLoadFlag>(ConfigCode.ReduceArgumentOnLoad);
        IgnoreUncalledFunction = instance.GetConfigValue<bool>(ConfigCode.IgnoreUncalledFunction);
        FunctionNotFoundWarning = instance.GetConfigValue<DisplayWarningFlag>(ConfigCode.FunctionNotFoundWarning);
        FunctionNotCalledWarning = instance.GetConfigValue<DisplayWarningFlag>(ConfigCode.FunctionNotCalledWarning);


        ChangeMasterNameIfDebug = instance.GetConfigValue<bool>(ConfigCode.ChangeMasterNameIfDebug);
        LastKey = instance.GetConfigValue<long>(ConfigCode.LastKey);
        ButtonWrap = instance.GetConfigValue<bool>(ConfigCode.ButtonWrap);

        TextEditor = instance.GetConfigValue<string>(ConfigCode.TextEditor);
        EditorType = instance.GetConfigValue<TextEditorType>(ConfigCode.EditorType);
        EditorArg = instance.GetConfigValue<string>(ConfigCode.EditorArgument);

        CompatiErrorLine = instance.GetConfigValue<bool>(ConfigCode.CompatiErrorLine);
        CompatiCALLNAME = instance.GetConfigValue<bool>(ConfigCode.CompatiCALLNAME);
        UseSaveFolder = instance.GetConfigValue<bool>(ConfigCode.UseSaveFolder);
        CompatiRAND = instance.GetConfigValue<bool>(ConfigCode.CompatiRAND);
        //CompatiDRAWLINE = instance.GetConfigValue<bool>(ConfigCode.CompatiDRAWLINE);
        CompatiLinefeedAs1739 = instance.GetConfigValue<bool>(ConfigCode.CompatiLinefeedAs1739);
        SystemAllowFullSpace = instance.GetConfigValue<bool>(ConfigCode.SystemAllowFullSpace);
        SystemSaveInUTF8 = instance.GetConfigValue<bool>(ConfigCode.SystemSaveInUTF8);
        if (SystemSaveInUTF8)
            SaveEncode = Encoding.GetEncoding("UTF-8");
        SystemSaveInBinary = instance.GetConfigValue<bool>(ConfigCode.SystemSaveInBinary);
        SystemIgnoreTripleSymbol = instance.GetConfigValue<bool>(ConfigCode.SystemIgnoreTripleSymbol);
        SystemIgnoreStringSet = instance.GetConfigValue<bool>(ConfigCode.SystemIgnoreStringSet);

        CompatiFuncArgAutoConvert = instance.GetConfigValue<bool>(ConfigCode.CompatiFuncArgAutoConvert);
        CompatiFuncArgOptional = instance.GetConfigValue<bool>(ConfigCode.CompatiFuncArgOptional);
        CompatiCallEvent = instance.GetConfigValue<bool>(ConfigCode.CompatiCallEvent);
        CompatiSPChara = instance.GetConfigValue<bool>(ConfigCode.CompatiSPChara);

        AllowLongInputByMouse = instance.GetConfigValue<bool>(ConfigCode.AllowLongInputByMouse);

        TimesNotRigorousCalculation = instance.GetConfigValue<bool>(ConfigCode.TimesNotRigorousCalculation);
        //一文字変数の禁止オプションを考えた名残
        //ForbidOneCodeVariable = instance.GetConfigValue<bool>(ConfigCode.ForbidOneCodeVariable);
        SystemNoTarget = instance.GetConfigValue<bool>(ConfigCode.SystemNoTarget);

        UseLanguage lang = instance.GetConfigValue<UseLanguage>(ConfigCode.useLanguage);
        switch (lang)
        {
            case UseLanguage.JAPANESE:
                Language = 0x0411; LangManager.setEncode(932); break;
            case UseLanguage.KOREAN:
                Language = 0x0412; LangManager.setEncode(949); break;
            case UseLanguage.CHINESE_HANS:
                Language = 0x0804; LangManager.setEncode(936); break;
            case UseLanguage.CHINESE_HANT:
                Language = 0x0404; LangManager.setEncode(950); break;
        }

        if (FontSize < 8)
        {
            Dialog.Show(LocalizationManager.MsgBox.ConfigError, LocalizationManager.MsgBox.TooSmallFontSize);
            FontSize = 8;
        }
        if (LineHeight < FontSize)
        {
            Dialog.Show(LocalizationManager.MsgBox.ConfigError, LocalizationManager.MsgBox.LineHeightLessThanFontSize);
            LineHeight = FontSize;
        }
        if (SaveDataNos < 20)
        {
            Dialog.Show(LocalizationManager.MsgBox.ConfigError, LocalizationManager.MsgBox.TooSmallDisplaySaveData);
            SaveDataNos = 20;
        }
        if (SaveDataNos > 80)
        {
            Dialog.Show(LocalizationManager.MsgBox.ConfigError, LocalizationManager.MsgBox.TooLargeDisplaySaveData);
            SaveDataNos = 80;
        }
        if (MaxLog < 500)
        {
            Dialog.Show(LocalizationManager.MsgBox.ConfigError, LocalizationManager.MsgBox.TooSmallLogSize);
            MaxLog = 500;
        }
        if (TextDrawingMode == TextDrawingMode.WINAPI)
        {
            Dialog.Show(LocalizationManager.MsgBox.ConfigError, LocalizationManager.MsgBox.WINAPINotSupported);
            TextDrawingMode = TextDrawingMode.TEXTRENDERER;
        }

        DrawingParam_ShapePositionShift = 3;
        DrawableWidth = WindowX - DrawingParam_ShapePositionShift;
        ForceSavDir = Program.ExeDir + "sav" + Path.DirectorySeparatorChar;
        if (UseSaveFolder)
            SavDir = Program.ExeDir + "sav" + Path.DirectorySeparatorChar;
        else
            SavDir = Program.ExeDir;
        if (UseSaveFolder && !Directory.Exists(SavDir))
            createSavDirAndMoveFiles();
    }


    public static SKFont DefaultFont { get { return FontFactory.GetFont("", FontStyle.Regular); } }

    /// <summary>
    /// ディレクトリ作成失敗のExceptionは呼び出し元で処理すること
    /// </summary>
    public static void ForceCreateSavDir()
    {
        if (!Directory.Exists(ForceSavDir))
        {
            Directory.CreateDirectory(ForceSavDir);
        }
    }

    /// <summary>
    /// ディレクトリ作成失敗のExceptionは呼び出し元で処理すること
    /// </summary>
    public static void CreateSavDir()
    {
        if (UseSaveFolder && !Directory.Exists(SavDir))
        {
            Directory.CreateDirectory(SavDir);
        }
    }

    private static void createSavDirAndMoveFiles()
    {
        try
        {
            Directory.CreateDirectory(SavDir);
        }
        catch
        {

            Dialog.Show(LocalizationManager.MsgBox.FolderCreationFailure, LocalizationManager.MsgBox.FailedCreateSavFolder);
            return;
        }
        bool existGlobal = File.Exists(Program.ExeDir + "global.sav");
        string[] savFiles = Directory.GetFiles(Program.ExeDir, "save*.sav", SearchOption.TopDirectoryOnly);
        if (!existGlobal && savFiles.Length == 0)
            return;
        var result = Dialog.ShowPrompt(LocalizationManager.MsgBox.DataTransfer, LocalizationManager.MsgBox.SavFolderCreated);
        if (result == false)
            return;
        //ダイアログが開いている間にフォルダを消してしまうような邪悪なユーザーがいるかもしれない
        if (!Directory.Exists(SavDir))
        {
            Dialog.Show(LocalizationManager.MsgBox.DataTransferFailure, LocalizationManager.MsgBox.MissingSavFolder);
            return;
        }
        //ダイアログが開いている間にファイルを変更するような邪悪なユーザーがいるかもしれない
        try
        {
            if (File.Exists(Program.ExeDir + "global.sav"))
                File.Move(Program.ExeDir + "global.sav", SavDir + "global.sav");
            savFiles = Directory.GetFiles(Program.ExeDir, "save*.sav", SearchOption.TopDirectoryOnly);
            foreach (string oldpath in savFiles)
                File.Move(oldpath, SavDir + Path.GetFileName(oldpath));
        }
        catch
        {
            Dialog.Show(LocalizationManager.MsgBox.DataTransferFailure, LocalizationManager.MsgBox.FailedMoveSavFiles);
        }
    }
    //先にSetConfigを呼ぶこと
    //戻り値はセーブが必要かどうか
    public static bool CheckUpdate()
    {
        if (ReduceArgumentOnLoad != ReduceArgumentOnLoadFlag.ONCE)
        {
            if (ReduceArgumentOnLoad == ReduceArgumentOnLoadFlag.YES)
                NeedReduceArgumentOnLoad = true;
            else if (ReduceArgumentOnLoad == ReduceArgumentOnLoadFlag.NO)
                NeedReduceArgumentOnLoad = false;
            return false;
        }

        long key = getUpdateKey();
        bool updated = LastKey != key;
        LastKey = key;
        NeedReduceArgumentOnLoad = updated;
        return updated;
    }

    private static long getUpdateKey()
    {
        SearchOption option = SearchOption.TopDirectoryOnly;
        if (SearchSubdirectory)
            option = SearchOption.AllDirectories;
        string[] erbFiles = CompatiblePath.GetFiles(Program.ErbDir, "*.ERB", option);
        string[] csvFiles = CompatiblePath.GetFiles(Program.CsvDir, "*.CSV", option);
        long[] writetimes = new long[erbFiles.Length + csvFiles.Length];
        for (int i = 0; i < erbFiles.Length; i++)
            if (Path.GetExtension(erbFiles[i]).Equals(".ERB", StringComparison.OrdinalIgnoreCase))
                writetimes[i] = File.GetLastWriteTime(erbFiles[i]).ToBinary();
        for (int i = 0; i < csvFiles.Length; i++)
            if (Path.GetExtension(csvFiles[i]).Equals(".CSV", StringComparison.OrdinalIgnoreCase))
                writetimes[i + erbFiles.Length] = File.GetLastWriteTime(csvFiles[i]).ToBinary();
        long key = 0;
        for (int i = 0; i < writetimes.Length; i++)
        {
            unchecked
            {
                key ^= writetimes[i] * 1103515245 + 12345;
            }
        }
        return key;
    }


    public static List<KeyValuePair<string, string>> GetFiles(string rootdir, string pattern)
    {
        var list = getFiles(rootdir, rootdir, pattern, !SearchSubdirectory, SortWithFilename);
#if WEB_RUNTIME
        var zipFiles = MinorShift.Emuera.Runtime.Utils.WebZipVirtualFs.GetFiles(rootdir, pattern, !SearchSubdirectory, SortWithFilename);
        if (zipFiles.Count > 0)
        {
            if (list.Count == 0)
                return zipFiles;
            var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var item in list)
                existing.Add(item.Value);
            foreach (var item in zipFiles)
            {
                if (existing.Add(item.Value))
                    list.Add(item);
            }
            if (SortWithFilename)
                list.Sort((a, b) => StringComparer.Ordinal.Compare(a.Key, b.Key));
        }
#endif
        return list;
    }

    //KeyValuePair<相対パス, 完全パス>のリストを返す。
    private static List<KeyValuePair<string, string>> getFiles(string dir, string rootdir, string pattern, bool toponly, bool sort)
    {
        List<KeyValuePair<string, string>> retList = [];

        string RelativePath;//相対ディレクトリ名
        if (string.Equals(dir, rootdir, StringComparison.OrdinalIgnoreCase))//現在のパスが検索ルートパスに等しい
            RelativePath = "";
        else
        {
            if (!dir.StartsWith(rootdir, StringComparison.OrdinalIgnoreCase))
                RelativePath = dir;
            else
                RelativePath = dir[rootdir.Length..];//前方が検索ルートパスと一致するならその部分を切り取る
            if (!RelativePath.EndsWith('\\') && !RelativePath.EndsWith('/'))
                RelativePath += Path.DirectorySeparatorChar;//末尾を実行OSの区切りにしてFile名を直接加算できるようにする
        }

        //filepathsは完全パスである
        string[] filepaths = CompatiblePath.GetFiles(dir, pattern);
        if (sort)
            Array.Sort(filepaths);
        for (int i = 0; i < filepaths.Length; i++)
            if (Path.GetExtension(filepaths[i]).Length <= 4)//".erb"や".csv"であること。放置すると".erb*"等を拾う。
                retList.Add(new KeyValuePair<string, string>(Path.Combine(RelativePath, Path.GetFileName(filepaths[i])), filepaths[i]));

        if (!toponly)
        {//サブフォルダ内の検索
            string[] dirList = Directory.GetDirectories(dir, "*", SearchOption.TopDirectoryOnly);
            if (dirList.Length > 0)
            {
                if (sort)
                    Array.Sort(dirList);
                for (int i = 0; i < dirList.Length; i++)
                    retList.AddRange(getFiles(dirList[i], rootdir, pattern, toponly, sort));
            }
        }
        return retList;
    }


    /// <summary>
    /// 関数名・属性名的な名前のIgnoreCaseフラグ
    /// 関数・属性・BEGINのキーワード 
    /// どうせeramaker用の互換処理なのでEmuera専用構文については適当に。
    /// </summary>
    public static bool IgnoreCase { get; private set; }

    /// <summary>
    /// 関数名・属性名的な名前の比較フラグ
    /// </summary>
    public static StringComparison StringComparison { get; private set; }
    /// <summary>
    /// ファイル名的な名前の比較フラグ
    /// </summary>
    public const StringComparison SCIgnoreCase = StringComparison.OrdinalIgnoreCase;
    /// <summary>
    /// 式中での文字列比較フラグ
    /// </summary>
    public const StringComparison SCExpression = StringComparison.Ordinal;

    /// <summary>
    /// 従来の描画位置に合わせるための横へのシフト値
    /// </summary>
    public static int DrawingParam_ShapePositionShift { get; private set; }


    public static bool UseRenameFile { get; private set; }
    public static bool UseReplaceFile { get; private set; }
    public static bool UseMouse { get; private set; }
    public static bool UseMenu { get; private set; }
    public static bool UseDebugCommand { get; private set; }
    public static bool AllowMultipleInstances { get; private set; }
    public static bool AutoSave { get; private set; }
    public static bool UseKeyMacro { get; private set; }
    public static bool SizableWindow { get; private set; }
    //public static bool UseImageBuffer { get; private set; }
    public static TextDrawingMode TextDrawingMode { get; private set; }
    public static int WindowX { get; private set; }
    /// <summary>
    /// 実際に描画可能な横幅
    /// </summary>
    public static int DrawableWidth { get; private set; }
    public static int WindowY { get; private set; }
    public static int WindowPosX { get; private set; }
    public static int WindowPosY { get; private set; }
    public static bool SetWindowPos { get; private set; }
    public static int MaxLog { get; private set; }
    public static int PrintCPerLine { get; private set; }
    public static int PrintCLength { get; private set; }
    public static Color ForeColor { get; private set; }
    public static Color BackColor { get; private set; }
    public static Color FocusColor { get; private set; }
    public static Color LogColor { get; private set; }
    public static int FontSize { get; private set; }
    public static string FontName { get; private set; }
    public static int LineHeight { get; private set; }
    public static int FPS { get; private set; }
    //public static int SkipFrame { get; private set; }
    public static int ScrollHeight { get; private set; }
    public static int InfiniteLoopAlertTime { get; private set; }
    public static int SaveDataNos { get; private set; }
    public static bool WarnBackCompatibility { get; private set; }
    public static bool WindowMaximixed { get; private set; }
    public static bool WarnNormalFunctionOverloading { get; private set; }
    public static bool SearchSubdirectory { get; private set; }
    public static bool SortWithFilename { get; private set; }

    public static bool AllowFunctionOverloading { get; private set; }
    public static bool WarnFunctionOverloading { get; private set; }

    public static int DisplayWarningLevel { get; private set; }
    public static bool DisplayReport { get; private set; }
    public static ReduceArgumentOnLoadFlag ReduceArgumentOnLoad { get; private set; }
    public static bool IgnoreUncalledFunction { get; private set; }
    public static DisplayWarningFlag FunctionNotFoundWarning { get; private set; }
    public static DisplayWarningFlag FunctionNotCalledWarning { get; private set; }

    public static bool ChangeMasterNameIfDebug { get; private set; }
    public static long LastKey { get; private set; }
    public static bool ButtonWrap { get; private set; }

    public static string TextEditor { get; private set; }
    public static TextEditorType EditorType { get; private set; }
    public static string EditorArg { get; private set; }

    public static bool CompatiErrorLine { get; private set; }
    public static bool CompatiCALLNAME { get; private set; }
    public static bool UseSaveFolder { get; private set; }
    public static bool CompatiRAND { get; private set; }
    //public static bool CompatiDRAWLINE { get; private set; }
    public static bool CompatiLinefeedAs1739 { get; private set; }
    public static bool SystemAllowFullSpace { get; private set; }
    public static bool SystemSaveInUTF8 { get; private set; }
    public static bool SystemSaveInBinary { get; private set; }
    public static bool CompatiFuncArgAutoConvert { get; private set; }
    public static bool CompatiFuncArgOptional { get; private set; }
    public static bool CompatiCallEvent { get; private set; }
    public static bool CompatiSPChara { get; private set; }
    public static bool SystemIgnoreTripleSymbol { get; private set; }
    public static bool SystemNoTarget { get; private set; }
    public static bool SystemIgnoreStringSet { get; private set; }

    public static int Language { get; private set; }

    public static string SavDir { get; private set; }
    public static string ForceSavDir { get; private set; }

    public static bool NeedReduceArgumentOnLoad { get; private set; }

    public static bool AllowLongInputByMouse { get; private set; }

    public static bool TimesNotRigorousCalculation { get; private set; }
    //一文字変数の禁止オプションを考えた名残
    //public static bool ForbidOneCodeVariable { get; private set; }
    #endregion

    #region debug
    public static void SetDebugConfig(ConfigData instance)
    {
        DebugShowWindow = instance.GetConfigValue<bool>(ConfigCode.DebugShowWindow);
        DebugWindowTopMost = instance.GetConfigValue<bool>(ConfigCode.DebugWindowTopMost);
        DebugWindowWidth = instance.GetConfigValue<int>(ConfigCode.DebugWindowWidth);
        DebugWindowHeight = instance.GetConfigValue<int>(ConfigCode.DebugWindowHeight);
        DebugSetWindowPos = instance.GetConfigValue<bool>(ConfigCode.DebugSetWindowPos);
        DebugWindowPosX = instance.GetConfigValue<int>(ConfigCode.DebugWindowPosX);
        DebugWindowPosY = instance.GetConfigValue<int>(ConfigCode.DebugWindowPosY);
    }
    public static bool DebugShowWindow { get; private set; }
    public static bool DebugWindowTopMost { get; private set; }
    public static int DebugWindowWidth { get; set; }
    public static int DebugWindowHeight { get; set; }
    public static bool DebugSetWindowPos { get; private set; }
    public static int DebugWindowPosX { get; private set; }
    public static int DebugWindowPosY { get; private set; }


    #endregion

    #region replace
    public static void SetReplace(ConfigData instance)
    {
        MoneyLabel = instance.GetConfigValue<string>(ConfigCode.MoneyLabel);
        MoneyFirst = instance.GetConfigValue<bool>(ConfigCode.MoneyFirst);
        LoadLabel = instance.GetConfigValue<string>(ConfigCode.LoadLabel);
        MaxShopItem = instance.GetConfigValue<int>(ConfigCode.MaxShopItem);
        DrawLineString = instance.GetConfigValue<string>(ConfigCode.DrawLineString);
        if (string.IsNullOrEmpty(DrawLineString))
            DrawLineString = "-";
        BarChar1 = instance.GetConfigValue<char>(ConfigCode.BarChar1);
        BarChar2 = instance.GetConfigValue<char>(ConfigCode.BarChar2);
        TitleMenuString0 = instance.GetConfigValue<string>(ConfigCode.TitleMenuString0);
        TitleMenuString1 = instance.GetConfigValue<string>(ConfigCode.TitleMenuString1);
        ComAbleDefault = instance.GetConfigValue<int>(ConfigCode.ComAbleDefault);
        StainDefault = instance.GetConfigValue<List<long>>(ConfigCode.StainDefault);
        TimeupLabel = instance.GetConfigValue<string>(ConfigCode.TimeupLabel);
        ExpLvDef = instance.GetConfigValue<List<long>>(ConfigCode.ExpLvDef);
        PalamLvDef = instance.GetConfigValue<List<long>>(ConfigCode.PalamLvDef);
        PbandDef = instance.GetConfigValue<long>(ConfigCode.pbandDef);
        RelationDef = instance.GetConfigValue<long>(ConfigCode.RelationDef);
    }

    public static string MoneyLabel { get; private set; }
    public static bool MoneyFirst { get; private set; }
    public static string LoadLabel { get; private set; }
    public static int MaxShopItem { get; private set; }
    public static string DrawLineString { get; private set; }
    public static char BarChar1 { get; private set; }
    public static char BarChar2 { get; private set; }
    public static string TitleMenuString0 { get; private set; }
    public static string TitleMenuString1 { get; private set; }
    public static int ComAbleDefault { get; private set; }
    public static List<long> StainDefault { get; private set; }
    public static string TimeupLabel { get; private set; }
    public static List<long> ExpLvDef { get; private set; }
    public static List<long> PalamLvDef { get; private set; }
    public static long PbandDef { get; private set; }
    public static long RelationDef { get; private set; }
    #endregion

    public static StringComparer StrComper = StringComparer.OrdinalIgnoreCase;

}
