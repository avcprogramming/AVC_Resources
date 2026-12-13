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

    //============================================================================ значения размерных переменных (перечисления)

    // Dimtad - вертикальное положение текста
    public static readonly string[] DimTadCentered = {
      "Centered on the dimension line", "По центру размерной линии", "Centrato sulla linea di quota", "Zentriert auf der Maßlinie",
      "居中于尺寸线", "Centrado en la línea de cota", "Centré sur la ligne de cote", "Ölçü çizgisinde ortalanmış"};

    public static readonly string[] DimTadAbove = {
      "Above the dimension line", "Над размерной линией", "Sopra la linea di quota", "Über der Maßlinie",
      "尺寸线上方", "Encima de la línea de cota", "Au-dessus de la ligne de cote", "Ölçü çizgisinin üstünde"};

    public static readonly string[] DimTadOutside = {
      "Outside: on the side farthest from the defining points", "Снаружи: со стороны, дальней от точек определения",
      "Esterno: sul lato più lontano dai punti di definizione", "Außen: auf der von den Definitionspunkten abgewandten Seite",
      "外部：远离定义点的一侧", "Fuera: en el lado más alejado de los puntos de definición",
      "Extérieur : du côté le plus éloigné des points de définition", "Dışarıda: tanım noktalarından uzak tarafta"};

    public static readonly string[] DimTadJis = {
      "JIS: according to Japanese Industrial Standards", "JIS: по японскому промышленному стандарту",
      "JIS: secondo gli standard industriali giapponesi", "JIS: nach japanischer Industrienorm", "JIS：按日本工业标准",
      "JIS: según las normas industriales japonesas", "JIS : selon les normes industrielles japonaises", "JIS: Japon Endüstri Standartlarına göre"};

    public static readonly string[] DimTadBelow = {
      "Below the dimension line", "Под размерной линией", "Sotto la linea di quota", "Unter der Maßlinie",
      "尺寸线下方", "Debajo de la línea de cota", "Sous la ligne de cote", "Ölçü çizgisinin altında"};

    // Dimjust - горизонтальное положение текста
    public static readonly string[] DimJustCentered = {
      "Centered between the extension lines", "По центру между выносными линиями", "Centrato tra le linee di estensione",
      "Zentriert zwischen den Hilfslinien", "在尺寸界线之间居中", "Centrado entre las líneas de referencia",
      "Centré entre les lignes d'attache", "Uzatma çizgileri arasında ortalanmış"};

    public static readonly string[] DimJustNearExt1 = {
      "Next to the first extension line", "У первой выносной линии", "Vicino alla prima linea di estensione", "Neben der ersten Hilfslinie",
      "靠近第一条尺寸界线", "Junto a la primera línea de referencia", "Près de la première ligne d'attache", "Birinci uzatma çizgisinin yanında"};

    public static readonly string[] DimJustNearExt2 = {
      "Next to the second extension line", "У второй выносной линии", "Vicino alla seconda linea di estensione", "Neben der zweiten Hilfslinie",
      "靠近第二条尺寸界线", "Junto a la segunda línea de referencia", "Près de la seconde ligne d'attache", "İkinci uzatma çizgisinin yanında"};

    public static readonly string[] DimJustOverExt1 = {
      "Above and along the first extension line", "Над первой выносной линией, вдоль нее", "Sopra e lungo la prima linea di estensione",
      "Über und entlang der ersten Hilfslinie", "第一条尺寸界线上方并沿其方向", "Sobre y a lo largo de la primera línea de referencia",
      "Au-dessus et le long de la première ligne d'attache", "Birinci uzatma çizgisinin üstünde ve boyunca"};

    public static readonly string[] DimJustOverExt2 = {
      "Above and along the second extension line", "Над второй выносной линией, вдоль нее", "Sopra e lungo la seconda linea di estensione",
      "Über und entlang der zweiten Hilfslinie", "第二条尺寸界线上方并沿其方向", "Sobre y a lo largo de la segunda línea de referencia",
      "Au-dessus et le long de la seconde ligne d'attache", "İkinci uzatma çizgisinin üstünde ve boyunca"};

    // Dimatfit - что выносить наружу при нехватке места
    public static readonly string[] DimFitBoth = {
      "Move text and arrows outside", "Текст и стрелки наружу", "Testo e frecce all'esterno", "Text und Pfeile nach außen",
      "文字和箭头都移到外部", "Texto y flechas fuera", "Texte et flèches à l'extérieur", "Metin ve oklar dışarıda"};

    public static readonly string[] DimFitArrows = {
      "Move arrows outside first, then text", "Сначала наружу стрелки, затем текст", "Prima all'esterno le frecce, poi il testo",
      "Zuerst Pfeile nach außen, dann Text", "先移出箭头，再移出文字", "Primero las flechas fuera, luego el texto",
      "D'abord les flèches à l'extérieur, puis le texte", "Önce oklar, sonra metin dışarı"};

    public static readonly string[] DimFitText = {
      "Move text outside first, then arrows", "Сначала наружу текст, затем стрелки", "Prima all'esterno il testo, poi le frecce",
      "Zuerst Text nach außen, dann Pfeile", "先移出文字，再移出箭头", "Primero el texto fuera, luego las flechas",
      "D'abord le texte à l'extérieur, puis les flèches", "Önce metin, sonra oklar dışarı"};

    public static readonly string[] DimFitBest = {
      "Best fit of text or arrows", "Наилучшее размещение текста или стрелок", "Adattamento ottimale di testo o frecce",
      "Optimale Anpassung von Text oder Pfeilen", "最佳效果：文字或箭头", "Mejor ajuste de texto o flechas",
      "Meilleur ajustement du texte ou des flèches", "Metin veya okların en iyi yerleşimi"};

    // Dimzin, Dimtzin, Dimaltz, Dimalttz, Dimazin - подавление нулей
    public static readonly string[] DimZinNoFeetInches = {
      "Suppress zero feet and zero inches (feet-inch units)", "Подавлять нулевые футы и дюймы (единицы футы-дюймы)",
      "Sopprimi piedi e pollici zero (unità piedi-pollici)", "Null Fuß und null Zoll unterdrücken (Fuß-Zoll-Einheiten)",
      "消除零英尺和零英寸（英尺-英寸单位）", "Suprimir cero pies y cero pulgadas (unidades pies-pulgadas)",
      "Supprimer zéro pied et zéro pouce (unités pieds-pouces)", "Sıfır fit ve sıfır inçi gizle (fit-inç birimleri)"};

    public static readonly string[] DimZinFeetInches = {
      "Keep zero feet and zero inches", "Показывать нулевые футы и дюймы", "Mostra piedi e pollici zero", "Null Fuß und null Zoll anzeigen",
      "保留零英尺和零英寸", "Mostrar cero pies y cero pulgadas", "Afficher zéro pied et zéro pouce", "Sıfır fit ve sıfır inçi göster"};

    public static readonly string[] DimZinFeet = {
      "Keep zero feet, suppress zero inches", "Показывать нулевые футы, подавлять нулевые дюймы", "Mostra piedi zero, sopprimi pollici zero",
      "Null Fuß anzeigen, null Zoll unterdrücken", "保留零英尺，消除零英寸", "Mostrar cero pies, suprimir cero pulgadas",
      "Afficher zéro pied, supprimer zéro pouce", "Sıfır fiti göster, sıfır inçi gizle"};

    public static readonly string[] DimZinInches = {
      "Keep zero inches, suppress zero feet", "Показывать нулевые дюймы, подавлять нулевые футы", "Mostra pollici zero, sopprimi piedi zero",
      "Null Zoll anzeigen, null Fuß unterdrücken", "保留零英寸，消除零英尺", "Mostrar cero pulgadas, suprimir cero pies",
      "Afficher zéro pouce, supprimer zéro pied", "Sıfır inçi göster, sıfır fiti gizle"};

    public static readonly string[] DimZinLeading = {
      "Suppress leading zeros (0.50 → .50)", "Подавлять ведущие нули (0.50 → .50)", "Sopprimi zeri iniziali (0.50 → .50)",
      "Führende Nullen unterdrücken (0.50 → .50)", "消除前导零 (0.50 → .50)", "Suprimir ceros iniciales (0.50 → .50)",
      "Supprimer les zéros de tête (0.50 → .50)", "Baştaki sıfırları gizle (0.50 → .50)"};

    public static readonly string[] DimZinTrailing = {
      "Suppress trailing zeros (12.50 → 12.5)", "Подавлять конечные нули (12.50 → 12.5)", "Sopprimi zeri finali (12.50 → 12.5)",
      "Nachkommanullen unterdrücken (12.50 → 12.5)", "消除后续零 (12.50 → 12.5)", "Suprimir ceros finales (12.50 → 12.5)",
      "Supprimer les zéros de fin (12.50 → 12.5)", "Sondaki sıfırları gizle (12.50 → 12.5)"};

    public static readonly string[] DimZinAllZeros = {
      "Show all zeros", "Показывать все нули", "Mostra tutti gli zeri", "Alle Nullen anzeigen",
      "显示所有零", "Mostrar todos los ceros", "Afficher tous les zéros", "Tüm sıfırları göster"};

    // Dimarcsym - символ длины дуги
    public static readonly string[] DimArcBefore = {
      "Arc length symbol before the text", "Символ дуги перед текстом", "Simbolo dell'arco prima del testo", "Bogensymbol vor dem Text",
      "弧长符号在文字前", "Símbolo de arco antes del texto", "Symbole d'arc avant le texte", "Yay simgesi metinden önce"};

    public static readonly string[] DimArcAbove = {
      "Arc length symbol above the text", "Символ дуги над текстом", "Simbolo dell'arco sopra il testo", "Bogensymbol über dem Text",
      "弧长符号在文字上方", "Símbolo de arco encima del texto", "Symbole d'arc au-dessus du texte", "Yay simgesi metnin üstünde"};

    public static readonly string[] DimArcNone = {
      "No arc length symbol", "Без символа дуги", "Nessun simbolo dell'arco", "Kein Bogensymbol",
      "无弧长符号", "Sin símbolo de arco", "Pas de symbole d'arc", "Yay simgesi yok"};

    // Dimtfill - фон текста
    public static readonly string[] DimFillNone = {
      "No text background", "Без фона текста", "Nessuno sfondo del testo", "Kein Texthintergrund",
      "无文字背景", "Sin fondo de texto", "Pas d'arrière-plan du texte", "Metin arka planı yok"};

    public static readonly string[] DimFillBackground = {
      "Background color of the drawing", "Цвет фона чертежа", "Colore di sfondo del disegno", "Hintergrundfarbe der Zeichnung",
      "图形背景色", "Color de fondo del dibujo", "Couleur d'arrière-plan du dessin", "Çizimin arka plan rengi"};

    public static readonly string[] DimFillColor = {
      "Color of Dimtfillclr", "Цвет Dimtfillclr", "Colore Dimtfillclr", "Farbe Dimtfillclr",
      "Dimtfillclr 颜色", "Color de Dimtfillclr", "Couleur Dimtfillclr", "Dimtfillclr rengi"};

    // Dimtmove - перемещение текста
    public static readonly string[] DimMoveWithLine = {
      "Move the dimension line with the text", "Перемещать размерную линию вместе с текстом", "Sposta la linea di quota con il testo",
      "Maßlinie mit dem Text verschieben", "尺寸线随文字移动", "Mover la línea de cota con el texto",
      "Déplacer la ligne de cote avec le texte", "Ölçü çizgisini metinle birlikte taşı"};

    public static readonly string[] DimMoveLeader = {
      "Move the text, add a leader", "Перемещать текст, добавлять выноску", "Sposta il testo, aggiungi una linea direttrice",
      "Text verschieben, Führungslinie hinzufügen", "移动文字，添加引线", "Mover el texto, añadir una directriz",
      "Déplacer le texte, ajouter une ligne de repère", "Metni taşı, kılavuz çizgi ekle"};

    public static readonly string[] DimMoveFree = {
      "Move the text freely without a leader", "Перемещать текст без выноски", "Sposta il testo liberamente senza linea direttrice",
      "Text frei ohne Führungslinie verschieben", "自由移动文字，不带引线", "Mover el texto libremente sin directriz",
      "Déplacer le texte librement sans ligne de repère", "Metni kılavuz çizgisiz serbestçe taşı"};

    // Dimlunit, Dimaltu - формат единиц
    public static readonly string[] DimUnitScientific = {
      "Scientific (1.55E+01)", "Научные (1.55E+01)", "Scientifiche (1.55E+01)", "Wissenschaftlich (1.55E+01)",
      "科学 (1.55E+01)", "Científicas (1.55E+01)", "Scientifiques (1.55E+01)", "Bilimsel (1.55E+01)"};

    public static readonly string[] DimUnitDecimal = {
      "Decimal (15.50)", "Десятичные (15.50)", "Decimali (15.50)", "Dezimal (15.50)",
      "小数 (15.50)", "Decimales (15.50)", "Décimales (15.50)", "Ondalık (15.50)"};

    public static readonly string[] DimUnitEngineering = {
      "Engineering (1'-3.50\")", "Инженерные (1'-3.50\")", "Ingegneristiche (1'-3.50\")", "Technisch (1'-3.50\")",
      "工程 (1'-3.50\")", "Ingeniería (1'-3.50\")", "Ingénierie (1'-3.50\")", "Mühendislik (1'-3.50\")"};

    public static readonly string[] DimUnitArchitectural = {
      "Architectural (1'-3 1/2\")", "Архитектурные (1'-3 1/2\")", "Architettoniche (1'-3 1/2\")", "Architektonisch (1'-3 1/2\")",
      "建筑 (1'-3 1/2\")", "Arquitectónicas (1'-3 1/2\")", "Architecturales (1'-3 1/2\")", "Mimari (1'-3 1/2\")"};

    public static readonly string[] DimUnitArchitecturalStacked = {
      "Architectural with stacked fractions", "Архитектурные с дробями в столбик", "Architettoniche con frazioni impilate",
      "Architektonisch mit gestapelten Brüchen", "建筑（堆叠分数）", "Arquitectónicas con fracciones apiladas",
      "Architecturales avec fractions empilées", "Yığılmış kesirli mimari"};

    public static readonly string[] DimUnitFractional = {
      "Fractional (15 1/2)", "Дробные (15 1/2)", "Frazionarie (15 1/2)", "Bruch (15 1/2)",
      "分数 (15 1/2)", "Fraccionarias (15 1/2)", "Fractionnaires (15 1/2)", "Kesirli (15 1/2)"};

    public static readonly string[] DimUnitFractionalStacked = {
      "Fractional with stacked fractions", "Дробные с дробями в столбик", "Frazionarie con frazioni impilate", "Bruch mit gestapelten Brüchen",
      "分数（堆叠）", "Fraccionarias con fracciones apiladas", "Fractionnaires avec fractions empilées", "Yığılmış kesirli"};

    public static readonly string[] DimUnitWindows = {
      "Windows desktop (regional settings)", "Рабочий стол Windows (региональные настройки)", "Desktop di Windows (impostazioni internazionali)",
      "Windows-Desktop (Regionaleinstellungen)", "Windows 桌面（区域设置）", "Escritorio de Windows (configuración regional)",
      "Bureau Windows (paramètres régionaux)", "Windows masaüstü (bölge ayarları)"};

    // Dimfrac - формат дробей
    public static readonly string[] DimFracHorizontal = {
      "Horizontal stacked fraction", "Дробь с горизонтальной чертой", "Frazione impilata orizzontale", "Horizontal gestapelter Bruch",
      "水平堆叠分数", "Fracción apilada horizontal", "Fraction empilée horizontale", "Yatay yığılmış kesir"};

    public static readonly string[] DimFracDiagonal = {
      "Diagonal stacked fraction", "Дробь с диагональной чертой", "Frazione impilata diagonale", "Diagonal gestapelter Bruch",
      "对角堆叠分数", "Fracción apilada diagonal", "Fraction empilée diagonale", "Çapraz yığılmış kesir"};

    public static readonly string[] DimFracNotStacked = {
      "Not stacked (1/2)", "В строку (1/2)", "Non impilata (1/2)", "Nicht gestapelt (1/2)",
      "不堆叠 (1/2)", "No apilada (1/2)", "Non empilée (1/2)", "Yığılmamış (1/2)"};

    // Dimaunit - формат углов
    public static readonly string[] DimAngDegrees = {
      "Decimal degrees (45.5°)", "Десятичные градусы (45.5°)", "Gradi decimali (45.5°)", "Dezimalgrad (45.5°)",
      "十进制度数 (45.5°)", "Grados decimales (45.5°)", "Degrés décimaux (45.5°)", "Ondalık derece (45.5°)"};

    public static readonly string[] DimAngDms = {
      "Degrees minutes seconds (45°30'0\")", "Градусы, минуты, секунды (45°30'0\")", "Gradi primi secondi (45°30'0\")",
      "Grad Minuten Sekunden (45°30'0\")", "度/分/秒 (45°30'0\")", "Grados minutos segundos (45°30'0\")",
      "Degrés minutes secondes (45°30'0\")", "Derece dakika saniye (45°30'0\")"};

    public static readonly string[] DimAngGrads = {
      "Grads (50.5g)", "Грады (50.5g)", "Gradienti (50.5g)", "Neugrad (50.5g)",
      "百分度 (50.5g)", "Grados centesimales (50.5g)", "Grades (50.5g)", "Grad (50.5g)"};

    public static readonly string[] DimAngRadians = {
      "Radians (0.79r)", "Радианы (0.79r)", "Radianti (0.79r)", "Bogenmaß (0.79r)",
      "弧度 (0.79r)", "Radianes (0.79r)", "Radians (0.79r)", "Radyan (0.79r)"};

    public static readonly string[] DimAngSurveyor = {
      "Surveyor's units (N 45d30' E)", "Топографические единицы (N 45d30' E)", "Unità topografiche (N 45d30' E)",
      "Vermessungseinheiten (N 45d30' E)", "勘测单位 (N 45d30' E)", "Unidades topográficas (N 45d30' E)",
      "Unités d'arpentage (N 45d30' E)", "Haritacı birimleri (N 45d30' E)"};

    // Dimtolj - выравнивание допусков
    public static readonly string[] DimTolBottom = {
      "Tolerance aligned with the bottom of the main text", "Допуск выровнен по низу основного текста",
      "Tolleranza allineata alla base del testo principale", "Toleranz am unteren Rand des Haupttextes ausgerichtet",
      "公差与主文字底部对齐", "Tolerancia alineada con la parte inferior del texto principal",
      "Tolérance alignée sur le bas du texte principal", "Tolerans ana metnin altına hizalı"};

    public static readonly string[] DimTolMiddle = {
      "Tolerance aligned with the middle of the main text", "Допуск выровнен по середине основного текста",
      "Tolleranza allineata al centro del testo principale", "Toleranz an der Mitte des Haupttextes ausgerichtet",
      "公差与主文字中部对齐", "Tolerancia alineada con el centro del texto principal",
      "Tolérance alignée sur le milieu du texte principal", "Tolerans ana metnin ortasına hizalı"};

    public static readonly string[] DimTolTop = {
      "Tolerance aligned with the top of the main text", "Допуск выровнен по верху основного текста",
      "Tolleranza allineata alla parte superiore del testo principale", "Toleranz am oberen Rand des Haupttextes ausgerichtet",
      "公差与主文字顶部对齐", "Tolerancia alineada con la parte superior del texto principal",
      "Tolérance alignée sur le haut du texte principal", "Tolerans ana metnin üstüne hizalı"};
  }
}
