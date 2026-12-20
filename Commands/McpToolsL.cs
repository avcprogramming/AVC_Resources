// A>V>C> avc.programming@gmail.com https://sites.google.com/site/avcplugins/

namespace AVC
{
  /// <summary>
  /// Тексты MCP-сервера для ИИ (только на английском): указания, описания инструментов и аргументов, сообщения.
  /// Хранятся здесь, а не в коде MCP, чтобы не увеличивать DLL плагина каждого CAD.
  /// Только static readonly: константы компилятор скопировал бы обратно в DLL плагина.
  /// Имена: инструмент (описание), инструмент + Brief, инструмент + аргумент + Arg, остальные - по объявлению или тексту
  /// </summary>
  public static class
  McpToolsL
  {

    //======================================================================================================================================
    #region McpTools

    public static readonly string
    Instructions = "Tools for settings of A>V>C> plugin commands and for drawing objects in AutoCAD/BricsCAD.\n" +
      "Settings: list_commands -> describe_command -> set_setting -> apply_settings (once after all changes: every CAD window rereads them). " +
      "Change settings with set_setting; registry_write (more_tools) only for values absent from the catalog. " +
      "read_help explains what a command and its settings do. " +
      "Commands with the same settingsGroup (list_commands) share settings and styles: a change applies to all of them. " +
      "uses= lists other settings groups whose current styles a command also uses, some only when a related option is on " +
      "(e.g. NCP uses DimDet only with its annotation on): change them through the owning command; a style that is not current " +
      "affects them only after it becomes current. Sections inside a style (Numbering, Filter...) are its own settings. " +
      "Styles of ALD, LeaderUpdate, PlaceLeaders are multileader styles of the drawing, the current one is CMLEADERSTYLE. " +
      "Create styles with create_style, switch with set_current_style, never through registry_write. " +
      "Table commands (DataTable, Saw, DrillTable, MatTable, AvcNum) keep columns in each style: list_columns, edit_columns; " +
      "substitutions allowed in column templates depend on the style Filter.Classes and DTFlags. " +
      "Before changing settings back them up with export_settings and tell the user the file path; roll back with import_settings " +
      "(more_tools, see list_settings_backups). " +
      "Flags: full list 'A, B' or changes '+A, -B'. Templates may contain %field% (get_substitutions): wrong syntax is an error, " +
      "unknown fields only warn (blocks absent from the drawing can't be checked).\n" +
      "Drawing: CAD styles (text, dimension, multileader, table styles, linetypes, annotation scales) - list_cad_styles, get_cad_style, " +
      "set_cad_style, create_cad_style; they are drawing objects, unlike command styles of list_styles. " +
      "get_properties/set_properties read and write properties of any object (entities, blocks, layers, layouts, groups, materials, " +
      "styles, the drawing) by handles, without handles - of the objects selected in CAD; with 'cells' - table cells, rows, columns. " +
      "Search: find_entities (A>V>C> Name/Kind/Info, type, layer, owner, style), find_text (text content), find_named_objects, " +
      "find_dependents in more_tools (objects referencing a layer, style, block...); get_selection/set_selection. " +
      "get_geometry gives extents, ECS and contours of entities (curves as polylines, boundaries of hatches and regions, " +
      "mesh vertices, lay matrix and CNC analysis of solids). " +
      "batch runs several tool calls in one request.\n" +
      "Editing: always prefer specialized tools to CAD commands in run_command: they take exact data, need no object snaps, UCS " +
      "or prompts, check all values first and make one undo step. " +
      "create_geometry - curves, regions, solids (a closed contour with holes extruded by thickness), hatches, wipeouts, points, rays, " +
      "xlines and solid primitives instead of LINE, PLINE, CIRCLE, ARC, REGION, EXTRUDE, BOX, CYLINDER, HATCH...; to extrude " +
      "an existing closed curve pass its contour and ecs from get_geometry to create_geometry type=Solid. " +
      "create_annotation - texts, mtexts, multileaders, dimensions and tables instead of TEXT, MTEXT, MLEADER, DIM..., TABLE. " +
      "transform_entities (more_tools) instead of MOVE, ROTATE, SCALE, MIRROR; set_properties instead of CHPROP, CHANGE, -LAYER " +
      "for properties of objects and layers; set/create_cad_style instead of -STYLE, -DIMSTYLE...; set_sysvar instead of SETVAR; " +
      "get_properties, get_geometry instead of LIST, ID, AREA; set_selection instead of SELECT; copy_blocks (more_tools) copies " +
      "block definitions from the template or another drawing. " +
      "Use run_command only for A>V>C> commands, for operations without a specialized tool (fillets, trims, arrays, " +
      "erasing...) or when the user asks for a command. Of commands with similar functions prefer A>V>C> commands to CAD commands: " +
      "A>V>C> commands process the objects preselected by run_command handles without prompts, e.g. SUnion, SInt instead of " +
      "UNION, INTERSECT for solids, CUnion, CInt for closed curves; AutoCAD UNION ignores the preselection and asks the user " +
      "to select objects, which stops run_command until the user answers (SSub, CSub also ask for the subtracted objects). " +
      "run_command runs a CAD command line with preselected objects (handles of entities " +
      "or of layers, blocks, styles... e.g. for AErase) and reports its messages, created, modified, erased objects and " +
      "changed system variables; commands dangerous for the computer or private data are blocked, " +
      "system variables are changed only with set_sysvar.\n" +
      "New and changed objects are shown automatically (zoom) after run_command, create_annotation, create_geometry, transform_entities, " +
      "once at the end of a batch or of a set_ai_status series, if they are off screen or too small: " +
      "don't zoom yourself; pass zoom=false only if the user asked to keep the view.\n" +
      "Options of A>V>C> commands that ask the user during the command (flags and settings named *Query, *Request, Request*, Dialog, " +
      "e.g. DTFlags MultiplyRequest - quantity multiplier, PTTFlags Dialog - choosing the table to fill) stop run_command " +
      "until the user answers: before running a command check its settings and turn such options off for your work, telling the user.\n" +
      "Size precision: Common setting Tolerance.EqPoint (drawing units, one value for all drawings) quantizes sizes. " +
      "After opening or switching a drawing or changing INSUNITS compare it with the units (drawing_info) and Common " +
      "LengthStyle.LengthFormat: the format step (0.# = 0.1, FR4/AR4 = 1/16, CU = LUNITS/LUPREC) must be a whole multiple of EqPoint " +
      "(e.g. 0.1 in an inch drawing breaks 1/16). Otherwise warn the user and suggest 0.1 mm in drawing units (1/256 for inches); " +
      "change EqPoint only with the user's approval.\n" +
      "If CAD is busy or waits for the user (a modal window, the text or table editor), tools fail or run_command returns early: " +
      "tell the user what to do and, without ending your turn, call cad_status with wait=30 to wait until CAD is free " +
      "(it also returns the run_command result), then continue the task.\n" +
      "Before a series of changes to the drawing or settings call set_ai_status state=working with a short description, " +
      "so that the user doesn't touch CAD meanwhile, and state=done after the last change, on failure or before asking the user; " +
      "not needed for read-only queries or a single change.\n" +
      "Values are invariant, not localized: numbers with a dot; lengths, areas, volumes in drawing units (see drawing_info); " +
      "angles in radians; lineweight in mm; transparency in percent; enumerations by name; colors ByLayer, ByBlock, ACI 1-255 or r,g,b. " +
      "Setting names, descriptions and texts are in the plugin UI language: answer the user in the user's language. " +
      "set_properties creates missing layers, linetypes, materials, styles only with create=true.\n" +
      "Several CAD windows running: optional 'cad' selects one by process id, CAD name/version (e.g. 'AutoCAD 2025') " +
      "or name of a drawing open in it (list_instances in more_tools). With one CAD omit it.\n" +
      "Licenses: settings and styles of not activated commands are read-only; tools that change the drawing " +
      "(set_properties, create_annotation, create_geometry, transform_entities, copy_blocks, set/create/delete_cad_style, run_command) " +
      "need AvcPalette, find_entities " +
      "needs FindName or AvcPalette. The metric of solids (A>V>C> sizes, area, perimeter, volume, weight, cost... in get_properties and " +
      "get_geometry) and the lay matrix need AvcPalette, Lay, NCP, Saw, DataTable, MatTable, DwgTree, Nesting or AvcNum, the CNC analysis " +
      "of solids in get_geometry - NCP, unfolds - Unfold " +
      "(see the tool descriptions). If a tool reports a missing license, tell the user which program includes it; " +
      "don't reproduce the licensed function with other tools.";

    public static readonly string
    CadArg = "Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD.";

    public static readonly string
    CommandArg = "Command id from list_commands (for example ALD or Common)";

    public static readonly string
    ActivatedText = " License: the command itself - styles of not activated commands cannot be changed (see list_commands).";

    public static readonly string
    StyleArg = "Optional style key or name (see list_styles). Omit for the current style";

    public static readonly string
    PartsArg = "Optional parts of the settings, comma separated: Account (user e-mail), Forms (sizes and positions of windows), " +
      "History (lists of last entered values), Updater (auto-update settings), All. Default: All";

    public static readonly string
    ListCommands = "List A>V>C> commands. By default only commands whose settings are available to the AI. " +
      "Shows command id, name, menu section, whether it has styles, activation state and settingsGroup: " +
      "commands with the same settingsGroup share one set of settings and styles; uses= lists settings groups of other commands " +
      "whose current styles the command also uses.";

    public static readonly string
    ListCommandsAllArg = "true - list all commands, including those without settings";

    public static readonly string
    DescribeCommand = "Describe all settings of a command: id, type, unit, range, names of allowed values, " +
      "registry path and current value, other commands sharing these settings, settings groups of other commands it also uses " +
      "and commands that use its current style. Read this before changing settings.";

    public static readonly string
    DescribeCommandDetailsArg = "true - also describe every enumeration and flag value (long). Default: names only, get_choices describes one setting";

    public static readonly string
    ReadHelp = "Read a page of the A>V>C> help site as text with links: what a command does, how to use it, meaning of its settings. " +
      "Pass 'command' for its help page, or 'page' with a link from another help page. Without arguments - the home page.";

    public static readonly string
    ReadHelpPageArg = "Help page name or URL on the A>V>C> help site (links from help pages)";

    public static readonly string
    ReadHelpLanguageArg = "en or ru. Default: ru if the plugin UI is Russian, otherwise en";

    public static readonly string
    ReadHelpOffsetArg = "Character offset to continue reading a long page";

    public static readonly string
    ListStyles = "List styles (named sets of settings) of a command and mark the current one.";

    public static readonly string
    CreateStyle = "Create a style of a command as a copy of an existing one (default: the current) with all settings and table columns. " +
      "Numbered styles get key 'key' or the first free key 1-9. For ALD, LeaderUpdate, PlaceLeaders a multileader style " +
      "is created in the active drawing; 'name' is required. Not current unless current=true; edit it with set_setting style=<key or name>.";

    public static readonly string
    CreateStyleNameArg = "Name of the new style. Optional for numbered styles (default: name of the source with the new key)";

    public static readonly string
    CreateStyleFromArg = "Source style key or name (see list_styles). Default: the current style";

    public static readonly string
    CreateStyleKeyArg = "Optional free key 1-9 for numbered styles. Default: the first free key";

    public static readonly string
    CreateStyleCurrentArg = "true - make the new style current";

    public static readonly string
    SetCurrentStyle = "Make a style of a command current: commands work with the current style, and commands of the same settings group " +
      "and commands that use this group switch too. For multileader styles (ALD, LeaderUpdate, PlaceLeaders) it sets CMLEADERSTYLE " +
      "of the active drawing. Call apply_settings after all changes.";

    public static readonly string
    SetCurrentStyleStyleArg = "Style key or name (see list_styles)";

    public static readonly string
    DeleteStyle = "Delete a numbered style of a command with all its settings. Style 1 cannot be deleted. " +
      "If the current style is deleted, the previous existing style becomes current. Make a backup with export_settings first. " +
      "Multileader styles are deleted with delete_cad_style kind=MLeaderStyle, not here.";

    public static readonly string
    DeleteStyleBrief = "delete a numbered style of a command";

    public static readonly string
    ListColumns = "Table columns of a style of a table command (DataTable, Saw, DrillTable, MatTable, AvcNum and others sharing their settings): " +
      "the optional group column and the data columns with header, template and flags, the meaning of the flags " +
      "and the substitution groups allowed in templates of this style.";

    public static readonly string
    EditColumns = "Change table columns of a style (see list_columns). Actions: add - insert a data column at 'index' " +
      "(1-based, default: last) with 'template', optional 'header' and 'flags' (defaults from the template); " +
      "update - change header/template/flags of column 'index'; delete - remove column 'index'; move - column 'index' to position 'to'; " +
      "group - template of the group column (always first, not a data column; empty - no grouping); reset - default columns. " +
      "Returns the changed column.";

    public static readonly string
    EditColumnsActionArg = "add, update, delete, move, group or reset";

    public static readonly string
    EditColumnsIndexArg = "Data column number from 1 (see list_columns)";

    public static readonly string
    EditColumnsToArg = "New position of the column for action=move";

    public static readonly string
    EditColumnsTemplateArg = "Column template: text with substitutions %field% or %field:format%; '=' at the start makes a formula";

    public static readonly string
    EditColumnsHeaderArg = "Column header. Empty string - generate from the template";

    public static readonly string
    GetSetting = "Get current value of one setting, or of all settings of a command if name is omitted.";

    public static readonly string
    GetSettingNameArg = "Setting id from describe_command, with section prefix (for example Filter.IgnoredLayers)";

    public static readonly string
    SetSetting = "Change settings of a command. Pass name+value for one setting or 'values' object {name: value} for several. " +
      "Values are strings: numbers with a dot, booleans true/false, enum value names, flags 'A, B' or '+A, -B'. " +
      "Lengths are in drawing units. The value is validated; the result shows the stored value. " +
      "Settings of not activated commands cannot be changed (License: the command itself). If the settings are shared with or used by other commands, " +
      "the result warns that the change affects them too. Call apply_settings after all changes.";

    public static readonly string
    SetSettingNameArg = "Setting id from describe_command";

    public static readonly string
    SetSettingValuesArg = "Several settings at once: {\"name\": \"value\"}";

    public static readonly string
    GetChoices = "Allowed values of an enum/flags setting with their descriptions, or suggested values (layers, text styles, materials...) " +
      "from the current drawing and the template drawing.";

    public static readonly string
    GetSubstitutions = "List substitution fields for template strings: %field%, %field:format%, indexed %fieldN% (N from 1). " +
      "Pass command+name of a setting to get exactly the fields it supports (with style - only object types of the style filter), " +
      "or groups (SubstitutionGroupEnum names, comma separated).";

    public static readonly string
    GetSubstitutionsStyleArg = "Optional style of the command: keep only the object types of its filter (Filter.Classes); " +
      "for table styles without 'name' - the fields of column templates";

    public static readonly string
    GetSubstitutionsGroupsArg = "Groups, for example 'Solid, Dwg'. Default: all object types and drawing";

    public static readonly string
    GetSubstitutionsSearchArg = "Optional word: only fields whose name or description contains it";

    public static readonly string
    ApplySettings = "Make running CAD windows reread changed settings (palettes, context menu, language, cached styles). " +
      "Without 'cad' applies in all running CAD windows. Call once after set_setting/registry_write.";

    public static readonly string
    RegistryRead = "Read raw A>V>C> settings from the registry under HKCU\\SOFTWARE\\AVC. Without name lists subkeys and values. " +
      "Prefer describe_command/get_setting.";

    public static readonly string
    RegistryReadPathArg = "Subkey relative to HKCU\\SOFTWARE\\AVC, empty for the root";

    public static readonly string
    RegistryReadBrief = "read raw settings from the registry";

    public static readonly string
    RegistryWrite = "Write a raw value under HKCU\\SOFTWARE\\AVC. Only for values not available through set_setting. " +
      "Subkeys Information and Mcp are protected. Call apply_settings afterwards.";

    public static readonly string
    RegistryWritePathArg = "Subkey relative to HKCU\\SOFTWARE\\AVC";

    public static readonly string
    RegistryWriteTypeArg = "string, dword, qword or delete. Default: type of the existing value or string";

    public static readonly string
    RegistryWriteBrief = "write a raw registry value that is not available through set_setting";

    public static readonly string
    ExportSettings = "Back up all A>V>C> settings (HKCU\\SOFTWARE\\AVC) to a .reg file. Call it before changing settings or importing. " +
      "Without 'file' creates a new timestamped file in the backup folder. Returns the file path - tell it to the user. " +
      "Secrets (license data, passwords, MCP token) are not exported.";

    public static readonly string
    ExportSettingsFileArg = "Optional full path of the .reg file. Default: new file in the backup folder";

    public static readonly string
    ExportSettingsOverwriteArg = "Overwrite an existing file. Default false";

    public static readonly string
    ImportSettings = "Restore A>V>C> settings from a .reg file made by export_settings or by the plugin export command. " +
      "Returns the imported parts exactly to the state of the export: changes made after the export are reverted, " +
      "settings absent from the file are deleted. Parts excluded by 'parts' or absent from the file are not touched. " +
      "The file is fully checked before any change; each registry section is imported separately, a failed section is reported and the others are imported. " +
      "(Importing the file with regedit.exe instead merges it and keeps settings absent from the file.) " +
      "Make a backup with export_settings first. Only HKCU\\SOFTWARE\\AVC sections are accepted; user account and MCP settings are not imported. " +
      "The imported settings are applied in all running CAD windows.";

    public static readonly string
    ImportSettingsFileArg = "Full path of the .reg file (see list_settings_backups)";

    public static readonly string
    ImportSettingsBrief = "restore settings from a backup .reg file (roll back changes)";

    public static readonly string
    ListSettingsBackups = "List settings backups (.reg files) in the backup folder, the last exported/imported file and the auto export/import file.";

    public static readonly string
    SetLanguage = "Show or change the language of the A>V>C> user interface (messages, dialogs, menu, setting names). " +
      "Without 'language' shows the current and available languages. Applied in all running CAD windows.";

    public static readonly string
    SetLanguageLanguageArg = "Language code (En, Ru, It, De, Zh, Es, Fr, Tr), name, index from 0, or 'system' for the Windows language";

    public static readonly string
    SetLanguageBrief = "show or change the A>V>C> UI language";

    public static readonly string
    ReloadMenu = "Reload A>V>C> menus, ribbon and toolbars (CUIX) in CAD. Use when the menu is missing, damaged or in a wrong language.";

    public static readonly string
    ReloadMenuBrief = "reload A>V>C> menus, ribbon and toolbars when they are missing or damaged";

    public static readonly string
    ResetDialogs = "Reset saved positions and sizes of A>V>C> dialogs and toolbars in the current CAD profile. " +
      "Use when a dialog opens off-screen or too small.";

    public static readonly string
    ResetDialogsAllArg = "true - reset all CAD dialogs and toolbars, not only A>V>C>";

    public static readonly string
    ResetDialogsBrief = "reset positions of dialogs that open off-screen or too small";

    public static readonly string
    GetSysvar = "Get a CAD system variable of the active drawing.";

    public static readonly string
    SetSysvar = "Set a CAD system variable. The value is converted to the type of the variable (int, real, string, point 'x,y[,z]').";

    public static readonly string
    DrawingInfo = "Information about an open drawing: path, units, current layer and lists of layers, text/dimension/table/multileader styles, " +
      "blocks with attributes and materials. Use these names as setting values.";

    public static readonly string
    DrawingArg = "Optional drawing name or full path. Default: the active drawing";

    public static readonly string
    GetCurrentDrawing = "Name and path of the active drawing.";

    public static readonly string
    GetCurrentDrawingBrief = "name and path of the active drawing";

    public static readonly string
    GetOpenDrawings = "Drawings open in all running CAD windows.";

    public static readonly string
    GetOpenDrawingsBrief = "drawings open in all running CAD windows";

    public static readonly string
    OpenDrawing = "Open a drawing file or switch to it if it is already open (in any running CAD window).";

    public static readonly string
    OpenDrawingPathArg = "Full path of a .dwg/.dwt file or name of an open drawing";

    public static readonly string
    OpenDrawingBrief = "open a drawing file or switch to an open drawing";

    public static readonly string
    ListInstances = "List running CAD windows with A>V>C> MCP server: process id, CAD name/version, port and open drawings.";

    public static readonly string
    ListInstancesBrief = "running CAD windows with the A>V>C> MCP server";

    public static readonly string
    Batch = "Run several tool calls in one request, in order. Returns the result of each call under '## n. tool'. " +
      "Rare tools of more_tools are called directly by name.";

    public static readonly string
    BatchCallsArg = "Calls: [{\"tool\": name, \"arguments\": {...}}]";

    public static readonly string
    BatchStopOnErrorArg = "true - stop at the first failed call";

    public static readonly string
    SetAiStatus = "Show the user in CAD that you are working with the drawing or settings, so that the user doesn't touch them. " +
      "state=working with text before a series of changes; state=done after the last change, on failure or before asking the user. " +
      "Not needed for read-only queries or a single change.";

    public static readonly string
    SetAiStatusTextArg = "working: what you are doing, briefly, in the user's language (required); done: optional result";

    public static readonly string
    RarelyNeededToolsCallWithTool = "Rarely needed tools. Call with 'tool' only to get its description and arguments, " +
      "then with 'tool' and 'arguments' ({} if none) to run it. Tools: ";

    public static readonly string
    ArgumentsOfTheToolOmitToGetIts = "Arguments of the tool. Omit to get its description";

    public static readonly string
    TheMCPServerIsBuiltIntoTheAV = "The MCP server is built into the A>V>C> plug-in for AutoCAD and BricsCAD and accepts requests only from the local " +
      "computer (Streamable HTTP, `http://localhost:7745/mcp`, `Authorization: Bearer` with the token from the AvcMcp settings). " +
      "An AI client receives the instructions and tool descriptions below from the server itself when it connects; " +
      "this page shows people what the AI can do in CAD and which tools change the drawing.";

    public static readonly string
    TheCadArgumentIsShownToTheAI = "The `cad` argument is shown to the AI only when several CAD windows are running.";

    public static readonly string
    SentToTheAIClientInTheInitialize = "Sent to the AI client in the `initialize` response.";

    public static readonly string
    ChangesTheDrawingTheSettings = "✏️ Changes the drawing, the settings or the CAD state. ";

    public static readonly string
    ArgumentTypeRequiredDescription = "| Argument | Type | Required | Description |";

    public static readonly string
    SoThatTheUserDoesntTouchCADAnd = "so that the user doesn't touch CAD, and state=done after the last change.";

    public static readonly string
    ArgumentCallsIsRequiredToolName = "❌ Argument 'calls' is required: [{\"tool\": name, \"arguments\": {...}}]";

    public static readonly string
    ArgumentTextIsRequiredForState = "❌ Argument 'text' is required for state=working";

    public static readonly string
    ArgumentStateMustBeWorkingOr = "❌ Argument 'state' must be 'working' or 'done'";

    public static readonly string
    BusyACommandIsRunningDrawings = "  (busy: a command is running, drawings unknown)";

    public static readonly string
    ArgumentCommandIsRequired = "❌ Argument 'command' is required";

    public static readonly string
    CommonMeasuringOfSolidsInAll = "Common (measuring of solids in all commands, depending on Common settings)";

    public static readonly string
    StylesOfThisSettingsGroupAre = "Styles of this settings group are not created separately: each style of the drawing listed by list_styles " +
      "has its own set of these settings with the same name. ";

    public static readonly string
    CreateStyleCreatesANewMultileader = "create_style creates a new multileader style in the active drawing";

    public static readonly string
    SwitchingItSwitchesTheCurrent = "switching it switches the current style of all these commands at once";

    public static readonly string
    IdNameSectionFlagsDescription = "id - name [section] (flags): description. Help page of a command: read_help command=<id>. " +
      "Commands with the same settingsGroup share one set of settings and styles: changing it for one changes it for all. " +
      "uses=G1+G2 - the command also works with the current styles of these settings groups of other commands";

    public static readonly string
    ToMakeANewStyleUseCreateStyle = "To make a new style use create_style";

    public static readonly string
    AlsoWorksWithTheCurrentStyles = "Also works with the current styles of other settings groups (their settings affect this command, " +
      "some of them only when the related option of this command is on; describe and change them through these commands): ";

    public static readonly string
    ItsStyleWithTheSameNameAsThe = " - its style with the same name as the used style of this command";

    public static readonly string
    ChangingItAffectsThemTooChanging = "Changing it affects them too; changing a style that is not current does not affect them until it becomes current";

    public static readonly string
    OnOtherCommandsWithSimilarSettings = "on other commands with similar settings";

    public static readonly string
    CreateStyleMakesANewOneSetCurrent = " (create_style makes a new one, set_current_style switches the current one)";

    public static readonly string
    TableColumnsArePartOfEachStyle = "Table columns are part of each style and are not listed below: read them with list_columns and change them with edit_columns. " +
      "Column templates accept substitutions; the allowed set depends on the object types of the style (Filter.Classes) and its DTFlags";

    public static readonly string
    PassNameAndValueOrValues = "❌ Pass name and value, or values";

    public static readonly string
    OtherSettingsWereChangedFixThe = "Other settings were changed. Fix the errors, then call apply_settings.";

    public static readonly string
    CallApplySettingsAfterAllChanges = "Call apply_settings after all changes.";

    public static readonly string
    SuggestedValuesOtherValuesAre = "suggested values (other values are allowed)";

    public static readonly string
    ArgumentNameIsRequiredNameOf = "❌ Argument 'name' is required: name of the new multileader style";

    public static readonly string
    TheMultileaderStyleExistsOnly = "The multileader style exists only in this drawing: save the drawing (or the template) to keep it. " +
      "Its A>V>C> settings are stored by the style name and apply to a style with this name in any drawing";

    public static readonly string
    ChangeAnExistingStyleOrDelete = "Change an existing style or delete one with delete_style (through more_tools)";

    public static readonly string
    StyleKeyMustBeADigit19 = "❌ Style key must be a digit 1-9";

    public static readonly string
    CommandsWorkOnlyWithTheCurrent = "Commands work only with the current style: use set_current_style to switch to the new style.";

    public static readonly string
    ChangeTheNewStyleWithSetSetting = "Change the new style with set_setting style=<its key or name>. Call apply_settings after all changes.";

    public static readonly string
    StylesOfThisCommandAreMultileader = "❌ Styles of this command are multileader styles of the drawing: delete them with delete_cad_style kind=MLeaderStyle";

    public static readonly string
    Style1IsTheBaseStyleOfTheSettings = "❌ Style 1 is the base style of the settings group and cannot be deleted";

    public static readonly string
    DefaultColumnsTheStyleHasNoOwn = ": default columns, the style has no own columns yet (edit_columns saves them into the style)";

    public static readonly string
    GroupColumnNoneRowsAreNotSplit = "Group column: none (rows are not split into groups)";

    public static readonly string
    DataColumnsFromLeftToRightIndex = "Data columns from left to right - index. header | template | flags:";

    public static readonly string
    AscAscendingDescDescendingAnd = "(Asc - ascending, Desc - descending) and numbered in this order; headers are not output, Sum columns are ignored.";

    public static readonly string
    FlagsAscSortRowsAscendingByThis = "Flags: Asc - sort rows ascending by this column, Desc - descending; sort priority is the column order; " +
      "rows with equal values in all sorted columns are merged into one row. Sum - not a sort key: numbers of merged rows are summed, " +
      "different strings are listed. SumTotal - Sum plus the total of the column in the last row of the table.";

    public static readonly string
    TemplatesTextWithSubstitutions = "Templates: text with substitutions %field% or %field:format% (indexed %field1%); a template starting with '=' is output as a formula, " +
      "for example =%p%*%c%. Allowed substitutions depend on the object types of the style (Filter.Classes) and its DTFlags " +
      "(MergeSameData adds Part, Materials adds Material, Drills adds CNC and Drill); after changing them check the templates again. ";

    public static readonly string
    GroupIsNotAFlagOfADataColumn = "❌ Group is not a flag of a data column: set the group column with action=group";

    public static readonly string
    UseOneOfTheColumnFlagsAscDesc = "❌ Use one of the column flags: Asc, Desc, Sum, SumTotal";

    public static readonly string
    ArgumentTemplateIsRequired = "❌ Argument 'template' is required";

    public static readonly string
    PassTemplateHeaderOrFlagsToChange = "❌ Pass template, header or flags to change";

    public static readonly string
    TheTemplateCannotBeEmptyUseAction = "❌ The template cannot be empty. Use action=delete to remove the column";

    public static readonly string
    TheTableMustHaveAtLeastOneData = "❌ The table must have at least one data column";

    public static readonly string
    SyntaxFieldInsertsAValueField = "Syntax: %field% inserts a value; %field:format% formats it (format examples are listed once below as F1, F2... " +
      "and a field refers to its list as (F1)); fields marked [indexed] need a number from 1 appended directly: %field1%, %field2:format%. " +
      "Any text around fields is kept.";

    public static readonly string
    ASingleStartsASubstitutionIn = " (a single '%' starts a substitution; in texts write a literal percent sign as %%%)";

    public static readonly string
    NothingChangedSeeGetSubstitutions = ". Nothing changed, see get_substitutions";

    public static readonly string
    OrCustomPropertiesOfTheCurrent = "or custom properties of the current drawing. Fine if they are attributes or parameters of blocks absent from this drawing - " +
      "those can't be checked here. Field names are case-sensitive";

    public static readonly string
    ThisRegistryValueIsProtected = "❌ This registry value is protected and cannot be changed by the AI";

    public static readonly string
    PassAFullPathOfTheRegFile = "❌ Pass a full path of the .reg file";

    public static readonly string
    TheFileMustHaveTheRegExtension = "❌ The file must have the .reg extension";

    public static readonly string
    TheFileIsNotImportedTheSettings = "❌ The file is not imported, the settings are not changed. ";

    public static readonly string
    OtherCADWindowsWillSwitchAfter = "Other CAD windows will switch after apply_settings or restart.";

    public static readonly string
    AndToolbarsWereResetInTheCurrent = "and toolbars were reset in the current CAD profile. They take effect the next time the dialogs are opened.";

    public static readonly string
    OnlyPagesOfTheAVCHelpSiteCan = "❌ Only pages of the A>V>C> help site can be read: ";

    public static readonly string
    ArgumentValueIsRequired = "❌ Argument 'value' is required";

    public static readonly string
    TemplateAvcSettingsTemplateFile = "Template (AvcSettings.TemplateFile): ";

    #endregion

    //======================================================================================================================================
    #region McpCadTools

    public static readonly string
    KindArg = "Style kind: TextStyle, DimStyle, MLeaderStyle, TableStyle, MlineStyle, VisualStyle, Linetype, AnnoScale";

    public static readonly string
    SectionViewStyleDetailViewStyle = ", SectionViewStyle, DetailViewStyle";

    public static readonly string
    HandlesArg = "Object handles (hex, as in other results) as an array or comma separated string; 'drawing' - the drawing itself. " +
      "Omit for the objects selected in CAD (including objects checked in the A>V>C> drawing tree)";

    public static readonly string
    ValuesArg = "Object {property: value}. Values in invariant format: numbers with a dot, lengths, areas, volumes in drawing units, " +
      "angles in radians (or with ° suffix), bool true/false, enumerations by name, colors ByLayer/ByBlock/ACI index/r,g,b/name, " +
      "lineweight in mm/ByLayer/ByBlock/Default, transparency 0-99 %/ByLayer/ByBlock, dates ISO 8601";

    public static readonly string
    DetailsArgText = "true - add types, ranges and descriptions (in the plugin UI language); enumeration values are described once at the end";

    public static readonly string
    LimitArg = "Maximum number of listed objects. Default: ";

    public static readonly string
    CellStylesArgText = "TableStyle only: cell styles to add as 'Name' or 'Name=SourceCellStyle' (copy). " +
      "Set their properties in values as Name.Property";

    public static readonly string
    ListCadStyles = "List CAD styles of a drawing: text, dimension, multileader, table, multiline and visual styles, linetypes, " +
      "annotation scales";

    public static readonly string
    ListCadStyles2 = ", section and detail view styles";

    public static readonly string
    ListCadStyles3 = ". Shows name, handle and marks current, built-in and read-only styles. " +
      "These are drawing objects, unlike the A>V>C> command styles of list_styles.";

    public static readonly string
    ListCadStylesKindArg = "Optional style kind. Default: all kinds. ";

    public static readonly string
    GetCadStyle = "Read all properties of a CAD style as name = value, (ro) - read-only; details=true adds types, ranges and descriptions. " +
      "Table styles also list the properties of their cell styles as CellStyle.Property. " +
      "Multiline style elements (offsets, colors, linetypes) are read-only: edit them with MLSTYLE in CAD.";

    public static readonly string
    GetCadStyleNameArg = "Style name. Omit for the current style";

    public static readonly string
    GetCadStylePropertiesArg = "Optional property names or wildcards (*, ?) to show. Default: all";

    public static readonly string
    SetCadStyle = "Change properties of a CAD style, rename it or make it current. All values are checked first: " +
      "if any value is wrong nothing is changed. Read the property names and types with get_cad_style. " +
      "Table cell style properties are set as CellStyle.Property, new cell styles are added with cellStyles.";

    public static readonly string
    SetCadStyleNewNameArg = "Optional new name of the style";

    public static readonly string
    CreateCadStyle = "Create a CAD style as a copy of an existing style (default: the current or standard one) and optionally " +
      "set its properties and make it current. Annotation scales are created by name like 1:50.";

    public static readonly string
    CreateCadStyleFromArg = "Optional name of the style to copy";

    public static readonly string
    DeleteCadStyle = "Delete an unused CAD style. Current, built-in and used styles are not deleted. " +
      "Deleting a style removes it only from this drawing.";

    public static readonly string
    DeleteCadStyleBrief = "delete an unused CAD style (text, dimension, multileader... style, linetype, annotation scale)";

    public static readonly string
    GetProperties = "Read properties of drawing objects as in the A>V>C> properties palette: entities, blocks, layers, layouts, groups, " +
      "materials, styles, the drawing itself. Output: name = value, (ro) - read-only. Several objects of one type are summarized: " +
      "equal values once, different ones *varies*. With 'cells' - texts and properties of table cells, rows and columns. " +
      "No license, but the metric of solids (Length, Width, Thickness, Area, Perimeter, Volume, Weight, Cost, Technology...) " +
      "is shown only with a license for ";

    public static readonly string
    GetPropertiesEachArg = "true - list each object (with 'cells' - each cell) separately instead of the summary";

    public static readonly string
    GetPropertiesDiffFromStyleArg = "true - only properties of texts, multileaders, dimensions, tables that differ from their style (overrides)";

    public static readonly string
    SetProperties = "Change properties of drawing objects as in the A>V>C> properties palette (the same values for all objects). " +
      "All values are checked first: if any value is wrong nothing is changed. Read property names with get_properties. " +
      "Hatch pattern, gradient type and boundaries are read-only: change them with HATCHEDIT in CAD. " +
      "With 'cells' - change text, formulas and properties of table cells, rows and columns (Borders.X and Margins set all 4 sides; " +
      "Merged=true merges the range; locked cells need ContentLocked=false / FormatLocked=false in the same values).";

    public static readonly string
    SetPropertiesCreateArg = "true - create missing layers, linetypes, materials and styles named in values (copies of the current ones). " +
      "Default: error if not found";

    public static readonly string
    GetSelection = "Objects selected in the active drawing: selected in CAD (PICKFIRST) and extra objects checked in the A>V>C> drawing tree " +
      "(entities inside blocks or in other spaces, layers, blocks, layouts, groups, materials).";

    public static readonly string
    GetSelectionCurrentSpaceOnlyArg = "true - only entities of the current space";

    public static readonly string
    SetSelection = "Select objects of the active drawing by handles. Entities of the current space are selected in CAD, " +
      "other objects (entities inside blocks or in other spaces, layers, blocks, layouts, groups, materials) become extra selected " +
      "for the A>V>C> palette and commands: e.g. select layers or blocks and run_command AErase to delete them with their content. " +
      "CAD styles can't be selected (use delete_cad_style). Empty handles without add clear the selection.";

    public static readonly string
    SetSelectionHandlesArg = "Object handles (hex) as an array or comma separated string";

    public static readonly string
    SetSelectionAddArg = "true - add to the current selection";

    public static readonly string
    FindEntities = "Find entities in all spaces and blocks: by A>V>C> Name, Kind and Info (substrings or wildcards) " +
      "and/or by type, layer, owner, style. Without all=true only entities with A>V>C> names.";

    public static readonly string
    FindEntitiesAllArg = "true - also entities without A>V>C> names";

    public static readonly string
    FindText = "Find text in the content of texts, mtexts, dimensions, multileaders (block attributes for block content), " +
      "block attributes and attribute definitions, table cells; optionally in string XData. Pattern: substring, " +
      "wildcard (*, ?) of the whole text or regular expression.";

    public static readonly string
    FindTextRegexArg = "true - pattern is a .NET regular expression";

    public static readonly string
    FindTextXdataArg = "true - also search string XData of all entities";

    public static readonly string
    FindDependents = "Objects that reference given drawing objects (layer, linetype, style, material, block, group...), " +
      "found by their DWG pointers in one pass over the drawing. For blocks also lists the block content; references of " +
      "dynamic blocks come through their anonymous blocks. Handles kept in XData and ByLayer/ByBlock usage are not found.";

    public static readonly string
    FindDependentsHandlesArg = "Handles of the referenced objects";

    public static readonly string
    FindDependentsObjectTypeArg = "With name instead of handles: Layer, Block, Material, Group, Layout, RegApp or a style kind";

    public static readonly string
    FindDependentsNameArg = "Name of the referenced object (with objectType)";

    public static readonly string
    FindDependentsBrief = "objects referencing a layer, linetype, style, material, block, group (and block content)";

    public static readonly string
    FindNamedObjects = "Find named objects of a drawing by type, name and description: layers, blocks, layouts, groups, materials and CAD styles. " +
      "Filters are substrings or wildcards (*, ?), case insensitive.";

    public static readonly string
    FindNamedObjectsTypeArg = "Optional types, comma separated: Layer, Block, Layout, Group, Material or a style kind. Default: all";

    public static readonly string
    FindNamedObjectsCountArg = "type - only count the found objects by type";

    public static readonly string
    PagingText = " Results are paged (offset, limit); count=type|layer|owner returns only numbers of found objects " +
      "(then offset, limit page the groups, default limit 30).";

    public static readonly string
    OffsetArgText = "Number of found objects to skip (paging). Default: 0";

    public static readonly string
    ObjectTypesNamesOrWildcardsE = "Object types: names or wildcards, e.g. Text, MText, BlockReference, 3dSolid, *Dimension, DXF names";

    public static readonly string
    OwnersModelLayoutOrBlockNames = "Owners: Model, layout or block names or wildcards";

    public static readonly string
    StyleNamesOfTextsDimensionsMultileaders = "Style names of texts, dimensions, multileaders, tables, multilines or wildcards";

    public static readonly string
    TypeLayerOwnerOnlyCountTheFound = "type|layer|owner - only count the found objects";

    public static readonly string
    TrueSelectTheFoundObjectsActive = "true - select the found objects (active drawing only)";

    public static readonly string
    TheMetricOfSolidsSizesAreaVolume = "The metric of solids (sizes, area, volume, weight, cost...) and the lay matrix";

    public static readonly string
    EditLicenseText = " License: AvcPalette (programs Palette, Kit2d, Kit, Pro).";

    public static readonly string
    FindLicenseText = " License: FindName or AvcPalette (programs FindName, Palette, Kit2d, Kit, Pro).";

    public static readonly string
    MetricLicenseList = "AvcPalette, Lay, NCP, Saw, DataTable, MatTable, DwgTree, Nesting or AvcNum " +
      "(programs Palette, Lay, NCPrepare, Saw, DataTable, MatTable, DwgTree, Nesting, Numbering, Kit2d, Kit, Pro)";

    public static readonly string
    ValuesMustBeAJSONObjectProperty = "❌ 'values' must be a JSON object {property: value}";

    public static readonly string
    ValuesMustBeAnObjectProperty = "❌ 'values' must be an object {property: value}";

    public static readonly string
    ColorType = "color: ByLayer|ByBlock|ACI index 1-255|r,g,b|color name";

    public static readonly string
    FlagsCombineNamesWith = " (flags: combine names with ', ')";

    public static readonly string
    RoReadOnlyDetailsTrueTypesRanges = "(ro) - read-only. details=true - types, ranges and descriptions";

    public static readonly string
    MaterialNameByLayerByBlockGlobal = "material name|ByLayer|ByBlock|Global";

    public static readonly string
    PlotStyleNameByLayerByBlockNamed = "plot style name|ByLayer|ByBlock (named plot styles only)";

    public static readonly string
    LineweightMmByLayerByBlockDefault = "lineweight mm|ByLayer|ByBlock|Default";

    public static readonly string
    Transparency099ByLayerByBlock = "transparency 0-99 %|ByLayer|ByBlock";

    public static readonly string
    ArrowBlockNameDefaultClosedFilled = "arrow block name ('' - default closed filled)";

    public static readonly string
    CellStylePropertiesAreNamedCellStyle = "Cell style properties are named CellStyle.Property; add cell styles with set_cad_style 'cellStyles'";

    public static readonly string
    CellStylesIsOnlyForTableStyle = "'cellStyles' is only for TableStyle";

    public static readonly string
    NothingToChangePassValuesNewName = "❌ Nothing to change: pass 'values', 'newName', 'current' or 'cellStyles'";

    public static readonly string
    NoAnnotationScalesInTheDrawing = "❌ No annotation scales in the drawing";

    public static readonly string
    SelectedObjectsAreAvailableOnly = "❌ Selected objects are available only in the active drawing. Pass 'handles'";

    public static readonly string
    NothingIsSelectedPassHandles = "❌ Nothing is selected. Pass 'handles' or select objects (set_selection)";

    public static readonly string
    ArgumentValuesIsRequiredProperty = "❌ Argument 'values' is required: {property: value}";

    public static readonly string
    TheDrawingUsesColorDependent = " (the drawing uses color-dependent plot styles)";

    public static readonly string
    PassCreateTrueToCreateMissing = "\nPass create=true to create missing layers, linetypes, materials and styles (copies of the current ones)";

    public static readonly string
    OthersAlreadyHadTheseValues = " (others already had these values)";

    public static readonly string
    ToDeleteAStyleUseDeleteCadStyle = " (to delete a style use delete_cad_style)";

    public static readonly string
    ObjectsCanBeSelectedOnlyInThe = "❌ Objects can be selected only in the active drawing";

    public static readonly string
    PassHandlesOrObjectTypeAndName = "❌ Pass 'handles' or 'objectType' and 'name'";

    #endregion

    //======================================================================================================================================
    #region McpTableCells

    public static readonly string
    CellsArg = "Table cells instead of object properties: Excel-like ranges 'B2', 'A1:C3', rows '2' or '2:4', columns 'B' or 'B:D', " +
      "'*' - the whole table. Cell properties (text, value, formula, style, alignment, colors, text style, borders, locks...), " +
      "row (RowHeight) and column (ColumnWidth, ColumnName) properties of the ranges. set_properties applies values to every cell of the ranges";

    public static readonly string
    CellTextType = "string: text without formatting, \\n - new line. Writing replaces the content (fields, formulas, blocks)";

    public static readonly string
    CellMTextType = "string: text with MText formatting codes (\\P - new line, {\\C1;red} ...)";

    public static readonly string
    CellValueType = "number or string: typed value of the cell (numbers are formatted by DataFormat)";

    public static readonly string
    CellFormulaType = "string: formula like =Sum(A1:A3), =A1*B1; \"\" - remove the content";

    public static readonly string
    CellFormulaParse = "expected a formula starting with =";

    public static readonly string
    CellBlockType = "string: name of the block shown in the cell";

    public static readonly string
    CellBlockParse = "a layout block can't be shown in a cell";

    public static readonly string
    CellContentTypeType = "read-only: Value (text or value), Field, Block";

    public static readonly string
    CellMergedType = "the merged range or false; writing: true - merge the whole range, false - unmerge the merged cells of the range";

    public static readonly string
    CellDataTypeType = "Type[/Unit]: General, String, Long, Double, Date, Point, Point3d...; units Unitless, Distance, Angle, Area, Volume, " +
      "Currency, Percentage. Example: Double/Distance";

    public static readonly string
    CellDataFormatType = "string: format of values, e.g. %lu2%pr3 (decimal, precision 3), \"\" - by the cell style";

    public static readonly string
    CellCellStyleType = "string: cell style of the table style (_TITLE, _HEADER, _DATA or user); \"\" - by the row or column";

    public static readonly string
    CellContentLayoutType = "enumeration CellContentLayout: layout of several contents of the cell";

    public static readonly string
    CellRotationType = "angle in radians (or with ° suffix)";

    public static readonly string
    CellScaleType = "number > 0: scale of the block in the cell";

    public static readonly string
    CellAutoScaleType = "bool: fit the block to the cell";

    public static readonly string
    CellContentLockedType = "bool: the content can't be edited";

    public static readonly string
    CellFormatLockedType = "bool: the format can't be edited";

    public static readonly string
    CellLinkedType = "read-only: the cell is linked to external data (data link)";

    public static readonly string
    LineweightInMmByLayerByBlock = "lineweight in mm|ByLayer|ByBlock|Default";

    public static readonly string
    Length0SpacingOfADoubleLine = "length > 0: spacing of a double line";

    public static readonly string
    Length0MarginBetweenTheBorder = "length >= 0: margin between the border and the content";

    public static readonly string
    CellRowHeightType = "length > 0: not less than RowMinimumHeight";

    public static readonly string
    CellRowMinimumHeightType = "read-only: height required by the content";

    public static readonly string
    CellColumnWidthType = "length > 0: not less than ColumnMinimumWidth";

    public static readonly string
    CellColumnMinimumWidthType = "read-only: width required by the content";

    public static readonly string
    ExpectedAnAngleInRadiansOrWith = "expected an angle in radians or with ° suffix";

    public static readonly string
    ExpectedAStandardLineweightIn = "expected a standard lineweight in mm (0.25, 0.5...), ByLayer, ByBlock or Default";

    public static readonly string
    NoTablesToReadOrChangeCells = "❌ No tables to read or change cells\n";

    public static readonly string
    NothingChangedTheCellsAlready = "✅ Nothing changed: the cells already have these values";

    #endregion

    //======================================================================================================================================
    #region McpEditTools

    public static readonly string
    PointsArgText = "Points in WCS as an array of \"x,y[,z]\" strings or [x,y,z] arrays";

    public static readonly string
    ZoomArgText = "Show the new and changed objects if they are off screen or too small. Default: true; false - keep the view";

    public static readonly string
    RunCommand = "Run a CAD command line in the active drawing and report what happened: command line output, commands with " +
      "their status, created, modified and erased objects, changed system variables. " +
      "Use it only for A>V>C> commands, operations without a specialized tool or at the user's request: create curves, regions, " +
      "solids (instead of EXTRUDE, BOX...), hatches with create_geometry, texts, dimensions, leaders, tables with create_annotation, " +
      "move, rotate, scale, mirror with transform_entities, change properties with set_properties. " +
      "Prefer A>V>C> commands to CAD commands with similar functions: they take the preselected handles without prompts " +
      "(SUnion instead of _UNION, which asks the user to select objects). " +
      "Space or line break acts as Enter (in text prompts only a line break); add line breaks to finish commands that repeat prompts. " +
      "Use English names with _ (_LINE, option _C) and - for command line versions without dialogs (-LAYER). " +
      "Dialogs are off (FILEDIA=0, CMDDIA=0): file names are asked in the command line. " +
      "Blocked: AutoLISP expressions, scripts, loading code and applications (APPLOAD, NETLOAD, VBA, VLISP), " +
      "operating system commands (including PGP), external programs and hyperlinks, SECURITYOPTIONS, QSAVE of an unnamed drawing; " +
      "change system variables only with set_sysvar (direct changes are restored). " +
      "Save, close, export or overwrite files only at the user's request; open drawings with open_drawing. " +
      "handles are selected before the command (pickfirst), including non-entities such as layers, blocks, styles for A>V>C> commands " +
      "(e.g. AErase deletes selected layers and blocks with their contents). " +
      "A command waiting for user input is cancelled after the timeout. " +
      "If a dialog or the text or table editor opens, run_command returns at once while the commands keep running " +
      "(the timeout is paused until the user closes it): tell the user and, in the same turn, wait for the result with cad_status wait=30.";

    public static readonly string
    RunCommand2 = " A>V>C> commands also check their own licenses.";

    public static readonly string
    RunCommandCommandArg = "Command line with options and values, e.g. \"SUnion\" with handles of solids or \"_-LAYER _M Walls _C 1 Walls\\n\\n\"";

    public static readonly string
    RunCommandHandlesArg = "Optional handles of objects to select before the command";

    public static readonly string
    RunCommandTimeoutArg = "Seconds to wait for the commands to finish, 1-300. Default: 30";

    public static readonly string
    CadStatus = "What CAD is doing now: idle, a running command and its duration, a command waiting for input (with the prompt), " +
      "busy computing, or waiting for the user: a modal window (with its title), the text editor or the table cell editor. " +
      "Also returns the result of a run_command that returned before its commands finished. " +
      "wait=N waits up to N seconds until the state changes or that run_command finishes. " +
      "Call it when run_command or another tool reports that CAD is busy or waits for the user.";

    public static readonly string
    CadStatusWaitArg = "Seconds to wait for a change, 0-50. Default: 0 - answer at once";

    public static readonly string
    CadStatusLimitArg = "50 per list of the run_command result";

    public static readonly string
    CreateAnnotation = "Create an annotation in a drawing: Text, MText, MLeader, dimensions (Linear, Aligned, Angular, Angular3Point, " +
      "Radial, Diametric, Ordinate, Arc) or Table, with a CAD style (list_cad_styles) and optional properties. " +
      "Use it instead of TEXT, MTEXT, MLEADER, DIM..., TABLE commands. " +
      "Points by type: Text, MText - insertion point; MLeader - arrow, content point, more arrows; " +
      "Linear, Aligned - two extension line points and a dimension line point; Angular - start and end of line 1, of line 2, arc point; " +
      "Angular3Point - center, two points, arc point; Radial - center, point on the curve; Diametric - two opposite points on the circle; " +
      "Ordinate - feature point, leader end point; Arc - center, arc start, arc end, dimension arc point; Table - top left corner. " +
      "values are set afterwards like set_properties (read names with get_properties): if a value is wrong nothing is created.";

    public static readonly string
    CreateAnnotationTypeArg = "Text, MText, MLeader, Linear, Aligned, Angular, Angular3Point, Radial, Diametric, Ordinate, Arc, Table";

    public static readonly string
    CreateAnnotationTextArg = "Text content; for dimensions - override text (<> - the measurement). Line breaks are allowed";

    public static readonly string
    CreateAnnotationStyleArg = "Optional text, dimension, multileader or table style name. Default: the current style";

    public static readonly string
    CreateAnnotationHeightArg = "Text, MText: text height in drawing units. Default: by the style";

    public static readonly string
    CreateAnnotationRotationArg = "Text, MText: rotation; Linear: dimension line angle (default: horizontal or vertical by the points). " +
      "Radians or degrees with ° suffix";

    public static readonly string
    CreateAnnotationWidthArg = "MText: width of the text box (0 - no wrap)";

    public static readonly string
    CreateAnnotationTitleArg = "Table: optional title row above the rows";

    public static readonly string
    CreateAnnotationHeaderArg = "Table: the first row is a header. Default: true when there are several rows";

    public static readonly string
    CreateAnnotationColumnWidthsArg = "Table: column widths. Default: fit the texts";

    public static readonly string
    CreateAnnotationLeaderLengthArg = "Radial, Diametric: leader length from the curve to the text. Default: 0";

    public static readonly string
    CreateAnnotationAxisArg = "Ordinate: X (measures X, vertical leader) or Y. Default: by the leader direction";

    public static readonly string
    CreateAnnotationSpaceArg = "Model, a layout name or a block name. Default: the current space";

    public static readonly string
    CreateAnnotationLayerArg = "Optional layer (created with create=true)";

    public static readonly string
    CreateAnnotationCreateArg = "true - create missing layers, linetypes, styles used in values";

    public static readonly string
    CreateGeometry = "Create geometry by exact data in one undo step: curves, regions, solids, hatches, wipeouts, points, rays, xlines " +
      "and solid primitives. Use it instead of drawing commands (LINE, PLINE, CIRCLE, REGION, EXTRUDE, BOX, CYLINDER, HATCH...): " +
      "no object snaps, UCS or prompts. To extrude an existing closed curve pass its contour and ecs from get_geometry as a Solid. " +
      "Contours: vertices \"x,y[,bulge]\" in the object's ECS, bulge of the segment to the next vertex = tan(arc angle/4), " +
      "positive counterclockwise (the get_geometry format; a circle - 2 vertices with bulge 1). " +
      "Types and fields: Polyline (vertices, closed), Curve (Line, Arc, Circle or Polyline by the vertices), Circle (center, radius), " +
      "Polyline3d (points, closed); closed contours with holes: Region, Solid (extruded by thickness along ECS Z, negative - back), " +
      "Hatch (pattern, scale, angle), Wipeout (no holes, arcs become segments); " +
      "Point (points; pointStyle, pointSize - PDMODE, PDSIZE of the drawing), Ray and XLine (basePoint, secondPoint or direction); " +
      "primitives with rotation rx,ry,rz in degrees about position (X, then Y, then Z): Box, Wedge (position - corner, size sx,sy,sz; " +
      "the vertical face at the corner, the slope goes down along +X), Cylinder, Cone (position - base center, radius and height " +
      "or size dx,dy,height for an elliptic base, Cone topRadius - frustum), Pyramid (base center, radius, height, sides 3-32, topRadius), " +
      "Sphere (center = position, radius), Torus (position, radius to the tube center, tubeRadius); " +
      "name, kind, info, material, texture - A>V>C> part properties of primitives. " +
      "ecs - ECS->WCS matrix by rows (as get_geometry returns) for any type: coordinates are in it; default WCS. " +
      "values are set afterwards like set_properties. If any object is wrong nothing is created.";

    public static readonly string
    CreateGeometryVerticesArg = "Contour vertices \"x,y[,bulge]\" in ECS";

    public static readonly string
    CreateGeometryClosedArg = "Polyline, Curve, Polyline3d: closed. Default: false";

    public static readonly string
    CreateGeometryHolesArg = "Region, Solid, Hatch: inner contours, each - vertices \"x,y[,bulge]\"";

    public static readonly string
    CreateGeometryPatternArg = "Hatch: predefined pattern name (acad.pat). Default: SOLID";

    public static readonly string
    CreateGeometryScaleArg = "Hatch: pattern scale. Default: 1";

    public static readonly string
    CreateGeometryAngleArg = "Hatch: pattern angle, radians or degrees with ° suffix";

    public static readonly string
    CreateGeometryChordToleranceArg = "Wipeout: max deviation of segments from arcs. Default: 0.001 of the contour size";

    public static readonly string
    CreateGeometryRadiusArg = "Circle, Cylinder, Cone, Pyramid, Sphere, Torus: radius";

    public static readonly string
    CreateGeometryPointsArg = "Point, Polyline3d: points \"x,y[,z]\"";

    public static readonly string
    CreateGeometryBasePointArg = "Ray, XLine: base point x,y[,z]";

    public static readonly string
    CreateGeometryDirectionArg = "Ray, XLine: direction vector x,y[,z]";

    public static readonly string
    CreateGeometryPositionArg = "Primitives: corner or base center x,y,z. Default: 0,0,0";

    public static readonly string
    CreateGeometrySizeArg = "Box, Wedge: sx,sy,sz; Cylinder, Cone: dx,dy,height";

    public static readonly string
    CreateGeometryHeightArg = "Cylinder, Cone, Pyramid: height";

    public static readonly string
    CreateGeometryTopRadiusArg = "Cone, Pyramid: top radius. Default: 0 - apex";

    public static readonly string
    CreateGeometrySidesArg = "Pyramid: number of sides 3-32. Default: 4";

    public static readonly string
    CreateGeometryTubeRadiusArg = "Torus: tube radius, less than radius";

    public static readonly string
    CreateGeometryRotationArg = "Primitives: rx,ry,rz in degrees";

    public static readonly string
    CreateGeometryInfoArg = "Primitives: A>V>C> part description";

    public static readonly string
    CreateGeometryMaterialArg = "Primitives: material (created if missing)";

    public static readonly string
    CreateGeometryTextureArg = "Primitives: texture direction x, y, z, along or across";

    public static readonly string
    CreateGeometryEcsArg = "ECS->WCS matrix by rows, 16 or 12 numbers. Default: WCS";

    public static readonly string
    CreateGeometryLayerArg = "Layer (created if missing). Default: the current layer";

    public static readonly string
    CreateGeometryColorArg = "Color: ByLayer, ByBlock, ACI number or r,g,b. Default: the current color";

    public static readonly string
    CreateGeometryPointStyleArg = "PDMODE: 0-4 plus 32 (circle), 64 (square)";

    public static readonly string
    CreateGeometryPointSizeArg = "PDSIZE: point size in drawing units, negative - percent of the screen, 0 - 5%";

    public static readonly string
    CreateGeometryCreateArg = "true - create missing linetypes and styles used in values";

    public static readonly string
    TransformEntities = "Transform entities by a matrix or by scale, rotate, mirror, move (applied in this order about basePoint). " +
      "Use it instead of MOVE, ROTATE, SCALE, MIRROR commands. " +
      "One undo step ATransform. Non-uniform scaling fails for circles, arcs, texts and blocks with such restriction. " +
      "Mirrored texts follow MIRRTEXT only in the MIRROR command: here they are mirrored as geometry.";

    public static readonly string
    TransformEntitiesMatrixArg = "4x4 (16 numbers) or 3x4 (12 numbers) transformation matrix by rows in WCS; last column - translation";

    public static readonly string
    TransformEntitiesBasePointArg = "Base point x,y[,z] for scale, rotate. Default: 0,0,0";

    public static readonly string
    TransformEntitiesRotateArg = "Rotation angle: radians or degrees with ° suffix, counterclockwise around axis";

    public static readonly string
    TransformEntitiesAxisArg = "Rotation axis vector x,y,z. Default: 0,0,1";

    public static readonly string
    TransformEntitiesMirrorArg = "Mirror line (2 points, vertical plane through them) or plane (3 points)";

    public static readonly string
    TransformEntitiesBrief = "move, rotate, scale, mirror entities or transform them by a matrix";

    public static readonly string
    CopyBlocks = "Copy block definitions with their nested blocks, layers and styles from another drawing or template (DWG, DWT, DXF) " +
      "keeping the face colors of solids. Without 'blocks' lists the blocks of the file. " +
      "Existing blocks are kept unless overwrite=true (then their references show the new contents). " +
      "A name equal to the file name copies its model space as a block.";

    public static readonly string
    CopyBlocksFileArg = "Full path of the source file or name of an open drawing. Default: the A>V>C> template drawing";

    public static readonly string
    CopyBlocksBlocksArg = "Block names or wildcards (*, ?) to copy. Omit to list the blocks of the file";

    public static readonly string
    CopyBlocksOverwriteArg = "true - replace existing block definitions";

    public static readonly string
    CopyBlocksBrief = "copy blocks from a template or another drawing";

    public static readonly string
    RunCommandCantBeCalledFromThe = "❌ run_command can't be called from the main CAD thread";

    public static readonly string
    CommandsRunOnlyInTheActiveDrawing = "❌ Commands run only in the active drawing. Switch to it with open_drawing";

    public static readonly string
    TheCommandsKeepRunningAndTheir = "The commands keep running and their timeout is paused. ";

    public static readonly string
    ItReturnsTheResultWhenTheCommands = ": it returns the result when the commands finish. Other tools fail until CAD is free";

    public static readonly string
    ACommandStillWaitsForInput = "⚠️ A command still waits for input";

    public static readonly string
    TimeoutTheCommandsWereCancelled = "⚠️ Timeout: the commands were cancelled";

    public static readonly string
    BlockedCommandsWereCancelled = "❌ Blocked commands were cancelled";

    public static readonly string
    ChangeSystemVariablesWithSet = "  Change system variables with set_sysvar";

    public static readonly string
    TheCommandStillWaitsForInput = "⚠️ The command still waits for input in CAD: ask the user to finish it or press Esc before other commands";

    public static readonly string
    TheLastRowOfTheMatrixMustBe0 = "❌ The last row of the matrix must be 0,0,0,1 (perspective is not supported)";

    public static readonly string
    TheMatrixIsSingularDeterminant = "❌ The matrix is singular (determinant 0)";

    public static readonly string
    PassEitherMatrixOrScaleRotate = "❌ Pass either 'matrix' or scale, rotate, mirror, move";

    public static readonly string
    PassMatrixOrAtLeastOneOfScale = "❌ Pass 'matrix' or at least one of scale, rotate, mirror, move";

    public static readonly string
    ScaleMustBeAFactorOrSxSySz = "❌ 'scale' must be a factor or sx,sy,sz";

    public static readonly string
    AxisCantBeAZeroVector = "❌ 'axis' can't be a zero vector";

    public static readonly string
    MirrorMustHave2PointsALineOr = "❌ 'mirror' must have 2 points (a line) or 3 points (a plane)";

    public static readonly string
    MirrorPointsDontDefineALineOr = "❌ Mirror points don't define a line or a plane";

    public static readonly string
    NothingIsSelectedPassHandles2 = "❌ Nothing is selected. Pass 'handles' or select entities (set_selection)";

    public static readonly string
    SeeTheToolDescriptionForTheir = "See the tool description for their meaning";

    public static readonly string
    TheArrowAndContentPointsOfThe = "❌ The arrow and content points of the multileader coincide";

    public static readonly string
    RowsMustBeAnArrayOfRowsEachAn = "❌ 'rows' must be an array of rows, each an array of cell texts";

    public static readonly string
    PassRowsAndOrTitleOfTheTable = "❌ Pass 'rows' and/or 'title' of the table";

    public static readonly string
    TheTableIsTooBigAtMost1000Rows = "❌ The table is too big: at most 1000 rows and 100 columns";

    public static readonly string
    ColumnWidthsMustBePositive = "❌ Column widths must be positive";

    public static readonly string
    TheTableWasNotCreatedSeeTheCAD = "❌ The table was not created (see the CAD command line)";

    public static readonly string
    CantCreateACurveByTheVertices = "can't create a curve by the vertices";

    public static readonly string
    TheContourIsSelfIntersecting = "the contour is self-intersecting or the holes cover it";

    public static readonly string
    TheContourHasLessThan3Points = "the contour has less than 3 points";

    public static readonly string
    TheSolidWasNotCreatedCheckThe = "the solid was not created: check the sizes";

    public static readonly string
    ObjectsMustBeANonEmptyArrayOf = "❌ 'objects' must be a non-empty array of objects with 'type'";

    public static readonly string
    PointStyleMustBe04Plus03264Or = "❌ 'pointStyle' must be 0-4 plus 0, 32, 64 or 96";

    public static readonly string
    PassFileTheAVCTemplateDrawing = "❌ Pass 'file': the A>V>C> template drawing is not set";

    public static readonly string
    PassTheFullPathOfTheFileOrThe = "❌ Pass the full path of the file or the name of an open drawing";

    public static readonly string
    TheFileMustBeDWGDWTOrDXF = "❌ The file must be DWG, DWT or DXF";

    public static readonly string
    TheSourceFileIsTheTargetDrawing = "❌ The source file is the target drawing itself";

    public static readonly string
    ExistingDefinitionsReplaced = " (existing definitions replaced)";

    public static readonly string
    ZoomToTheCommandResults = "⚠️ zoom to the command results: ";

    public static readonly string
    ASeparateUndoStepTheFirstURestores = " (a separate undo step: the first U restores the view)";

    #endregion

    //======================================================================================================================================
    #region McpGeomTools

    public static readonly string
    GetGeometry = "Geometry of entities, coordinates in WCS. Several entities: only extents (min, max, size) of each one and the total. " +
      "One entity: extents and by its type: " +
      "2D objects (curves, texts, dimensions, multileaders, hatches, regions, wipeouts...) - ECS: the plane of the 2D coordinates " +
      "with the matrix ECS->WCS (WCS point = matrix x (x, y, 0, 1)); " +
      "planar curves - the curve as a polyline in ECS: vertices x,y[,bulge], bulge = tan(arc angle/4) of the segment from this vertex, " +
      "+ counterclockwise; splines and ellipses are approximated within tolerance; " +
      "dimensions and multileaders - text extents (block extents for a block multileader); " +
      "hatches, regions, wipeouts - boundaries as polylines in ECS split into outer ones and inner ones (holes); " +
      "meshes - vertices; " +
      "3D solids - lay matrix (WCS->laid part, as A>V>C> lays parts) and the analysis of the laid part as for CNC (in analysis coordinates " +
      "with its own matrix): outline, windows, planes (tops, bottoms, dadoes, islands, slopes), edges, drills, 3D surfaces; " +
      "sweep solids (bent parts) - instead of the analysis the flat unfold as the LAY command makes it (in its own 2D coordinates, " +
      "extents min at the origin): outside contour, holes, contours of faces laid into holes, joint lines, other contours; " +
      "rays and xlines - base point and direction. " +
      "License: A>V>C> sizes and the lay matrix of solids - ";

    public static readonly string
    GetGeometry2 = ", their CNC analysis - NCP " +
      "(programs NCPrepare, Kit2d, Pro), the unfold of sweep solids - Unfold (programs Unfold, Kit2d, Kit, Pro); the rest needs no license.";

    public static readonly string
    GetGeometryToleranceArg = "Curve approximation tolerance in drawing units. Default: A>V>C> point tolerance (0.1 mm)";

    public static readonly string
    GetGeometryLimitArg = "Maximum number of listed entities and of listed vertices in each contour or mesh. Default: ";

    public static readonly string
    ToleranceMustBeAPositiveNumber = "❌ 'tolerance' must be a positive number";

    public static readonly string
    NotAPlanarCurveNoPolyline = "⚠️ Not a planar curve: no polyline";

    public static readonly string
    CantApproximateTheCurve = "⚠️ Can't approximate the curve: ";

    public static readonly string
    EmptySolidNothingToAnalyze = "⚠️ Empty solid: nothing to analyze";

    public static readonly string
    NoLayMatrixTheSolidCantBeMeasured = "⚠️ No lay matrix: the solid can't be measured";

    public static readonly string
    LayMatrixWCSLaidPartByRows = "Lay matrix (WCS->laid part) by rows: ";

    public static readonly string
    TheLaidSolidCantBeAnalyzed = "⚠️ The laid solid can't be analyzed";

    public static readonly string
    SweepSolidTheUnfoldCantBeBuilt = "⚠️ Sweep solid: the unfold can't be built, the laid solid is analyzed instead";

    public static readonly string
    AnalysisCoordinatesTheLaidPart = "Analysis coordinates: the laid part moved up to Z >= 0, face up. Analysis->WCS matrix by rows: ";

    #endregion

    //======================================================================================================================================
    #region McpCadState

    public static readonly string
    CADWaitsForTheUserToCloseIt = ": CAD waits for the user to close it";

    public static readonly string
    CADIsIdleNoCommandIsRunning = "✅ CAD is idle: no command is running";

    public static readonly string
    WaitHint = "Don't end your turn: tell the user what to do (close the window or finish editing), then in the same turn " +
      "call cad_status with wait=30, again while CAD still waits for the user (up to 3 times)";

    public static readonly string
    CADCantRunTheRequestNow = "❌ CAD can't run the request now. ";

    public static readonly string
    AndRetryTheRequestWhenCADIsFree = ", and retry the request when CAD is free";

    #endregion

    //======================================================================================================================================
    #region McpAgent

    public static readonly string
    StatusTimerThePreviousTickHas = "⚠️ status timer: the previous tick has not finished for 10 s";

    public static readonly string
    MainCADInstanceDoesNotAnswer = "⚠️ main CAD instance does not answer /avc/agent";

    public static readonly string
    StateIsTakenFromTheMainCADInstance = "state is taken from the main CAD instance";

    public static readonly string
    T404EventStreamOfAClosedSession = "← 404 event stream of a closed session";

    public static readonly string
    EventStreamCouldNotSendTheFirst = "⚠️ event stream: could not send the first comment";

    public static readonly string
    ThePreviousWriteIsNotSent = "the previous write is not sent";

    public static readonly string
    NotificationNotSentNoEventStreams = "   notification not sent: no event streams";

    public static readonly string
    HintToAIDeclareWorkWithSetAi = "hint to AI: declare work with set_ai_status";

    #endregion

    //======================================================================================================================================
    #region McpServer

    public static readonly string
    T404SessionOfAnotherPlugInVersion = "← 404 session of another plug-in version";

    public static readonly string
    SessionExpiredAVCPlugInWasUpdated = "Session expired: A>V>C> plug-in was updated";

    public static readonly string
    T404SessionClosedByTheClient = "← 404 session closed by the client";

    public static readonly string
    InvalidParamsLevelMustBeOneOf = "Invalid params: level must be one of ";

    #endregion
  }
}
