// A>V>C> avc.programming@gmail.com https://sites.google.com/site/avcplugins/
namespace AVC
{
  /// <summary>
  /// Сообщения AVC-классов стилей CAD (AvcStyle и наследники)
  /// </summary>
  public static class
  StyleL
  {
    public static readonly string[] PropNotEditable = {
      "⚠️ Style '{0}': property {1} cannot be changed",
      "⚠️ Стиль '{0}': свойство {1} не может быть изменено",
      "⚠️ Stile '{0}': la proprietà {1} non può essere modificata",
      "⚠️ Stil '{0}': Eigenschaft {1} kann nicht geändert werden",
      "⚠️ 样式'{0}'：属性 {1} 无法更改",
      "⚠️ Estilo '{0}': la propiedad {1} no se puede cambiar",        // ES
      "⚠️ Style '{0}' : la propriété {1} ne peut pas être modifiée",  // FR
      "⚠️ Stil '{0}': {1} özelliği değiştirilemez"};                 // TR

    public static readonly string[] PropValueErr = {
      "⚠️ Style '{0}': invalid value {1}",
      "⚠️ Стиль '{0}': недопустимое значение {1}",
      "⚠️ Stile '{0}': valore non valido {1}",
      "⚠️ Stil '{0}': ungültiger Wert {1}",
      "⚠️ 样式'{0}'：无效值 {1}",
      "⚠️ Estilo '{0}': valor no válido {1}",                         // ES
      "⚠️ Style '{0}' : valeur non valide {1}",                       // FR
      "⚠️ Stil '{0}': geçersiz değer {1}"};                           // TR

    public static readonly string[] PropWriteErr = {
      "⚠️ Style '{0}': failed to write property {1}: {2}",
      "⚠️ Стиль '{0}': не удалось записать свойство {1}: {2}",
      "⚠️ Stile '{0}': impossibile scrivere la proprietà {1}: {2}",
      "⚠️ Stil '{0}': Eigenschaft {1} konnte nicht geschrieben werden: {2}",
      "⚠️ 样式'{0}'：无法写入属性 {1}：{2}",
      "⚠️ Estilo '{0}': no se pudo escribir la propiedad {1}: {2}",   // ES
      "⚠️ Style '{0}' : impossible d'écrire la propriété {1} : {2}",  // FR
      "⚠️ Stil '{0}': {1} özelliği yazılamadı: {2}"};                 // TR

    public static readonly string[] SaveErr = {
      "❌ Style '{0}' cannot be saved: {1}",
      "❌ Стиль '{0}' не может быть сохранен: {1}",
      "❌ Lo stile '{0}' non può essere salvato: {1}",
      "❌ Stil '{0}' kann nicht gespeichert werden: {1}",
      "❌ 无法保存样式'{0}'：{1}",
      "❌ No se puede guardar el estilo '{0}': {1}",                   // ES
      "❌ Impossible d'enregistrer le style '{0}' : {1}",             // FR
      "❌ '{0}' stili kaydedilemiyor: {1}"};                           // TR

    public static readonly string[] RenameErr = {
      "⚠️ Style '{0}' cannot be renamed to '{1}': {2}",
      "⚠️ Стиль '{0}' не может быть переименован в '{1}': {2}",
      "⚠️ Lo stile '{0}' non può essere rinominato in '{1}': {2}",
      "⚠️ Stil '{0}' kann nicht in '{1}' umbenannt werden: {2}",
      "⚠️ 样式'{0}'无法重命名为'{1}'：{2}",
      "⚠️ El estilo '{0}' no se puede renombrar a '{1}': {2}",        // ES
      "⚠️ Le style '{0}' ne peut pas être renommé en '{1}' : {2}",    // FR
      "⚠️ '{0}' stili '{1}' olarak yeniden adlandırılamaz: {2}"};     // TR

    public static readonly string[] InvalidName = {
      "❌ Invalid style name '{0}'",
      "❌ Недопустимое имя стиля '{0}'",
      "❌ Nome di stile non valido '{0}'",
      "❌ Ungültiger Stilname '{0}'",
      "❌ 无效的样式名称'{0}'",
      "❌ Nombre de estilo no válido '{0}'",                           // ES
      "❌ Nom de style non valide '{0}'",                              // FR
      "❌ Geçersiz stil adı '{0}'"};                                   // TR

    public static readonly string[] CreateErr = {
      "❌ Style '{0}' cannot be created: {1}",
      "❌ Стиль '{0}' не может быть создан: {1}",
      "❌ Lo stile '{0}' non può essere creato: {1}",
      "❌ Stil '{0}' kann nicht erstellt werden: {1}",
      "❌ 无法创建样式'{0}'：{1}",
      "❌ No se puede crear el estilo '{0}': {1}",                     // ES
      "❌ Impossible de créer le style '{0}' : {1}",                  // FR
      "❌ '{0}' stili oluşturulamıyor: {1}"};                          // TR

    public static readonly string[] Created = {
      "  Created style '{0}'",
      "  Создан стиль '{0}'",
      "  Creato lo stile '{0}'",
      "  Stil '{0}' erstellt",
      "  已创建样式'{0}'",
      "  Se creó el estilo '{0}'",                                    // ES
      "  Style '{0}' créé",                                           // FR
      "  '{0}' stili oluşturuldu"};                                   // TR

    public static readonly string[] NotFound = {
      "'{0}' not found",
      "'{0}' не найден",
      "'{0}' non trovato",
      "'{0}' nicht gefunden",
      "未找到'{0}'",
      "No se encontró '{0}'",                                         // ES
      "'{0}' introuvable",                                            // FR
      "'{0}' bulunamadı"};                                            // TR

    public static readonly string[] EmptyName = {
      "empty name is not allowed",
      "пустое имя недопустимо",
      "il nome vuoto non è consentito",
      "leerer Name ist nicht zulässig",
      "不允许使用空名称",
      "no se permite un nombre vacío",                                // ES
      "un nom vide n'est pas autorisé",                               // FR
      "boş ad kullanılamaz"};                                         // TR

    public static readonly string[] ShapeStyle = {
      "'{0}' is a shape file style",
      "'{0}' - стиль файла форм",
      "'{0}' è uno stile di file di forme",
      "'{0}' ist ein Formdateistil",
      "'{0}'是形文件样式",
      "'{0}' es un estilo de archivo de formas",                      // ES
      "'{0}' est un style de fichier de formes",                      // FR
      "'{0}' bir şekil dosyası stilidir"};                            // TR

    public static readonly string[] ArrowNotActive = {
      "standard arrow '{0}' can be created only in the active drawing",
      "стандартная стрелка '{0}' может быть создана только в активном чертеже",
      "la freccia standard '{0}' può essere creata solo nel disegno attivo",
      "Standardpfeil '{0}' kann nur in der aktiven Zeichnung erstellt werden",
      "标准箭头'{0}'只能在当前图形中创建",
      "la flecha estándar '{0}' solo se puede crear en el dibujo activo", // ES
      "la flèche standard '{0}' ne peut être créée que dans le dessin actif", // FR
      "standart ok '{0}' yalnızca etkin çizimde oluşturulabilir"};    // TR

    public static readonly string[] FontNotFound = {
      "⚠️ Text style '{0}': font file '{1}' not found",
      "⚠️ Текстовый стиль '{0}': файл шрифта '{1}' не найден",
      "⚠️ Stile di testo '{0}': file di carattere '{1}' non trovato",
      "⚠️ Textstil '{0}': Schriftdatei '{1}' nicht gefunden",
      "⚠️ 文字样式'{0}'：未找到字体文件'{1}'",
      "⚠️ Estilo de texto '{0}': no se encontró el archivo de fuente '{1}'", // ES
      "⚠️ Style de texte '{0}' : fichier de police '{1}' introuvable", // FR
      "⚠️ Metin stili '{0}': '{1}' yazı tipi dosyası bulunamadı"};    // TR

    public static readonly string[] BigFontNotShx = {
      "⚠️ Text style '{0}': big font can be used only with SHX font",
      "⚠️ Текстовый стиль '{0}': большой шрифт можно использовать только с SHX-шрифтом",
      "⚠️ Stile di testo '{0}': il big font può essere usato solo con un carattere SHX",
      "⚠️ Textstil '{0}': Großschrift kann nur mit SHX-Schrift verwendet werden",
      "⚠️ 文字样式'{0}'：大字体只能与 SHX 字体一起使用",
      "⚠️ Estilo de texto '{0}': la fuente grande solo se puede usar con una fuente SHX", // ES
      "⚠️ Style de texte '{0}' : la grande police ne peut être utilisée qu'avec une police SHX", // FR
      "⚠️ Metin stili '{0}': büyük yazı tipi yalnızca SHX yazı tipiyle kullanılabilir"}; // TR

    public static readonly string[] CellStyleExists = {
      "⚠️ Table style '{0}': cell style '{1}' already exists",
      "⚠️ Табличный стиль '{0}': стиль ячеек '{1}' уже существует",
      "⚠️ Stile di tabella '{0}': lo stile di cella '{1}' esiste già",
      "⚠️ Tabellenstil '{0}': Zellenstil '{1}' ist bereits vorhanden",
      "⚠️ 表格样式'{0}'：单元样式'{1}'已存在",
      "⚠️ Estilo de tabla '{0}': el estilo de celda '{1}' ya existe", // ES
      "⚠️ Style de tableau '{0}' : le style de cellule '{1}' existe déjà", // FR
      "⚠️ Tablo stili '{0}': '{1}' hücre stili zaten var"};           // TR

    public static readonly string[] CellStyleErr = {
      "❌ Table style '{0}': cell style '{1}' cannot be created: {2}",
      "❌ Табличный стиль '{0}': стиль ячеек '{1}' не может быть создан: {2}",
      "❌ Stile di tabella '{0}': impossibile creare lo stile di cella '{1}': {2}",
      "❌ Tabellenstil '{0}': Zellenstil '{1}' kann nicht erstellt werden: {2}",
      "❌ 表格样式'{0}'：无法创建单元样式'{1}'：{2}",
      "❌ Estilo de tabla '{0}': no se puede crear el estilo de celda '{1}': {2}", // ES
      "❌ Style de tableau '{0}' : impossible de créer le style de cellule '{1}' : {2}", // FR
      "❌ Tablo stili '{0}': '{1}' hücre stili oluşturulamıyor: {2}"}; // TR

    public static readonly string[] MlineStyleUsed = {
      "⚠️ Multiline style '{0}' is used in the drawing, its elements cannot be changed",
      "⚠️ Стиль мультилинии '{0}' используется в чертеже, его элементы нельзя изменить",
      "⚠️ Lo stile multilinea '{0}' è usato nel disegno, i suoi elementi non possono essere modificati",
      "⚠️ Multilinienstil '{0}' wird in der Zeichnung verwendet, seine Elemente können nicht geändert werden",
      "⚠️ 多线样式'{0}'已在图形中使用，无法更改其元素",
      "⚠️ El estilo de multilínea '{0}' se usa en el dibujo, sus elementos no se pueden cambiar", // ES
      "⚠️ Le style de multiligne '{0}' est utilisé dans le dessin, ses éléments ne peuvent pas être modifiés", // FR
      "⚠️ '{0}' çoklu çizgi stili çizimde kullanılıyor, öğeleri değiştirilemez"}; // TR

    public static readonly string[] ViewUpdate = {
      "⚠️ Style '{0}' changed: update the related drawing views with the VIEWUPDATE command",
      "⚠️ Стиль '{0}' изменен: обновите связанные виды чертежа командой VIEWUPDATE",
      "⚠️ Stile '{0}' modificato: aggiornare le viste di disegno correlate con il comando VIEWUPDATE",
      "⚠️ Stil '{0}' geändert: aktualisieren Sie die zugehörigen Zeichnungsansichten mit dem Befehl VIEWUPDATE",
      "⚠️ 样式'{0}'已更改：请使用 VIEWUPDATE 命令更新相关的图形视图",
      "⚠️ Estilo '{0}' modificado: actualice las vistas de dibujo relacionadas con el comando VIEWUPDATE", // ES
      "⚠️ Style '{0}' modifié : mettez à jour les vues de dessin associées avec la commande VIEWUPDATE", // FR
      "⚠️ '{0}' stili değiştirildi: ilgili çizim görünümlerini VIEWUPDATE komutuyla güncelleyin"}; // TR
  }
}
