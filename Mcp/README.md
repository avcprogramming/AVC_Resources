# A>V>C> MCP server tools

Generated from the A>V>C> plug-in 2026.12.5. User guide: [English](https://sites.google.com/site/avcplugins/mcp), [Russian](https://sites.google.com/site/avcprg/mcp).

The MCP server is built into the A>V>C> plug-in for AutoCAD and BricsCAD and accepts requests only from the local computer (Streamable HTTP, `http://localhost:7745/mcp`, `Authorization: Bearer` with the token from the AvcMcp settings). An AI client receives the instructions and tool descriptions below from the server itself when it connects; this page shows people what the AI can do in CAD and which tools change the drawing.

Marks: ✏️ - changes the drawing, the settings or the CAD state; 📦 - rarely needed tool: it is not in tools/list, the AI gets its description and calls it through `more_tools`. The `cad` argument is shown to the AI only when several CAD windows are running.

## Contents

| Tool | Marks | Summary |
|---|---|---|
| [`list_commands`](#list_commands) |  | List A>V>C> commands |
| [`describe_command`](#describe_command) |  | Describe all settings of a command |
| [`read_help`](#read_help) |  | Read a page of the A>V>C> help site as text with links |
| [`list_styles`](#list_styles) |  | List styles (named sets of settings) of a command and mark the current one |
| [`create_style`](#create_style) | ✏️ | Create a style of a command as a copy of an existing one (default: the current) with all settings and table columns |
| [`set_current_style`](#set_current_style) | ✏️ | Make a style of a command current |
| [`delete_style`](#delete_style) | ✏️📦 | Delete a numbered style of a command |
| [`list_columns`](#list_columns) |  | Table columns of a style of a table command (DataTable, Saw, DrillTable, MatTable, AvcNum and others sharing their settings) |
| [`edit_columns`](#edit_columns) | ✏️ | Change table columns of a style (see list_columns) |
| [`get_setting`](#get_setting) |  | Get current value of one setting, or of all settings of a command if name is omitted |
| [`set_setting`](#set_setting) | ✏️ | Change settings of a command |
| [`get_choices`](#get_choices) |  | Allowed values of an enum/flags setting with their descriptions, or suggested values (layers, text styles, materials...) from the current drawing and the template drawing |
| [`get_substitutions`](#get_substitutions) |  | List substitution fields for template strings |
| [`apply_settings`](#apply_settings) | ✏️ | Make running CAD windows reread changed settings (palettes, context menu, language, cached styles) |
| [`registry_read`](#registry_read) | 📦 | Read raw settings from the registry |
| [`registry_write`](#registry_write) | ✏️📦 | Write a raw registry value that is not available through set_setting |
| [`export_settings`](#export_settings) |  | Back up all A>V>C> settings (HKCU\\SOFTWARE\\AVC) to a .reg file |
| [`import_settings`](#import_settings) | ✏️📦 | Restore settings from a backup .reg file (roll back changes) |
| [`list_settings_backups`](#list_settings_backups) | 📦 | List settings backups |
| [`set_language`](#set_language) | ✏️📦 | Show or change the A>V>C> UI language |
| [`reload_menu`](#reload_menu) | ✏️📦 | Reload A>V>C> menus, ribbon and toolbars when they are missing or damaged |
| [`reset_dialogs`](#reset_dialogs) | ✏️📦 | Reset positions of dialogs that open off-screen or too small |
| [`get_sysvar`](#get_sysvar) | 📦 | Get a CAD system variable |
| [`set_sysvar`](#set_sysvar) | ✏️📦 | Set a CAD system variable |
| [`drawing_info`](#drawing_info) |  | Information about an open drawing |
| [`get_current_drawing`](#get_current_drawing) | 📦 | Name and path of the active drawing |
| [`get_open_drawings`](#get_open_drawings) | 📦 | Drawings open in all running CAD windows |
| [`open_drawing`](#open_drawing) | ✏️📦 | Open a drawing file or switch to an open drawing |
| [`list_instances`](#list_instances) | 📦 | Running CAD windows with the A>V>C> MCP server |
| [`batch`](#batch) |  | Run several tool calls in one request, in order |
| [`set_ai_status`](#set_ai_status) |  | Show the user in CAD that you are working with the drawing or settings, so that the user doesn't touch them |
| [`list_cad_styles`](#list_cad_styles) |  | List CAD styles of a drawing |
| [`get_cad_style`](#get_cad_style) |  | Read all properties of a CAD style as name = value, (ro) - read-only; details=true adds types, ranges and descriptions |
| [`set_cad_style`](#set_cad_style) | ✏️ | Change properties of a CAD style, rename it or make it current |
| [`create_cad_style`](#create_cad_style) | ✏️ | Create a CAD style as a copy of an existing style (default: the current or standard one) and optionally set its properties and make it current |
| [`delete_cad_style`](#delete_cad_style) | ✏️📦 | Delete an unused CAD style (text, dimension, multileader... style, linetype, annotation scale) |
| [`get_properties`](#get_properties) |  | Read properties of drawing objects as in the A>V>C> properties palette |
| [`set_properties`](#set_properties) | ✏️ | Change properties of drawing objects as in the A>V>C> properties palette (the same values for all objects) |
| [`get_selection`](#get_selection) |  | Objects selected in the active drawing |
| [`set_selection`](#set_selection) |  | Select objects of the active drawing by handles |
| [`find_entities`](#find_entities) |  | Find entities in all spaces and blocks |
| [`find_text`](#find_text) |  | Find text in the content of texts, mtexts, dimensions, multileaders (block attributes for block content), block attributes and attribute definitions, table cells; optionally in string XData |
| [`find_dependents`](#find_dependents) | 📦 | Objects referencing a layer, linetype, style, material, block, group (and block content) |
| [`find_named_objects`](#find_named_objects) |  | Find named objects of a drawing by type, name and description |
| [`run_command`](#run_command) | ✏️ | Run a CAD command line in the active drawing and report what happened |
| [`cad_status`](#cad_status) |  | What CAD is doing now |
| [`create_annotation`](#create_annotation) | ✏️ | Create an annotation in a drawing |
| [`create_geometry`](#create_geometry) | ✏️ | Create geometry by exact data in one undo step |
| [`transform_entities`](#transform_entities) | ✏️📦 | Move, rotate, scale, mirror entities or transform them by a matrix |
| [`copy_blocks`](#copy_blocks) | ✏️📦 | Copy blocks from a template or another drawing |
| [`get_geometry`](#get_geometry) |  | Geometry of entities, coordinates in WCS |

## Instructions for the AI

Sent to the AI client in the `initialize` response.

```text
Tools for settings of A>V>C> plugin commands and for drawing objects in AutoCAD/BricsCAD.
Settings: list_commands -> describe_command -> set_setting -> apply_settings (once after all changes: every CAD window rereads them). Change settings with set_setting; registry_write (more_tools) only for values absent from the catalog. read_help explains what a command and its settings do. Commands with the same settingsGroup (list_commands) share settings and styles: a change applies to all of them. uses= lists other settings groups whose current styles a command also uses, some only when a related option is on (e.g. NCP uses DimDet only with its annotation on): change them through the owning command; a style that is not current affects them only after it becomes current. Sections inside a style (Numbering, Filter...) are its own settings. Styles of ALD, LeaderUpdate, PlaceLeaders are multileader styles of the drawing, the current one is CMLEADERSTYLE. Create styles with create_style, switch with set_current_style, never through registry_write. Table commands (DataTable, Saw, DrillTable, MatTable, AvcNum) keep columns in each style: list_columns, edit_columns; substitutions allowed in column templates depend on the style Filter.Classes and DTFlags. Before changing settings back them up with export_settings and tell the user the file path; roll back with import_settings (more_tools, see list_settings_backups). Flags: full list 'A, B' or changes '+A, -B'. Templates may contain %field% (get_substitutions): wrong syntax is an error, unknown fields only warn (blocks absent from the drawing can't be checked).
Drawing: CAD styles (text, dimension, multileader, table styles, linetypes, annotation scales) - list_cad_styles, get_cad_style, set_cad_style, create_cad_style; they are drawing objects, unlike command styles of list_styles. get_properties/set_properties read and write properties of any object (entities, blocks, layers, layouts, groups, materials, styles, the drawing) by handles, without handles - of the objects selected in CAD; with 'cells' - table cells, rows, columns. Search: find_entities (A>V>C> Name/Kind/Info, type, layer, owner, style), find_text (text content), find_named_objects, find_dependents in more_tools (objects referencing a layer, style, block...); get_selection/set_selection. get_geometry gives extents, ECS and contours of entities (curves as polylines, boundaries of hatches and regions, mesh vertices, lay matrix and CNC analysis of solids). batch runs several tool calls in one request.
Editing: always prefer specialized tools to CAD commands in run_command: they take exact data, need no object snaps, UCS or prompts, check all values first and make one undo step. create_geometry - curves, regions, solids (a closed contour with holes extruded by thickness), hatches, wipeouts, points, rays, xlines and solid primitives instead of LINE, PLINE, CIRCLE, ARC, REGION, EXTRUDE, BOX, CYLINDER, HATCH...; to extrude an existing closed curve pass its contour and ecs from get_geometry to create_geometry type=Solid. create_annotation - texts, mtexts, multileaders, dimensions and tables instead of TEXT, MTEXT, MLEADER, DIM..., TABLE. transform_entities (more_tools) instead of MOVE, ROTATE, SCALE, MIRROR; set_properties instead of CHPROP, CHANGE, -LAYER for properties of objects and layers; set/create_cad_style instead of -STYLE, -DIMSTYLE...; set_sysvar instead of SETVAR; get_properties, get_geometry instead of LIST, ID, AREA; set_selection instead of SELECT; copy_blocks (more_tools) copies block definitions from the template or another drawing. Use run_command only for A>V>C> commands, for operations without a specialized tool (fillets, trims, arrays, erasing...) or when the user asks for a command. Of commands with similar functions prefer A>V>C> commands to CAD commands: A>V>C> commands process the objects preselected by run_command handles without prompts, e.g. SUnion, SInt instead of UNION, INTERSECT for solids, CUnion, CInt for closed curves; AutoCAD UNION ignores the preselection and asks the user to select objects, which stops run_command until the user answers (SSub, CSub also ask for the subtracted objects). run_command runs a CAD command line with preselected objects (handles of entities or of layers, blocks, styles... e.g. for AErase) and reports its messages, created, modified, erased objects and changed system variables; commands dangerous for the computer or private data are blocked, system variables are changed only with set_sysvar.
New and changed objects are shown automatically (zoom) after run_command, create_annotation, create_geometry, transform_entities, once at the end of a batch or of a set_ai_status series, if they are off screen or too small: don't zoom yourself; pass zoom=false only if the user asked to keep the view.
Options of A>V>C> commands that ask the user during the command (flags and settings named *Query, *Request, Request*, Dialog, e.g. DTFlags MultiplyRequest - quantity multiplier, PTTFlags Dialog - choosing the table to fill) stop run_command until the user answers: before running a command check its settings and turn such options off for your work, telling the user.
Size precision: Common setting Tolerance.EqPoint (drawing units, one value for all drawings) quantizes sizes. After opening or switching a drawing or changing INSUNITS compare it with the units (drawing_info) and Common LengthStyle.LengthFormat: the format step (0.# = 0.1, FR4/AR4 = 1/16, CU = LUNITS/LUPREC) must be a whole multiple of EqPoint (e.g. 0.1 in an inch drawing breaks 1/16). Otherwise warn the user and suggest 0.1 mm in drawing units (1/256 for inches); change EqPoint only with the user's approval.
If CAD is busy or waits for the user (a modal window, the text or table editor), tools fail or run_command returns early: tell the user what to do and, without ending your turn, call cad_status with wait=30 to wait until CAD is free (it also returns the run_command result), then continue the task.
Before a series of changes to the drawing or settings call set_ai_status state=working with a short description, so that the user doesn't touch CAD meanwhile, and state=done after the last change, on failure or before asking the user; not needed for read-only queries or a single change.
Values are invariant, not localized: numbers with a dot; lengths, areas, volumes in drawing units (see drawing_info); angles in radians; lineweight in mm; transparency in percent; enumerations by name; colors ByLayer, ByBlock, ACI 1-255 or r,g,b. Setting names, descriptions and texts are in the plugin UI language: answer the user in the user's language. set_properties creates missing layers, linetypes, materials, styles only with create=true.
Several CAD windows running: optional 'cad' selects one by process id, CAD name/version (e.g. 'AutoCAD 2025') or name of a drawing open in it (list_instances in more_tools). With one CAD omit it.
Licenses: settings and styles of not activated commands are read-only; tools that change the drawing (set_properties, create_annotation, create_geometry, transform_entities, copy_blocks, set/create/delete_cad_style, run_command) need AvcPalette, find_entities needs FindName or AvcPalette. The metric of solids (A>V>C> sizes, area, perimeter, volume, weight, cost... in get_properties and get_geometry) and the lay matrix need AvcPalette, Lay, NCP, Saw, DataTable, MatTable, DwgTree, Nesting or AvcNum, the CNC analysis of solids in get_geometry - NCP, unfolds - Unfold (see the tool descriptions). If a tool reports a missing license, tell the user which program includes it; don't reproduce the licensed function with other tools.
```

## Tools

### list_commands

List A>V>C> commands. By default only commands whose settings are available to the AI. Shows command id, name, menu section, whether it has styles, activation state and settingsGroup: commands with the same settingsGroup share one set of settings and styles; uses= lists settings groups of other commands whose current styles the command also uses.

| Argument | Type | Required | Description |
|---|---|---|---|
| `all` | boolean |  | true - list all commands, including those without settings |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### describe_command

Describe all settings of a command: id, type, unit, range, names of allowed values, registry path and current value, other commands sharing these settings, settings groups of other commands it also uses and commands that use its current style. Read this before changing settings.

| Argument | Type | Required | Description |
|---|---|---|---|
| `command` | string | yes | Command id from list_commands (for example ALD or Common) |
| `style` | string |  | Optional style key or name (see list_styles). Omit for the current style |
| `details` | boolean |  | true - also describe every enumeration and flag value (long). Default: names only, get_choices describes one setting |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### read_help

Read a page of the A>V>C> help site as text with links: what a command does, how to use it, meaning of its settings. Pass 'command' for its help page, or 'page' with a link from another help page. Without arguments - the home page.

| Argument | Type | Required | Description |
|---|---|---|---|
| `command` | string |  | Command id from list_commands (for example ALD or Common) |
| `page` | string |  | Help page name or URL on the A>V>C> help site (links from help pages) |
| `language` | string |  | en or ru. Default: ru if the plugin UI is Russian, otherwise en |
| `offset` | integer |  | Character offset to continue reading a long page |

### list_styles

List styles (named sets of settings) of a command and mark the current one.

| Argument | Type | Required | Description |
|---|---|---|---|
| `command` | string | yes | Command id from list_commands (for example ALD or Common) |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### create_style

✏️ Changes the drawing, the settings or the CAD state. 

Create a style of a command as a copy of an existing one (default: the current) with all settings and table columns. Numbered styles get key 'key' or the first free key 1-9. For ALD, LeaderUpdate, PlaceLeaders a multileader style is created in the active drawing; 'name' is required. Not current unless current=true; edit it with set_setting style=&lt;key or name>. License: the command itself - styles of not activated commands cannot be changed (see list_commands).

| Argument | Type | Required | Description |
|---|---|---|---|
| `command` | string | yes | Command id from list_commands (for example ALD or Common) |
| `name` | string |  | Name of the new style. Optional for numbered styles (default: name of the source with the new key) |
| `from` | string |  | Source style key or name (see list_styles). Default: the current style |
| `key` | string |  | Optional free key 1-9 for numbered styles. Default: the first free key |
| `current` | boolean |  | true - make the new style current |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### set_current_style

✏️ Changes the drawing, the settings or the CAD state. 

Make a style of a command current: commands work with the current style, and commands of the same settings group and commands that use this group switch too. For multileader styles (ALD, LeaderUpdate, PlaceLeaders) it sets CMLEADERSTYLE of the active drawing. Call apply_settings after all changes. License: the command itself - styles of not activated commands cannot be changed (see list_commands).

| Argument | Type | Required | Description |
|---|---|---|---|
| `command` | string | yes | Command id from list_commands (for example ALD or Common) |
| `style` | string | yes | Style key or name (see list_styles) |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### delete_style

✏️ Changes the drawing, the settings or the CAD state. 📦 Rarely needed: called through `more_tools`.

Delete a numbered style of a command with all its settings. Style 1 cannot be deleted. If the current style is deleted, the previous existing style becomes current. Make a backup with export_settings first. Multileader styles are deleted with delete_cad_style kind=MLeaderStyle, not here. License: the command itself - styles of not activated commands cannot be changed (see list_commands).

| Argument | Type | Required | Description |
|---|---|---|---|
| `command` | string | yes | Command id from list_commands (for example ALD or Common) |
| `style` | string | yes | Style key or name (see list_styles) |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### list_columns

Table columns of a style of a table command (DataTable, Saw, DrillTable, MatTable, AvcNum and others sharing their settings): the optional group column and the data columns with header, template and flags, the meaning of the flags and the substitution groups allowed in templates of this style.

| Argument | Type | Required | Description |
|---|---|---|---|
| `command` | string | yes | Command id from list_commands (for example ALD or Common) |
| `style` | string |  | Optional style key or name (see list_styles). Omit for the current style |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### edit_columns

✏️ Changes the drawing, the settings or the CAD state. 

Change table columns of a style (see list_columns). Actions: add - insert a data column at 'index' (1-based, default: last) with 'template', optional 'header' and 'flags' (defaults from the template); update - change header/template/flags of column 'index'; delete - remove column 'index'; move - column 'index' to position 'to'; group - template of the group column (always first, not a data column; empty - no grouping); reset - default columns. Returns the changed column. License: the command itself - styles of not activated commands cannot be changed (see list_commands).

| Argument | Type | Required | Description |
|---|---|---|---|
| `command` | string | yes | Command id from list_commands (for example ALD or Common) |
| `action` | string | yes | add, update, delete, move, group or reset |
| `index` | integer |  | Data column number from 1 (see list_columns) |
| `to` | integer |  | New position of the column for action=move |
| `template` | string |  | Column template: text with substitutions %field% or %field:format%; '=' at the start makes a formula |
| `header` | string |  | Column header. Empty string - generate from the template |
| `flags` | string |  | Asc, Desc, Sum or SumTotal |
| `style` | string |  | Optional style key or name (see list_styles). Omit for the current style |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### get_setting

Get current value of one setting, or of all settings of a command if name is omitted.

| Argument | Type | Required | Description |
|---|---|---|---|
| `command` | string | yes | Command id from list_commands (for example ALD or Common) |
| `name` | string |  | Setting id from describe_command, with section prefix (for example Filter.IgnoredLayers) |
| `style` | string |  | Optional style key or name (see list_styles). Omit for the current style |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### set_setting

✏️ Changes the drawing, the settings or the CAD state. 

Change settings of a command. Pass name+value for one setting or 'values' object {name: value} for several. Values are strings: numbers with a dot, booleans true/false, enum value names, flags 'A, B' or '+A, -B'. Lengths are in drawing units. The value is validated; the result shows the stored value. Settings of not activated commands cannot be changed (License: the command itself). If the settings are shared with or used by other commands, the result warns that the change affects them too. Call apply_settings after all changes.

| Argument | Type | Required | Description |
|---|---|---|---|
| `command` | string | yes | Command id from list_commands (for example ALD or Common) |
| `name` | string |  | Setting id from describe_command |
| `value` | string |  | New value as string |
| `values` | object |  | Several settings at once: {"name": "value"} |
| `style` | string |  | Optional style key or name (see list_styles). Omit for the current style |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### get_choices

Allowed values of an enum/flags setting with their descriptions, or suggested values (layers, text styles, materials...) from the current drawing and the template drawing.

| Argument | Type | Required | Description |
|---|---|---|---|
| `command` | string | yes | Command id from list_commands (for example ALD or Common) |
| `name` | string | yes | Setting id |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### get_substitutions

List substitution fields for template strings: %field%, %field:format%, indexed %fieldN% (N from 1). Pass command+name of a setting to get exactly the fields it supports (with style - only object types of the style filter), or groups (SubstitutionGroupEnum names, comma separated).

| Argument | Type | Required | Description |
|---|---|---|---|
| `command` | string |  | Command id from list_commands (for example ALD or Common) |
| `name` | string |  | Setting id with substitutions |
| `style` | string |  | Optional style of the command: keep only the object types of its filter (Filter.Classes); for table styles without 'name' - the fields of column templates |
| `groups` | string |  | Groups, for example 'Solid, Dwg'. Default: all object types and drawing |
| `search` | string |  | Optional word: only fields whose name or description contains it |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### apply_settings

✏️ Changes the drawing, the settings or the CAD state. 

Make running CAD windows reread changed settings (palettes, context menu, language, cached styles). Without 'cad' applies in all running CAD windows. Call once after set_setting/registry_write.

| Argument | Type | Required | Description |
|---|---|---|---|
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### registry_read

📦 Rarely needed: called through `more_tools`.

Read raw A>V>C> settings from the registry under HKCU\\SOFTWARE\\AVC. Without name lists subkeys and values. Prefer describe_command/get_setting.

| Argument | Type | Required | Description |
|---|---|---|---|
| `path` | string |  | Subkey relative to HKCU\\SOFTWARE\\AVC, empty for the root |
| `name` | string |  | Optional value name |

### registry_write

✏️ Changes the drawing, the settings or the CAD state. 📦 Rarely needed: called through `more_tools`.

Write a raw value under HKCU\\SOFTWARE\\AVC. Only for values not available through set_setting. Subkeys Information and Mcp are protected. Call apply_settings afterwards.

| Argument | Type | Required | Description |
|---|---|---|---|
| `path` | string | yes | Subkey relative to HKCU\\SOFTWARE\\AVC |
| `name` | string | yes | Value name |
| `value` | string |  | Value as string |
| `type` | string |  | string, dword, qword or delete. Default: type of the existing value or string |

### export_settings

Back up all A>V>C> settings (HKCU\\SOFTWARE\\AVC) to a .reg file. Call it before changing settings or importing. Without 'file' creates a new timestamped file in the backup folder. Returns the file path - tell it to the user. Secrets (license data, passwords, MCP token) are not exported.

| Argument | Type | Required | Description |
|---|---|---|---|
| `file` | string |  | Optional full path of the .reg file. Default: new file in the backup folder |
| `parts` | string |  | Optional parts of the settings, comma separated: Account (user e-mail), Forms (sizes and positions of windows), History (lists of last entered values), Updater (auto-update settings), All. Default: All |
| `overwrite` | boolean |  | Overwrite an existing file. Default false |

### import_settings

✏️ Changes the drawing, the settings or the CAD state. 📦 Rarely needed: called through `more_tools`.

Restore A>V>C> settings from a .reg file made by export_settings or by the plugin export command. Returns the imported parts exactly to the state of the export: changes made after the export are reverted, settings absent from the file are deleted. Parts excluded by 'parts' or absent from the file are not touched. The file is fully checked before any change; each registry section is imported separately, a failed section is reported and the others are imported. (Importing the file with regedit.exe instead merges it and keeps settings absent from the file.) Make a backup with export_settings first. Only HKCU\\SOFTWARE\\AVC sections are accepted; user account and MCP settings are not imported. The imported settings are applied in all running CAD windows.

| Argument | Type | Required | Description |
|---|---|---|---|
| `file` | string | yes | Full path of the .reg file (see list_settings_backups) |
| `parts` | string |  | Optional parts of the settings, comma separated: Account (user e-mail), Forms (sizes and positions of windows), History (lists of last entered values), Updater (auto-update settings), All. Default: All |

### list_settings_backups

📦 Rarely needed: called through `more_tools`.

List settings backups (.reg files) in the backup folder, the last exported/imported file and the auto export/import file.

No arguments.

### set_language

✏️ Changes the drawing, the settings or the CAD state. 📦 Rarely needed: called through `more_tools`.

Show or change the language of the A>V>C> user interface (messages, dialogs, menu, setting names). Without 'language' shows the current and available languages. Applied in all running CAD windows.

| Argument | Type | Required | Description |
|---|---|---|---|
| `language` | string |  | Language code (En, Ru, It, De, Zh, Es, Fr, Tr), name, index from 0, or 'system' for the Windows language |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### reload_menu

✏️ Changes the drawing, the settings or the CAD state. 📦 Rarely needed: called through `more_tools`.

Reload A>V>C> menus, ribbon and toolbars (CUIX) in CAD. Use when the menu is missing, damaged or in a wrong language.

| Argument | Type | Required | Description |
|---|---|---|---|
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### reset_dialogs

✏️ Changes the drawing, the settings or the CAD state. 📦 Rarely needed: called through `more_tools`.

Reset saved positions and sizes of A>V>C> dialogs and toolbars in the current CAD profile. Use when a dialog opens off-screen or too small.

| Argument | Type | Required | Description |
|---|---|---|---|
| `all` | boolean |  | true - reset all CAD dialogs and toolbars, not only A>V>C> |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### get_sysvar

📦 Rarely needed: called through `more_tools`.

Get a CAD system variable of the active drawing.

| Argument | Type | Required | Description |
|---|---|---|---|
| `name` | string | yes | System variable name |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### set_sysvar

✏️ Changes the drawing, the settings or the CAD state. 📦 Rarely needed: called through `more_tools`.

Set a CAD system variable. The value is converted to the type of the variable (int, real, string, point 'x,y[,z]').

| Argument | Type | Required | Description |
|---|---|---|---|
| `name` | string | yes | System variable name |
| `value` | string | yes | New value |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### drawing_info

Information about an open drawing: path, units, current layer and lists of layers, text/dimension/table/multileader styles, blocks with attributes and materials. Use these names as setting values.

| Argument | Type | Required | Description |
|---|---|---|---|
| `drawing` | string |  | Optional drawing name or full path. Default: the active drawing |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### get_current_drawing

📦 Rarely needed: called through `more_tools`.

Name and path of the active drawing.

| Argument | Type | Required | Description |
|---|---|---|---|
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### get_open_drawings

📦 Rarely needed: called through `more_tools`.

Drawings open in all running CAD windows.

| Argument | Type | Required | Description |
|---|---|---|---|
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### open_drawing

✏️ Changes the drawing, the settings or the CAD state. 📦 Rarely needed: called through `more_tools`.

Open a drawing file or switch to it if it is already open (in any running CAD window).

| Argument | Type | Required | Description |
|---|---|---|---|
| `path` | string | yes | Full path of a .dwg/.dwt file or name of an open drawing |
| `readOnly` | boolean |  | Open read-only |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### list_instances

📦 Rarely needed: called through `more_tools`.

List running CAD windows with A>V>C> MCP server: process id, CAD name/version, port and open drawings.

No arguments.

### batch

Run several tool calls in one request, in order. Returns the result of each call under '## n. tool'. Rare tools of more_tools are called directly by name.

| Argument | Type | Required | Description |
|---|---|---|---|
| `calls` | array of objects | yes | Calls: [{"tool": name, "arguments": {...}}] |
| `calls[].tool` | string | yes |  |
| `calls[].arguments` | object |  |  |
| `stopOnError` | boolean |  | true - stop at the first failed call |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### set_ai_status

Show the user in CAD that you are working with the drawing or settings, so that the user doesn't touch them. state=working with text before a series of changes; state=done after the last change, on failure or before asking the user. Not needed for read-only queries or a single change.

| Argument | Type | Required | Description |
|---|---|---|---|
| `state` | string | yes | One of: working, done |
| `text` | string |  | working: what you are doing, briefly, in the user's language (required); done: optional result |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### list_cad_styles

List CAD styles of a drawing: text, dimension, multileader, table, multiline and visual styles, linetypes, annotation scales, section and detail view styles. Shows name, handle and marks current, built-in and read-only styles. These are drawing objects, unlike the A>V>C> command styles of list_styles.

| Argument | Type | Required | Description |
|---|---|---|---|
| `kind` | string |  | Optional style kind. Default: all kinds. Style kind: TextStyle, DimStyle, MLeaderStyle, TableStyle, MlineStyle, VisualStyle, Linetype, AnnoScale, SectionViewStyle, DetailViewStyle |
| `drawing` | string |  | Optional drawing name or full path. Default: the active drawing |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### get_cad_style

Read all properties of a CAD style as name = value, (ro) - read-only; details=true adds types, ranges and descriptions. Table styles also list the properties of their cell styles as CellStyle.Property. Multiline style elements (offsets, colors, linetypes) are read-only: edit them with MLSTYLE in CAD.

| Argument | Type | Required | Description |
|---|---|---|---|
| `kind` | string | yes | Style kind: TextStyle, DimStyle, MLeaderStyle, TableStyle, MlineStyle, VisualStyle, Linetype, AnnoScale, SectionViewStyle, DetailViewStyle |
| `name` | string |  | Style name. Omit for the current style |
| `properties` | array of strings |  | Optional property names or wildcards (\*, ?) to show. Default: all |
| `details` | boolean |  | true - add types, ranges and descriptions (in the plugin UI language); enumeration values are described once at the end |
| `drawing` | string |  | Optional drawing name or full path. Default: the active drawing |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### set_cad_style

✏️ Changes the drawing, the settings or the CAD state. 

Change properties of a CAD style, rename it or make it current. All values are checked first: if any value is wrong nothing is changed. Read the property names and types with get_cad_style. Table cell style properties are set as CellStyle.Property, new cell styles are added with cellStyles. License: AvcPalette (programs Palette, Kit2d, Kit, Pro).

| Argument | Type | Required | Description |
|---|---|---|---|
| `kind` | string | yes | Style kind: TextStyle, DimStyle, MLeaderStyle, TableStyle, MlineStyle, VisualStyle, Linetype, AnnoScale, SectionViewStyle, DetailViewStyle |
| `name` | string |  | Style name. Omit for the current style |
| `values` | object |  | Object {property: value}. Values in invariant format: numbers with a dot, lengths, areas, volumes in drawing units, angles in radians (or with ° suffix), bool true/false, enumerations by name, colors ByLayer/ByBlock/ACI index/r,g,b/name, lineweight in mm/ByLayer/ByBlock/Default, transparency 0-99 %/ByLayer/ByBlock, dates ISO 8601 |
| `cellStyles` | array of strings |  | TableStyle only: cell styles to add as 'Name' or 'Name=SourceCellStyle' (copy). Set their properties in values as Name.Property |
| `newName` | string |  | Optional new name of the style |
| `current` | boolean |  | true - make the style current |
| `drawing` | string |  | Optional drawing name or full path. Default: the active drawing |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### create_cad_style

✏️ Changes the drawing, the settings or the CAD state. 

Create a CAD style as a copy of an existing style (default: the current or standard one) and optionally set its properties and make it current. Annotation scales are created by name like 1:50. License: AvcPalette (programs Palette, Kit2d, Kit, Pro).

| Argument | Type | Required | Description |
|---|---|---|---|
| `kind` | string | yes | Style kind: TextStyle, DimStyle, MLeaderStyle, TableStyle, MlineStyle, VisualStyle, Linetype, AnnoScale, SectionViewStyle, DetailViewStyle |
| `name` | string | yes | Name of the new style |
| `from` | string |  | Optional name of the style to copy |
| `values` | object |  | Object {property: value}. Values in invariant format: numbers with a dot, lengths, areas, volumes in drawing units, angles in radians (or with ° suffix), bool true/false, enumerations by name, colors ByLayer/ByBlock/ACI index/r,g,b/name, lineweight in mm/ByLayer/ByBlock/Default, transparency 0-99 %/ByLayer/ByBlock, dates ISO 8601 |
| `cellStyles` | array of strings |  | TableStyle only: cell styles to add as 'Name' or 'Name=SourceCellStyle' (copy). Set their properties in values as Name.Property |
| `current` | boolean |  | true - make the new style current |
| `drawing` | string |  | Optional drawing name or full path. Default: the active drawing |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### delete_cad_style

✏️ Changes the drawing, the settings or the CAD state. 📦 Rarely needed: called through `more_tools`.

Delete an unused CAD style. Current, built-in and used styles are not deleted. Deleting a style removes it only from this drawing. License: AvcPalette (programs Palette, Kit2d, Kit, Pro).

| Argument | Type | Required | Description |
|---|---|---|---|
| `kind` | string | yes | Style kind: TextStyle, DimStyle, MLeaderStyle, TableStyle, MlineStyle, VisualStyle, Linetype, AnnoScale, SectionViewStyle, DetailViewStyle |
| `name` | string | yes | Style name |
| `drawing` | string |  | Optional drawing name or full path. Default: the active drawing |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### get_properties

Read properties of drawing objects as in the A>V>C> properties palette: entities, blocks, layers, layouts, groups, materials, styles, the drawing itself. Output: name = value, (ro) - read-only. Several objects of one type are summarized: equal values once, different ones \*varies\*. With 'cells' - texts and properties of table cells, rows and columns. No license, but the metric of solids (Length, Width, Thickness, Area, Perimeter, Volume, Weight, Cost, Technology...) is shown only with a license for AvcPalette, Lay, NCP, Saw, DataTable, MatTable, DwgTree, Nesting or AvcNum (programs Palette, Lay, NCPrepare, Saw, DataTable, MatTable, DwgTree, Nesting, Numbering, Kit2d, Kit, Pro).

| Argument | Type | Required | Description |
|---|---|---|---|
| `handles` | array of strings |  | Object handles (hex, as in other results) as an array or comma separated string; 'drawing' - the drawing itself. Omit for the objects selected in CAD (including objects checked in the A>V>C> drawing tree) |
| `properties` | array of strings |  | Optional property names or wildcards (\*, ?) to show. Default: all |
| `cells` | array of strings |  | Table cells instead of object properties: Excel-like ranges 'B2', 'A1:C3', rows '2' or '2:4', columns 'B' or 'B:D', '\*' - the whole table. Cell properties (text, value, formula, style, alignment, colors, text style, borders, locks...), row (RowHeight) and column (ColumnWidth, ColumnName) properties of the ranges. set_properties applies values to every cell of the ranges |
| `details` | boolean |  | true - add types, ranges and descriptions (in the plugin UI language); enumeration values are described once at the end |
| `each` | boolean |  | true - list each object (with 'cells' - each cell) separately instead of the summary |
| `diffFromStyle` | boolean |  | true - only properties of texts, multileaders, dimensions, tables that differ from their style (overrides) |
| `limit` | integer |  | Maximum number of listed objects. Default: 500, with each=true 20 |
| `drawing` | string |  | Optional drawing name or full path. Default: the active drawing |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### set_properties

✏️ Changes the drawing, the settings or the CAD state. 

Change properties of drawing objects as in the A>V>C> properties palette (the same values for all objects). All values are checked first: if any value is wrong nothing is changed. Read property names with get_properties. Hatch pattern, gradient type and boundaries are read-only: change them with HATCHEDIT in CAD. With 'cells' - change text, formulas and properties of table cells, rows and columns (Borders.X and Margins set all 4 sides; Merged=true merges the range; locked cells need ContentLocked=false / FormatLocked=false in the same values). License: AvcPalette (programs Palette, Kit2d, Kit, Pro).

| Argument | Type | Required | Description |
|---|---|---|---|
| `handles` | array of strings |  | Object handles (hex, as in other results) as an array or comma separated string; 'drawing' - the drawing itself. Omit for the objects selected in CAD (including objects checked in the A>V>C> drawing tree) |
| `values` | object | yes | Object {property: value}. Values in invariant format: numbers with a dot, lengths, areas, volumes in drawing units, angles in radians (or with ° suffix), bool true/false, enumerations by name, colors ByLayer/ByBlock/ACI index/r,g,b/name, lineweight in mm/ByLayer/ByBlock/Default, transparency 0-99 %/ByLayer/ByBlock, dates ISO 8601 |
| `cells` | array of strings |  | Table cells instead of object properties: Excel-like ranges 'B2', 'A1:C3', rows '2' or '2:4', columns 'B' or 'B:D', '\*' - the whole table. Cell properties (text, value, formula, style, alignment, colors, text style, borders, locks...), row (RowHeight) and column (ColumnWidth, ColumnName) properties of the ranges. set_properties applies values to every cell of the ranges |
| `create` | boolean |  | true - create missing layers, linetypes, materials and styles named in values (copies of the current ones). Default: error if not found |
| `drawing` | string |  | Optional drawing name or full path. Default: the active drawing |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### get_selection

Objects selected in the active drawing: selected in CAD (PICKFIRST) and extra objects checked in the A>V>C> drawing tree (entities inside blocks or in other spaces, layers, blocks, layouts, groups, materials).

| Argument | Type | Required | Description |
|---|---|---|---|
| `currentSpaceOnly` | boolean |  | true - only entities of the current space |
| `limit` | integer |  | Maximum number of listed objects. Default: 100 |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### set_selection

Select objects of the active drawing by handles. Entities of the current space are selected in CAD, other objects (entities inside blocks or in other spaces, layers, blocks, layouts, groups, materials) become extra selected for the A>V>C> palette and commands: e.g. select layers or blocks and run_command AErase to delete them with their content. CAD styles can't be selected (use delete_cad_style). Empty handles without add clear the selection.

| Argument | Type | Required | Description |
|---|---|---|---|
| `handles` | array of strings |  | Object handles (hex) as an array or comma separated string |
| `add` | boolean |  | true - add to the current selection |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### find_entities

Find entities in all spaces and blocks: by A>V>C> Name, Kind and Info (substrings or wildcards) and/or by type, layer, owner, style. Without all=true only entities with A>V>C> names. Results are paged (offset, limit); count=type|layer|owner returns only numbers of found objects (then offset, limit page the groups, default limit 30). License: FindName or AvcPalette (programs FindName, Palette, Kit2d, Kit, Pro).

| Argument | Type | Required | Description |
|---|---|---|---|
| `name` | string |  | Filter by Name |
| `kind` | string |  | Filter by Kind |
| `info` | string |  | Filter by Info |
| `all` | boolean |  | true - also entities without A>V>C> names |
| `type` | array of strings |  | Object types: names or wildcards, e.g. Text, MText, BlockReference, 3dSolid, \*Dimension, DXF names |
| `layer` | array of strings |  | Layer names or wildcards |
| `owner` | array of strings |  | Owners: Model, layout or block names or wildcards |
| `style` | array of strings |  | Style names of texts, dimensions, multileaders, tables, multilines or wildcards |
| `count` | string |  | type\|layer\|owner - only count the found objects |
| `offset` | integer |  | Number of found objects to skip (paging). Default: 0 |
| `limit` | integer |  | Maximum number of listed objects. Default: 100 |
| `select` | boolean |  | true - select the found objects (active drawing only) |
| `drawing` | string |  | Optional drawing name or full path. Default: the active drawing |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### find_text

Find text in the content of texts, mtexts, dimensions, multileaders (block attributes for block content), block attributes and attribute definitions, table cells; optionally in string XData. Pattern: substring, wildcard (\*, ?) of the whole text or regular expression. Results are paged (offset, limit); count=type|layer|owner returns only numbers of found objects (then offset, limit page the groups, default limit 30).

| Argument | Type | Required | Description |
|---|---|---|---|
| `pattern` | string | yes | Text to find |
| `regex` | boolean |  | true - pattern is a .NET regular expression |
| `caseSensitive` | boolean |  | true - case sensitive |
| `xdata` | boolean |  | true - also search string XData of all entities |
| `type` | array of strings |  | Object types: names or wildcards, e.g. Text, MText, BlockReference, 3dSolid, \*Dimension, DXF names |
| `layer` | array of strings |  | Layer names or wildcards |
| `owner` | array of strings |  | Owners: Model, layout or block names or wildcards |
| `style` | array of strings |  | Style names of texts, dimensions, multileaders, tables, multilines or wildcards |
| `count` | string |  | type\|layer\|owner - only count the found objects |
| `offset` | integer |  | Number of found objects to skip (paging). Default: 0 |
| `limit` | integer |  | Maximum number of listed objects. Default: 100 |
| `select` | boolean |  | true - select the found objects (active drawing only) |
| `drawing` | string |  | Optional drawing name or full path. Default: the active drawing |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### find_dependents

📦 Rarely needed: called through `more_tools`.

Objects that reference given drawing objects (layer, linetype, style, material, block, group...), found by their DWG pointers in one pass over the drawing. For blocks also lists the block content; references of dynamic blocks come through their anonymous blocks. Handles kept in XData and ByLayer/ByBlock usage are not found. Results are paged (offset, limit); count=type|layer|owner returns only numbers of found objects (then offset, limit page the groups, default limit 30).

| Argument | Type | Required | Description |
|---|---|---|---|
| `handles` | array of strings |  | Handles of the referenced objects |
| `objectType` | string |  | With name instead of handles: Layer, Block, Material, Group, Layout, RegApp or a style kind |
| `name` | string |  | Name of the referenced object (with objectType) |
| `type` | array of strings |  | Object types: names or wildcards, e.g. Text, MText, BlockReference, 3dSolid, \*Dimension, DXF names |
| `layer` | array of strings |  | Layer names or wildcards |
| `owner` | array of strings |  | Owners: Model, layout or block names or wildcards |
| `style` | array of strings |  | Style names of texts, dimensions, multileaders, tables, multilines or wildcards |
| `count` | string |  | type\|layer\|owner - only count the found objects |
| `offset` | integer |  | Number of found objects to skip (paging). Default: 0 |
| `limit` | integer |  | Maximum number of listed objects. Default: 100 |
| `select` | boolean |  | true - select the found objects (active drawing only) |
| `drawing` | string |  | Optional drawing name or full path. Default: the active drawing |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### find_named_objects

Find named objects of a drawing by type, name and description: layers, blocks, layouts, groups, materials and CAD styles. Filters are substrings or wildcards (\*, ?), case insensitive. Results are paged (offset, limit); count=type|layer|owner returns only numbers of found objects (then offset, limit page the groups, default limit 30).

| Argument | Type | Required | Description |
|---|---|---|---|
| `type` | string |  | Optional types, comma separated: Layer, Block, Layout, Group, Material or a style kind. Default: all |
| `name` | string |  | Filter by name |
| `description` | string |  | Filter by description |
| `count` | string |  | type - only count the found objects by type |
| `offset` | integer |  | Number of found objects to skip (paging). Default: 0 |
| `limit` | integer |  | Maximum number of listed objects. Default: 200 |
| `drawing` | string |  | Optional drawing name or full path. Default: the active drawing |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### run_command

✏️ Changes the drawing, the settings or the CAD state. 

Run a CAD command line in the active drawing and report what happened: command line output, commands with their status, created, modified and erased objects, changed system variables. Use it only for A>V>C> commands, operations without a specialized tool or at the user's request: create curves, regions, solids (instead of EXTRUDE, BOX...), hatches with create_geometry, texts, dimensions, leaders, tables with create_annotation, move, rotate, scale, mirror with transform_entities, change properties with set_properties. Prefer A>V>C> commands to CAD commands with similar functions: they take the preselected handles without prompts (SUnion instead of \_UNION, which asks the user to select objects). Space or line break acts as Enter (in text prompts only a line break); add line breaks to finish commands that repeat prompts. Use English names with \_ (\_LINE, option \_C) and - for command line versions without dialogs (-LAYER). Dialogs are off (FILEDIA=0, CMDDIA=0): file names are asked in the command line. Blocked: AutoLISP expressions, scripts, loading code and applications (APPLOAD, NETLOAD, VBA, VLISP), operating system commands (including PGP), external programs and hyperlinks, SECURITYOPTIONS, QSAVE of an unnamed drawing; change system variables only with set_sysvar (direct changes are restored). Save, close, export or overwrite files only at the user's request; open drawings with open_drawing. handles are selected before the command (pickfirst), including non-entities such as layers, blocks, styles for A>V>C> commands (e.g. AErase deletes selected layers and blocks with their contents). A command waiting for user input is cancelled after the timeout. If a dialog or the text or table editor opens, run_command returns at once while the commands keep running (the timeout is paused until the user closes it): tell the user and, in the same turn, wait for the result with cad_status wait=30. License: AvcPalette (programs Palette, Kit2d, Kit, Pro). A>V>C> commands also check their own licenses.

| Argument | Type | Required | Description |
|---|---|---|---|
| `command` | string | yes | Command line with options and values, e.g. "SUnion" with handles of solids or "\_-LAYER \_M Walls \_C 1 Walls\\n\\n" |
| `handles` | array of strings |  | Optional handles of objects to select before the command |
| `timeout` | integer |  | Seconds to wait for the commands to finish, 1-300. Default: 30 |
| `limit` | integer |  | Maximum number of listed objects. Default: 50 per list |
| `zoom` | boolean |  | Show the new and changed objects if they are off screen or too small. Default: true; false - keep the view |
| `drawing` | string |  | Optional drawing name or full path. Default: the active drawing |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### cad_status

What CAD is doing now: idle, a running command and its duration, a command waiting for input (with the prompt), busy computing, or waiting for the user: a modal window (with its title), the text editor or the table cell editor. Also returns the result of a run_command that returned before its commands finished. wait=N waits up to N seconds until the state changes or that run_command finishes. Call it when run_command or another tool reports that CAD is busy or waits for the user.

| Argument | Type | Required | Description |
|---|---|---|---|
| `wait` | integer |  | Seconds to wait for a change, 0-50. Default: 0 - answer at once |
| `limit` | integer |  | Maximum number of listed objects. Default: 50 per list of the run_command result |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### create_annotation

✏️ Changes the drawing, the settings or the CAD state. 

Create an annotation in a drawing: Text, MText, MLeader, dimensions (Linear, Aligned, Angular, Angular3Point, Radial, Diametric, Ordinate, Arc) or Table, with a CAD style (list_cad_styles) and optional properties. Use it instead of TEXT, MTEXT, MLEADER, DIM..., TABLE commands. Points by type: Text, MText - insertion point; MLeader - arrow, content point, more arrows; Linear, Aligned - two extension line points and a dimension line point; Angular - start and end of line 1, of line 2, arc point; Angular3Point - center, two points, arc point; Radial - center, point on the curve; Diametric - two opposite points on the circle; Ordinate - feature point, leader end point; Arc - center, arc start, arc end, dimension arc point; Table - top left corner. values are set afterwards like set_properties (read names with get_properties): if a value is wrong nothing is created. License: AvcPalette (programs Palette, Kit2d, Kit, Pro).

| Argument | Type | Required | Description |
|---|---|---|---|
| `type` | string | yes | Text, MText, MLeader, Linear, Aligned, Angular, Angular3Point, Radial, Diametric, Ordinate, Arc, Table |
| `points` | array of strings |  | Points in WCS as an array of "x,y[,z]" strings or [x,y,z] arrays |
| `text` | string |  | Text content; for dimensions - override text (&lt;> - the measurement). Line breaks are allowed |
| `style` | string |  | Optional text, dimension, multileader or table style name. Default: the current style |
| `height` | number |  | Text, MText: text height in drawing units. Default: by the style |
| `rotation` | string |  | Text, MText: rotation; Linear: dimension line angle (default: horizontal or vertical by the points). Radians or degrees with ° suffix |
| `width` | number |  | MText: width of the text box (0 - no wrap) |
| `rows` | array of arrays |  | Table: rows of cell texts |
| `title` | string |  | Table: optional title row above the rows |
| `header` | boolean |  | Table: the first row is a header. Default: true when there are several rows |
| `columnWidths` | array of numbers |  | Table: column widths. Default: fit the texts |
| `leaderLength` | number |  | Radial, Diametric: leader length from the curve to the text. Default: 0 |
| `axis` | string |  | Ordinate: X (measures X, vertical leader) or Y. Default: by the leader direction |
| `space` | string |  | Model, a layout name or a block name. Default: the current space |
| `layer` | string |  | Optional layer (created with create=true) |
| `values` | object |  | Object {property: value}. Values in invariant format: numbers with a dot, lengths, areas, volumes in drawing units, angles in radians (or with ° suffix), bool true/false, enumerations by name, colors ByLayer/ByBlock/ACI index/r,g,b/name, lineweight in mm/ByLayer/ByBlock/Default, transparency 0-99 %/ByLayer/ByBlock, dates ISO 8601 |
| `create` | boolean |  | true - create missing layers, linetypes, styles used in values |
| `zoom` | boolean |  | Show the new and changed objects if they are off screen or too small. Default: true; false - keep the view |
| `drawing` | string |  | Optional drawing name or full path. Default: the active drawing |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### create_geometry

✏️ Changes the drawing, the settings or the CAD state. 

Create geometry by exact data in one undo step: curves, regions, solids, hatches, wipeouts, points, rays, xlines and solid primitives. Use it instead of drawing commands (LINE, PLINE, CIRCLE, REGION, EXTRUDE, BOX, CYLINDER, HATCH...): no object snaps, UCS or prompts. To extrude an existing closed curve pass its contour and ecs from get_geometry as a Solid. Contours: vertices "x,y[,bulge]" in the object's ECS, bulge of the segment to the next vertex = tan(arc angle/4), positive counterclockwise (the get_geometry format; a circle - 2 vertices with bulge 1). Types and fields: Polyline (vertices, closed), Curve (Line, Arc, Circle or Polyline by the vertices), Circle (center, radius), Polyline3d (points, closed); closed contours with holes: Region, Solid (extruded by thickness along ECS Z, negative - back), Hatch (pattern, scale, angle), Wipeout (no holes, arcs become segments); Point (points; pointStyle, pointSize - PDMODE, PDSIZE of the drawing), Ray and XLine (basePoint, secondPoint or direction); primitives with rotation rx,ry,rz in degrees about position (X, then Y, then Z): Box, Wedge (position - corner, size sx,sy,sz; the vertical face at the corner, the slope goes down along +X), Cylinder, Cone (position - base center, radius and height or size dx,dy,height for an elliptic base, Cone topRadius - frustum), Pyramid (base center, radius, height, sides 3-32, topRadius), Sphere (center = position, radius), Torus (position, radius to the tube center, tubeRadius); name, kind, info, material, texture - A>V>C> part properties of primitives. ecs - ECS->WCS matrix by rows (as get_geometry returns) for any type: coordinates are in it; default WCS. values are set afterwards like set_properties. If any object is wrong nothing is created. License: AvcPalette (programs Palette, Kit2d, Kit, Pro).

| Argument | Type | Required | Description |
|---|---|---|---|
| `objects` | array of objects | yes | Objects to create |
| `objects[].type` | string | yes | aOV, aOv, aOW, aOw, aOX, aOx, aOY, aOy, aOZ, aOz, aoA, aoa, aoB, aob, aoC, aoc, aoD, aod |
| `objects[].vertices` | array of strings |  | Contour vertices "x,y[,bulge]" in ECS |
| `objects[].closed` | boolean |  | Polyline, Curve, Polyline3d: closed. Default: false |
| `objects[].holes` | array of arrays |  | Region, Solid, Hatch: inner contours, each - vertices "x,y[,bulge]" |
| `objects[].thickness` | number |  | Solid: extrusion along ECS Z |
| `objects[].pattern` | string |  | Hatch: predefined pattern name (acad.pat). Default: SOLID |
| `objects[].scale` | number |  | Hatch: pattern scale. Default: 1 |
| `objects[].angle` | string |  | Hatch: pattern angle, radians or degrees with ° suffix |
| `objects[].chordTolerance` | number |  | Wipeout: max deviation of segments from arcs. Default: 0.001 of the contour size |
| `objects[].center` | string |  | Circle: center x,y[,z] |
| `objects[].radius` | number |  | Circle, Cylinder, Cone, Pyramid, Sphere, Torus: radius |
| `objects[].points` | array of strings |  | Point, Polyline3d: points "x,y[,z]" |
| `objects[].basePoint` | string |  | Ray, XLine: base point x,y[,z] |
| `objects[].secondPoint` | string |  | Ray, XLine: point on the line |
| `objects[].direction` | string |  | Ray, XLine: direction vector x,y[,z] |
| `objects[].position` | string |  | Primitives: corner or base center x,y,z. Default: 0,0,0 |
| `objects[].size` | string |  | Box, Wedge: sx,sy,sz; Cylinder, Cone: dx,dy,height |
| `objects[].height` | number |  | Cylinder, Cone, Pyramid: height |
| `objects[].topRadius` | number |  | Cone, Pyramid: top radius. Default: 0 - apex |
| `objects[].sides` | integer |  | Pyramid: number of sides 3-32. Default: 4 |
| `objects[].tubeRadius` | number |  | Torus: tube radius, less than radius |
| `objects[].rotation` | string |  | Primitives: rx,ry,rz in degrees |
| `objects[].name` | string |  | Primitives: A>V>C> part name |
| `objects[].kind` | string |  | Primitives: A>V>C> part kind |
| `objects[].info` | string |  | Primitives: A>V>C> part description |
| `objects[].material` | string |  | Primitives: material (created if missing) |
| `objects[].texture` | string |  | Primitives: texture direction x, y, z, along or across |
| `objects[].ecs` | array of numbers |  | ECS->WCS matrix by rows, 16 or 12 numbers. Default: WCS |
| `objects[].layer` | string |  | Layer (created if missing). Default: the current layer |
| `objects[].color` | string |  | Color: ByLayer, ByBlock, ACI number or r,g,b. Default: the current color |
| `objects[].values` | object |  | Object {property: value}. Values in invariant format: numbers with a dot, lengths, areas, volumes in drawing units, angles in radians (or with ° suffix), bool true/false, enumerations by name, colors ByLayer/ByBlock/ACI index/r,g,b/name, lineweight in mm/ByLayer/ByBlock/Default, transparency 0-99 %/ByLayer/ByBlock, dates ISO 8601 |
| `space` | string |  | Model, a layout name or a block name. Default: the current space |
| `pointStyle` | integer |  | PDMODE: 0-4 plus 32 (circle), 64 (square) |
| `pointSize` | number |  | PDSIZE: point size in drawing units, negative - percent of the screen, 0 - 5% |
| `create` | boolean |  | true - create missing linetypes and styles used in values |
| `zoom` | boolean |  | Show the new and changed objects if they are off screen or too small. Default: true; false - keep the view |
| `drawing` | string |  | Optional drawing name or full path. Default: the active drawing |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### transform_entities

✏️ Changes the drawing, the settings or the CAD state. 📦 Rarely needed: called through `more_tools`.

Transform entities by a matrix or by scale, rotate, mirror, move (applied in this order about basePoint). Use it instead of MOVE, ROTATE, SCALE, MIRROR commands. One undo step ATransform. Non-uniform scaling fails for circles, arcs, texts and blocks with such restriction. Mirrored texts follow MIRRTEXT only in the MIRROR command: here they are mirrored as geometry. License: AvcPalette (programs Palette, Kit2d, Kit, Pro).

| Argument | Type | Required | Description |
|---|---|---|---|
| `handles` | array of strings |  | Object handles (hex, as in other results) as an array or comma separated string; 'drawing' - the drawing itself. Omit for the objects selected in CAD (including objects checked in the A>V>C> drawing tree) |
| `matrix` | array of numbers |  | 4x4 (16 numbers) or 3x4 (12 numbers) transformation matrix by rows in WCS; last column - translation |
| `basePoint` | string |  | Base point x,y[,z] for scale, rotate. Default: 0,0,0 |
| `scale` | string |  | Scale factor or sx,sy,sz |
| `rotate` | string |  | Rotation angle: radians or degrees with ° suffix, counterclockwise around axis |
| `axis` | string |  | Rotation axis vector x,y,z. Default: 0,0,1 |
| `mirror` | array of strings |  | Mirror line (2 points, vertical plane through them) or plane (3 points) |
| `move` | string |  | Displacement dx,dy[,dz] |
| `zoom` | boolean |  | Show the new and changed objects if they are off screen or too small. Default: true; false - keep the view |
| `drawing` | string |  | Optional drawing name or full path. Default: the active drawing |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### copy_blocks

✏️ Changes the drawing, the settings or the CAD state. 📦 Rarely needed: called through `more_tools`.

Copy block definitions with their nested blocks, layers and styles from another drawing or template (DWG, DWT, DXF) keeping the face colors of solids. Without 'blocks' lists the blocks of the file. Existing blocks are kept unless overwrite=true (then their references show the new contents). A name equal to the file name copies its model space as a block. License: AvcPalette (programs Palette, Kit2d, Kit, Pro).

| Argument | Type | Required | Description |
|---|---|---|---|
| `file` | string |  | Full path of the source file or name of an open drawing. Default: the A>V>C> template drawing |
| `blocks` | array of strings |  | Block names or wildcards (\*, ?) to copy. Omit to list the blocks of the file |
| `overwrite` | boolean |  | true - replace existing block definitions |
| `limit` | integer |  | Maximum number of listed objects. Default: 200 |
| `drawing` | string |  | Optional drawing name or full path. Default: the active drawing |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |

### get_geometry

Geometry of entities, coordinates in WCS. Several entities: only extents (min, max, size) of each one and the total. One entity: extents and by its type: 2D objects (curves, texts, dimensions, multileaders, hatches, regions, wipeouts...) - ECS: the plane of the 2D coordinates with the matrix ECS->WCS (WCS point = matrix x (x, y, 0, 1)); planar curves - the curve as a polyline in ECS: vertices x,y[,bulge], bulge = tan(arc angle/4) of the segment from this vertex, + counterclockwise; splines and ellipses are approximated within tolerance; dimensions and multileaders - text extents (block extents for a block multileader); hatches, regions, wipeouts - boundaries as polylines in ECS split into outer ones and inner ones (holes); meshes - vertices; 3D solids - lay matrix (WCS->laid part, as A>V>C> lays parts) and the analysis of the laid part as for CNC (in analysis coordinates with its own matrix): outline, windows, planes (tops, bottoms, dadoes, islands, slopes), edges, drills, 3D surfaces; sweep solids (bent parts) - instead of the analysis the flat unfold as the LAY command makes it (in its own 2D coordinates, extents min at the origin): outside contour, holes, contours of faces laid into holes, joint lines, other contours; rays and xlines - base point and direction. License: A>V>C> sizes and the lay matrix of solids - AvcPalette, Lay, NCP, Saw, DataTable, MatTable, DwgTree, Nesting or AvcNum (programs Palette, Lay, NCPrepare, Saw, DataTable, MatTable, DwgTree, Nesting, Numbering, Kit2d, Kit, Pro), their CNC analysis - NCP (programs NCPrepare, Kit2d, Pro), the unfold of sweep solids - Unfold (programs Unfold, Kit2d, Kit, Pro); the rest needs no license.

| Argument | Type | Required | Description |
|---|---|---|---|
| `handles` | array of strings |  | Object handles (hex, as in other results) as an array or comma separated string; 'drawing' - the drawing itself. Omit for the objects selected in CAD (including objects checked in the A>V>C> drawing tree) |
| `tolerance` | number |  | Curve approximation tolerance in drawing units. Default: A>V>C> point tolerance (0.1 mm) |
| `limit` | integer |  | Maximum number of listed entities and of listed vertices in each contour or mesh. Default: 1000 |
| `drawing` | string |  | Optional drawing name or full path. Default: the active drawing |
| `cad` | string |  | Optional target CAD when several are running: process id, CAD name/version or name of a drawing open in it. Omit for the main CAD. |
