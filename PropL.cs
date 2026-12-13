// A>V>C> avc.programming@gmail.com https://sites.google.com/site/avcplugins/

// Ignore Spelling: Viewports Nameds Dwg Bandings Asymmetry Uniscale Asym CNC CCW Plottable Linetype Chirality

using System;
using System.Collections.Generic;
using System.Reflection;

namespace AVC
{
  /// <summary>
  /// Localization of properties
  /// Имена и описания для всех свойств объектов чертежа на всех языках
  /// </summary>
  [Obfuscation(Exclude = true, Feature = "renaming")]
  public static class
  PropL
  {

    // ================================================================================================
    // Object
    // ================================================================================================

    public static readonly string[] Object = {
      "Object",
      "Объект",
      "Oggetto",
      "Objekt",
      "对象",
      "Objeto",
      "Objet",
      "Nesne"};

    public static readonly string[] Objects = {
      "Objects",
      "Объекты",
      "Gli oggetti",
      "Die Objekte",
      "多个对象",
      "Objetos",
      "Objets",
      "Nesneler"};

    public static readonly string[] Id = { "ID" };

    public static readonly string[] IdTip = {
      "Object identifier. Changes each time the drawing is loaded.",
      "Идентификатор объекта. Меняется при каждой загрузке чертежа.",
      "Identificatore di oggetto. Cambia ogni volta che viene caricato il disegno.",
      "Objektkennung. Ändert sich jedes Mal, wenn die Zeichnung geladen wird.",
      "对象标识符。 每次加载图形时都会更改。",
      "Identificador de objeto. Cambia cada vez que se carga el dibujo.",
      "Identifiant d'objet. Change à chaque chargement du dessin.",
      "Nesne tanımlayıcısı. Çizim her yüklendiğinde değişir."};

    public static readonly string[] Handle = { "Handle", "Хэндл" };

    public static readonly string[] HandleTip = {
      "Object identifier. \r\n" +
        "It is immutable, but local, that is, it can be repeated in an external reference.",
      "Идентификатор объекта. \r\n" +
        "Неизменен, но локален, то есть может повториться во внешней ссылке.",
      "Identificatore di oggetto. \r\n" +
        "È immutabile, ma locale, cioè può essere ripetuto in un riferimento esterno.",
      "Objektkennung. \r\n" +
        "Es ist unveränderlich, aber lokal, dh es kann in einer externen Referenz wiederholt werden.",
      "对象标识符。 \r\n" +
         "它是不可变的，但是是局部的，也就是说，它可以在外部引用中重复。",
      "Identificador de objeto. \r\n" +
        "Es inmutable, pero local, es decir, puede repetirse en una referencia externa.",
      "Identifiant d'objet. \r\n" +
        "Il est immuable, mais local, c'est-à-dire qu'il peut être répété dans une référence externe.",
      "Nesne tanımlayıcısı. \r\n" +
        "Değişmezdir, ancak yereldir, yani harici bir referansta tekrarlanabilir."};

    public static readonly string[] ObjectType = {
      "Object Type",
      "Тип объекта",
      "Tipo di oggetto",
      "Objekttyp",
      "对象类型",
      "Tipo de objeto",
      "Type d'objet",
      "Nesne türü"};

    public static readonly string[] ObjectTypeTip = {
      "The public name of this drawing object type.",
      "Внутреннее название данного типа объектов чертежа.",
      "Il nome interno di questo tipo di oggetto di disegno.",
      "Der interne Name dieses Zeichnungsobjekttyps.",
      "此图形对象类型的内部名称。",
      "El nombre público de este tipo de objeto de dibujo.",
      "Le nom public de ce type d'objet de dessin.",
      "Bu çizim nesnesi türünün genel adı."};

    public static readonly string[] xData = {
      "xData ",
      "хДанные ",
      "xData ",
      "xData ",
      "xData ",
      "xData ",
      "xData ",
      "xData "};

    public static readonly string[] Name = {
      "Name",
      "Имя",
      "Nome",
      "Name",
      "姓名",
      "Nombre",
      "Nom",
      "Ad"};

    public static readonly string[] NameTip = {
      "The number or name for this object. \r\n" +
        "Use for detail headers in plugins A>V>C> (LAY, Sawing Table, Smart Leader)",
      "Номер позиции или наименование для этого объекта. \r\n" +
        "Используйте для заголовков деталей в плагинах A>V>C> (Выкладка, Таблица напилки, Умные выноски)",
      "Il numero o il nome per questo oggetto. \r\n" +
        "Utilizzare per le intestazioni dei dettagli nei plug-in A>V>C> (LAY, Sawing Table, Smart Leader)",
      "Die Nummer oder der Name für dieses Objekt. \r\n" +
        "Verwendung für Detailkopfzeilen in Plugins A>V>C> (LAY, Sägetabelle, Smart Leader)",
      "此对象的编号或名称。 \r\n" +
        "用于插件A>V>C>（LAY，Sawing Table，Smart Leader）中的详细标题",
      "El número o nombre de este objeto. \r\n" +
        "Úselo para encabezados de detalles en complementos A>V>C> (LAY, Tabla de aserrado, Smart Leader)",
      "Le numéro ou le nom de cet objet. \r\n" +
        "À utiliser pour les en-têtes de détails dans les plug-ins A>V>C> (LAY, Sawing Table, Smart Leader)",
      "Bu nesnenin numarası veya adı. \r\n" +
        "A>V>C> eklentilerinde (LAY, Sawing Table, Smart Leader) ayrıntı başlıkları için kullanın"};

    public static readonly string[] Kind = {
      "Kind",
      "Сорт",
      "Tipo",
      "Art",
      "种类",
      "Tipo",
      "Type",
      "Tür"};

    public static readonly string[] KindTip = {
      "Kind, type of object. \r\n" +
        "Use it for plugins Lay, Sawing Table, Smart Leader",
      "Тип, сорт, вид объекта. \r\n" +
        "Можно использовать для заметок и для плагинов Выкладка, Таблица напилки, Умные выноски",
      "Genere, tipo di oggetto. \r\n" +
        "Può essere utilizzato per note e plug-in LAY, Tavolo da Sega, Smart Leader",
      "Art, Typ des Objekts. \r\n" +
        "Kann für Notizen und Plug-Ins LAY, Sägetabelle, Smart Leader verwendet werden",
      "对象的种类和类型。 \r\n" +
        "用于插件 Lay(平铺), Sawing Table(数据表), Smart Leader(智能多重引线)",
      "Tipo, clase de objeto. \r\n" +
        "Úselo para complementos Lay, Sawing Table, Smart Leader",
      "Genre, type d'objet. \r\n" +
        "Utilisez-le pour les plug-ins Lay, Sawing Table, Smart Leader",
      "Tür, nesne türü. \r\n" +
        "Lay, Sawing Table, Smart Leader eklentileri için kullanın"};

    public static readonly string[] Info = {
      "Info",
      "Информация",
      "Informazioni",
      "Info",
      "信息",
      "Información",
      "Info",
      "Bilgi"};

    public static readonly string[] InfoTip = {
      "Description of this object.\r\n" +
        "You can write any text. You can insert line breaks.\r\n" +
        "Usually this data is not visible in the drawing, but can be used when extracting the data.",
      "Описание данного объекта. \r\n" +
        "Можно написать любой текст.  Можно вставлять переносы строки. \r\n" +
        "Обычно эти данные не видимы в чертеже, но могут быть использованы при извлечении данных.",
      "Descrizione di questo oggetto. \r\n" +
        "Puoi scrivere qualsiasi testo. È possibile inserire interruzioni di riga. \r\n" +
        "Solitamente questi dati non sono visibili nel disegno, \r\n" +
        "ma possono essere utilizzati durante l'estrazione dei dati.",
      "Beschreibung dieses Objekts. \r\n" +
        "Sie können jeden beliebigen Text schreiben. Sie können Zeilenumbrüche einfügen. \r\n" +
        "Normalerweise sind diese Daten in der Zeichnung nicht sichtbar, \r\n" +
        "können aber beim Extrahieren der Daten verwendet werden.",
      "此对象的描述说明。 你可以写任何文字。 您可以插入换行符。 \r\n" +
        "通常这些数据在绘图中是不可见的，但可以在提取数据时使用。",
      "Descripción de este objeto.\r\n" +
        "Puede escribir cualquier texto. Puede insertar saltos de línea.\r\n" +
        "Por lo general, estos datos no son visibles en el dibujo, pero se pueden usar al extraer los datos.",
      "Description de cet objet.\r\n" +
        "Vous pouvez écrire n'importe quel texte. Vous pouvez insérer des sauts de ligne.\r\n" +
        "Généralement, ces données ne sont pas visibles dans le dessin, mais peuvent être utilisées lors de l'extraction des données.",
      "Bu nesnenin açıklaması.\r\n" +
        "Herhangi bir metin yazabilirsiniz. Satır sonları ekleyebilirsiniz.\r\n" +
        "Genellikle bu veriler çizimde görünmez, ancak verileri çıkarırken kullanılabilir."};

    public static readonly string[] CustomPropertyTip = {
      "Additional custom property for storing any text.",
      "Дополнительное пользовательское свойство для хранения любого текста.",
      "Proprietà personalizzata aggiuntiva per la memorizzazione di qualsiasi testo.",
      "Zusätzliche benutzerdefinierte Eigenschaft zum Speichern von beliebigem Text.",
      "用于存储任何文本的附加自定义属性。",
      "Propiedad personalizada adicional para almacenar cualquier texto.",
      "Propriété personnalisée supplémentaire pour stocker n'importe quel texte.",
      "Herhangi bir metni depolamak için ek özel özellik."};

    public static readonly string[] Named = {
      "Named",
      "Именованный",
      "Detto",
      "Benannt",
      "命名",
      "Nombrado",
      "Nommé",
      "Adlandırılmış"};

    public static readonly string[] Nameds = {
      "Named",
      "Именованные",
      "Detto",
      "Benannt",
      "命名",
      "Nombrados",
      "Nommés",
      "Adlandırılmış"};

    // ============================================================================================
    // Entity =====================================================================================

    public static readonly string[] Entity = {
      "Entity",
      "Примитив",
      "Entità",
      "Entität",
      "实体",
      "Entidad",
      "Entité",
      "Varlık"};

    public static readonly string[] Entities = {
      "Entities",
      "Примитивы",
      "Entità",
      "Entitäten",
      "多个实体",
      "Entidades",
      "Entités",
      "Varlıklar"};

    public static readonly string[] Area = {
      "Area",
      "Площадь",
      "Area",
      "Fläche",
      "面积",
      "Área",
      "Superficie",
      "Alan"};

    public static readonly string[] AreaTip = {
      "The area of the front side of a solid or the area of a curve or surface.\r\n" +
        "In a millimeter drawing, the area will be converted to square meters.",
      "Площадь фасадной стороны солида или площадь кривой или поверхности.\r\n" +
        "В миллиметровом чертеже площадь будет пересчитана в квадратные метры.",
      "L'area del lato anteriore di un solido o l'area di una curva o superficie.\r\n" +
        "In un disegno millimetrico, l'area verrà convertita in metri quadrati.",
      "Die Fläche der Vorderseite eines Volumenkörpers oder die Fläche einer Kurve oder Fläche.\r\n" +
        "Bei einer Millimeterzeichnung wird die Fläche in Quadratmeter umgerechnet.",
      "实体正面的面积或曲线或曲面的面积。\r\n" +
         "在毫米单位图形中，面积将转换为平方米。",
      "El área del lado frontal de un sólido o el área de una curva o superficie.\r\n" +
        "En un dibujo milimétrico, el área se convertirá a metros cuadrados.",
      "La surface du côté avant d'un solide ou la surface d'une courbe ou d'une surface.\r\n" +
        "Dans un dessin en millimètres, la surface sera convertie en mètres carrés.",
      "Bir katının ön yüzünün alanı veya bir eğrinin veya yüzeyin alanı.\r\n" +
        "Milimetre çiziminde alan metrekareye dönüştürülecektir."};

    public static readonly string[] BasePoint = {
      "Base Point",
      "Базовая Точка",
      "Punto base",
      "Basispunkt",
      "基点",
      "Punto base",
      "Point de base",
      "Taban noktası"};

    public static readonly string[] BasePointX = {
      "Base Point X",
      "Базовая Точка X",
      "Punto base X",
      "Basispunkt X",
      "基点 X",
      "Punto base X",
      "Point de base X",
      "Taban noktası X"};

    public static readonly string[] BasePointY = {
      "Base Point Y",
      "Базовая Точка Y",
      "Punto base Y",
      "Basispunkt Y",
      "基点 Y",
      "Punto base Y",
      "Point de base Y",
      "Taban noktası Y"};

    public static readonly string[] BasePointZ = {
      "Base Point Z",
      "Базовая Точка Z",
      "Punto base Z",
      "Basispunkt Z",
      "基点 Z",
      "Punto base Z",
      "Point de base Z",
      "Taban noktası Z"};

    public static readonly string[] BasePointXTip = {
      "X coordinate of the base point = position, insertion point, first vertex.\r\n" +
        "In current user coordinate system (UCS)",
      "X координата базовой точки  = позиция, точка вставки, первый вертекс.\r\n" +
        "В текущей пользовательской системе координат (UCS)",
      "Coordinata X del punto base = posizione, punto di inserimento, primo vertice.\r\n" +
        "Nel sistema di coordinate utente corrente (UCS)",
      "X-Koordinate des Basispunktes = Position, Einfügepunkt, erster Eckpunkt.\r\n" +
        "Im aktuellen Benutzerkoordinatensystem (BKS)",
      "基点 X 坐标 = 位置、插入点、第一个顶点。\r\n" +
         "在当前用户坐标系 (UCS)",
      "Coordenada X del punto base = posición, punto de inserción, primer vértice.\r\n" +
        "En el sistemas de coordenadas personales actual (SCP)",
      "Coordonnée X du point de base = position, point d'insertion, premier sommet.\r\n" +
        "Dans le système de coordonnées utilisateur actuel (SCU)",
      "Taban noktasının X koordinatı = konum, ekleme noktası, ilk köşe.\r\n" +
        "Geçerli kullanıcı koordinat sisteminde (UCS)"};

    public static readonly string[] BasePointYTip = {
      "Y coordinate of the base point = position, insertion point, first vertex.\r\n" +
        "In current user coordinate system (UCS)",
      "Y координата базовой точки  = позиция, точка вставки, первый вертекс.\r\n" +
        "В текущей пользовательской системе координат (UCS)",
      "Coordinata Y del punto base = posizione, punto di inserimento, primo vertice.\r\n" +
        "Nel sistema di coordinate utente corrente (UCS)",
      "Y-Koordinate des Basispunktes = Position, Einfügepunkt, erster Eckpunkt.\r\n" +
        "Im aktuellen Benutzerkoordinatensystem (BKS)",
      "基点 Y 坐标 = 位置、插入点、第一个顶点。\r\n" +
         "在当前用户坐标系 (UCS)",
      "Coordenada Y del punto base = posición, punto de inserción, primer vértice.\r\n" +
        "En el sistemas de coordenadas personales actual (SCP)",
      "Coordonnée Y du point de base = position, point d'insertion, premier sommet.\r\n" +
        "Dans le système de coordonnées utilisateur actuel (SCU)",
      "Taban noktasının Y koordinatı = konum, ekleme noktası, ilk köşe.\r\n" +
        "Geçerli kullanıcı koordinat sisteminde (UCS)"};

    public static readonly string[] BasePointZTip = {
      "Z coordinate of the base point = position, insertion point, first vertex.\r\n" +
        "In current user coordinate system (UCS)",
      "Z координата базовой точки  = позиция, точка вставки, первый вертекс.\r\n" +
        "В текущей пользовательской системе координат (UCS)",
      "Coordinata Z del punto base = posizione, punto di inserimento, primo vertice.\r\n" +
        "Nel sistema di coordinate utente corrente (UCS)",
      "Z-Koordinate des Basispunktes = Position, Einfügepunkt, erster Eckpunkt.\r\n" +
        "Im aktuellen Benutzerkoordinatensystem (BKS)",
      "基点 Y 坐标 = 位置、插入点、第一个顶点。\r\n" +
         "在当前用户坐标系 (UCS)",
      "Coordenada Z del punto base = posición, punto de inserción, primer vértice.\r\n" +
        "En el sistemas de coordenadas personales actual (SCP)",
      "Coordonnée Z du point de base = position, point d'insertion, premier sommet.\r\n" +
        "Dans le système de coordonnées utilisateur actuel (SCU)",
      "Taban noktasının Z koordinatı = konum, ekleme noktası, ilk köşe.\r\n" +
        "Geçerli kullanıcı koordinat sisteminde (UCS)"};

    public static readonly string[] ColorName = {
      "Color",
      "Цвет",
      "Colore",
      "Farbe",
      "颜色",
      "Color",
      "Couleur",
      "Renk"};

    public static readonly string[] ColorNameTip = {
      "You can write any color name.\r\n" +
        "The program will try to recognize it.\r\n" +
        "The ByLayer color will be replaced with the layer color.",
      "Можете написать любое название цвета.\r\n" +
        "Программа постарается его распознать.\r\n" +
        "Цвет ПоСлою будет заменен на цвет слоя.",
      "Puoi scrivere qualsiasi nome di colore.\r\n" +
        "Il programma cercherà di riconoscerlo.\r\n" +
        "Il colore ByLayer verrà sostituito con il colore del livello.",
      "Sie können einen beliebigen Farbnamen schreiben.\r\n" +
        "Das Programm wird versuchen, es zu erkennen.\r\n" +
        "Die VonLayer-Farbe wird durch die Layer-Farbe ersetzt.",
      "您可以编写任何颜色名称。\r\n" +
         "程序将尝试识别它。\r\n" +
         "ByLayer 颜色将替换为图层颜色。",
      "Puede escribir cualquier nombre de color.\r\n" +
        "El programa intentará reconocerlo.\r\n" +
        "El color PorCapa se reemplazará con el color de la capa.",
      "Vous pouvez écrire n'importe quel nom de couleur.\r\n" +
        "Le programme essaiera de le reconnaître.\r\n" +
        "La couleur DuCalque sera remplacée par la couleur du calque.",
      "Herhangi bir renk adı yazabilirsiniz.\r\n" +
        "Program onu tanımaya çalışacaktır.\r\n" +
        "KatmanaGöre rengi katman rengiyle değiştirilecektir."};

    public static readonly string[] ColorKey = {
      "Color",
      "Цвет",
      "Colore",
      "Farbe",
      "颜色",
      "Color",
      "Couleur",
      "Renk"};

    public static readonly string[] ColorKeyTip = {
      "Color without specifying a color book. \r\n" +
        "If the color does not have a name, then the digital color index or RGB code. \r\n" +
        "The ByLayer color is replaced by the color of the layer.",
      "Цвет без указания цветовой книги. \r\n" +
        "Если у цвета нет имени – цифровой индекс цвета или RGB-код. \r\n" +
        "«По слою» - заменяется на цвет слоя.",
      "Colora senza specificare un libro dei colori. \r\n" +
        "Se il colore non ha un nome, allora l'indice di colore digitale o il codice RGB. \r\n" +
        "'ByLayer'- viene sostituito dal colore del layer.",
      "Farbe ohne Angabe eines Farbbuchs. \r\n" +
        "Wenn die Farbe keinen Namen hat, dann der digitale Farbindex oder RGB-Code. \r\n" +
        "Die VonLayer-Farbe wird durch die Layer-Farbe ersetzt.",
      "不指定配色系统的颜色。 \r\n" +
         "如果颜色没有名称，则为数字颜色索引或 RGB 代码。\r\n" +
         "ByLayer 颜色被图层颜色替换。",
      "Color sin especificar un libro de colores. \r\n" +
        "Si el color no tiene nombre, entonces el índice de color digital o código RGB. \r\n" +
        "El color PorCapa se reemplaza por el color de la capa.",
      "Couleur sans spécifier un nuancier. \r\n" +
        "Si la couleur n'a pas de nom, alors l'index de couleur numérique ou le code RVB. \r\n" +
        "La couleur DuCalque est remplacée par la couleur du calque.",
      "Renk kitabı belirtmeden renk. \r\n" +
        "Rengin adı yoksa, dijital renk indeksi veya RGB kodu. \r\n" +
        "KatmanaGöre rengi katmanın rengiyle değiştirilir."};

    public static readonly string[] ColorBook = {
      "Color Book",
      "Цветовая книга",
      "Libro a colori",
      "Farbbuch",
      "颜色库",
      "Libro de colores",
      "Nuancier",
      "Renk kitabı"};

    public static readonly string[] ColorBookTip = {
      "The full name of the color. \r\n" +
        "If the color does not have a name, then the digital color index or RGB code. \r\n" +
        "The ByLayer color will be replaced with the layer color. \r\n" +
        "If the color is selected From a color book, then the name of the book is indicated.",
      "Полное имя цвета. \r\n" +
        "Если у цвета нет имени – цифровой индекс цвета или RGB-код. \r\n" +
        "«По слою» -заменяется на цвет слоя. \r\n" +
        "Если цвет выбран из книги цветов, то указывается название книги.",
      "Il nome completo del colore. \r\n" +
        "Se il colore non ha un nome, allora l'indice di colore digitale o il codice RGB. \r\n" +
        "Il colore ByLayer verrà sostituito con il colore del livello. \r\n" +
        "Se il colore viene selezionato da un libro dei colori, viene indicato il nome del libro.",
      "Der vollständige Name der Farbe. \r\n" +
        "Wenn die Farbe keinen Namen hat, dann der digitale Farbindex oder RGB-Code. \r\n" +
        "Die VonLayer-Farbe wird durch die Layer-Farbe ersetzt. \r\n" +
        "Wenn die Farbe aus einem Farbbuch ausgewählt wird, wird der Name des Buches angezeigt.",
      "颜色的全称。 \r\n" +
         "如果颜色没有名称，则为数字颜色索引或 RGB 代码。\r\n" +
         "ByLayer 颜色将替换为图层颜色。\r\n" +
         "如果颜色是从颜色库中选择的，那么会显示该颜色的名称。",
      "El nombre completo del color. \r\n" +
        "Si el color no tiene nombre, entonces el índice de color digital o código RGB. \r\n" +
        "El color PorCapa se reemplazará con el color de la capa. \r\n" +
        "Si el color se selecciona de un libro de colores, se indica el nombre del libro.",
      "Le nom complet de la couleur. \r\n" +
        "Si la couleur n'a pas de nom, alors l'index de couleur numérique ou le code RVB. \r\n" +
        "La couleur DuCalque sera remplacée par la couleur du calque. \r\n" +
        "Si la couleur est sélectionnée dans un nuancier, le nom du livre est indiqué.",
      "Rengin tam adı. \r\n" +
        "Rengin adı yoksa, dijital renk indeksi veya RGB kodu. \r\n" +
        "KatmanaGöre rengi katman rengiyle değiştirilecektir. \r\n" +
        "Renk bir renk kitabından seçilirse, kitabın adı belirtilir."};

    public static readonly string[] LineType = {
      "Line Type",
      "Тип линий",
      "Tipo di linea",
      "Linientyp",
      "线型",
      "Tipo de línea",
      "Type de ligne",
      "Çizgi tipi"};

    public static readonly string[] LineTypeTip = {
      "The style of strokes and spaces used to represent the lines of an object.",
      "Стиль штрихов и пробелов, которыми изображаются линии объекта.",
      "Lo stile dei tratti e degli spazi utilizzati per rappresentare le linee di un oggetto.",
      "Der Stil von Strichen und Leerzeichen, der zur Darstellung der Linien eines Objekts verwendet wird.",
      "用于表示对象线条的笔画和空格的样式。",
      "El estilo de trazos y espacios utilizados para representar las líneas de un objeto.",
      "Le style de traits et d'espaces utilisés pour représenter les lignes d'un objet.",
      "Bir nesnenin çizgilerini temsil etmek için kullanılan vuruş ve boşluk stili."};

    public static readonly string[] LinetypeScale = {
      "Linetype Scale",
      "Масштаб линий",
      "Scala della linea",
      "Linientypskalierung",
      "线型比例",
      "Escala de tipo de línea",
      "Échelle de type de ligne",
      "Çizgi tipi ölçeği"};

    public static readonly string[] LinetypeScaleTip = {
      "The scale by which the line type is increased. Sets the sizes of strokes and spaces.",
      "Масштаб на который увеличивается тип линий. Задает размеры штрихов и пробелов.",
      "La scala in base alla quale viene aumentato il tipo di linea. Imposta le dimensioni dei tratti e degli spazi.",
      "Der Maßstab, um den der Linientyp vergrößert wird. Legt die Größe von Strichen und Leerzeichen fest.",
      "线型增加的比例。 设置笔画和空格的大小。",
      "La escala por la cual se aumenta el tipo de línea. Establece los tamaños de trazos y espacios.",
      "L'échelle à laquelle le type de ligne est augmenté. Définit les tailles des traits et des espaces.",
      "Çizgi tipinin artırıldığı ölçek. Vuruş ve boşlukların boyutlarını ayarlar."};

    public static readonly string[] LineWeight = {
      "Line Weight",
      "Вес линий",
      "Spessore",
      "Linienstärke",
      "线宽",
      "Grosor de línea",
      "Épaisseur de ligne",
      "Çizgi kalınlığı"};

    public static readonly string[] LineWeightTip = {
      "Line thickness when printing",
      "Толщина линий при печати",
      "Spessore della linea durante la stampa",
      "Linienstärke beim Drucken",
      "打印时线宽",
      "Grosor de línea al imprimir",
      "Épaisseur de ligne lors de l'impression",
      "Yazdırma sırasında çizgi kalınlığı"};

    public static readonly string[] Transparency = {
      "Transparency",
      "Прозрачность",
      "Trasparenza",
      "Transparenz",
      "透明度",
      "Transparencia",
      "Transparence",
      "Şeffaflık"};

    public static readonly string[] TransparencyTip = {
      "The object's transparency percentage. From 0% (completely opaque) to 90% (almost invisible)",
      "Процент прозрачности объекта. От 0% (совсем непрозрачен) до 90% (почти невидимый)",
      "La percentuale di trasparenza dell'oggetto. Dallo 0% (completamente opaco) al 90% (quasi invisibile)",
      "Der Transparenzprozentsatz des Objekts. Von 0 % (völlig undurchsichtig) bis 90 % (fast unsichtbar)",
      "对象的透明度百分比。 从 0%（完全不透明）到 90%（几乎不可见）",
      "El porcentaje de transparencia del objeto. Del 0% (completamente opaco) al 90% (casi invisible)",
      "Le pourcentage de transparence de l'objet. De 0% (complètement opaque) à 90% (presque invisible)",
      "Nesnenin şeffaflık yüzdesi. %0'dan (tamamen opak) %90'a (neredeyse görünmez)"};

    public static readonly string[] PlotStyleName = {
      "Plot Style",
      "Стиль печати",
      "Stile di trama",
      "Handlungsstil",
      "情节风格",
      "Estilo de trazado",
      "Style de tracé",
      "Çizim stili"};

    public static readonly string[] PlotStyleNameTip = {
      "The print style sets the color and thickness of the lines on the printer. \r\n" +
        "This property is available if the entire drawing is configured to print by style rather than by color.",
      "Стиль печати задает цвет и толщину линий на принтере. \r\n" +
        "Данное свойство доступно если весь чертеж настроен на печать по стилям, а не по цвету",
      "Lo stile di stampa imposta il colore e lo spessore delle linee sulla stampante. \r\n" +
        "Questa proprietà è disponibile se l'intero disegno è configurato per la stampa in base allo stile anziché al colore.",
      "Der Druckstil legt die Farbe und Stärke der Linien auf dem Drucker fest. \r\n" +
        "Diese Eigenschaft ist verfügbar, wenn die gesamte Zeichnung so konfiguriert ist, \r\n" +
        "dass sie nach Stil und nicht nach Farbe gedruckt wird.",
      "打印样式设置打印机上线条的颜色和粗细。 如果整个绘图配置为按样式而不是按颜色打印，则此属性可用。",
      "El estilo de impresión establece el color y grosor de las líneas en la impresora. \r\n" +
        "Esta propiedad está disponible si todo el dibujo está configurado para imprimir por estilo en lugar de por color.",
      "Le style d'impression définit la couleur et l'épaisseur des lignes sur l'imprimante. \r\n" +
        "Cette propriété est disponible si l'ensemble du dessin est configuré pour imprimer par style plutôt que par couleur.",
      "Yazdırma stili, yazıcıdaki çizgilerin rengini ve kalınlığını ayarlar. \r\n" +
        "Bu özellik, tüm çizim renge göre değil stile göre yazdırılacak şekilde yapılandırılmışsa kullanılabilir."};

    public static readonly string[] ExtentsX = {
      "Extents X",
      "Габарит X",
      "Dimensioni X",
      "Maße X",
      "范围 X",
      "Extensión X",
      "Étendue X",
      "Kapsam X"};

    public static readonly string[] Visible = {
      "Visible",
      "Видимый",
      "Visibile",
      "Sichtbar",
      "可见的",
      "Visible",
      "Visible",
      "Görünür"};

    public static readonly string[] VisibleTip = {
      "Showing an object in a drawing. Objects hidden in this way are only available in the Drawing Tree.",
      "Показ объекта в чертеже. Скрытые таким способом объекты доступны только в Дереве Чертежа.",
      "Mostrare un oggetto in un disegno. Gli oggetti nascosti in questo modo sono disponibili solo nell'Albero di disegno.",
      "Ein Objekt in einer Zeichnung anzeigen. Auf diese Weise ausgeblendete Objekte sind nur im Zeichnungsbaum verfügbar.",
      "在绘图中显示对象。 以这种方式隐藏的对象仅在绘图树中可用。",
      "Mostrar un objeto en un dibujo. Los objetos ocultos de esta manera solo están disponibles en el Árbol de dibujo.",
      "Afficher un objet dans un dessin. Les objets masqués de cette manière ne sont disponibles que dans l'arborescence de dessin.",
      "Bir çizimde bir nesneyi gösterme. Bu şekilde gizlenen nesneler yalnızca Çizim Ağacında mevcuttur."};

    public static readonly string[] IsPhysical = {
      "Physical",
      "Физический",
      "Fisico",
      "Physisch",
      "物理的",
      "Físico",      // ES
      "Physique",    // FR
      "Fiziksel"};   // TR

    public static readonly string[] IsPhysicalTip = {
      "A physical object for which a material makes sense:\r\n" +
        "solids, surfaces, regions, meshes, curves, block references.\r\n" +
        "Read-only.",
      "Физический объект, для которого имеет смысл материал:\r\n" +
        "солиды, поверхности, области, сети, кривые, вхождения блоков.\r\n" +
        "Только для чтения.",
      "Un oggetto fisico per il quale ha senso un materiale:\r\n" +
        "solidi, superfici, regioni, mesh, curve, riferimenti a blocchi.\r\n" +
        "Sola lettura.",
      "Ein physisches Objekt, für das ein Material sinnvoll ist:\r\n" +
        "Volumenkörper, Flächen, Regionen, Netze, Kurven, Blockreferenzen.\r\n" +
        "Schreibgeschützt.",
      "材质对其有意义的物理对象：\r\n" +
         "实体、曲面、面域、网格、曲线、块参照。\r\n" +
         "只读。",
      "Un objeto físico para el que tiene sentido un material:\r\n" +
        "sólidos, superficies, regiones, mallas, curvas, referencias de bloque.\r\n" +
        "Solo lectura.",
      "Un objet physique pour lequel un matériau a un sens :\r\n" +
        "solides, surfaces, régions, maillages, courbes, références de bloc.\r\n" +
        "Lecture seule.",
      "Malzemenin anlamlı olduğu fiziksel bir nesne:\r\n" +
        "katılar, yüzeyler, bölgeler, ağlar, eğriler, blok referansları.\r\n" +
        "Salt okunur."};


    public static readonly string[] ExtentsXTip = {
      "X dimensions of the dimensional box into which the object fits. \r\n" +
        "In WCS world coordinate system or owner block coordinate system. \r\n" +
        "Does not work for blocks and some auxiliary objects.",
      "Размеры по X габаритного бокса, в который влезает объект. \r\n" +
        "В мировой системе координат WCS или системе координат блока-владельца. \r\n" +
        "Не работает у блоков и некоторых вспомогательных объектов.",
      "Dimensioni X della scatola dimensionale in cui si inserisce l'oggetto. \r\n" +
        "Nel sistema di coordinate mondiali WCS o nel sistema di coordinate del blocco proprietario. \r\n" +
        "Non funziona per blocchi e alcuni oggetti ausiliari.",
      "X-Abmessungen des Maßkastens, in den das Objekt passt. \r\n" +
        "Im WCS-Weltkoordinatensystem oder Eigentümerblock-Koordinatensystem. \r\n" +
        "Funktioniert nicht für Blöcke und einige Hilfsobjekte.",
      "对象适合的尺寸框的X尺寸。 \r\n" +
         "在 WCS 世界坐标系或所有者块坐标系中。\r\n" +
         "不适用于块和一些辅助对象。",
      "Dimensiones X del cuadro dimensional en el que cabe el objeto. \r\n" +
        "En el sistema de coordenadas mundial WCS o sistema de coordenadas del bloque propietario. \r\n" +
        "No funciona para bloques y algunos objetos auxiliares.",
      "Dimensions X de la boîte dimensionnelle dans laquelle l'objet s'insère. \r\n" +
        "Dans le système de coordonnées mondial WCS ou le système de coordonnées du bloc propriétaire. \r\n" +
        "Ne fonctionne pas pour les blocs et certains objets auxiliaires.",
      "Nesnenin sığdığı boyutsal kutunun X boyutları. \r\n" +
        "WCS dünya koordinat sisteminde veya sahip blok koordinat sisteminde. \r\n" +
        "Bloklar ve bazı yardımcı nesneler için çalışmaz."};

    public static readonly string[] ExtentsY = {
      "Extents Y",
      "Габарит Y",
      "Dimensioni Y",
      "Maße Y",
      "范围 Y",
      "Extensión Y",
      "Étendue Y",
      "Kapsam Y"};

    public static readonly string[] ExtentsYTip = {
      "Y dimensions of the dimensional box into which the object fits. \r\n" +
        "In WCS world coordinate system or owner block coordinate system. \r\n" +
        "Does not work for blocks and some auxiliary objects.",
      "Размеры по Y габаритного бокса, в который влезает объект. \r\n" +
        "В мировой системе координат WCS или системе координат блока-владельца. \r\n" +
        "Не работает у блоков и некоторых вспомогательных объектов.",
      "Dimensioni Y della scatola dimensionale in cui si inserisce l'oggetto. \r\n" +
        "Nel sistema di coordinate mondiali WCS o nel sistema di coordinate del blocco proprietario. \r\n" +
        "Non funziona per blocchi e alcuni oggetti ausiliari.",
      "Y-Abmessungen des Maßkastens, in den das Objekt passt. \r\n" +
        "Im WCS-Weltkoordinatensystem oder Eigentümerblock-Koordinatensystem. \r\n" +
        "Funktioniert nicht für Blöcke und einige Hilfsobjekte.",
      "对象适合的尺寸框的Y尺寸。 \r\n" +
         "在 WCS 世界坐标系或所有者块坐标系中。\r\n" +
         "不适用于块和一些辅助对象。",
      "Dimensiones Y del cuadro dimensional en el que cabe el objeto. \r\n" +
        "En el sistema de coordenadas mundial WCS o sistema de coordenadas del bloque propietario. \r\n" +
        "No funciona para bloques y algunos objetos auxiliares.",
      "Dimensions Y de la boîte dimensionnelle dans laquelle l'objet s'insère. \r\n" +
        "Dans le système de coordonnées mondial WCS ou le système de coordonnées du bloc propriétaire. \r\n" +
        "Ne fonctionne pas pour les blocs et certains objets auxiliaires.",
      "Nesnenin sığdığı boyutsal kutunun Y boyutları. \r\n" +
        "WCS dünya koordinat sisteminde veya sahip blok koordinat sisteminde. \r\n" +
        "Bloklar ve bazı yardımcı nesneler için çalışmaz."};

    public static readonly string[] ExtentsZ = {
      "Extents Z",
      "Габарит Z",
      "Dimensioni Z",
      "Maße Z",
      "范围 Z",
      "Extensión Z",
      "Étendue Z",
      "Kapsam Z"};

    public static readonly string[] ExtentsZTip = {
      "Z dimensions of the dimensional box into which the object fits. \r\n" +
        "In WCS world coordinate system or owner block coordinate system. \r\n" +
        "Does not work for blocks and some auxiliary objects.",
      "Размеры по Z габаритного бокса, в который влезает объект. \r\n" +
        "В мировой системе координат WCS или системе координат блока-владельца. \r\n" +
        "Не работает у блоков и некоторых вспомогательных объектов.",
      "Dimensioni Z della scatola dimensionale in cui si inserisce l'oggetto. \r\n" +
        "Nel sistema di coordinate mondiali WCS o nel sistema di coordinate del blocco proprietario. \r\n" +
        "Non funziona per blocchi e alcuni oggetti ausiliari.",
      "Z-Abmessungen des Maßkastens, in den das Objekt passt. \r\n" +
        "Im WCS-Weltkoordinatensystem oder Eigentümerblock-Koordinatensystem. \r\n" +
        "Funktioniert nicht für Blöcke und einige Hilfsobjekte.",
      "对象适合的尺寸框的Z尺寸。 \r\n" +
         "在 WCS 世界坐标系或所有者块坐标系中。\r\n" +
         "不适用于块和一些辅助对象。",
      "Dimensiones Z del cuadro dimensional en el que cabe el objeto. \r\n" +
        "En el sistema de coordenadas mundial WCS o sistema de coordenadas del bloque propietario. \r\n" +
        "No funciona para bloques y algunos objetos auxiliares.",
      "Dimensions Z de la boîte dimensionnelle dans laquelle l'objet s'insère. \r\n" +
        "Dans le système de coordonnées mondial WCS ou le système de coordonnées du bloc propriétaire. \r\n" +
        "Ne fonctionne pas pour les blocs et certains objets auxiliaires.",
      "Nesnenin sığdığı boyutsal kutunun Z boyutları. \r\n" +
        "WCS dünya koordinat sisteminde veya sahip blok koordinat sisteminde. \r\n" +
        "Bloklar ve bazı yardımcı nesneler için çalışmaz."};

    public static readonly string[] Hyperlink = {
      "Hyperlink",
      "Гиперссылка",
      "Hyperlink",
      "Hyperlink",
      "超链接",
      "Hipervínculo",
      "Hyperlien",
      "Köprü"};

    public static readonly string[] HyperlinkURL = {
      "Hyperlink URL",
      "Гиперссылка Адрес",
      "Hyperlink URL",
      "Hyperlink URL",
      "超链接 URL",
      "URL de hipervínculo",
      "URL d'hyperlien",
      "Köprü URL'si"};

    public static readonly string[] HyperlinkTip = {
      "Hyperlink to any site.\r\n" +
        "The beginning of the link (site address) can be common for all objects in the drawing.\r\n" +
        "To do this, write the site into the Link property of the drawing, and for objects,\r\n" +
        "write only the end of the URL (the name of the web page).\r\n" +
        "If you assign references to solids and polylines,\r\n" +
        "then you cannot use CTRL to select sub-objects (faces and segments).",
      "Гиперссылка на любой сайт.\r\n" +
        "Начало ссылки (адрес сайта) может быть общим у всех объектов чертежа.\r\n" +
        "Для этого запишите сайт в свойство Ссылка чертежа, а у объектов записывайте только конец URL (имя web-страницы).\r\n" +
        "Если вы присвоите ссылки солидам и полилиниям,\r\n" +
        "то вы не сможете использовать CTRL для выбора подобъектов (граней и сегментов).",
      "Collegamento ipertestuale a qualsiasi sito.\r\n" +
        "L'inizio del collegamento (indirizzo del sito) può essere comune a tutti gli oggetti nel disegno.\r\n" +
        "Per fare ciò, scrivi il sito nella proprietà Link del disegno e, \r\n" +
        "per gli oggetti, scrivi solo la fine dell'URL (il nome della pagina web).\r\n" +
        "Se assegni riferimenti a solidi e polilinee,\r\n" +
        "quindi non è possibile utilizzare CTRL per selezionare i sub-oggetti (facce e segmenti).",
      "Hyperlink zu einer beliebigen Site.\r\n" +
        "Der Anfang des Links (Site-Adresse) kann für alle Objekte in der Zeichnung gleich sein.\r\n" +
        "Schreiben Sie dazu die Site in die Link-Eigenschaft der Zeichnung \r\n" +
        "und schreiben Sie bei Objekten nur das Ende der URL (den Namen der Webseite).\r\n" +
        "Wenn Sie Volumenkörpern und Polylinien Referenzen zuweisen,\r\n" +
        "dann können Sie die STRG-Taste nicht verwenden, um Unterobjekte (Flächen und Segmente) auszuwählen.",
      "指向任何站点的超链接。\r\n" +
         "链接的开头（网站地址）对于绘图中的所有对象可以是通用的。\r\n" +
         "为此，将网址写入绘图的 Link 属性，对于对象，\r\n" +
         "只写 URL 的结尾（网页的名称）。\r\n" +
         "如果将引用指定给实体和多段线，\r\n" +
         "那么您不能使用 CTRL 来选择子对象（面和线段）。",
      "Hipervínculo a cualquier sitio.\r\n" +
        "El inicio del enlace (dirección del sitio) puede ser común para todos los objetos en el dibujo.\r\n" +
        "Para hacer esto, escriba el sitio en la propiedad Link del dibujo, y para objetos,\r\n" +
        "escriba solo el final de la URL (el nombre de la página web).\r\n" +
        "Si asigna referencias a sólidos y polilíneas,\r\n" +
        "entonces no puede usar CTRL para seleccionar sub-objetos (caras y segmentos).",
      "Hyperlien vers n'importe quel site.\r\n" +
        "Le début du lien (adresse du site) peut être commun à tous les objets du dessin.\r\n" +
        "Pour ce faire, écrivez le site dans la propriété Link du dessin, et pour les objets,\r\n" +
        "écrivez seulement la fin de l'URL (le nom de la page web).\r\n" +
        "Si vous attribuez des références aux solides et aux polylignes,\r\n" +
        "alors vous ne pouvez pas utiliser CTRL pour sélectionner des sous-objets (faces et segments).",
      "Herhangi bir siteye köprü.\r\n" +
        "Bağlantının başlangıcı (site adresi) çizimdeki tüm nesneler için ortak olabilir.\r\n" +
        "Bunu yapmak için, siteyi çizimin Link özelliğine yazın ve nesneler için,\r\n" +
        "yalnızca URL'nin sonunu (web sayfasının adı) yazın.\r\n" +
        "Katılara ve çoklu çizgilere referanslar atarsanız,\r\n" +
        "o zaman alt nesneleri (yüzler ve segmentler) seçmek için CTRL kullanamazsınız."};

    public static readonly string[] Layer = {
      "Layer",
      "Слой",
      "Layer",
      "Layer",
      "图层",
      "Capa",
      "Calque",
      "Katman"};

    public static readonly string[] Layers = {
      "Layers",
      "Слои",
      "Layer",
      "Layer",
      "图层",
      "Capas",
      "Calques",
      "Katmanlar"};

    public static readonly string[] LayerTip = {
      "You can write any layer name.\r\n" +
        "The program will find the layer in the drawing or template.\r\n" +
        "Or create a new layer.",
      "Можете написать любое название слоя.\r\n" +
        "Программа найдет слой в чертеже или шаблоне.\r\n" +
        "Или создаст новый слой.",
      "Puoi scrivere qualsiasi nome di livello.\r\n" +
        "Il programma troverà il livello nel disegno o nel modello.\r\n" +
        "Oppure crea un nuovo livello.",
      "Sie können einen beliebigen Layernamen schreiben.\r\n" +
        "Das Programm findet die Ebene in der Zeichnung oder Vorlage.\r\n" +
        "Oder erstellen Sie eine neue Ebene.",
      "您可以编写任何图层名称。\r\n" +
         "程序将在绘图或模板中查找图层。\r\n" +
         "或者创建一个新图层。",
      "Puede escribir cualquier nombre de capa.\r\n" +
        "El programa encontrará la capa en el dibujo o plantilla.\r\n" +
        "O crear una nueva capa.",
      "Vous pouvez écrire n'importe quel nom de calque.\r\n" +
        "Le programme trouvera le calque dans le dessin ou le modèle.\r\n" +
        "Ou créer un nouveau calque.",
      "Herhangi bir katman adı yazabilirsiniz.\r\n" +
        "Program katmanı çizimde veya şablonda bulacaktır.\r\n" +
        "Veya yeni bir katman oluşturun."};

    public static readonly string[] Length = {
      "Length",
      "Длина",
      "Lunghezza",
      "Länge",
      "长度",
      "Longitud",
      "Longueur",
      "Uzunluk"};

    public static readonly string[] LengthTip = {
      "The maximum of the overall dimensions of the solid or the length of the line.",
      "Максимальный из габаритных размеров солида или длина линии.",
      "Il massimo delle dimensioni complessive del solido o la lunghezza della linea.",
      "Das Maximum der Gesamtabmessungen des Volumenkörpers oder der Länge der Linie.",
      "三维实体整体尺寸的最大值或线的长度。",
      "El máximo de las dimensiones generales del sólido o la longitud de la línea.",
      "Le maximum des dimensions globales du solide ou la longueur de la ligne.",
      "Katının genel boyutlarının maksimumu veya çizginin uzunluğu."};

    public static readonly string[] MinExtentsX = {
      "Minimum point of extents X",
      "Минимальная точка габаритов X",
      "Punto minimo delle dimensioni X",
      "Mindestpunkt der Abmessungen X",
      "范围 X 的最小点",
      "Punto mínimo de extensión X",
      "Point minimum d'étendue X",
      "Kapsam X'in minimum noktası"};

    public static readonly string[] MinExtentsXTip = {
      "The X-coordinate of the minimum point of the bounding box into which the object fits. \r\n" +
        "In WCS world coordinate system or owner block coordinate system. \r\n" +
        "Does not work for blocks and some auxiliary objects.",
      "Координата X минимальной точки габаритного бокса, в который влезает объект. \r\n" +
        "В мировой системе координат WCS или системе координат блока-владельца. \r\n" +
        "Не работает у блоков и некоторых вспомогательных объектов.",
      "La coordinata X del punto minimo del riquadro di delimitazione in cui si inserisce l'oggetto. \r\n" +
        "Nel sistema di coordinate mondiali WCS o nel sistema di coordinate del blocco proprietario. \r\n" +
        "Non funziona per blocchi e alcuni oggetti ausiliari.",
      "Die X-Koordinate des kleinsten Punkts des Begrenzungsrahmens, in den das Objekt passt. \r\n" +
        "Im WCS-Weltkoordinatensystem oder Eigentümerblock-Koordinatensystem. \r\n" +
        "Funktioniert nicht für Blöcke und einige Hilfsobjekte.",
      "对象适合的边界框最小点的 X 坐标。 \r\n" +
         "在 WCS 世界坐标系或所有者块坐标系中。\r\n" +
         "不适用于块和一些辅助对象。",
      "La coordenada X del punto mínimo del cuadro delimitador en el que cabe el objeto. \r\n" +
        "En el sistema de coordenadas mundial WCS o sistema de coordenadas del bloque propietario. \r\n" +
        "No funciona para bloques y algunos objetos auxiliares.",
      "La coordonnée X du point minimum de la boîte englobante dans laquelle l'objet s'insère. \r\n" +
        "Dans le système de coordonnées mondial WCS ou le système de coordonnées du bloc propriétaire. \r\n" +
        "Ne fonctionne pas pour les blocs et certains objets auxiliaires.",
      "Nesnenin sığdığı sınırlayıcı kutunun minimum noktasının X koordinatı. \r\n" +
        "WCS dünya koordinat sisteminde veya sahip blok koordinat sisteminde. \r\n" +
        "Bloklar ve bazı yardımcı nesneler için çalışmaz."};

    public static readonly string[] MinExtentsY = {
      "Minimum point of extents Y",
      "Минимальная точка габаритов Y",
      "Punto minimo delle dimensioni Y",
      "Mindestpunkt der Abmessungen Y",
      "范围 Y 的最小点",
      "Punto mínimo de extensión Y",
      "Point minimum d'étendue Y",
      "Kapsam Y'nin minimum noktası"};

    public static readonly string[] MinExtentsYTip = {
      "The Y-coordinate of the minimum point of the bounding box into which the object fits. \r\n" +
        "In WCS world coordinate system or owner block coordinate system. \r\n" +
        "Does not work for blocks and some auxiliary objects.",
      "Координата Y минимальной точки габаритного бокса, в который влезает объект. \r\n" +
        "В мировой системе координат WCS или системе координат блока-владельца. \r\n" +
        "Не работает у блоков и некоторых вспомогательных объектов.",
      "La coordinata Y del punto minimo del riquadro di delimitazione in cui si inserisce l'oggetto. \r\n" +
        "Nel sistema di coordinate mondiali WCS o nel sistema di coordinate del blocco proprietario. \r\n" +
        "Non funziona per blocchi e alcuni oggetti ausiliari.",
      "Die Y-Koordinate des kleinsten Punkts des Begrenzungsrahmens, in den das Objekt passt. \r\n" +
        "Im WCS-Weltkoordinatensystem oder Eigentümerblock-Koordinatensystem. \r\n" +
        "Funktioniert nicht für Blöcke und einige Hilfsobjekte.",
      "对象适合的边界框最小点的 Y 坐标。 \r\n" +
         "在 WCS 世界坐标系或所有者块坐标系中。\r\n" +
         "不适用于块和一些辅助对象。",
      "La coordenada Y del punto mínimo del cuadro delimitador en el que cabe el objeto. \r\n" +
        "En el sistema de coordenadas mundial WCS o sistema de coordenadas del bloque propietario. \r\n" +
        "No funciona para bloques y algunos objetos auxiliares.",
      "La coordonnée Y du point minimum de la boîte englobante dans laquelle l'objet s'insère. \r\n" +
        "Dans le système de coordonnées mondial WCS ou le système de coordonnées du bloc propriétaire. \r\n" +
        "Ne fonctionne pas pour les blocs et certains objets auxiliaires.",
      "Nesnenin sığdığı sınırlayıcı kutunun minimum noktasının Y koordinatı. \r\n" +
        "WCS dünya koordinat sisteminde veya sahip blok koordinat sisteminde. \r\n" +
        "Bloklar ve bazı yardımcı nesneler için çalışmaz."};

    public static readonly string[] MinExtentsZ = {
      "Minimum point of extents Z",
      "Минимальная точка габаритов Z",
      "Punto minimo delle dimensioni Z",
      "Mindestpunkt der Abmessungen Z",
      "范围 Z 的最小点",
      "Punto mínimo de extensión Z",
      "Point minimum d'étendue Z",
      "Kapsam Z'nin minimum noktası"};

    public static readonly string[] MinExtentsZTip = {
      "The Z-coordinate of the minimum point of the bounding box into which the object fits. \r\n" +
        "In WCS world coordinate system or owner block coordinate system. \r\n" +
        "Does not work for blocks and some auxiliary objects.",
      "Координата Z минимальной точки габаритного бокса, в который влезает объект. \r\n" +
        "В мировой системе координат WCS или системе координат блока-владельца. \r\n" +
        "Не работает у блоков и некоторых вспомогательных объектов.",
      "La coordinata Z del punto minimo del riquadro di delimitazione in cui si inserisce l'oggetto. \r\n" +
        "Nel sistema di coordinate mondiali WCS o nel sistema di coordinate del blocco proprietario. \r\n" +
        "Non funziona per blocchi e alcuni oggetti ausiliari.",
      "Die Z-Koordinate des kleinsten Punkts des Begrenzungsrahmens, in den das Objekt passt. \r\n" +
        "Im WCS-Weltkoordinatensystem oder Eigentümerblock-Koordinatensystem. \r\n" +
        "Funktioniert nicht für Blöcke und einige Hilfsobjekte.",
      "对象适合的边界框最小点的 Z 坐标。 \r\n" +
         "在 WCS 世界坐标系或所有者块坐标系中。\r\n" +
         "不适用于块和一些辅助对象。",
      "La coordenada Z del punto mínimo del cuadro delimitador en el que cabe el objeto. \r\n" +
        "En el sistema de coordenadas mundial WCS o sistema de coordenadas del bloque propietario. \r\n" +
        "No funciona para bloques y algunos objetos auxiliares.",
      "La coordonnée Z du point minimum de la boîte englobante dans laquelle l'objet s'insère. \r\n" +
        "Dans le système de coordonnées mondial WCS ou le système de coordonnées du bloc propriétaire. \r\n" +
        "Ne fonctionne pas pour les blocs et certains objets auxiliaires.",
      "Nesnenin sığdığı sınırlayıcı kutunun minimum noktasının Z koordinatı. \r\n" +
        "WCS dünya koordinat sisteminde veya sahip blok koordinat sisteminde. \r\n" +
        "Bloklar ve bazı yardımcı nesneler için çalışmaz."};

    public static readonly string[] MaxExtentsX = {
      "Maximum point of extents X",
      "Максимальная точка габаритов X",
      "Punto massimo delle dimensioni X",
      "Maximaler Punkt der Abmessungen X",
      "范围 X 的最大点",
      "Punto máximo de extensión X",
      "Point maximum d'étendue X",
      "Kapsam X'in maksimum noktası"};

    public static readonly string[] MaxExtentsXTip = {
      "The X coordinates of the maximum point of the bounding box into which the object fits. \r\n" +
        "In WCS world coordinate system or owner block coordinate system. \r\n" +
        "Does not work for blocks and some auxiliary objects.",
      "Координаты X максимальной точки габаритного бокса, в который влезает объект. \r\n" +
        "В мировой системе координат WCS или системе координат блока-владельца. \r\n" +
        "Не работает у блоков и некоторых вспомогательных объектов.",
      "Le coordinate X del punto massimo del riquadro di delimitazione in cui si inserisce l'oggetto. \r\n" +
        "Nel sistema di coordinate mondiali WCS o nel sistema di coordinate del blocco proprietario. \r\n" +
        "Non funziona per blocchi e alcuni oggetti ausiliari.",
      "Die X-Koordinaten des höchsten Punkts des Begrenzungsrahmens, in den das Objekt passt. \r\n" +
        "Im WCS-Weltkoordinatensystem oder Eigentümerblock-Koordinatensystem. \r\n" +
        "Funktioniert nicht für Blöcke und einige Hilfsobjekte.",
      "对象适合的边界框最大点的 X 坐标。 \r\n" +
         "在 WCS 世界坐标系或所有者块坐标系中。\r\n" +
         "不适用于块和一些辅助对象。",
      "Las coordenadas X del punto máximo del cuadro delimitador en el que cabe el objeto. \r\n" +
        "En el sistema de coordenadas mundial WCS o sistema de coordenadas del bloque propietario. \r\n" +
        "No funciona para bloques y algunos objetos auxiliares.",
      "Les coordonnées X du point maximum de la boîte englobante dans laquelle l'objet s'insère. \r\n" +
        "Dans le système de coordonnées mondial WCS ou le système de coordonnées du bloc propriétaire. \r\n" +
        "Ne fonctionne pas pour les blocs et certains objets auxiliaires.",
      "Nesnenin sığdığı sınırlayıcı kutunun maksimum noktasının X koordinatları. \r\n" +
        "WCS dünya koordinat sisteminde veya sahip blok koordinat sisteminde. \r\n" +
        "Bloklar ve bazı yardımcı nesneler için çalışmaz."};

    public static readonly string[] MaxExtentsY = {
      "Maximum point of extents Y",
      "Максимальная точка габаритов Y",
      "Punto massimo delle dimensioni Y",
      "Maximaler Punkt der Abmessungen Y",
      "范围 Y 的最大点",
      "Punto máximo de extensión Y",
      "Point maximum d'étendue Y",
      "Kapsam Y'nin maksimum noktası"};

    public static readonly string[] MaxExtentsYTip = {
      "The Y coordinates of the maximum point of the bounding box into which the object fits. \r\n" +
        "In WCS world coordinate system or owner block coordinate system. \r\n" +
        "Does not work for blocks and some auxiliary objects.",
      "Координаты Y максимальной точки габаритного бокса, в который влезает объект. \r\n" +
        "В мировой системе координат WCS или системе координат блока-владельца. \r\n" +
        "Не работает у блоков и некоторых вспомогательных объектов.",
      "Le coordinate Y del punto massimo del riquadro di delimitazione in cui si inserisce l'oggetto. \r\n" +
        "Nel sistema di coordinate mondiali WCS o nel sistema di coordinate del blocco proprietario. \r\n" +
        "Non funziona per blocchi e alcuni oggetti ausiliari.",
      "Die Y-Koordinaten des höchsten Punkts des Begrenzungsrahmens, in den das Objekt passt. \r\n" +
        "Im WCS-Weltkoordinatensystem oder Eigentümerblock-Koordinatensystem. \r\n" +
        "Funktioniert nicht für Blöcke und einige Hilfsobjekte.",
      "对象适合的边界框最大点的 Y 坐标。 \r\n" +
         "在 WCS 世界坐标系或所有者块坐标系中。\r\n" +
         "不适用于块和一些辅助对象。",
      "Las coordenadas Y del punto máximo del cuadro delimitador en el que cabe el objeto. \r\n" +
        "En el sistema de coordenadas mundial WCS o sistema de coordenadas del bloque propietario. \r\n" +
        "No funciona para bloques y algunos objetos auxiliares.",
      "Les coordonnées Y du point maximum de la boîte englobante dans laquelle l'objet s'insère. \r\n" +
        "Dans le système de coordonnées mondial WCS ou le système de coordonnées du bloc propriétaire. \r\n" +
        "Ne fonctionne pas pour les blocs et certains objets auxiliaires.",
      "Nesnenin sığdığı sınırlayıcı kutunun maksimum noktasının Y koordinatları. \r\n" +
        "WCS dünya koordinat sisteminde veya sahip blok koordinat sisteminde. \r\n" +
        "Bloklar ve bazı yardımcı nesneler için çalışmaz."};

    public static readonly string[] MaxExtentsZ = {
      "Maximum point of extents Z",
      "Максимальная точка габаритов Z",
      "Punto massimo delle dimensioni Z",
      "Maximaler Punkt der Abmessungen Z",
      "范围 Z 的最大点",
      "Punto máximo de extensión Z",
      "Point maximum d'étendue Z",
      "Kapsam Z'nin maksimum noktası"};

    public static readonly string[] MaxExtentsZTip = {
      "The Z coordinates of the maximum point of the bounding box into which the object fits. \r\n" +
        "In WCS world coordinate system or owner block coordinate system. \r\n" +
        "Does not work for blocks and some auxiliary objects.",
      "Координаты Z максимальной точки габаритного бокса, в который влезает объект. \r\n" +
        "В мировой системе координат WCS или системе координат блока-владельца. \r\n" +
        "Не работает у блоков и некоторых вспомогательных объектов.",
      "Le coordinate z del punto massimo del riquadro di delimitazione in cui si inserisce l'oggetto. \r\n" +
        "Nel sistema di coordinate mondiali WCS o nel sistema di coordinate del blocco proprietario. \r\n" +
        "Non funziona per blocchi e alcuni oggetti ausiliari.",
      "Die Z-Koordinaten des höchsten Punkts des Begrenzungsrahmens, in den das Objekt passt. \r\n" +
        "Im WCS-Weltkoordinatensystem oder Eigentümerblock-Koordinatensystem. \r\n" +
        "Funktioniert nicht für Blöcke und einige Hilfsobjekte.",
      "对象适合的边界框最大点的 Z 坐标。 \r\n" +
         "在 WCS 世界坐标系或所有者块坐标系中。\r\n" +
         "不适用于块和一些辅助对象。",
      "Las coordenadas Z del punto máximo del cuadro delimitador en el que cabe el objeto. \r\n" +
        "En el sistema de coordenadas mundial WCS o sistema de coordenadas del bloque propietario. \r\n" +
        "No funciona para bloques y algunos objetos auxiliares.",
      "Les coordonnées Z du point maximum de la boîte englobante dans laquelle l'objet s'insère. \r\n" +
        "Dans le système de coordonnées mondial WCS ou le système de coordonnées du bloc propriétaire. \r\n" +
        "Ne fonctionne pas pour les blocs et certains objets auxiliaires.",
      "Nesnenin sığdığı sınırlayıcı kutunun maksimum noktasının Z koordinatları. \r\n" +
        "WCS dünya koordinat sisteminde veya sahip blok koordinat sisteminde. \r\n" +
        "Bloklar ve bazı yardımcı nesneler için çalışmaz."};

    public static readonly string[] Perimeter = {
      "Perimeter",
      "Периметр",
      "Perimetro",
      "Umfang",
      "周长",
      "Perímetro",
      "Périmètre",
      "Çevre"};

    public static readonly string[] PerimeterTip = {
      "The length of the perimeter of the front side of the solid or the length of the line. \r\n" +
        "In a millimeter drawing, the perimeter will be converted to meters.",
      "Длина периметра фасадной стороны солида или длина линии.\r\n" +
        " В миллиметровом чертеже периметр будет пересчитан в метры.",
      "La lunghezza del perimetro del lato anteriore del solido o la lunghezza della linea. \r\n" +
        "In un disegno millimetrico, il perimetro sarà convertito in metri.",
      "Die Länge des Umfangs der Vorderseite des Volumenkörpers oder die Länge der Linie. \r\n" +
        "In einer Millimeterzeichnung wird der Umfang in Meter umgerechnet.",
      "实体正面的周长或线的长度。 \r\n" +
         "在毫米单位图形中，周长将转换为米。",
      "La longitud del perímetro del lado frontal del sólido o la longitud de la línea. \r\n" +
        "En un dibujo milimétrico, el perímetro se convertirá a metros.",
      "La longueur du périmètre du côté avant du solide ou la longueur de la ligne. \r\n" +
        "Dans un dessin en millimètres, le périmètre sera converti en mètres.",
      "Katının ön tarafının çevresinin uzunluğu veya çizginin uzunluğu. \r\n" +
        "Milimetre çizimde, çevre metreye dönüştürülecektir."};

    //public static readonly string[] Extents = { "Extents", "Габарит", "Dimensioni", "Maße" };


    // ==========================================================================================================
    // Arc Circle
    // =====================================================================================================

    public static readonly string[] Arc = {
      "Arc",
      "Дуга",
      "Arco",
      "Bogen",
      "弧",
      "Arco",
      "Arc",
      "Yay"};

    public static readonly string[] Circle = {
      "Circle",
      "Окружность",
      "Cerchio",
      "Kreis",
      "圆",
      "Círculo",
      "Cercle",
      "Daire"};

    public static readonly string[] Circles = {
      "Circles",
      "Окружности",
      "Cerchi",
      "Kreise",
      "圆圈",
      "Círculos",
      "Cercles",
      "Daireler"};

    public static readonly string[] Angle = {
      "Angle",
      "Угол",
      "Angolo",
      "Winkel",
      "角度",
      "Ángulo",
      "Angle",
      "Açı"};

    public static readonly string[] Diameter = {
      "Diameter",
      "Диаметр",
      "Diametro",
      "Durchmesser",
      "直径",
      "Diámetro",
      "Diamètre",
      "Çap"};

    public static readonly string[] Radius = {
      "Radius",
      "Радиус",
      "Raggio",
      "Radius",
      "半径",
      "Radio",
      "Rayon",
      "Yarıçap"};

    // ================================================================================================
    // Attribute ======================================================================================

    public static readonly string[] Attribute = {
      "Attribute",
      "Атрибут",
      "Attributo",
      "Attribut",
      "属性",
      "Atributo",
      "Attribut",
      "Öznitelik"};

    public static readonly string[] Attributes = {
      "Attributes",
      "Атрибуты",
      "Attributo",
      "Attribut",
      "属性",
      "Atributos",
      "Attributs",
      "Öznitelikler"};

    public static readonly string[] Constant = {
      "Constant",
      "Константный",
      "Costante",
      "Konstante",
      "持续的",
      "Constante",
      "Constante",
      "Sabit"};

    public static readonly string[] ConstantTip = {
      "The attribute is stored only in the block definition, it is not present in block references.\r\n" +
        "The value of the attribute is set at creation and is no longer mutable.",
      "Атрибут хранится только в определении блока, его нет у ссылок на блок.\r\n" +
        "Значение атрибута задано при создании. Менять его у разных ссылок нельзя.",
      "L'attributo è memorizzato solo nella definizione di blocco, non è presente nei riferimenti di blocco.\r\n" +
        "Il valore dell'attributo è impostato al momento della creazione e non è più modificabile.",
      "Das Attribut wird nur in der Blockdefinition gespeichert, es ist nicht in Blockreferenzen vorhanden.\r\n" +
        "Der Wert des Attributs wird bei der Erstellung festgelegt und ist nicht mehr änderbar.",
      "该属性仅存储在块定义中，不存在于块引用中。\r\n" +
         "属性的值是在创建时设置的，不再是可变的。",
      "El atributo se almacena solo en la definición del bloque, no está presente en las referencias de bloque.\r\n" +
        "El valor del atributo se establece en la creación y ya no es mutable.",
      "L'attribut est stocké uniquement dans la définition de bloc, il n'est pas présent dans les références de bloc.\r\n" +
        "La valeur de l'attribut est définie lors de la création et n'est plus modifiable.",
      "Öznitelik yalnızca blok tanımında saklanır, blok referanslarında bulunmaz.\r\n" +
        "Özniteliğin değeri oluşturulurken ayarlanır ve artık değiştirilemez."};

    public static readonly string[] Invisible = {
      "Invisible",
      "Невидимый",
      "Invisibile",
      "Unsichtbar",
      "不可见",
      "Invisible",
      "Invisible",
      "Görünmez"};

    public static readonly string[] InvisibleTip = {
      "The attribute is hidden From view in the drawing,\r\n" +
        "is intended only for storing information for later retrieval of data.",
      "Атрибут скрыт от просмотра в чертеже,\r\n" +
        "предназначен только для хранения информации для последующего извлечения данных.",
      "L'attributo è nascosto alla vista nel disegno,\r\n" +
        "è inteso solo per la memorizzazione di informazioni per il successivo recupero dei dati.",
      "Das Attribut ist in der Zeichnung nicht sichtbar,\r\n" +
        "ist nur zum Speichern von Informationen zum späteren Abrufen von Daten bestimmt.",
      "该属性在绘图中被隐藏，\r\n" +
         "仅用于存储信息以供以后检索数据。",
      "El atributo está oculto en el dibujo,\r\n" +
        "está destinado solo para almacenar información para la recuperación posterior de datos.",
      "L'attribut est masqué dans le dessin,\r\n" +
        "il est destiné uniquement au stockage d'informations pour la récupération ultérieure des données.",
      "Öznitelik çizimde görünümden gizlenmiştir,\r\n" +
        "yalnızca verilerin daha sonra alınması için bilgi depolamaya yöneliktir."};

    // ==========================================================================================================
    // Block
    // ==========================================================================================================

    public static readonly string[] Block = {
      "Block",
      "Блок",
      "Blocco",
      "Block",
      "块",
      "Bloque",
      "Bloc",
      "Blok"};

    public static readonly string[] Blocks = {
      "Blocks",
      "Блоки",
      "Blocchi",
      "Mehrere Block",
      "块",
      "Bloques",
      "Blocs",
      "Bloklar"};

    public static readonly string[] BlockDefinitions = {
      "Block definitions",
      "Определения блоков",
      "Definizioni di blocco",
      "Blockdefinitionen",
      "块定义",
      "Definiciones de bloques",
      "Définitions de blocs",
      "Blok tanımları"};

    public static readonly string[] BlockOwner = {
      "Block Owner",
      "Блок-владелец",
      "Blocca proprietario",
      "Blockbesitzer",
      "区块拥有者",
      "Propietario del bloque",
      "Propriétaire du bloc",
      "Blok sahibi"};

    public static readonly string[] Array = {
      "Array",
      "Массив",
      "Serie",
      "Anordnung",
      "阵列",
      "Matriz",
      "Réseau",
      "Dizi"};

    public static readonly string[] Arrays = {
      "Arrays",
      "Массивы",
      "Serie",
      "Anordnung",
      "阵列",
      "Matrices",
      "Réseaux",
      "Diziler"};

    public static readonly string[] Assembly = {
      "Assembly",
      "Сборка",
      "Assemblee",
      "Montage",
      "集会",
      "Ensamblaje",
      "Assemblage",
      "Montaj"};

    public static readonly string[] IsAssembly = {
      "Assembly",
      "Сборка",
      "Assemblee",
      "Montage",
      "集会",
      "Ensamblaje",
      "Assemblage",
      "Montaj"};

    public static readonly string[] Assemblies = {
      "Assemblies",
      "Сборки",
      "Assemblea",
      "Montage",
      "装配体",
      "Ensamblajes",
      "Assemblages",
      "Montajlar"};

    public static readonly string[] IsProduct = {
      "Product",
      "Изделие",
      "Prodotto",
      "Produkt",
      "产品",
      "Producto",
      "Produit",
      "Ürün"};

    public static readonly string[] BlockInstance = {
      "Block Instance",
      "Экземпляр блока",
      "Istanza di blocco",
      "Blockinstanz",
      "块实例",
      "Instancia de bloque",
      "Instance de bloc",
      "Blok örneği"};

    public static readonly string[] BlockInstances = {
      "Block Instances",
      "Экземпляры блока",
      "Istanze di blocco",
      "Instanzen von Block",
      "块的实例",
      "Instancias de bloque",
      "Instances de bloc",
      "Blok örnekleri"};

    public static readonly string[] IsAssemblyTip = {
      "The block will be used as an assembly. AVC programs will search it for parts and other assemblies. \r\n" +
        "However, the block itself does not need to be written to the product or procurement table. \r\n" +
        "By default, all exploding blocks are considered assemblies. \r\n" +
        "You can mark any block as an assembly, and the program will save this setting in the constant 'Use' attribute.",
      "Блок будет использоваться как сборка. Программы AVC будут искать в нем детали и другие сборки. \r\n" +
        "Но в таблицу изделий или закупок сам блок записывать не надо. \r\n" +
        "По-умолчанию все взрываемые блоки считаются сборками. \r\n" +
        "Вы можете пометить любой блок как сборку, и программа сохранит эту настройку в константном атрибуте Use.",
      "Il blocco sarà usato come un assemblaggio. I programmi AVC lo cercheranno per parti e altri assemblaggi. \r\n" +
        "Tuttavia, il blocco stesso non deve essere scritto nella tabella dei prodotti o degli acquisti. \r\n" +
        "Per impostazione predefinita, tutti i blocchi esplodibili sono considerati assemblaggi. \r\n" +
        "Puoi contrassegnare qualsiasi blocco come un assemblaggio e il programma salverà questa impostazione nell'attributo costante 'Use'.",
      "Der Block wird als Baugruppe verwendet. AVC-Programme suchen darin nach Teilen und anderen Baugruppen. \r\n" +
        "Der Block selbst muss jedoch nicht in die Produkt- oder Einkaufstabelle geschrieben werden. \r\n" +
        "Standardmäßig werden alle explodierbaren Blöcke als Baugruppen betrachtet. \r\n" +
        "Sie können jeden Block als Baugruppe markieren, und das Programm speichert diese Einstellung im konstanten Attribut 'Use'.",
      "该块将用作组件。 AVC 程序将搜索其中的零件和其他组件。 \r\n" +
         "但是，块本身不需要写入产品或采购表中。 \r\n" +
         "默认情况下，所有可爆炸的块都被视为组件。 \r\n" +
         "您可以将任何块标记为组件，程序将把此设置保存在常量属性“Use”中。",
      "El bloque se usará como un ensamblaje. Los programas AVC lo buscarán para partes y otros ensamblajes. \r\n" +
        "Sin embargo, el bloque en sí no necesita ser escrito en la tabla de productos o compras. \r\n" +
        "De forma predeterminada, todos los bloques explotables se consideran ensamblajes. \r\n" +
        "Puede marcar cualquier bloque como un ensamblaje y el programa guardará esta configuración en el atributo constante 'Use'.",
      "Le bloc sera utilisé comme un assemblage. Les programmes AVC le rechercheront pour les pièces et les autres assemblages. \r\n" +
        "Cependant, le bloc lui-même n'a pas besoin d'être écrit dans la table des produits ou des achats. \r\n" +
        "Par défaut, tous les blocs explosables sont considérés comme des assemblages. \r\n" +
        "Vous pouvez marquer n'importe quel bloc comme un assemblage et le programme enregistrera ce paramètre dans l'attribut constant 'Use'.",
      "Blok bir montaj olarak kullanılacaktır. AVC programları, parçalar ve diğer montajlar için onu arayacaktır. \r\n" +
        "Ancak, blokun kendisi ürün veya satın alma tablosuna yazılmasına gerek yoktur. \r\n" +
        "Varsayılan olarak, tüm patlayıcı bloklar montaj olarak kabul edilir. \r\n" +
        "Herhangi bir bloğu montaj olarak işaretleyebilirsiniz ve program bu ayarı 'Use' sabit özniteliğinde saklayacaktır."};

    public static readonly string[] IsProductTip = {
      "The block will be used as a Product, for accounting in product, parts, or procurement tables. \r\n" +
        "But the contents of this block are irrelevant; there is no need to extract nested blocks and parts. \r\n" +
        "By default, all blocks that are prohibited from being exploded are considered Products. \r\n" +
        "But you can mark any block as a Product, and the program will save this setting in the 'Use' constant attribute.",
      "Блок будет использоваться как Изделие, для учета в таблицах изделий, деталей или закупок. \r\n" +
        "Но содержимое этого блока не имеет значения, извлекать вложенные блоки и детали не надо. \r\n" +
        "По-умолчанию изделиями считаются все блоки, которые запрещено взрывать. \r\n" +
        "Но вы можете пометить любой блок как изделие, и программа сохранит эту настройку в константном атрибуте 'Use'.",
      "Il blocco sarà usato come un Prodotto, per la contabilizzazione in tabelle di prodotti, parti o acquisti. \r\n" +
        "Ma il contenuto di questo blocco è irrilevante, non è necessario estrarre blocchi e parti nidificati. \r\n" +
        "Per impostazione predefinita, tutti i blocchi a cui è vietato esplodere sono considerati Prodotti. \r\n" +
        "Ma puoi contrassegnare qualsiasi blocco come Prodotto e il programma salverà questa impostazione nell'attributo costante 'Use'.",
      "Der Block wird als Produkt verwendet, für die Buchhaltung in Produkt-, Teile- oder Einkaufstabellen. \r\n" +
        "Aber der Inhalt dieses Blocks ist irrelevant, es ist nicht notwendig, verschachtelte Blöcke und Teile zu extrahieren. \r\n" +
        "Standardmäßig werden alle Blöcke, die nicht explodiert werden dürfen, als Produkte betrachtet. \r\n" +
        "Aber Sie können jeden Block als Produkt markieren und das Programm speichert diese Einstellung im konstanten Attribut 'Use'.",
      "该块将用作产品，用于在产品、零件或采购表中进行会计处理。 \r\n" +
         "但这个块的内容无关紧要，不需要提取嵌套的块和零件。 \r\n" +
         "默认情况下，所有禁止爆炸的块都被视为产品。 \r\n" +
         "但您可以将任何块标记为产品，程序将把此设置保存在“Use”常量属性中。",
      "El bloque se usará como un Producto, para la contabilidad en tablas de productos, partes o compras. \r\n" +
        "Pero el contenido de este bloque es irrelevante, no es necesario extraer bloques y partes anidados. \r\n" +
        "De forma predeterminada, todos los bloques a los que se prohíbe explotar se consideran Productos. \r\n" +
        "Pero puede marcar cualquier bloque como un Producto y el programa guardará esta configuración en el atributo constante 'Use'.",
      "Le bloc sera utilisé comme un Produit, pour la comptabilité dans les tableaux de produits, pièces ou achats. \r\n" +
        "Mais le contenu de ce bloc est sans importance, il n'est pas nécessaire d'extraire les blocs et les pièces imbriqués. \r\n" +
        "Par défaut, tous les blocs auxquels il est interdit d'exploser sont considérés comme des Produits. \r\n" +
        "Mais vous pouvez marquer n'importe quel bloc comme un Produit et le programme enregistrera ce paramètre dans l'attribut constant 'Use'.",
      "Blok, ürün, parçalar veya satın alma tablolarında muhasebe için bir Ürün olarak kullanılacaktır. \r\n" +
        "Ancak, bu bloğun içeriği önemsizdir, iç içe geçmiş blokları ve parçaları çıkarmak gerekli değildir. \r\n" +
        "Varsayılan olarak, patlaması yasak olan tüm bloklar Ürün olarak kabul edilir. \r\n" +
        "Ancak, herhangi bir bloğu Ürün olarak işaretleyebilirsiniz ve program bu ayarı 'Use' sabit özniteliğinde saklayacaktır."};

    public static readonly string[] BlockNameTip = {
      "Name of selected block.\r\n" +
        "The name must be unique.\r\n" +
        "The following characters are not allowed in names\r\n" +
        ";,=\\|/:*?`\"<>",
      "Имя выбранного блока.\r\n" +
        "Имя должно быть уникальным в чертеже.\r\n" +
        "Следующие символы недопустимы в именах блоков:\r\n" +
        ";,=\\|/:*?`\"<>",
      "Nome del blocco selezionato.\r\n" +
        "Il nome deve essere univoco.\r\n" +
        "I seguenti caratteri non sono ammessi nei nomi\r\n" +
        ";,=\\|/:*?`\"<>",
      "Name des ausgewählten Blocks.\r\n" +
        "Der Name muss eindeutig sein.\r\n" +
        "Die folgenden Zeichen sind in Namen nicht erlaubt\r\n" +
        ";,=\\|/:*?`\"<>",
      "所选块的名称。\r\n" +
         "名称必须是唯一的。\r\n" +
         "名称中不允许出现以下字符\r\n" +
         ";,=\\|/:*?`\"<>",
      "Nombre del bloque seleccionado.\r\n" +
        "El nombre debe ser único.\r\n" +
        "Los siguientes caracteres no están permitidos en los nombres\r\n" +
        ";,=\\|/:*?`\"<>",
      "Nom du bloc sélectionné.\r\n" +
        "Le nom doit être unique.\r\n" +
        "Les caractères suivants ne sont pas autorisés dans les noms\r\n" +
        ";,=\\|/:*?`\"<>",
      "Seçilen bloğun adı.\r\n" +
        "Ad benzersiz olmalıdır.\r\n" +
        "Adlarda aşağıdaki karakterlere izin verilmez\r\n" +
        ";,=\\|/:*?`\"<>"};

    public static readonly string[] BlockEditor = {
      "Block Editor",
      "Редактор блоков",
      "Editor di blocchi",
      "Blockeditor",
      "块编辑器",
      "Editor de bloques",
      "Éditeur de blocs",
      "Blok düzenleyici"};

    public static readonly string[] Annotative = {
      "Annotative",
      "Аннотативный",
      "Annotativo",
      "Anmerkung",
      "注释性的",
      "Anotativo",
      "Annotatif",
      "Açıklayıcı"};

    public static readonly string[] AnnotativeTip = {
      "The block is annotative, that is, it is some kind of symbol, icon, label, and not an object of the real world.\r\n"+
         "In model space, such blocks can be automatically scaled depending on the print settings.\r\n" +
         "AVC programs ignore such blocks, do not consider them as assemblies or products.",
      "Блок аннотативный, то есть это какое-то условное обозначение, значок, метка, а не предмет реального мира.\r\n" +
        "В пространстве модели, такие блоки могут автоматически масштабироваться в зависимости от настроек печати.\r\n" +
        "Программы AVC игнорирую такие блоки, не считают их ни сборками, ни изделиями.",
      "Il blocco è annotativo, cioè è una sorta di simbolo, icona, etichetta e non un oggetto del mondo reale.\r\n" +
        "Nello spazio modello, tali blocchi possono essere ridimensionati automaticamente \r\n" +
        "a seconda delle impostazioni di stampa.\r\n" +
        "I programmi AVC ignorano tali blocchi, non li considerano come assemblaggi o articoli acquistati.",
      "Der Block ist annotativ, das heißt, er ist eine Art Symbol, Icon, Label und kein Objekt der realen Welt.\r\n" +
         "Im Modellbereich können solche Blöcke je nach Druckeinstellungen automatisch skaliert werden.\r\n" +
         "AVC-Programme ignorieren solche Blöcke, betrachten sie nicht als Baugruppen oder gekaufte Artikel.",
      "块是注释性的，即它是某种符号、图标、标签，而不是现实世界的对象。\r\n" +
         "在模型空间中，这些块可以根据打印设置自动缩放。\r\n" +
         "AVC 程序会忽略此类块，不会将它们视为程序集或购买的物品。",
      "El bloque es anotativo, es decir, es algún tipo de símbolo, icono, etiqueta, y no un objeto del mundo real.\r\n" +
         "En el espacio modelo, tales bloques se pueden escalar automáticamente según la configuración de impresión.\r\n" +
         "Los programas AVC ignoran tales bloques, no los consideran como ensamblajes o artículos comprados.",
      "Le bloc est annotatif, c'est-à-dire qu'il s'agit d'une sorte de symbole, d'icône, d'étiquette, et non d'un objet du monde réel.\r\n" +
         "Dans l'espace modèle, ces blocs peuvent être automatiquement mis à l'échelle en fonction des paramètres d'impression.\r\n" +
         "Les programmes AVC ignorent ces blocs, ne les considèrent pas comme des assemblages ou des articles achetés.",
      "Blok açıklayıcıdır, yani bir tür sembol, simge, etiket olup gerçek dünyanın bir nesnesi değildir.\r\n" +
         "Model uzayında, bu tür bloklar yazdırma ayarlarına bağlı olarak otomatik olarak ölçeklendirilebilir.\r\n" +
         "AVC programları bu tür blokları görmezden gelir, bunları montaj veya satın alınan öğeler olarak kabul etmez."};

    public static readonly string[] Explodable = {
      "Explodable",
      "Взрываемый",
      "Consenti Esplodi",
      "Explodieren zulassen",
      "可分解的",
      "Explotable",
      "Explosable",
      "Patlatılabilir"};

    public static readonly string[] ExplodableTip = {
      "This block can be exploded into separate parts.\r\n" +
        "In AVC programs, such blocks are considered as assemblies, \r\n" +
        "and you can work with parts inside such blocks.\r\n" +
        "If the block is non-explosive, then AVC programs treat it as a product \r\n" +
        "and do not attempt to work with the parts inside it.",
      "Данный блок можно взорвать на отдельные детали.\r\n" +
        "В программах AVC такие блоки считаются сборками и можно работать с деталями внутри таких блоков.\r\n" +
        "Если блок невзрываемый, то программы AVC считают его изделием \r\n" +
        "и не пытаются работать с деталями внутри него.",
      "Questo blocco può essere esploso in parti separate.\r\n" +
        "Nei programmi AVC, tali blocchi sono considerati come assiemi \r\n" +
        "e puoi lavorare con parti all'interno di tali blocchi.\r\n" +
        "Se il blocco non è esplosivo, i programmi AVC lo trattano come un prodotto acquistato \r\n" +
        "e non tentano di lavorare con le parti al suo interno.",
      "Dieser Block kann in einzelne Teile zerlegt werden.\r\n" +
        "In AVC-Programmen werden solche Blöcke als Baugruppen betrachtet, \r\n" +
        "und Sie können mit Teilen in solchen Blöcken arbeiten.\r\n" +
        "Wenn der Block nicht explosiv ist, behandeln AVC-Programme ihn wie ein gekauftes Produkt \r\n" +
        "und versuchen nicht, mit den darin enthaltenen Teilen zu arbeiten.",
      "这个块可以分解成单独的零件。\r\n" +
         "在 AVC 程序中，此类块被视为组件，您可以在此类块内处理零件。\r\n" +
         "如果块是非爆炸性的，那么 AVC 程序会将其视为购买的产品，并且不会尝试使用其中的零件。",
      "Este bloque se puede descomponer en partes separadas.\r\n" +
        "En los programas AVC, tales bloques se consideran como ensamblajes, \r\n" +
        "y puede trabajar con piezas dentro de tales bloques.\r\n" +
         "Si el bloque no es explosivo, los programas AVC lo tratan como un producto comprado \r\n" +
        "y no intentan trabajar con las piezas dentro de él.",
      "Ce bloc peut être éclaté en parties séparées.\r\n" +
        "Dans les programmes AVC, ces blocs sont considérés comme des assemblages, \r\n" +
        "et vous pouvez travailler avec des pièces à l'intérieur de ces blocs.\r\n" +
         "Si le bloc n'est pas explosif, les programmes AVC le traitent comme un produit acheté \r\n" +
        "et ne tentent pas de travailler avec les pièces à l'intérieur.",
      "Bu blok ayrı parçalara ayrılabilir.\r\n" +
        "AVC programlarında, bu tür bloklar montaj olarak kabul edilir, \r\n" +
        "ve bu tür blokların içindeki parçalarla çalışabilirsiniz.\r\n" +
         "Blok patlayıcı değilse, AVC programları onu satın alınan bir ürün olarak değerlendirir \r\n" +
        "ve içindeki parçalarla çalışmayı denemez."};

    public static readonly string[] NonExplodable = {
      "Prohibit exploding",
      "Не взрываемый",
      "Proibire l'esplosione",
      "Explodieren verbieten",
      "非爆炸性",
      "Prohibir la explosión",
      "Interdire l'explosion",
      "Patlatmayı yasakla"};

    public static readonly string[] Units = {
      "Units",
      "Единицы",
      "Unità",
      "Einheiten",
      "单位",
      "Unidades",
      "Unités",
      "Birimler"};

    public static readonly string[] UnitsTip = {
      "It is important to correctly set up drawing and block units.\r\n" +
        "Otherwise, there will be problems with the scale of inserting blocks into different drawings.",
      "Важно правильно настроить единицы чертежа и блоков.\r\n" +
        "Иначе будут проблемы с масштабом вставки блоков в разные чертежи.",
      "È importante impostare correttamente le unità di disegno e blocco.\r\n" +
        "In caso contrario, ci saranno problemi con la scala di inserimento di blocchi in disegni diversi.",
      "Es ist wichtig, Zeichnungs- und Blockeinheiten richtig einzurichten.\r\n" +
        "Andernfalls treten Probleme mit dem Maßstab beim Einfügen von Blöcken in verschiedene Zeichnungen auf.",
      "正确设置绘图和块单位很重要。\r\n" +
         "否则，在不同的图纸中插入块的比例会出现问题。",
      "Es importante configurar correctamente las unidades de dibujo y bloques.\r\n" +
        "De lo contrario, habrá problemas con la escala de inserción de bloques en diferentes dibujos.",
      "Il est important de configurer correctement les unités de dessin et de bloc.\r\n" +
        "Sinon, il y aura des problèmes avec l'échelle d'insertion de blocs dans différents dessins.",
      "Çizim ve blok birimlerini doğru şekilde ayarlamak önemlidir.\r\n" +
        "Aksi takdirde, blokların farklı çizimlere eklenmesi ölçeğinde sorunlar olacaktır."};

    public static readonly string[] Measure = {
      "Measure",
      "Обмерять",
      "Misurare",
      "Messen",
      "措施",
      "Medir",
      "Mesurer",
      "Ölçmek"};

    public static readonly string[] MeasureTip = {
      "Allow the program to replace the metric values when calling the commands SolSize, Lay, Saw and others.",
      "Разрешить программе подменять значения метрик при вызове SolSize, Lay, Saw и других команд.",
      "Consenti al programma di sostituire i valori metrici quando si chiamano i comandi SolSize, Lay, Saw e altri.",
      "Lassen Sie das Programm die Metrikwerte ersetzen, wenn Sie die Befehle SolSize, Lay, Saw und andere aufrufen.",
      "允许程序在调用 SolSize、Lay、Saw 等命令时替换度量值。",
      "Permita que el programa reemplace los valores métricos al llamar a los comandos SolSize, Lay, Saw y otros.",
      "Autoriser le programme à remplacer les valeurs métriques lors de l'appel des commandes SolSize, Lay, Saw et autres.",
      "Programın SolSize, Lay, Saw ve diğer komutları çağırırken metrik değerleri değiştirmesine izin verin."};

    public static readonly string[] MeasureBlockTip = {
      "Enable or disable block size analysis in the BlockMetric command.\r\n" +
        "If there is a nested block for which measurement is disabled, \r\n" +
        "the program will add those metrics that were previously recorded.",
      "Разрешить или блокированить анализ размеров блока в команде BlockMetric.\r\n" +
        "Если найдется вложенный блок, у которого запрещен обмер, \r\n" +
        "то программа прибавит те метрики, какие были ранее записаны.",
      "Abilita o disabilita l'analisi della dimensione del blocco nel comando BlockMetric.\r\n" +
        "Se è presente un blocco nidificato per il quale la misurazione è disabilitata, \r\n" +
        "il programma aggiungerà le metriche precedentemente registrate.",
      "Aktivieren oder deaktivieren Sie die Blockgrößenanalyse im BlockMetric-Befehl.\r\n" +
        "Wenn es einen verschachtelten Block gibt, für den die Messung deaktiviert ist, \r\n" +
        "fügt das Programm die zuvor aufgezeichneten Metriken hinzu.",
      "在 BlockMetric 命令中启用或禁用块大小分析。\r\n" +
         "如果存在禁用测量的嵌套块，\r\n" +
         "该程序将添加之前记录的那些指标。",
      "Habilita o deshabilita el análisis de tamaño de bloque en el comando BlockMetric.\r\n" +
        "Si hay un bloque anidado para el que la medición está deshabilitada, \r\n" +
        "el programa agregará las métricas que se registraron previamente.",
      "Activer ou désactiver l'analyse de la taille du bloc dans la commande BlockMetric.\r\n" +
        "S'il existe un bloc imbriqué pour lequel la mesure est désactivée, \r\n" +
        "le programme ajoutera les métriques qui ont été enregistrées précédemment.",
      "BlockMetric komutunda blok boyutu analizini etkinleştirin veya devre dışı bırakın.\r\n" +
        "Ölçüm devre dışı bırakılmış iç içe geçmiş bir blok varsa, \r\n" +
        "program daha önce kaydedilen metrikleri ekleyecektir."};

    public static readonly string[] MeasureBlocked = {
      "Solid measurement prohibited",
      "Обмер солида запрещен",
      "Misurazione solida vietata",
      "Volumenkörper Messung verboten",
      "禁止固体测量",
      "Medición de sólidos prohibida",
      "Mesure solide interdite",
      "Katı ölçüm yasak"};

    public static readonly string[] Size = {
      "Size",
      "Размер",
      "Dimensioni",
      "Größe",
      "尺寸",
      "Tamaño",
      "Taille",
      "Boyut"};

    public static readonly string[] BlockMetricAreaTip = {
      "Block metric. The total area of all objects in the block.\n " +
        "For solids, the area of the facade surface is taken into account.",
      "Метрика блока. Суммарная площадь всех объектов в блоке.\n " +
        "Для солидов учитывается площадь фасадной поверхности.",
      "Blocco metrica. L'area totale di tutti gli oggetti nel blocco.\n " +
        "Per i solidi, viene presa in considerazione l'area della superficie della facciata.",
      "Metrik blockieren. Die Gesamtfläche aller Objekte im Block.\n " +
        "Bei Volumenkörpern wird die Fläche der Fassadenfläche berücksichtigt.",
      "块指标。 块中所有对象的总面积。\n " +
         "对于三维实体，考虑了立面面积。",
      "Métrica de bloque. El área total de todos los objetos en el bloque.\n " +
        "Para sólidos, se tiene en cuenta el área de la superficie de la fachada.",
      "Métrique de bloc. La surface totale de tous les objets dans le bloc.\n " +
        "Pour les solides, la surface de la surface de la façade est prise en compte.",
      "Blok metriği. Bloktaki tüm nesnelerin toplam alanı.\n " +
        "Katılar için, cephe yüzeyinin alanı dikkate alınır."};

    public static readonly string[] BlockMetricCostTip = {
      "Block metric. The total price of parts, coatings and nested blocks.",
      "Метрика блока. Суммарная цена деталей, покрытий и вложенных блоков.",
      "Blocco metrica. Il prezzo totale di parti, rivestimenti e blocchi annidati.",
      "Metrik blockieren. Der Gesamtpreis von Teilen, Beschichtungen und verschachtelten Blöcken.",
      "块指标。 零件、涂层和嵌套块的总价格。",
      "Métrica de bloque. El precio total de piezas, revestimientos y bloques anidados.",
      "Métrique de bloc. Le prix total des pièces, revêtements et blocs imbriqués.",
      "Blok metriği. Parçaların, kaplamaların ve iç içe blokların toplam fiyatı."};

    public static readonly string[] BlockMetricSizeXTip = {
      "Block metric. Overall dimension X in the public coordinate system of the block.",
      "Метрика блока. Габаритный размер X во внутренней системе координат блока.",
      "Blocca metrica. Dimensione complessiva X nel sistema di coordinate interne del blocco.",
      "Metrik blockieren. Gesamtmaß X im internen Koordinatensystem des Blocks.",
      "块指标。 块内部坐标系中的总尺寸(外形) X。",
      "Métrica de bloque. Dimensión general X en el sistema de coordenadas interno del bloque.",
      "Métrique de bloc. Dimension globale X dans le système de coordonnées interne du bloc.",
      "Blok metriği. Bloğun iç koordinat sisteminde toplam boyut X."};

    public static readonly string[] BlockMetricSizeYTip = {
      "Block metric. Overall dimension Y in the public coordinate system of the block.",
      "Метрика блока. Габаритный размер Y во внутренней системе координат блока.",
      "Blocca metrica. Dimensione complessiva Y nel sistema di coordinate interne del blocco.",
      "Metrik blockieren. Gesamtmaß Y im internen Koordinatensystem des Blocks.",
      "块指标。 块内部坐标系中的总尺寸(外形) Y。",
      "Métrica de bloque. Dimensión general Y en el sistema de coordenadas interno del bloque.",
      "Métrique de bloc. Dimension globale Y dans le système de coordonnées interne du bloc.",
      "Blok metriği. Bloğun iç koordinat sisteminde toplam boyut Y."};

    public static readonly string[] BlockMetricSizeZTip = {
      "Block metric. Overall dimension Z in the public coordinate system of the block.",
      "Метрика блока. Габаритный размер Z во внутренней системе координат блока.",
      "Blocca metrica. Dimensione complessiva Z nel sistema di coordinate interne del blocco.",
      "Metrik blockieren. Gesamtmaß Z im internen Koordinatensystem des Blocks.",
      "块指标。 块内部坐标系中的总尺寸(外形) Z。",
      "Métrica de bloque. Dimensión general Z en el sistema de coordenadas interno del bloque.",
      "Métrique de bloc. Dimension globale Z dans le système de coordonnées interne du bloc.",
      "Blok metriği. Bloğun iç koordinat sisteminde toplam boyut Z."};

    public static readonly string[] BlockMetricPerimeterTip = {
      "Block metric. The total length of all curves in the block. \r\n" +
        "The sum of the perimeters of the facades of all solid.",
      "Метрика блока. Суммарная длина всех кривых в блоке. \r\n" +
        "Сумма периметров фасадов всех солидов.",
      "Blocco metrica. La lunghezza totale di tutte le curve nel blocco. \r\n" +
        "La somma dei perimetri delle facciate di tutti i solidi.",
      "Metrik blockieren. Die Gesamtlänge aller Kurven im Block. \r\n" +
        "Die Summe der Umfänge der Fassaden aller soliden.",
      "块指标。 块中所有曲线的总长度。 \r\n" +
         "所有实体立面的周长总和。",
      "Métrica de bloque. La longitud total de todas las curvas en el bloque. \r\n" +
        "La suma de los perímetros de las fachadas de todos los sólidos.",
      "Métrique de bloc. La longueur totale de toutes les courbes dans le bloc. \r\n" +
        "La somme des périmètres des façades de tous les solides.",
      "Blok metriği. Bloktaki tüm eğrilerin toplam uzunluğu. \r\n" +
        "Tüm katıların cephelerinin çevrelerinin toplamı."};

    public static readonly string[] BlockMetricMeasureTip = {
      "Setting the measurement procedure for this block.\n  " +
        "Yes - software measurement.\n  " +
        "No - use the metric values entered by the user.",
      "Настройка процедуры обмера для данного блока.\n  " +
        "Да - обмерять программно.\n  " +
        "Нет - использовать значения метрики, которые ввел пользователь.",
      "Impostazione della procedura di misurazione per questo blocco.\n  " +
        "Sì - misurazione software.\n  " +
        "No - utilizzare i valori metrici inseriti dall'utente.",
      "Einstellen des Messverfahrens für diesen Block.\n  " +
        "Ja - Softwaremessung.\n  " +
        "Nein - Verwenden Sie die vom Benutzer eingegebenen metrischen Werte.",
      "设置此块的测量程序。\n " +
         "是 - 软件测量。\n " +
         "否 - 使用用户输入的值。",
      "Configuración del procedimiento de medición para este bloque.\n  " +
        "Sí - medición de software.\n  " +
        "No - use los valores métricos ingresados por el usuario.",
      "Définition de la procédure de mesure pour ce bloc.\n  " +
        "Oui - mesure logicielle.\n  " +
        "Non - utilisez les valeurs métriques saisies par l'utilisateur.",
      "Bu blok için ölçüm prosedürünün ayarlanması.\n  " +
        "Evet - yazılım ölçümü.\n  " +
        "Hayır - kullanıcı tarafından girilen metrik değerleri kullanın."};

    public static readonly string[] BlockMetricVolumeTip = {
      "Block metric. The total volume of all objects in the block.",
      "Метрика блока. Суммарный объем всех объектов в блоке.",
      "Blocco metrica. Il volume totale di tutti gli oggetti nel blocco.",
      "Metrik blockieren. Das Gesamtvolumen aller Objekte im Block.",
      "块指标。 块中所有对象的总体积。",
      "Métrica de bloque. El volumen total de todos los objetos en el bloque.",
      "Métrique de bloc. Le volume total de tous les objets dans le bloc.",
      "Blok metriği. Bloktaki tüm nesnelerin toplam hacmi."};

    public static readonly string[] BlockMetricWeightTip = {
      "Block metric. \r\n" +
        "The weight of the parts for which the material is indicated, \r\n" +
        "and for the material the density is indicated.",
      "Метрика блока. \r\n" +
        "Вес деталей у которых указан материал, а у материала указана плотность.",
      "Blocco metrica. \r\n" +
        "Il peso delle parti per le quali è indicato il materiale e per il materiale è indicata la densità.",
      "Metrik blockieren. \r\n" +
        "Das Gewicht der Teile, für die das Material angegeben ist, \r\n" +
        "und für das Material wird die Dichte angegeben.",
      "块指标。\r\n" +
         "指定材料的零件重量，\r\n" +
         "对于材料，显示密度。",
      "Métrica de bloque. \r\n" +
        "El peso de las piezas para las cuales se indica el material, \r\n" +
        "y para el material se indica la densidad.",
      "Métrique de bloc. \r\n" +
        "Le poids des pièces pour lesquelles le matériau est indiqué, \r\n" +
        "et pour le matériau la densité est indiquée.",
      "Blok metriği. \r\n" +
        "Malzemenin belirtildiği parçaların ağırlığı, \r\n" +
        "ve malzeme için yoğunluk belirtilir."};

    public static readonly string[] Package = {
      "Package",
      "Упаковка",
      "Pacchetto",
      "Paket",
      "包装",
      "Paquete",
      "Paquet",
      "Paket" };

    public static readonly string[] PackageTip = {
      "The number of products in a store package. To calculate the number of packages in the Purchasing Table (MatTable)",
      "Количество изделий в магазинной упаковке. Для вычисления количества упаковок в Таблице Закупок (MatTable)",
      "Il numero di prodotti in un pacchetto del negozio. Per calcolare il numero di pacchetti nella Tabella degli acquisti (MatTable)",
      "Die Anzahl der Produkte in einer Store-Packung. Um die Anzahl der Pakete in der Einkaufstabelle (MatTable) zu berechnen",
      "商店包装中的产品数量。 要计算采购表 (MatTable) 中的包裹数量",
      "El número de productos en un paquete de tienda. Para calcular el número de paquetes en la Tabla de compras (MatTable)",
      "Le nombre de produits dans un paquet de magasin. Pour calculer le nombre de colis dans le tableau des achats (MatTable)",
      "Mağaza paketindeki ürün sayısı. Satın Alma Tablosunda (MatTable) paket sayısını hesaplamak için" };

    public static readonly string[] BlockNameExistsErr = {
      "This block name already exists in the drawing: {0}",
      "Такое имя блока уже есть в чертеже: {0}",
      "Questo nome di blocco esiste già nel disegno: {0}",
      "Dieser Blockname ist bereits in der Zeichnung vorhanden: {0}",
      "图形中已存在此块名：{0}",
      "Este nombre de bloque ya existe en el dibujo: {0}",
      "Ce nom de bloc existe déjà dans le dessin: {0}",
      "Bu blok adı çizimde zaten var: {0}"};

    public static readonly string[] LayoutNameExistsErr = {
      "This layout name already exists in the drawing: {0}",
      "Такое имя листа уже есть в чертеже: {0}",
      "Questo nome di layout esiste già nel disegno: {0}",
      "Dieser Layoutname ist bereits in der Zeichnung vorhanden: {0}",
      "此布局名称已存在于绘图中：{0}",
      "Este nombre de diseño ya existe en el dibujo: {0}",
      "Ce nom de mise en page existe déjà dans le dessin: {0}",
      "Bu düzen adı çizimde zaten var: {0}"};

    public static readonly string[] AssignNameErr = {
      "Can not assign a name {0}",
      "Невозможно присвоить имя  {0}",
      "Non è possibile assegnare un nome  {0}",
      "Kann keinen Namen vergeben  {0}",
      "无法指定名称 {0}",
      "No se puede asignar un nombre {0}",
      "Impossible d'attribuer un nom {0}",
      "Bir ad atanamıyor {0}"};

    // ================================================================================================
    // Entity Filter for Blocks
    // ================================================================================================

    public static readonly string[] BlockAssembly = {
      "Block-Assembly",
      "Блок-Сборки",
      "Blocco-Assemblee",
      "Block-Montage",
      "块-集会",
      "Bloque-Ensamblaje",
      "Bloc-Assemblage",
      "Blok-Montaj"};

    public static readonly string[] BlockProduct = {
      "Block-Product",
      "Блок-Изделие",
      "Blocco-Prodotto",
      "Block-Produkt",
      "块-产品",
      "Bloque-Producto",
      "Bloc-Produit",
      "Blok-Ürün"};

    public static readonly string[] BlockAnnotation = {
      "Block-Annotation",
      "Блок-Аннотация",
      "Blocco-Annotazione",
      "Block-Anmerkung",
      "块-注解",
      "Bloque-Anotación",
      "Bloc-Annotation",
      "Blok-Açıklama"};

    // ================================================================================================
    // BlockRef
    // ================================================================================================

    public static readonly string[] BlockReference = {
      "Block Reference",
      "Ссылка на блок",
      "Riferimento di blocco",
      "Blockreferenz",
      "块参照",
      "Referencia de bloque",
      "Référence de bloc",
      "Blok referansı"};

    public static readonly string[] BlockReferences = {
      "Block References",
      "Ссылки на блоки",
      "Riferimenti a blocchi",
      "Verweise blockieren",
      "块参照",
      "Referencias de bloques",
      "Références de blocs",
      "Blok referansları"};

    public static readonly string[] BlockRefNameTip = {
      "Block name.\r\n" +
        "Use the Block tab to edit the name\r\n" +
        "and other immutable block properties.",
      "Имя блока.\r\n" +
        "Используйте закладку Блок, чтоб редактировать имя\r\n" +
        "и другие неизменяемые свойства блока.",
      "Nome del blocco.\r\n" +
        "Utilizzare la scheda Blocca per modificare il nome\r\n" +
        "e altre proprietà di blocco immutabili.",
      "Blockname.\r\n" +
        "Verwenden Sie die Registerkarte Block, um den Namen zu bearbeiten\r\n" +
        "und andere unveränderliche Blockeigenschaften.",
      "块名称。\r\n" +
         "使用块选项卡编辑名称\r\n" +
         "和其他不可变的块属性。",
      "Nombre del bloque.\r\n" +
        "Use la pestaña Bloque para editar el nombre\r\n" +
        "y otras propiedades inmutables del bloque.",
      "Nom du bloc.\r\n" +
        "Utilisez l'onglet Bloc pour modifier le nom\r\n" +
        "et d'autres propriétés de bloc immuables.",
      "Blok adı.\r\n" +
        "Adı düzenlemek için Blok sekmesini kullanın\r\n" +
        "ve diğer değişmez blok özellikleri."};

    public static readonly string[] InstanceName = {
      "Instance Name",
      "Имя экземпляра",
      "Nome dell'istanza",
      "Instanzname",
      "实例名称",
      "Nombre de instancia",   // ES
      "Nom de l'instance",     // FR
      "Örnek adı"};            // TR

    public static readonly string[] InstanceNameTip = {
      "The name of the anonymous block definition (variant) of a dynamic block\r\n" +
        "that the reference actually points to,\r\n" +
        "or the instance name of a BricsCAD Mechanical component.\r\n" +
        "Read-only.",
      "Имя анонимного описания (варианта) динамического блока,\r\n" +
        "на который на самом деле ссылается вхождение,\r\n" +
        "или имя экземпляра компонента BricsCAD Mechanical.\r\n" +
        "Только для чтения.",
      "Il nome della definizione anonima (variante) di un blocco dinamico\r\n" +
        "a cui il riferimento punta effettivamente,\r\n" +
        "oppure il nome dell'istanza di un componente BricsCAD Mechanical.\r\n" +
        "Sola lettura.",
      "Der Name der anonymen Blockdefinition (Variante) eines dynamischen Blocks,\r\n" +
        "auf die die Referenz tatsächlich verweist,\r\n" +
        "oder der Instanzname einer BricsCAD Mechanical-Komponente.\r\n" +
        "Schreibgeschützt.",
      "块参照实际指向的动态块匿名定义（变体）的名称，\r\n" +
         "或 BricsCAD Mechanical 组件的实例名称。\r\n" +
         "只读。",
      "El nombre de la definición anónima (variante) de un bloque dinámico\r\n" +
        "a la que realmente apunta la referencia,\r\n" +
        "o el nombre de instancia de un componente de BricsCAD Mechanical.\r\n" +
        "Solo lectura.",
      "Le nom de la définition anonyme (variante) d'un bloc dynamique\r\n" +
        "vers laquelle pointe réellement la référence,\r\n" +
        "ou le nom d'instance d'un composant BricsCAD Mechanical.\r\n" +
        "Lecture seule.",
      "Referansın gerçekte işaret ettiği dinamik bloğun\r\n" +
        "anonim tanımının (varyantının) adı\r\n" +
        "veya bir BricsCAD Mechanical bileşeninin örnek adı.\r\n" +
        "Salt okunur."};

    public static readonly string[] NonUniscale = {
      "Distorted",
      "Искажен",
      "Distorsione",
      "Verzerrt",
      "扭曲的",
      "Distorsionado",
      "Déformé",
      "Bozulmuş"};

    public static readonly string[] Scale = {
      "Scale",
      "Масштаб",
      "Scale",
      "Rahmen",
      "比例",
      "Escala",
      "Échelle",
      "Ölçek"};

    public static readonly string[] ScaleTip = {
      "The scale for inserting the block into the model.\r\n" +
        "If scales differ on different axes, then 0. Negative scale (mirror) is set in a separate property.",
      "Масштаб вставки блока в модель. Если масштабы отличаются по разным осям, то 0.\r\n" +
        "Отрицательный масштаб (зеркальность) настраивается в отдельном свойстве.",
      "La scala per l'inserimento del blocco nel modello. Se le scale differiscono su assi diversi, allora 0.\r\n" +
        "La scala negativa (specchio) viene impostata in una proprietà separata.",
      "Die Skala zum Einfügen des Blocks in das Modell. Wenn Skalen auf verschiedenen Achsen unterschiedlich sind, dann 0.\r\n" +
        "Negative Skala (Spiegelung) wird in einer separaten Eigenschaft eingestellt.",
      "将块插入模型的比例。\r\n" +
         "如果不同轴上的比例不同，则为 0。负比例（镜像）在单独的属性中设置。",
      "La escala para insertar el bloque en el modelo.\r\n" +
        "Si las escalas difieren en diferentes ejes, entonces 0. La escala negativa (espejo) se establece en una propiedad separada.",
      "L'échelle pour insérer le bloc dans le modèle.\r\n" +
        "Si les échelles diffèrent sur différents axes, alors 0. L'échelle négative (miroir) est définie dans une propriété distincte.",
      "Bloğu modele eklemek için ölçek.\r\n" +
        "Farklı eksenlerde ölçekler farklıysa, o zaman 0. Negatif ölçek (ayna) ayrı bir özellikte ayarlanır."};

    public static readonly string[] StandardScale = {
      "Standard Scale",
      "Стандартный Масштаб",
      "Scala standard",
      "Standard-Skala",
      "标准比例",
      "Escala estándar",
      "Échelle standard",
      "Standart ölçek"};

    public static readonly string[] Mirror = {
      "Mirror",
      "Зеркальный",
      "Specchio",
      "Spiegelbildlich",
      "镜像",
      "Espejo",
      "Miroir",
      "Ayna"};

    public static readonly string[] BlockMirrorTip = {
      "Inserting a mirrored block.\r\n" +
        "When this property is switched, the program changes the sign of the scale along the X axis",
      "Вставка отзеркаленного блока.\r\n" +
        "При пререключении этого свойства, программа меняет знак масштаба по оси X",
      "Inserimento di un blocco specchiato.\r\n" +
        "Quando questa proprietà viene cambiata, il programma cambia il segno della scala lungo l'asse X",
      "Einfügen eines gespiegelten Blocks.\r\n" +
        "Wenn diese Eigenschaft umgeschaltet wird, ändert das Programm das Vorzeichen der Skala entlang der X-Achse",
      "插入一个镜像块。\r\n" +
         "切换此属性时，程序沿X轴改变刻度的符号",
      "Insertar un bloque reflejado.\r\n" +
        "Cuando se cambia esta propiedad, el programa cambia el signo de la escala a lo largo del eje X",
      "Insertion d'un bloc en miroir.\r\n" +
        "Lorsque cette propriété est modifiée, le programme change le signe de l'échelle le long de l'axe X",
      "Aynalı bir blok ekleme.\r\n" +
        "Bu özellik değiştirildiğinde, program X ekseni boyunca ölçeğin işaretini değiştirir"};

    public static readonly string[] Instance = {
      "Instance",
      "Экземпляр",
      "Esempio",
      "Beispiel",
      "实例",
      "Instancia",
      "Instance",
      "Örnek"};

    public static readonly string[] InstanceTip = {
      "Instance name of a dynamic block or mechanical component, set of parameters",
      "Имя экземпляра динамического блока или Mechanical-компонента, вариант набора параметров",
      "Nome istanza di un blocco dinamico o componente meccanico, set di parametri",
      "Instanzname eines dynamischen Blocks oder einer mechanischen Komponente, Parametersatz",
      "动态块或机械组件的实例名称，一组参数",
      "Nombre de instancia de un bloque dinámico o componente mecánico, conjunto de parámetros",
      "Nom d'instance d'un bloc dynamique ou d'un composant mécanique, ensemble de paramètres",
      "Dinamik bir bloğun veya mekanik bileşenin örnek adı, parametre kümesi"};

    // ================================================================================================
    // Curve     
    // ================================================================================================

    public static readonly string[] Curve = {
      "Curve",
      "Кривая",
      "Curva",
      "Kurve",
      "曲线",
      "Curva",
      "Courbe",
      "Eğri"};

    public static readonly string[] Curves = {
      "Curves",
      "Кривые",
      "Curve",
      "Kurven",
      "曲线",
      "Curvas",
      "Courbes",
      "Eğriler"};

    public static readonly string[] Line = {
      "Line",
      "Линия",
      "Linea",
      "Linie",
      "线",
      "Línea",
      "Ligne",
      "Çizgi"};

    public static readonly string[] Ray = {
      "Ray",
      "Луч",
      "Raggio",
      "Strahl",
      "射线",
      "Rayo",
      "Rayon",
      "Işın"};

    public static readonly string[] Spline = {
      "Spline",
      "Сплайн",
      "Spline",
      "Spline",
      "样条曲线",
      "Spline",
      "Spline",
      "Eğri (Spline)"};

    public static readonly string[] Ellipse = {
      "Ellipse",
      "Эллипс",
      "Ellisse",
      "Ellipse",
      "椭圆",
      "Elipse",
      "Ellipse",
      "Elips"};

    public static readonly string[] Thickness3d = {
      "Thickness 3D",
      "3D толщина",
      "Spessore 3D",
      "Dicke 3D",
      "厚度 3D",
      "Espesor 3D",
      "Épaisseur 3D",
      "3D kalınlık"};

    public static readonly string[] Thickness3dTip = {
      "Pseudo-3D curve height in the Z-axis direction. A curve with thickness looks like a surface.\r\n" +
        "Can be set to less than zero. Used to set the milling depth on some CNCs.",
      "Псевдо-3D высота кривой в направлении оси Z. Кривая с толщиной выглядит как поверхность.\r\n" +
        "Можно задать меньше ноля. Используется для задания глубины фрезерования на некоторых ЧПУ.",
      "Altezza pseudo-3D della curva lungo l'asse Z. Una curva con spessore appare come una superficie.\r\n" +
        "Puoi impostare un valore inferiore a zero. \r\n" +
        "Viene utilizzato per specificare la profondità di fresatura su alcuni CNC.",
      "Pseudo-3D-Höhe der Kurve in Richtung der Z-Achse. Eine Kurve mit Dicke sieht aus wie eine Oberfläche.\r\n" +
        "Sie können einen Wert kleiner als Null angeben. \r\n" +
        "Wird zum Festlegen der Frästiefe auf einigen CNCs verwendet.",
      "曲线在 Z 轴方向上的伪 3D 高度。具有厚度的曲线看起来像一个表面。\r\n" +
         "可以设置小于零的值。用于在某些 CNC 上指定铣削深度。",
      "Altura de curva pseudo-3D en la dirección del eje Z. Una curva con espesor parece una superficie.\r\n" +
        "Se puede establecer en menos de cero. Se usa para establecer la profundidad de fresado en algunos CNC.",
      "Hauteur de courbe pseudo-3D dans la direction de l'axe Z. Une courbe avec épaisseur ressemble à une surface.\r\n" +
        "Peut être défini sur moins de zéro. Utilisé pour définir la profondeur de fraisage sur certaines CNC.",
      "Z ekseni yönünde sözde 3D eğri yüksekliği. Kalınlığı olan bir eğri bir yüzey gibi görünür.\r\n" +
        "Sıfırdan küçük olarak ayarlanabilir. Bazı CNC'lerde frezeleme derinliğini ayarlamak için kullanılır."};

    public static readonly string[] EndPointX = {
      "End Point X",
      "Конечная Точка X",
      "Punto finale X",
      "Endpunkt X",
      "终点 X",
      "Punto final X",
      "Point final X",
      "Son nokta X"};

    public static readonly string[] EndPointY = {
      "End Point Y",
      "Конечная Точка Y",
      "Punto finale Y",
      "Endpunkt Y",
      "终点 Y",
      "Punto final Y",
      "Point final Y",
      "Son nokta Y"};

    public static readonly string[] EndPointZ = {
      "End Point Z",
      "Конечная Точка Z",
      "Punto finale Z",
      "Endpunkt Z",
      "终点 Z",
      "Punto final Z",
      "Point final Z",
      "Son nokta Z"};

    public static readonly string[] MidPointX = {
      "Mid Point X",
      "Средняя Точка X",
      "Punto medio X",
      "Mittelpunkt X",
      "中点 X",
      "Punto medio X",
      "Point milieu X",
      "Orta nokta X"};

    public static readonly string[] MidPointY = {
      "Mid Point Y",
      "Средняя Точка Y",
      "Punto medio Y",
      "Mittelpunkt Y",
      "中点 Y",
      "Punto medio Y",
      "Point milieu Y",
      "Orta nokta Y"};

    public static readonly string[] MidPointZ = {
      "Mid Point Z",
      "Средняя Точка Z",
      "Punto medio Z",
      "Mittelpunkt Z",
      "中点 Z",
      "Punto medio Z",
      "Point milieu Z",
      "Orta nokta Z"};

    // ================================================================================================
    // CNC Contours     
    // ================================================================================================

    public static readonly string[] CNC = {
      "CNC",
      "ЧПУ",
      "CNC",
      "CNC",
      "数控",
      "CNC",
      "CNC",
      "CNC"};

    public static readonly string[] ZCoordinate = {
      "Z coordinate",
      "Координата Z",
      "Coordinata Z",
      "Z-Koordinate",
      "Z坐标",
      "Coordenada Z",
      "Coordonnée Z",
      "Z koordinatı"};

    public static readonly string[] ZFromTop = {
      "Z From top",
      "Z от верха",
      "Z dall'alto",
      "Z von oben",
      "从顶部开始的 Z 坐标",
      "Z Desde arriba",
      "Z Depuis le haut",
      "Üstten Z"};

    public static readonly string[] Depth = {
      "Depth",
      "Глубина",
      "Profondità",
      "Tiefe",
      "深度",
      "Profundidad",
      "Profondeur",
      "Derinlik"};

    public static readonly string[] Passage = {
      "Passage",
      "Проход",
      "Passaggio",
      "Passage",
      "頻道",
      "Pasaje",
      "Passage",
      "Geçiş"};

    public static readonly string[] Number = {
      "Drilling Number",
      "Номер сверления",
      "Numero del trapano",
      "Bohrernummer",
      "鑽頭數量",
      "Número de perforación",
      "Numéro de perçage",
      "Delme numarası"};

    public static readonly string[] AngleFromVertical = {
      "Incline",
      "Наклон",
      "Inclinare",
      "Neigung",
      "倾斜",
      "Inclinación",
      "Inclinaison",
      "Eğim"};

    public static readonly string[] AngleMinus = {
      "Incline. Inverted",
      "Наклон. Инверт.",
      "Inclinare. invertito",
      "Neigung. Invertiert",
      "倾斜。 倒",
      "Inclinación. Invertido",
      "Inclinaison. Inversé",
      "Eğim. Ters çevrilmiş"};

    public static readonly string[] Rotation = {
      "Rotation",
      "Разворот",
      "Rotazione",
      "Drehung",
      "旋转",
      "Rotación",
      "Rotation",
      "Dönüş"};

    public static readonly string[] RotationMinus = {
      "Rotation From -X",
      "Вращение от -X",
      "Rotazione da -X",
      "Drehung von -X.",
      "从 -X 轴旋转",
      "Rotación desde -X",
      "Rotation depuis -X",
      "-X'ten dönüş"};

    public static readonly string[] Slope = {
      "Slope angle",
      "Угол уклона",
      "Pendio",
      "Steigung",
      "坡度角",
      "Ángulo de pendiente",
      "Angle de pente",
      "Eğim açısı"};

    public static readonly string[] SlopeMinus = {
      "Slope angle. With sign change",
      "Угол уклона. С заменой знака",
      "Pendio. Con cambio di segno",
      "Steigung. Mit Vorzeichenwechsel",
      "坡度角。 随着符号变化",
      "Ángulo de pendiente. Con cambio de signo",
      "Angle de pente. Avec changement de signe",
      "Eğim açısı. İşaret değişikliği ile"};

    public static readonly string[] DrillDirection = {
      "Drilling Direction",
      "Направление сверления",
      "Direzione di perforazione",
      "Bohrrichtung",
      "钻孔方向",
      "Dirección de perforación",
      "Direction de perçage",
      "Delme yönü"};

    public static readonly string[] DrillType = {
      "Drilling Type",
      "Тип сверления",
      "Tipo di perforazione",
      "Bohrertyp",
      "钻孔类型",
      "Tipo de perforación",
      "Type de perçage",
      "Delme tipi"};

    public static readonly string[] Countersink = {
      "Countersink",
      "Зенковать",
      "Svasatore",
      "Versenken",
      "埋头孔",
      "Avellanado",
      "Fraisage",
      "Havşa"};

    public static readonly string[] CountersinkAngle = {
      "Countersink Angle",
      "Угол зенковки",
      "Angolo di svasatura",
      "Senkwinkel",
      "埋头孔角度",
      "Ángulo de avellanado",
      "Angle de fraisage",
      "Havşa açısı"};

    public static readonly string[] CountersinkDiam = {
      "Countersink Diameter",
      "Диаметр зенковки",
      "Diametro svasatore",
      "Senkerdurchmesser",
      "埋头孔直径",
      "Diámetro de avellanado",
      "Diamètre de fraisage",
      "Havşa çapı"};

    public static readonly string[] CountersinkDepth = {
      "Countersink Depth",
      "Глубина зенковки",
      "Profondità svasatore",
      "Senktiefe",
      "埋头孔深度",
      "Profundidad de avellanado",
      "Profondeur de fraisage",
      "Havşa derinliği"};

    public static readonly string[] DrillNumber = {
      "Drilling Number",
      "Номер сверления",
      "Numero di perforazione",
      "Bohrnummer",
      "钻孔编号",
      "Número de perforación",
      "Numéro de perçage",
      "Delme numarası"};

    public static readonly string[] EdgeLength = {
      "Edge length",
      "Длина торца",
      "Lunghezza",
      "Länge",
      "边长",
      "Longitud del borde",
      "Longueur du bord",
      "Kenar uzunluğu"};

    public static readonly string[] CutterDiameter = {
      "Cutter diameter",
      "Диаметр фрезы",
      "Diametro fresa",
      "Fräserdurchmesser",
      "刀具直径",
      "Diámetro de fresa",
      "Diamètre de fraise",
      "Freze çapı"};

    public static readonly string[] SawDiameter = {
      "Saw blade diameter",
      "Диаметр диска пилы",
      "Diametro della lama della sega",
      "Sägeblattdurchmesser",
      "锯片直径",
      "Diámetro de hoja de sierra",
      "Diamètre de lame de scie",
      "Testere bıçağı çapı"};

    public static readonly string[] SawThickness = {
      "Saw blade thickness",
      "Толщина диска пилы",
      "Spessore della lama della sega",
      "Sägeblattdicke",
      "锯片厚度",
      "Espesor de hoja de sierra",
      "Épaisseur de lame de scie",
      "Testere bıçağı kalınlığı"};

    public static readonly string[] MillTool = {
      "Milling cutter",
      "Фреза",
      "Fresa",
      "Fräser",
      "铣刀",
      "Fresa",
      "Fraise",
      "Freze"};

    public static readonly string[] MillToolTip = {
      "The name or number of the tool (cutter) as it is named in the CNC machine.\r\n" +
        "This name can be used in the %milltool% substitution in all NC-layer names.\r\n" +
        "The program will use this name From the material properties of the part,\r\n" +
        "even if a different tool name is specified in the CNC style.",
      "Имя или номер инструмента (фрезы), как он назван в станке ЧПУ.\r\n" +
        "Это имя можно использовать в подстановке %milltool% во всех именах слоев ЧПУ.\r\n" +
        "Программа будет использовать это имя из свойств материала детали,\r\n" +
        "даже если в стиле ЧПУ задано другое имя инструмента.",
      "Il nome o il numero dell'utensile (fresa) come viene chiamato nella macchina CNC.\r\n" +
        "Questo nome può essere utilizzato nella sostituzione %milltool% in tutti i nomi dei livelli NC.\r\n" +
        "Il programma utilizzerà questo nome dalle proprietà del materiale della parte,\r\n" +
        "anche se nello stile CNC è specificato un nome utensile diverso.",
      "Der Name oder die Nummer des Werkzeugs (Fräsers), wie es in der CNC-Maschine genannt wird.\r\n" +
        "Dieser Name kann in der %milltool%-Ersetzung in allen NC-Layer-Namen verwendet werden.\r\n" +
        "Das Programm verwendet diesen Namen aus den Materialeigenschaften des Teils,\r\n" +
        "auch wenn im CNC-Stil ein anderer Werkzeugname angegeben ist.",
      "CNC 机床中命名的刀具（刀具）的名称或编号。\r\n" +
         "此名称可用于所有 NC 图层名称中的 %milltool% 替换。\r\n" +
         "程序将从零件的材料属性中使用这个名称，\r\n" +
         "即使在 CNC 样式中指定了不同的刀具名称。",
      "El nombre o número de la herramienta (fresa) como se denomina en la máquina CNC.\r\n" +
        "Este nombre se puede usar en la sustitución %milltool% en todos los nombres de capas NC.\r\n" +
        "El programa usará este nombre de las propiedades del material de la pieza,\r\n" +
        "incluso si se especifica un nombre de herramienta diferente en el estilo CNC.",
      "Le nom ou le numéro de l'outil (fraise) tel qu'il est nommé dans la machine CNC.\r\n" +
        "Ce nom peut être utilisé dans la substitution %milltool% dans tous les noms de calques NC.\r\n" +
        "Le programme utilisera ce nom à partir des propriétés du matériau de la pièce,\r\n" +
        "même si un nom d'outil différent est spécifié dans le style CNC.",
      "CNC makinesinde adlandırıldığı gibi takımın (freze) adı veya numarası.\r\n" +
        "Bu ad, tüm NC katman adlarında %milltool% ikamesinde kullanılabilir.\r\n" +
        "Program bu adı parçanın malzeme özelliklerinden kullanacaktır,\r\n" +
        "CNC stilinde farklı bir takım adı belirtilmiş olsa bile."};

    public static readonly string[] SawTool = {
      "Saw blade",
      "Диск пилы",
      "Lama d/sega",
      "Sägeblatt",
      "锯片",
      "Hoja de sierra",
      "Lame de scie",
      "Testere bıçağı"};

    public static readonly string[] SawToolTip = {
      "The name or number of the tool (disk), as it is named in the CNC machine.\r\n" +
        "This name can be used in the %sawtool% substitution in all NC-layer names.\r\n" +
        "The program will use this name From the material properties of the part,\r\n" +
        "even if a different tool name is specified in the CNC style.",
      "Имя или номер инструмента (диска), как он назван в станке ЧПУ. \r\n" +
        "Это имя можно использовать в подстановке %sawtool% во всех именах слоев ЧПУ.\r\n" +
        "Программа будет использовать это имя из свойств материала детали,\r\n" +
        "даже если в стиле ЧПУ задано другое имя инструмента.",
      "Il nome o il numero dell'utensile (disco), come viene chiamato nella macchina CNC.\r\n" +
        "Questo nome può essere utilizzato nella sostituzione %sawtool% in tutti i nomi dei livelli NC.\r\n" +
        "Il programma utilizzerà questo nome dalle proprietà del materiale della parte,\r\n" +
        "anche se nello stile CNC è specificato un nome utensile diverso.",
      "Der Name oder die Nummer des Werkzeugs (Diskette), wie es in der CNC-Maschine genannt wird.\r\n" +
        "Dieser Name kann in der %sawtool%-Ersetzung in allen NC-Layer-Namen verwendet werden.\r\n" +
        "Das Programm verwendet diesen Namen aus den Materialeigenschaften des Teils,\r\n" +
        "auch wenn im CNC-Stil ein anderer Werkzeugname angegeben ist.",
      "刀具（盘）的名称或编号，与 CNC 机床中的名称相同。\r\n" +
         "此名称可用于所有 NC 图层名称中的 %sawtool% 替换。\r\n" +
         "程序将从零件的材料属性中使用这个名称，\r\n" +
         "即使在 CNC 样式中指定了不同的刀具名称。",
      "El nombre o número de la herramienta (disco) como se denomina en la máquina CNC.\r\n" +
        "Este nombre se puede usar en la sustitución %sawtool% en todos los nombres de capas NC.\r\n" +
        "El programa usará este nombre de las propiedades del material de la pieza,\r\n" +
        "incluso si se especifica un nombre de herramienta diferente en el estilo CNC.",
      "Le nom ou le numéro de l'outil (disque) tel qu'il est nommé dans la machine CNC.\r\n" +
        "Ce nom peut être utilisé dans la substitution %sawtool% dans tous les noms de calques NC.\r\n" +
        "Le programme utilisera ce nom à partir des propriétés du matériau de la pièce,\r\n" +
        "même si un nom d'outil différent est spécifié dans le style CNC.",
      "CNC makinesinde adlandırıldığı gibi takımın (disk) adı veya numarası.\r\n" +
        "Bu ad, tüm NC katman adlarında %sawtool% ikamesinde kullanılabilir.\r\n" +
        "Program bu adı parçanın malzeme özelliklerinden kullanacaktır,\r\n" +
        "CNC stilinde farklı bir takım adı belirtilmiş olsa bile."};

    public static readonly string[] MillMode = {
      "Milling mode",
      "Режим фрезы",
      "Modalità di fres.",
      "Fräsmodus",
      "铣削方式",
      "Modo de fresado",
      "Mode de fraisage",
      "Frezeleme modu"};

    public static readonly string[] MillModeTip = {
      "Processing mode (milling).\r\n" +
        "This text can be used in the %millmode% substitution in all NC layer names.",
      "Режим обработки (фрезеровки). \r\n" +
        "Этот текст можно использовать в подстановке %millmode% во всех именах слоев ЧПУ.",
      "Modalità di lavorazione (fresatura).\r\n" +
        "Questo testo può essere utilizzato nella sostituzione %millmode% in tutti i nomi dei livelli NC.",
      "Bearbeitungsmodus (Fräsen).\r\n" +
        "Dieser Text kann in der %millmode%-Ersetzung in allen NC-Layer-Namen verwendet werden.",
      "加工模式（铣削）。\r\n" +
         "此文本可用于所有 NC 图层名称中的 %millmode% 替换。",
      "Modo de procesamiento (fresado).\r\n" +
        "Este texto se puede usar en la sustitución %millmode% en todos los nombres de capas NC.",
      "Mode de traitement (fraisage).\r\n" +
        "Ce texte peut être utilisé dans la substitution %millmode% dans tous les noms de calques NC.",
      "İşleme modu (frezeleme).\r\n" +
        "Bu metin tüm NC katman adlarında %millmode% ikamesinde kullanılabilir."};

    public static readonly string[] SawMode = {
      "Sawing mode",
      "Режим пиления",
      "Modalità segatura",
      "Sägemodus",
      "锯切方式",
      "Modo de aserrado",
      "Mode de sciage",
      "Testere modu"};

    public static readonly string[] SawModeTip = {
      "Processing mode (sawing).\r\n" +
        "This text can be used in the %sawmode% substitution in all NC layer names.",
      "Режим обработки (напилки). \r\n" +
        "Этот текст можно использовать в подстановке %sawmode% во всех именах слоев ЧПУ.",
      "Modalità di lavorazione (segatura).\r\n" +
        "Questo testo può essere utilizzato nella sostituzione %sawmode% in tutti i nomi dei livelli NC.",
      "Bearbeitungsmodus (Sägen).\r\n" +
        "Dieser Text kann in der %sawmode%-Ersetzung in allen NC-Layer-Namen verwendet werden.",
      "加工模式（锯切）。\r\n" +
         "此文本可用于所有 NC 图层名称中的 %sawmode% 替换。",
      "Modo de procesamiento (aserrado).\r\n" +
        "Este texto se puede usar en la sustitución %sawmode% en todos los nombres de capas NC.",
      "Mode de traitement (sciage).\r\n" +
        "Ce texte peut être utilisé dans la substitution %sawmode% dans tous les noms de calques NC.",
      "İşleme modu (testere).\r\n" +
        "Bu metin tüm NC katman adlarında %sawmode% ikamesinde kullanılabilir."};

    public static readonly string[] Downward = {
      "Downward slope",
      "Наклон снизу",
      "Inclinazione inferiore",
      "Bodenneigung",
      "下坡",
      "Pendiente descendente",
      "Pente descendante",
      "Aşağı doğru eğim"};

    public static readonly string[] CenterX = {
      "Center X",
      "Центр X",
      "Centro X",
      "Center X",
      "中心 X",
      "Centro X",
      "Centre X",
      "Merkez X"};

    public static readonly string[] CenterY = {
      "Center Y",
      "Центр Y",
      "Centro Y",
      "Center Y",
      "中心 Y",
      "Centro Y",
      "Centre Y",
      "Merkez Y"};

    public static readonly string[] CenterZ = {
      "Center Z",
      "Центр Z",
      "Centro Z",
      "Center Z",
      "中心 Z",
      "Centro Z",
      "Centre Z",
      "Merkez Z"};

    // ==========================================================================================================
    // Dimension
    // ==========================================================================================================

    public static readonly string[] Annotations = {
      "Annotations",
      "Аннотации",
      "Annotazioni",
      "Anmerkungen",
      "注释",
      "Anotaciones",
      "Annotations",
      "Açıklamalar"};

    public static readonly string[] Dimension = {
      "Dimension",
      "Размер",
      "Dimensione",
      "Abmessungen",
      "尺寸",
      "Dimensión",
      "Dimension",
      "Boyut"};

    public static readonly string[] Dimensions = {
      "Dimensions",
      "Размеры",
      "Dimensioni",
      "Abmessungen",
      "尺寸",
      "Dimensiones",
      "Dimensions",
      "Boyutlar"};

    public static readonly string[] Measurement = {
      "Measurement",
      "Измерено",
      "Misurazione",
      "Messung",
      "测量",
      "Medición",
      "Mesure",
      "Ölçüm"};

    public static readonly string[] MeasurementTip = {
      "Measured distance",
      "Измеренное расстояние",
      "Distanza misurata",
      "Gemessene Entfernung",
      "测量距离",
      "Distancia medida",
      "Distance mesurée",
      "Ölçülen mesafe"};

    public static readonly string[] Style = {
      "Style",
      "Стиль",
      "Stile",
      "Stil",
      "样式",
      "Estilo",
      "Style",
      "Stil"};

    public static readonly string[] StyleTip = {
      "A set of pre-made settings",
      "Набор предварительно сделанных настроек",
      "Una serie di impostazioni predefinite",
      "Eine Reihe von vorgefertigten Einstellungen",
      "一组预制设置",
      "Un conjunto de configuraciones predefinidas",
      "Un ensemble de paramètres prédéfinis",
      "Önceden yapılmış ayarlar kümesi"};

    public static readonly string[] DimTextStringTip = {
      "Content displayed on the drawing.\r\n" +
        "Use the <> characters to insert the measured distance into the text.",
      "Содержимое, выводимое на чертеж.\r\n" +
        "Используйте символы <> чтоб вставить в текст измеренное расстояние.",
      "Contenuto visualizzato nel disegno.\r\n" +
        "Utilizzare i simboli <> per inserire nel testo la distanza misurata.",
      "In der Zeichnung angezeigter Inhalt.\r\n" +
        "Verwenden Sie die Symbole <>, um die gemessene Entfernung in den Text einzufügen.",
      "绘图上显示的内容。\r\n" +
         "使用 <> 字符将测量的距离插入到文本中。",
      "Contenido mostrado en el dibujo.\r\n" +
        "Use los caracteres <> para insertar la distancia medida en el texto.",
      "Contenu affiché sur le dessin.\r\n" +
        "Utilisez les caractères <> pour insérer la distance mesurée dans le texte.",
      "Çizimde görüntülenen içerik.\r\n" +
        "Ölçülen mesafeyi metne eklemek için <> karakterlerini kullanın."};

    // ================================================================================================
    // DWG
    // ================================================================================================

    public static readonly string[] Author = {
      "Author",
      "Автор",
      "Autore",
      "Autor",
      "作者",
      "Autor",
      "Auteur",
      "Yazar"};

    public static readonly string[] AuthorTip = {
      "Your name",
      "Ваше имя",
      "Il tuo nome",
      "Ihr Name",
      "你的名字",
      "Tu nombre",
      "Votre nom",
      "Adınız"};

    public static readonly string[] ColorDialogTip = {
      "Color Picker Dialog",
      "Диалог выбора цвета",
      "Finestra di dialogo Selettore colore",
      "Dialogfeld 'Farbauswahl'.",
      "颜色选择器对话框",
      "Diálogo de selector de color",
      "Boîte de dialogue Sélecteur de couleurs",
      "Renk Seçici İletişim Kutusu"};

    public static readonly string[] Comments = {
      "Comments",
      "Комментарии",
      "Commenti",
      "Bemerkungen",
      "注释",
      "Comentarios",
      "Commentaires",
      "Yorumlar"};

    public static readonly string[] CommentsTip = {
      "Any information about the drawing, comments From editors and reviewers.",
      "Любая информация о чертеже, комментарии редакторов и проверяющих.",
      "Qualsiasi informazione sul disegno, commenti da editori e revisori.",
      "Alle Informationen über die Zeichnung, Kommentare von Redakteuren und Rezensenten.",
      "有关绘图的任何信息、编辑和审稿人的评论。",
      "Cualquier información sobre el dibujo, comentarios de editores y revisores.",
      "Toute information sur le dessin, commentaires des éditeurs et réviseurs.",
      "Çizim hakkında herhangi bir bilgi, editörlerden ve inceleyenlerden yorumlar."};

    public static readonly string[] Drawing = {
      "Drawing",
      "Чертеж",
      "Disegno",
      "Zeichnen",
      "文件属性",
      "Dibujo",
      "Dessin",
      "Çizim"};

    public static readonly string[] Drawings = {
      "Drawings",
      "Чертежи",
      "Disegni",
      "Zeichnungen",
      "文件属性",
      "Dibujos",
      "Dessins",
      "Çizimler"};

    public static readonly string[] DwgColorTip = {
      "Color for new drawing objects.\r\n" +
        "You can write any color name, the program will try to recognize it.",
      "Цвет для новых объектов чертежа.\r\n" +
        "Вы можете написать любое название цвета, программа попробует распознать его.",
      "Colore per nuovi oggetti di disegno.\r\n" +
        "Puoi scrivere qualsiasi nome di colore, il programma proverà a riconoscerlo.",
      "Farbe für neue Zeichnungsobjekte.\r\n" +
        "Sie können einen beliebigen Farbnamen eingeben, das Programm wird versuchen, ihn zu erkennen.",
      "新图形对象的颜色。\r\n" +
         "你可以写任何颜色名称，程序会尝试识别它。",
      "Color para nuevos objetos de dibujo.\r\n" +
        "Puede escribir cualquier nombre de color, el programa intentará reconocerlo.",
      "Couleur pour les nouveaux objets de dessin.\r\n" +
        "Vous pouvez écrire n'importe quel nom de couleur, le programme essaiera de le reconnaître.",
      "Yeni çizim nesneleri için renk.\r\n" +
        "Herhangi bir renk adı yazabilirsiniz, program onu tanımaya çalışacaktır."};

    public static readonly string[] DwgCreated = {
      "Dwg Created",
      "DWG создан",
      "Dwg creato",
      "Dwg erstellt",
      "创建的图纸",
      "Dibujo creado",
      "Dessin créé",
      "Çizim oluşturuldu"};

    public static readonly string[] DwgCreatedTip = {
      "The date the drawing was created.",
      "Дата создания чертежа.",
      "La data di creazione del disegno.",
      "Das Datum, an dem die Zeichnung erstellt wurde.",
      "图纸 DXG 文件是何时创建的？",
      "La fecha en que se creó el dibujo.",
      "La date de création du dessin.",
      "Çizimin oluşturulma tarihi."};

    public static readonly string[] DwgLayerTip = {
      "Layer for new drawing objects.\r\n" +
        "You can write any name.\r\n" +
        "The program will find the layer in the drawing or template.\r\n" +
        "And if it doesn't find it, a new layer will be created.",
      "Слой для новых объектов чертежа.\r\n" +
        "Вы можете написать любое название.\r\n" +
        "Программа найдет слой в чертеже или в шаблоне.\r\n" +
        "А если не найдет - будет создан новый слой.",
      "Layer per nuovi oggetti di disegno.\r\n" +
        "Puoi scrivere qualsiasi nome.\r\n" +
        "Il programma troverà il livello nel disegno o nel modello.\r\n" +
        "E se non lo trova, verrà creato un nuovo livello.",
      "Layer für neue Zeichenobjekte.\r\n" +
        "Sie können einen beliebigen Namen schreiben.\r\n" +
        "Das Programm findet die Ebene in der Zeichnung oder Vorlage.\r\n" +
        "Und wenn es sie nicht findet, wird eine neue Ebene erstellt.",
      "新绘图对象的图层。\r\n" +
         "你可以写任何名字。\r\n" +
         "程序将在绘图或模板中查找图层。\r\n" +
         "如果没有找到，就会创建一个新层。",
      "Capa para nuevos objetos de dibujo.\r\n" +
        "Puede escribir cualquier nombre.\r\n" +
        "El programa encontrará la capa en el dibujo o plantilla.\r\n" +
        "Y si no la encuentra, se creará una nueva capa.",
      "Calque pour les nouveaux objets de dessin.\r\n" +
        "Vous pouvez écrire n'importe quel nom.\r\n" +
        "Le programme trouvera le calque dans le dessin ou le modèle.\r\n" +
        "Et s'il ne le trouve pas, un nouveau calque sera créé.",
      "Yeni çizim nesneleri için katman.\r\n" +
        "Herhangi bir ad yazabilirsiniz.\r\n" +
        "Program katmanı çizimde veya şablonda bulacaktır.\r\n" +
        "Ve bulamazsa, yeni bir katman oluşturulacaktır."};

    public static readonly string[] DwgMaterialTip = {
      "Material for new drawing objects.\r\n" +
        "You can write any name.\r\n" +
        "The program will find the material in the drawing or template.\r\n" +
        "And if it doesn't find it, a new material will be created.",
      "Материал для новых объектов чертежа.\r\n" +
        "Вы можете написать любое название.\r\n" +
        "Программа найдет материал в чертеже или в шаблоне.\r\n" +
        "А если не найдет - будет создан новый материал.",
      "Materiale per i nuovi oggetti di disegno.\r\n" +
        "Puoi scrivere qualsiasi nome.\r\n" +
        "Il programma troverà il materiale nel disegno o nel modello.\r\n" +
        "E se non lo trova, verrà creato un nuovo materiale.",
      "Material für neue Zeichnungsobjekte.\r\n" +
        "Sie können einen beliebigen Namen schreiben.\r\n" +
        "Das Programm findet das Material in der Zeichnung oder Vorlage.\r\n" +
        "Und wenn es es nicht findet, wird ein neues Material erstellt.",
      "新绘图对象的材料。\r\n" +
        "您可以写任何名称。\r\n" +
        "程序会在图纸或模板中找到材料。\r\n" +
        "如果没有找到，将创建一个新材料。",
      "Material para nuevos objetos de dibujo.\r\n" +
        "Puede escribir cualquier nombre.\r\n" +
        "El programa encontrará el material en el dibujo o plantilla.\r\n" +
        "Y si no lo encuentra, se creará un nuevo material.",
      "Matériau pour les nouveaux objets de dessin.\r\n" +
        "Vous pouvez écrire n'importe quel nom.\r\n" +
        "Le programme trouvera le matériau dans le dessin ou le modèle.\r\n" +
        "Et s'il ne le trouve pas, un nouveau matériau sera créé.",
      "Yeni çizim nesneleri için malzeme.\r\n" +
        "Herhangi bir ad yazabilirsiniz.\r\n" +
        "Program malzemeyi çizimde veya şablonda bulacaktır.\r\n" +
        "Ve bulamazsa, yeni bir malzeme oluşturulacaktır."};

    public static readonly string[] DwgUnits = {
      "Dwg Units",
      "Единицы Dwg",
      "Unità Dwg",
      "Dwg-Einheiten",
      "单位",
      "Unidades Dwg",
      "Unités Dwg",
      "Çizim birimleri"};

    public static readonly string[] DwgUnitsTip = {
      "The value of the INSUNITS system variable.\r\n" +
        "It is important to correctly set up drawing and block units.\r\n" +
        "Otherwise, there will be problems with the scale of inserting blocks into different drawings.\r\n" +
        "In addition plugins A>V>C> choose default values\r\n" +
        "for all settings based on drawing units.\r\n" +
        "Choose inches or millimeters.",
      "Значение системной переменной INSUNITS.\r\n" +
        "Важно правильно настроить единицы чертежа и блоков.\r\n" +
        "Иначе будут проблемы с масштабом вставки блоков в разные чертежи.\r\n" +
        "Кроме того плагины A>V>C> выбирают значения по умолчанию\r\n" +
        "для всех настроек исходя из единиц чертежа.\r\n" +
        "Выберите дюймы или миллиметры.",
      "Il valore della variabile di sistema INSUNITS.\r\n" +
        "È importante impostare correttamente le unità di disegno e blocco.\r\n" +
        "In caso contrario, ci saranno problemi con la scala di inserimento di blocchi in disegni diversi.\r\n" +
        "Inoltre i plugin A>V>C> scelgono i valori predefiniti\r\n" +
        "per tutte le impostazioni basate sulle unità di disegno.\r\n" +
        "Scegli pollici o millimetri.",
      "Der Wert der Systemvariablen INSUNITS.\r\n" +
        "Es ist wichtig, Zeichnungs- und Blockeinheiten richtig einzurichten.\r\n" +
        "Andernfalls treten Probleme mit dem Maßstab beim Einfügen von Blöcken in verschiedene Zeichnungen auf.\r\n" +
        "Außerdem wählen die Plugins A>V>C> Standardwerte\r\n" +
        "für alle Einstellungen basierend auf Zeichnungseinheiten.\r\n" +
        "Wählen Sie Zoll oder Millimeter.",
      "INSUNITS 系统变量的值。\r\n" +
         "正确设置绘图和块单位很重要。\r\n" +
         "否则在不同的图纸中插入方块会出现比例问题。\r\n" +
         "另外插件 A>V>C> 选择默认值\r\n" +
         "基于绘图单位的所有设置。\r\n" +
         "选择英寸或毫米。",
      "El valor de la variable del sistema INSUNITS.\r\n" +
        "Es importante configurar correctamente las unidades de dibujo y bloques.\r\n" +
        "De lo contrario, habrá problemas con la escala de inserción de bloques en diferentes dibujos.\r\n" +
        "Además, los complementos A>V>C> eligen valores predeterminados\r\n" +
        "para todas las configuraciones basadas en unidades de dibujo.\r\n" +
        "Elija pulgadas o milímetros.",
      "La valeur de la variable système INSUNITS.\r\n" +
        "Il est important de configurer correctement les unités de dessin et de bloc.\r\n" +
        "Sinon, il y aura des problèmes avec l'échelle d'insertion de blocs dans différents dessins.\r\n" +
        "De plus, les plug-ins A>V>C> choisissent les valeurs par défaut\r\n" +
        "pour tous les paramètres basés sur les unités de dessin.\r\n" +
        "Choisissez pouces ou millimètres.",
      "INSUNITS sistem değişkeninin değeri.\r\n" +
        "Çizim ve blok birimlerini doğru şekilde ayarlamak önemlidir.\r\n" +
        "Aksi takdirde, blokların farklı çizimlere eklenmesi ölçeğinde sorunlar olacaktır.\r\n" +
        "Ayrıca A>V>C> eklentileri varsayılan değerleri seçer\r\n" +
        "çizim birimlerine dayalı tüm ayarlar için.\r\n" +
        "İnç veya milimetre seçin."};

    public static readonly string[] DwgUpdated = {
      "Dwg Updated",
      "DWG обновлен",
      "DWG aggiornato",
      "Dwg aktualisiert",
      "更新日期",
      "Dibujo actualizado",
      "Dessin mis à jour",
      "Çizim güncellendi"};

    public static readonly string[] DwgUpdatedTip = {
      "The date the drawing was last saved.",
      "Дата последнего сохранения чертежа.",
      "La data dell'ultimo salvataggio del disegno.",
      "Das Datum, an dem die Zeichnung zuletzt gespeichert wurde.",
      "上次修改图形文件的日期。",
      "La fecha en que se guardó el dibujo por última vez.",
      "La date de la dernière sauvegarde du dessin.",
      "Çizimin en son kaydedildiği tarih."};

    public static readonly string[] Filename = {
      "File Name",
      "Имя файла",
      "Nome del file",
      "Dateiname",
      "文件名",
      "Nombre de archivo",
      "Nom de fichier",
      "Dosya adı"};

    public static readonly string[] FilenameTip = {
      "File Name",
      "Имя файла",
      "Nome del file",
      "Dateiname",
      "文件名",
      "Nombre de archivo",
      "Nom de fichier",
      "Dosya adı"};

    public static readonly string[] Folder = {
      "Folder",
      "Папка",
      "Cartella",
      "Ordner",
      "文件夹",
      "Carpeta",
      "Dossier",
      "Klasör"};

    public static readonly string[] FolderTip = {
      "The path to the file",
      "Путь к файлу",
      "Il percorso del file",
      "Der Pfad zur Datei",
      "文件路径",
      "La ruta al archivo",
      "Le chemin vers le fichier",
      "Dosyanın yolu"};

    public static readonly string[] HyperlinkBaseTip = {
      "The base address for all object hyperlinks in this drawing.\r\n" +
        "The URL of a site on the Internet or the address of a folder on disk.",
      "Базовый адрес для всех гиперссылок объектов данного чертежа.\r\n" +
        "URL сайта в интернете или адрес папки на диске.",
      "L'indirizzo di base per tutti i collegamenti ipertestuali agli oggetti in questo disegno.\r\n" +
        "L'URL di un sito su Internet o l'indirizzo di una cartella su disco.",
      "Die Basisadresse für alle Objekt-Hyperlinks in dieser Zeichnung.\r\n" +
        "Die URL einer Website im Internet oder die Adresse eines Ordners auf der Festplatte.",
      "此图形中所有对象超链接的基地址。\r\n" +
        "Internet 上站点的 URL 或磁盘上文件夹的地址。",
      "La dirección base para todos los hipervínculos de objetos en este dibujo.\r\n" +
        "La URL de un sitio en Internet o la dirección de una carpeta en disco.",
      "L'adresse de base pour tous les liens hypertexte d'objets dans ce dessin.\r\n" +
        "L'URL d'un site sur Internet ou l'adresse d'un dossier sur disque.",
      "Bu çizimdeki tüm nesne köprüleri için temel adres.\r\n" +
        "İnternet'teki bir sitenin URL'si veya diskteki bir klasörün adresi."};

    public static readonly string[] InDwg = {
      "In Dwg",
      "В чертеже",
      "In Dwg",
      "In Dwg",
      "编辑时长",
      "En Dwg",
      "Dans Dwg",
      "Çizimde"};

    public static readonly string[] InDwgTip = {
      "How long has the drawing been edited.",
      "Сколько времени уже редактируется чертеж.",
      "Da quanto tempo è stato modificato il disegno.",
      "Wie lange wurde die Zeichnung bearbeitet.",
      "绘图已编辑多长时间。",
      "Cuánto tiempo se ha editado el dibujo.",
      "Depuis combien de temps le dessin est-il modifié.",
      "Çizim ne kadar süredir düzenleniyor."};

    public static readonly string[] Keywords = {
      "Keywords",
      "Ключевые слова",
      "Parole",
      "Schlüsselwörter",
      "关键词(标记)",
      "Palabras clave",
      "Mots-clés",
      "Anahtar kelimeler"};

    public static readonly string[] KeywordsTip = {
      "Any words for the convenience of finding a drawing",
      "Любые слова для удобства поиска чертежа",
      "Qualsiasi parola per la comodità di trovare un disegno",
      "Irgendwelche Worte für die Bequemlichkeit, eine Zeichnung zu finden",
      "关键字方便查找图形的任何单词,windows10中显示为标记列",
      "Cualquier palabra para la comodidad de encontrar un dibujo",
      "N'importe quel mot pour la commodité de trouver un dessin",
      "Bir çizim bulmanın kolaylığı için herhangi bir kelime"};

    public static readonly string[] LastSavedBy = {
      "Saved by",
      "Сохранил",
      "Salvato da",
      "Gemerkt von",
      "保存者",
      "Guardado por",
      "Enregistré par",
      "Kaydeden"};

    public static readonly string[] LastSavedByTip = {
      "Who last saved the drawing.",
      "Кто последним сохранил чертеж.",
      "Chi per ultimo ha salvato il disegno.",
      "Wer hat die Zeichnung zuletzt gespeichert?",
      "谁最后保存了绘图。",
      "Quién guardó el dibujo por última vez.",
      "Qui a enregistré le dessin en dernier.",
      "Çizimi en son kim kaydetti."};

    public static readonly string[] Multiplier = {
      "Multiplier",
      "Множитель",
      "Moltiplicatore",
      "Multiplikator",
      "乘数",
      "Multiplicador",
      "Multiplicateur",
      "Çarpan"};

    public static readonly string[] MultiplierTip = {
      "The number by which the number of objects will be multiplied.\r\n" +
        "Use to calculate the number of parts in a batch.",
      "Число, на которое будет умножено количество объектов.\r\n" +
        "Используйте для вычисления количества деталей в партии.",
      "Il numero per il quale verrà moltiplicato il numero di oggetti.\r\n" +
        "Utilizzare per calcolare il numero di parti in una serie.",
      "Die Zahl, mit der die Anzahl der Objekte multipliziert wird.\r\n" +
        "Wird verwendet, um die Anzahl der Teile in einer Serie zu berechnen.",
      "对象数量将乘以的数字。\r\n" +
         "用于计算批次中的零件数量。",
      "El número por el cual se multiplicará el número de objetos.\r\n" +
        "Úselo para calcular el número de piezas en un lote.",
      "Le nombre par lequel le nombre d'objets sera multiplié.\r\n" +
        "Utilisez pour calculer le nombre de pièces dans un lot.",
      "Nesne sayısının çarpılacağı sayı.\r\n" +
        "Bir partideki parça sayısını hesaplamak için kullanın."};

    public static readonly string[] NumberAssemblies = {
      "Number of Assemblies",
      "Количество сборок",
      "Numero di assemblee",
      "Anzahl Baugruppen",
      "组件数量",
      "Número de ensamblajes",
      "Nombre d'assemblages",
      "Montaj sayısı"};

    public static readonly string[] NumberAssembliesTip = {
      "The number of assembly blocks in the drawing.\r\n" +
        "The numbering of assemblies will continue From this number.",
      "Количество блоков-сборок в чертеже.\r\n" +
        "С этой цифры будет продолжена нумерация сборок.",
      "Il numero di blocchi di assieme nel disegno.\r\n" +
        "La numerazione delle assemblee continuerà da questo numero.",
      "Die Anzahl der Montageblöcke in der Zeichnung.\r\n" +
        "Die Nummerierung der Baugruppen wird ab dieser Nummer fortgesetzt.",
      "绘图中的装配块数。\r\n" +
         "组件的编号将从这个编号继续。",
      "El número de bloques de ensamblaje en el dibujo.\r\n" +
        "La numeración de ensamblajes continuará desde este número.",
      "Le nombre de blocs d'assemblage dans le dessin.\r\n" +
        "La numérotation des assemblages continuera à partir de ce nombre.",
      "Çizimdeki montaj bloklarının sayısı.\r\n" +
        "Montajların numaralandırılması bu numaradan devam edecektir."};

    public static readonly string[] NumberDetails = {
      "Number of Details",
      "Количество деталей",
      "Numero di dettagli",
      "Anzahl der Details",
      "细节数量",
      "Número de detalles",
      "Nombre de détails",
      "Detay sayısı"};

    public static readonly string[] NumberDetailsTip = {
      "The number of parts in the drawing.\r\n" +
        "From this figure, the numbering of parts can be continued.",
      "Количество деталей в чертеже.\r\n" +
        "С этой цифры может быть продолжена нумерация деталей.",
      "Il numero di parti nel disegno.\r\n" +
        "Da questa figura si può continuare la numerazione delle parti.",
      "Die Anzahl der Teile in der Zeichnung.\r\n" +
        "Von dieser Figur aus kann die Nummerierung der Teile fortgesetzt werden.",
      "图形中的零件数。\r\n" +
         "根据此图，可以继续对部件进行编号。",
      "El número de piezas en el dibujo.\r\n" +
        "Desde esta cifra, se puede continuar la numeración de piezas.",
      "Le nombre de pièces dans le dessin.\r\n" +
        "À partir de ce chiffre, la numérotation des pièces peut être poursuivie.",
      "Çizimdeki parça sayısı.\r\n" +
        "Bu rakamdan parçaların numaralandırılması devam ettirilebilir."};

    public static readonly string[] Revision = {
      "Revision",
      "Ревизия",
      "Revisione",
      "Revision",
      "修订",
      "Revisión",
      "Révision",
      "Revizyon"};

    public static readonly string[] RevisionTip = {
      "The number or index of the current version of the drawing changes.\r\n" +
        "The field has a built-in calculator for calculating mathematical expressions.",
      "Номер или индекс текущего варианта изменений чертежа.\r\n" +
        "В поле встроен калькулятор для вычисления математических выражений.",
      "Il numero o l'indice della versione corrente del disegno cambia.\r\n" +
        "Il campo ha una calcolatrice incorporata per il calcolo delle espressioni matematiche.",
      "Die Nummer oder der Index der aktuellen Version der Zeichnung ändert sich.\r\n" +
        "Das Feld verfügt über einen integrierten Taschenrechner zur Berechnung mathematischer Ausdrücke.",
      "图形当前版本的编号或索引更改。\r\n" +
         "该字段具有用于计算数学表达式的内置计算器。",
      "El número o índice de la versión actual del dibujo cambia.\r\n" +
        "El campo tiene una calculadora integrada para calcular expresiones matemáticas.",
      "Le numéro ou l'index de la version actuelle du dessin change.\r\n" +
        "Le champ dispose d'une calculatrice intégrée pour calculer des expressions mathématiques.",
      "Çizimin mevcut sürümünün numarası veya dizini değişir.\r\n" +
        "Alan, matematiksel ifadeleri hesaplamak için yerleşik bir hesap makinesine sahiptir."};

    public static readonly string[] Subject = {
      "Subject",
      "Тема",
      "Soggetto",
      "Gegenstand",
      "主题",
      "Asunto",
      "Sujet",
      "Konu"};

    public static readonly string[] SubjectTip = {
      "Purpose of the drawing. You can write down the customer's name.",
      "Предназначение чертежа. Можно записать имя заказчика.",
      "Scopo del disegno. Puoi scrivere il nome del cliente.",
      "Zweck der Zeichnung. Sie können den Namen des Kunden aufschreiben.",
      "绘图的目的。 您可以写下客户的姓名。",
      "Propósito del dibujo. Puede escribir el nombre del cliente.",
      "Objectif du dessin. Vous pouvez noter le nom du client.",
      "Çizimin amacı. Müşterinin adını yazabilirsiniz."};

    public static readonly string[] Title = {
      "Title",
      "Заглавие",
      "Titolo",
      "Titel",
      "标题",
      "Título",
      "Titre",
      "Başlık"};

    public static readonly string[] TitleTip = {
      "Project name, title",
      "Название проекта, заголовок",
      "Nome progetto, titolo",
      "Projektname, Titel",
      "项目名称、标题",
      "Nombre del proyecto, título",
      "Nom du projet, titre",
      "Proje adı, başlık"};

    public static readonly string[] UserTimer = {
      "User Timer",
      "Таймер пользователя",
      "Timer utente",
      "Benutzer-Timer",
      "用户计时器",
      "Temporizador de usuario",
      "Minuterie utilisateur",
      "Kullanıcı zamanlayıcısı"};

    public static readonly string[] UserTimerTip = {
      "How much time was spent editing the drawing.\r\n" +
        "This counter can be reset at any time with the _Time command.",
      "Сколько времени потрачено на редактирование чертежа.\r\n" +
        "Этот счетчик можно сбросить в любой момент командой _Time.",
      "Quanto tempo è stato dedicato alla modifica del disegno.\r\n" +
        "Questo contatore può essere azzerato in qualsiasi momento con il comando _Time.",
      "Wie viel Zeit wurde für die Bearbeitung der Zeichnung aufgewendet?\r\n" +
        "Dieser Zähler kann jederzeit mit dem Befehl _Time zurückgesetzt werden.",
      "编辑图形花费了多少时间。\r\n" +
         "此计时器可以随时使用 _Time 命令重置。",
      "Cuánto tiempo se dedicó a editar el dibujo.\r\n" +
        "Este contador se puede restablecer en cualquier momento con el comando _Time.",
      "Combien de temps a été consacré à la modification du dessin.\r\n" +
        "Ce compteur peut être réinitialisé à tout moment avec la commande _Time.",
      "Çizimi düzenlemek için ne kadar zaman harcandı.\r\n" +
        "Bu sayaç _Time komutuyla herhangi bir zamanda sıfırlanabilir."};

    public static readonly string[] DrawingProperties = {
      "Drawing properties",
      "Свойства чертежа",
      "Proprietà del disegno",
      "Zeichnungseigenschaften",
      "图纸属性",
      "Propiedades del dibujo",
      "Propriétés du dessin",
      "Çizim özellikleri"};

    public static readonly string[] CustomProperties = {
      "Custom",
      "Пользовательские",
      "Personalizzate",
      "Benutzerspezifisch",
      "习惯",
      "Personalizado",
      "Personnalisé",
      "Özel"};

    // ========================================================================================================
    // DTPart
    // ========================================================================================================

    public static readonly string[] Part = {
      "Part",
      "Деталь",
      "Dettaglio",
      "Detail",
      "部分",
      "Pieza",
      "Pièce",
      "Parça"};

    public static readonly string[] Details = {
      "Details",
      "Детали",
      "Dettagli",
      "Einzelheiten",
      "细节数量",
      "Detalles",
      "Détails",
      "Detaylar"};

    public static readonly string[] Row = {
      "#",
      "№",
      "#",
      "#",
      "#",
      "#",
      "#",
      "#"};

    public static readonly string[] Quantity = {
      "Quantity",
      "Количество",
      "Quantità",
      "Menge",
      "数量",
      "Cantidad",
      "Quantité",
      "Miktar"};

    public static readonly string[] RightQuantity = {
      "Right Quantity",
      "Кол-во прямых",
      "Numero di corretti",
      "Anzahl der Richtigen",
      "正确的数量",
      "Cantidad derecha",
      "Quantité droite",
      "Sağ miktar"};

    public static readonly string[] MirrorQuantity = {
      "Mirror Quantity",
      "Кол-во зеркальных",
      "Numero di specchio",
      "Anzahl der Gespiegelten",
      "镜像数量",
      "Cantidad espejo",
      "Quantité miroir",
      "Ayna miktar"};

    public static readonly string[] QuantityPerAssembly = {
      "Quantity per assembly",
      "Кол-во в сборке",
      "Quantità per assemblaggio",
      "Menge pro Baugruppe",
      "每个组件的数量",
      "Cantidad por ensamblaje",
      "Quantité par assemblage",
      "Montaj başına miktar"};

    public static readonly string[] RightMirror = {
      "Right+Mirror",
      "Кол-во шт+Зеркальных",
      "Corretti+Specchio",
      "Richtige+Gespiegelte",
      "件+镜像",
      "Derecha+Espejo",
      "Droite+Miroir",
      "Sağ+Ayna"};

    public static readonly string[] Pcs = {
      "pcs",
      "шт.",
      "pezzi",
      "Stck",
      "件",
      "pcs",
      "pcs",
      "adet"};

    public static readonly string[] MirrorPcs = {
      "mirror",
      "зерк.",
      "specchio",
      "Spiegel",
      "镜像",
      "espejo",
      "miroir",
      "ayna"};

    // =======================================================================================================
    // Leader
    // =======================================================================================================

    public static readonly string[] Leader = {
      "Leader",
      "Выноска",
      "Direttrice",
      "Führungslinie",
      "多重引线",
      "Directriz",
      "Ligne de repère",
      "Çizgi"};

    public static readonly string[] Leaders = {
      "Leaders",
      "Выноски",
      "Direttrice",
      "Führungslinie",
      "多重引线",
      "Directrices",
      "Lignes de repère",
      "Çizgiler"};

    public static readonly string[] Format = {
      "Format",
      "Формат",
      "Formato",
      "Format",
      "格式",
      "Formato",
      "Format",
      "Biçim"};

    public static readonly string[] FormatTip = {
      "Leader text.\r\n" +
        "For Leaders with a block, you can edit the attribute of the block if there is only one attribute.\r\n" +
        "If you write any substitution in the text, the Leader will become 'smart'\r\n" +
        "and will try to load the substitution value From the object under the arrow.",
      "Текст выноски.\r\n" +
        "У выносок с блоком, можно редактировать атрибут блока, еcли атрибут только один.\r\n" +
        "Если записать в текст любую подстановку, то выноска станет 'умной'\r\n" +
        "и попробует загрузить значение подстановки из объекта под стрелкой.",
      "Testo di Direttrice.\r\n" +
        "Per i Direttrice con un blocco, è possibile modificare l'attributo del blocco se è presente un solo attributo.\r\n" +
        "Se scrivi qualsiasi sostituzione nel testo, il Direttrice diventerà 'intelligente'\r\n" +
        "e proverà a caricare il valore di sostituzione dall'oggetto sotto la freccia.",
      "Führungslinie-Text.\r\n" +
        "Bei Führungslinie mit einem Block können Sie das Attribut des Blocks bearbeiten, wenn nur ein Attribut vorhanden ist.\r\n" +
        "Wenn Sie eine Ersetzung in den Text schreiben, wird das Führungslinie 'intelligent'\r\n" +
        "und versucht, den Ersatzwert aus dem Objekt unter dem Pfeil zu laden.",
      "引线文本。\r\n" +
         "对于具有块的引线，如果只有一个属性，则可以编辑块的属性。\r\n" +
         "如果你在文本中写任何替换，Leader 会变得'聪明'\r\n" +
         "并且会尝试从箭头下的对象加载替换值。",
      "Texto de directriz.\r\n" +
        "Para directrices con un bloque, puede editar el atributo del bloque si solo hay un atributo.\r\n" +
        "Si escribe cualquier sustitución en el texto, la directriz se volverá 'inteligente'\r\n" +
        "e intentará cargar el valor de sustitución del objeto debajo de la flecha.",
      "Texte de ligne de repère.\r\n" +
        "Pour les lignes de repère avec un bloc, vous pouvez modifier l'attribut du bloc s'il n'y a qu'un seul attribut.\r\n" +
        "Si vous écrivez une substitution dans le texte, la ligne de repère deviendra 'intelligente'\r\n" +
        "et essaiera de charger la valeur de substitution à partir de l'objet sous la flèche.",
      "Çizgi metni.\r\n" +
        "Bloğu olan çizgiler için, yalnızca bir öznitelik varsa bloğun özniteliğini düzenleyebilirsiniz.\r\n" +
        "Metinde herhangi bir ikame yazarsanız, çizgi 'akıllı' hale gelecektir\r\n" +
        "ve okun altındaki nesneden ikame değerini yüklemeye çalışacaktır."};

    // ================================================================================================================
    // Material, Cover
    // ================================================================================================================

    public static readonly string[] Material = {
      "Material",
      "Материал",
      "Materiale",
      "Material",
      "材料",
      "Material",
      "Matériau",
      "Malzeme"};

    public static readonly string[] Materials = {
      "Materials",
      "Материалы",
      "Materiale",
      "Material",
      "材料",
      "Materiales",
      "Matériaux",
      "Malzemeler"};

    public static readonly string[] MaterialTip = {
      "The name of the rendering material that AVC plugins use as the material From which the part is made.",
      "Название материала рендеринга, который плагины AVC используют как материал из которого изготовлена деталь.",
      "Il nome del materiale di rendering utilizzato dai plugin AVC come materiale da cui è realizzata la parte.",
      "Der Name des Rendering-Materials, das AVC-Plugins als Material verwenden, aus dem das Teil erstellt wird.",
      "AVC 插件用作制作零件的材质的渲染材质的名称。",
      "El nombre del material de renderizado que usan los complementos AVC como material del que está hecha la pieza.",
      "Le nom du matériau de rendu que les plug-ins AVC utilisent comme matériau à partir duquel la pièce est fabriquée.",
      "AVC eklentilerinin parçanın yapıldığı malzeme olarak kullandığı işleme malzemesinin adı."};

    public static readonly string[] Cover = {
      "Cover",
      "Покрытие",
      "Rivestimento",
      "Belag",
      "覆盖",
      "Cubierta",
      "Revêtement",
      "Kaplama"};

    public static readonly string[] Covers = {
      "Covers",
      "Покрытия",
      "Rivestimenti",
      "Belag",
      "覆盖",
      "Cubiertas",
      "Revêtements",
      "Kaplamalar"};

    public static readonly string[] MaterialId = {
      "Material ID",
      "Материал - ID",
      "Materiale ID",
      "Material ID",
      "材料 ID",
      "Material ID",
      "Matériau ID",
      "Malzeme ID"};

    public static readonly string[] MaterialHandle = {
      "Material Handle",
      "Материал - Хэндл",
      "Materiale Handle",
      "Material Handle",
      "材料 Handle",
      "Material Handle",
      "Matériau Handle",
      "Malzeme Tanıtıcısı"};

    public static readonly string[] Article = {
      "Article",
      "Артикул",
      "Articolo",
      "Code",
      "代码",
      "Artículo",
      "Article",
      "Ürün Kodu"};

    public static readonly string[] ArticleTip = {
      "Long digital code of the material.\r\n" +
        "Use for procurement and for link with databases.\r\n" +
        "The article must be unique for all drawings.\r\n" +
        "And it should match the same materials in different drawings,\r\n" +
        "even if you are a little mistaken in the name of the material.",
      "Длинный цифровой код материала.\r\n" +
        "Используйте для закупок и для связи с базами данных.\r\n" +
        "Артикул должен быть уникальным для всех чертежей.\r\n" +
        "И он должен совпадать у одинаковых материалов в разных чертежах,\r\n" +
        "даже если вы немного ошиблись в названии материала.",
      "Codice digitale lungo del materiale.\r\n" +
        "Utilizzare per l'approvvigionamento e per il collegamento con i database.\r\n" +
        "L'articolo deve essere unico per tutti i disegni.\r\n" +
        "E dovrebbe corrispondere agli stessi materiali in diversi disegni,\r\n" +
        "anche se sbagli un po' nel nome del materiale.",
      "Langer digitaler Code des Materials.\r\n" +
        "Verwendung zur Beschaffung und zur Verknüpfung mit Datenbanken.\r\n" +
        "Der Artikel muss für alle Zeichnungen eindeutig sein.\r\n" +
        "Und es sollte mit den gleichen Materialien in verschiedenen Zeichnungen übereinstimmen,\r\n" +
        "auch wenn Sie sich im Namen des Materials ein wenig irren.",
      "材料的长数字代码。\r\n" +
         "用于采购和与数据库的链接。\r\n" +
         "对于所有图纸，代码必须是唯一的。\r\n" +
         "并且应该在不同的图纸中匹配相同的材料，\r\n" +
         "即使你对材料的名称有一点误解。",
      "Código digital largo del material.\r\n" +
        "Úselo para adquisiciones y para vincular con bases de datos.\r\n" +
        "El artículo debe ser único para todos los dibujos.\r\n" +
        "Y debe coincidir con los mismos materiales en diferentes dibujos,\r\n" +
        "incluso si se equivoca un poco en el nombre del material.",
      "Code numérique long du matériau.\r\n" +
        "À utiliser pour les achats et pour le lien avec les bases de données.\r\n" +
        "L'article doit être unique pour tous les dessins.\r\n" +
        "Et il doit correspondre aux mêmes matériaux dans différents dessins,\r\n" +
        "même si vous vous trompez un peu sur le nom du matériau.",
      "Malzemenin uzun dijital kodu.\r\n" +
        "Satın alma ve veritabanlarıyla bağlantı için kullanın.\r\n" +
        "Ürün kodu tüm çizimler için benzersiz olmalıdır.\r\n" +
        "Ve farklı çizimlerde aynı malzemelerle eşleşmelidir,\r\n" +
        "malzemenin adında biraz yanılsanız bile."};

    public static readonly string[] MaterialKindTip = {
      "Kind, type of material. \r\n" +
        "For grouping materials in the purchasing tables.",
      "Тип, сорт, вид материала. \r\n" +
        "Для группировки материалов в таблицах закупок.",
      "Tipo, tipo di materiale. \r\n" +
        "Per raggruppare i materiali nelle tabelle degli acquisti.",
      "Art, Materialart. \r\n" +
        "Zur Gruppierung von Materialien in Einkaufstabellen.",
      "材料的种类、类型。 \r\n" +
         "用于在采购表中对材料进行分组。",
      "Tipo de material. \r\n" +
        "Para agrupar materiales en las tablas de compras.",
      "Type de matériau. \r\n" +
        "Pour regrouper les matériaux dans les tableaux d'achat.",
      "Malzeme türü. \r\n" +
        "Satın alma tablolarında malzemeleri gruplamak için."};

    public static readonly string[] MaterialHyperlinkTip = {
      "The address of the material page on the manufacturer's or supplier's website on the Internet.\r\n" +
        "The hyperlink can be used in Excel for the HYPERLINK function.",
      "Адрес странички материала на сайте производителя или поставщика в Интернете.\r\n" +
        "Гиперссылка может использоваться в Excel для функции HYPERLINK.",
      "L'indirizzo della pagina del materiale sul sito Web del produttore o del fornitore su Internet.\r\n" +
        "Il collegamento ipertestuale può essere utilizzato in Excel per la funzione HYPERLINK.",
      "Die Adresse der Materialseite auf der Website des Herstellers oder Lieferanten im Internet.\r\n" +
        "Der Hyperlink kann in Excel für die HYPERLINK-Funktion verwendet werden.",
      "材料页面在互联网上制造商或供应商网站的地址。\r\n" +
         "超链接可以在 Excel 中用于 HYPERLINK 函数。",
      "La dirección de la página del material en el sitio web del fabricante o proveedor en Internet.\r\n" +
        "El hipervínculo se puede usar en Excel para la función HYPERLINK.",
      "L'adresse de la page du matériau sur le site Web du fabricant ou du fournisseur sur Internet.\r\n" +
        "Le lien hypertexte peut être utilisé dans Excel pour la fonction HYPERLINK.",
      "Malzeme sayfasının İnternet'teki üreticinin veya tedarikçinin web sitesindeki adresi.\r\n" +
        "Köprü, Excel'de HYPERLINK işlevi için kullanılabilir."};

    public static readonly string[] Supplier = {
      "Supplier",
      "Поставщик",
      "Fornitore",
      "Lieferant",
      "供应商",
      "Proveedor",
      "Fournisseur",
      "Tedarikçi"};

    public static readonly string[] SupplierTip = {
      "Supplier or manufacturer of the material.",
      "Поставщик или производитель материала.",
      "Fornitore o produttore del materiale.",
      "Lieferant oder Hersteller des Materials.",
      "材料的供应商或制造商。",
      "Proveedor o fabricante del material.",
      "Fournisseur ou fabricant du matériau.",
      "Malzemenin tedarikçisi veya üreticisi."};

    public static readonly string[] ImagePath = {
      "Image",
      "Изображение",
      "Immagine",
      "Bild",
      "图片",
      "Imagen",
      "Image",
      "Görüntü"};

    public static readonly string[] ImportBadClipboard = {
      "The clipboard does not contain catalog data: a line of {0} Tab-separated fields is expected.",
      "Буфер обмена не содержит данных каталога: ожидается строка из {0} полей, разделенных Tab.",
      "Gli appunti non contengono dati di catalogo: è prevista una riga di {0} campi separati da Tab.",
      "Die Zwischenablage enthält keine Katalogdaten: erwartet wird eine Zeile mit {0} durch Tab getrennten Feldern.",
      "剪贴板不包含目录数据：需要一行由 Tab 分隔的 {0} 个字段。",
      "El portapapeles no contiene datos de catálogo: se espera una línea de {0} campos separados por Tab.",
      "Le presse-papiers ne contient pas de données de catalogue : une ligne de {0} champs séparés par Tab est attendue.",
      "Pano katalog verisi içermiyor: Tab ile ayrılmış {0} alandan oluşan bir satır bekleniyor."};

    public static readonly string[] ImportBadValue = {
      "⚠️ Import: field {0} ({1}) - cannot convert the value \"{2}\". The old value is kept.",
      "⚠️ Импорт: поле {0} ({1}) - не удалось преобразовать значение \"{2}\". Оставлено старое значение.",
      "⚠️ Importazione: campo {0} ({1}) - impossibile convertire il valore \"{2}\". Il vecchio valore viene mantenuto.",
      "⚠️ Import: Feld {0} ({1}) - der Wert \"{2}\" kann nicht konvertiert werden. Der alte Wert bleibt erhalten.",
      "⚠️ 导入：字段 {0}（{1}）- 无法转换值 \"{2}\"。保留旧值。",
      "⚠️ Importación: campo {0} ({1}) - no se puede convertir el valor \"{2}\". Se conserva el valor anterior.",
      "⚠️ Importation : champ {0} ({1}) - impossible de convertir la valeur \"{2}\". L'ancienne valeur est conservée.",
      "⚠️ İçe aktarma: alan {0} ({1}) - \"{2}\" değeri dönüştürülemiyor. Eski değer korunuyor."};

    public static readonly string[] ImportImageFailed = {
      "⚠️ Import: the image could not be loaded \"{0}\". {1}",
      "⚠️ Импорт: не удалось загрузить картинку \"{0}\". {1}",
      "⚠️ Importazione: impossibile caricare l'immagine \"{0}\". {1}",
      "⚠️ Import: das Bild \"{0}\" konnte nicht geladen werden. {1}",
      "⚠️ 导入：无法加载图片 \"{0}\"。{1}",
      "⚠️ Importación: no se pudo cargar la imagen \"{0}\". {1}",
      "⚠️ Importation : impossible de charger l'image \"{0}\". {1}",
      "⚠️ İçe aktarma: \"{0}\" görüntüsü yüklenemedi. {1}"};

    public static readonly string[] ImagePathTip = {
      "A path to a file containing a material image or an image URL on the internet. \r\n" +
        "Can be used in Excel for the IMAGE function. However, this is not a texture for rendering.",
      "Путь к файлу с картинкой материала или URL картинки в интернете. \r\n" +
        "Можно использовать в Excel для функции IMAGE. Но это не текстура для рендера.",
      "Un percorso a un file contenente un'immagine del materiale o un URL dell'immagine su Internet. \r\n" +
        "Può essere utilizzato in Excel per la funzione IMMAGINE. Tuttavia, questa non è una texture per il rendering.",
      "Ein Pfad zu einer Datei, die ein Materialbild oder eine Bild-URL im Internet enthält. \r\n" +
        "Kann in Excel für die IMAGE-Funktion verwendet werden. Dies ist jedoch keine Textur für das Rendering.",
      "包含材料图像的文件路径或互联网上的图像 URL。 \r\n" +
        "可以在 Excel 中用于 IMAGE 函数。但是，这不是渲染纹理。",
      "Una ruta a un archivo que contiene una imagen del material o una URL de imagen en Internet. \r\n" +
        "Puede utilizarse en Excel para la función IMAGEN. Sin embargo, esto no es una textura para renderizar.",
      "Un chemin vers un fichier contenant une image de matériau ou une URL d'image sur Internet. \r\n" +
        "Peut être utilisé dans Excel pour la fonction IMAGE. Cependant, ce n'est pas une texture pour le rendu.",
      "Malzeme görüntüsü içeren bir dosyaya veya internetteki bir görüntü URL'sine giden bir yol. \r\n" +
        "Excel'de IMAGE fonksiyonu için kullanılabilir. Ancak, bu, render için bir doku değildir."};

    public static readonly string[] LengthMargin = {
      "Length margin",
      "Припуск по длине",
      "Margine lunghezza",
      "Längenzugabe",
      "长度余量",
      "Margen de longitud",
      "Marge de longueur",
      "Uzunluk payı"};

    public static readonly string[] LengthMarginTip = {
      "An additional allowance for the length of each part made of this material.\r\n" +
        "Added to the part length, this gives the blank size for sawing.\r\n" +
        "Used to secure the blank on the machine for subsequent finish milling.\r\n" +
        "The blank length of a part with an allowance can be obtained in tables using the %blanklength% substitution.",
      "Дополнительный припуск к длине каждой детали из этого материала.\r\n" +
        "В сумме с длиной детали дает размер заготовки для напилки.\r\n" +
        "Используется для закрепления заготовки на станке и дальнейшей чистовой фрезеровки детали.\r\n" +
        "Длину заготовки детали с припуском можно получить в таблицах с помощью подстановки %blanklength%",
      "Un'ulteriore tolleranza per la lunghezza di ogni parte realizzata con questo materiale.\r\n" +
        "Aggiunto alla lunghezza della parte, questo dà la dimensione del grezzo per la segatura.\r\n" +
        "Utilizzato per fissare il grezzo sulla macchina per la successiva fresatura di finitura.\r\n" +
        "La lunghezza del grezzo di una parte con tolleranza può essere ottenuta nelle tabelle utilizzando la sostituzione %blanklength%.",
      "Eine zusätzliche Zugabe für die Länge jedes Teils aus diesem Material.\r\n" +
        "Zusätzlich zur Teilelänge ergibt dies die Rohlinggröße für das Sägen.\r\n" +
        "Wird verwendet, um den Rohling auf der Maschine für die anschließende Endbearbeitung zu sichern.\r\n" +
        "Die Rohlinglänge eines Teils mit Zugabe kann in Tabellen mit der Substitution %blanklength% erhalten werden.",
      "对由此材料制成的每个零件的长度的额外公差。\r\n" +
         "加上零件长度，这给出了锯切的毛坯尺寸。\r\n" +
         "用于在机器上固定毛坯以进行后续精加工铣削。\r\n" +
         "使用 %blanklength% 替换可以在表中获得带有余量的零件毛坯长度。",
      "Una tolerancia adicional para la longitud de cada pieza hecha de este material.\r\n" +
        "Agregado a la longitud de la pieza, esto da el tamaño en bruto para el aserrado.\r\n" +
        "Se utiliza para asegurar la pieza en bruto en la máquina para el posterior fresado de acabado.\r\n" +
        "La longitud en bruto de una pieza con una tolerancia se puede obtener en tablas utilizando la sustitución %blanklength%.",
      "Une tolérance supplémentaire pour la longueur de chaque pièce fabriquée à partir de ce matériau.\r\n" +
        "Ajouté à la longueur de la pièce, cela donne la taille brute pour le classement.\r\n" +
        "Utilisé pour sécuriser la pièce brute sur la machine pour le fraisage de finition ultérieur.\r\n" +
        "La longueur brute d'une pièce avec une tolérance peut être obtenue dans les tableaux en utilisant la substitution %blanklength%.",
      "Bu malzemeden yapılmış her parçanın uzunluğu için ek bir tolerans.\r\n" +
        "Parça uzunluğuna eklenmiş, bu dosyalama için ham boyutu verir.\r\n" +
        "Sonraki bitirme frezeleme için makinede boşluğu güvence altına almak için kullanılır.\r\n" +
        "Bir toleransa sahip bir parçanın ham uzunluğu, %blanklength% ikamesi kullanılarak tablolarla elde edilebilir."};

    public static readonly string[] WidthMargin = {
      "Width margin",
      "Припуск по ширине",
      "Margine larghezza",
      "Breitenzugabe",
      "宽度余量",
      "Margen de ancho",
      "Marge de largeur",
      "Genişlik payı"};

    public static readonly string[] WidthMarginTip = {
      "An additional allowance for the width of each part made of this material.\r\n" +
        "Added to the part width, this gives the blank size for sawing.\r\n" +
        "Used to secure the blank on the machine for subsequent finish milling.\r\n" +
        "The blank width of a part with an allowance can be obtained in tables using the %blankwidth% substitution.",
      "Дополнительный припуск к ширине каждой детали из этого материала.\r\n" +
        "В сумме с шириной детали дает размер заготовки для распила.\r\n" +
        "Используется для закрепления заготовки на станке и дальнейшей чистовой фрезеровки детали.\r\n" +
        "Ширину заготовки детали с припуском можно получить в таблицах с помощью подстановки %blankwidth%",
      "Un'ulteriore tolleranza per la larghezza di ogni parte realizzata con questo materiale.\r\n" +
        "Aggiunto alla larghezza della parte, questo dà la dimensione del grezzo per la segatura.\r\n" +
        "Utilizzato per fissare il grezzo sulla macchina per la successiva fresatura di finitura.\r\n" +
        "La larghezza del grezzo di una parte con tolleranza può essere ottenuta nelle tabelle utilizzando la sostituzione %blankwidth%.",
      "Eine zusätzliche Zugabe für die Breite jedes Teils aus diesem Material.\r\n" +
        "Zusätzlich zur Teilebreite ergibt dies die Rohlinggröße für das Sägen.\r\n" +
        "Wird verwendet, um den Rohling auf der Maschine für die anschließende Endbearbeitung zu sichern.\r\n" +
        "Die Rohlingbreite eines Teils mit Zugabe kann in Tabellen mit der Substitution %blankwidth% erhalten werden.",
      "对由此材料制成的每个零件的宽度的额外公差。\r\n" +
         "加上零件宽度，这给出了锯切的毛坯尺寸。\r\n" +
         "用于在机器上固定毛坯以进行后续精加工铣削。\r\n" +
         "使用 %blankwidth% 替换可以在表中获得带有余量的零件毛坯宽度。",
      "Una tolerancia adicional para el ancho de cada pieza hecha de este material.\r\n" +
        "Agregado al ancho de la pieza, esto da el tamaño en bruto para el aserrado.\r\n" +
        "Se utiliza para asegurar la pieza en bruto en la máquina para el posterior fresado de acabado.\r\n" +
        "El ancho en bruto de una pieza con una tolerancia se puede obtener en tablas utilizando la sustitución %blankwidth%.",
      "Une tolérance supplémentaire pour la largeur de chaque pièce fabriquée à partir de ce matériau.\r\n" +
        "Ajouté à la largeur de la pièce, cela donne la taille brute pour le sciage.\r\n" +
        "Utilisé pour sécuriser la pièce brute sur la machine pour le fraisage de finition ultérieur.\r\n" +
        "La largeur brute d'une pièce avec une tolérance peut être obtenue dans les tableaux en utilisant la substitution %blankwidth%.",
      "Bu malzemeden yapılmış her parçanın genişliği için ek bir tolerans.\r\n" +
        "Parça genişliğine eklenmiş, bu testere için ham boyutu verir.\r\n" +
        "Sonraki bitirme frezeleme için makinede boşluğu güvence altına almak için kullanılır.\r\n" +
        "Bir toleransa sahip bir parçanın ham genişliği, %blankwidth% ikamesi kullanılarak tablolarla elde edilebilir."};
    
    public static readonly string[] MaterialColor = {
      "Material Color",
      "Материал - Цвет",
      "Materiale - Colore",
      "Materialfarbe",
      "材料-颜色",
      "Material - Color",
      "Matériau - Couleur",
      "Malzeme - Renk"};

    public static readonly string[] MaterialColorTip = {
      "Diffuse color of the material. You can write any name for the color. The program will try to recognize it.\r\n" +
        "Write an empty line to show the inherited solid color (ByObject).\r\n" +
        "When changing this color, the program will also change the Ambient color of the material,\r\n" +
        "if it is not inherited From the object (not ByObject).\r\n" +
        "The same color can be assigned to solids and surfaces when changing materials (see General settings)\r\n" +
        "and then you will see this color in any visual style.",
      "Диффузный (diffuse) цвет материала. \r\n" +
        "Можете написать любое название цвета. Программа постарается его распознать.\r\n" +
        "Запишите пустую строку, чтоб показывать унаследованный цвет солида (Inherited = ByObject).\r\n" +
        "При смене этого цвета, программа также поменяет рассеянный (Ambient) цвет материала,\r\n" +
        "если тот не унаследован от объекта (не ByObject).\r\n" +
        "Этот же цвет можно присваивать солидам и поверхностям при смене материала\r\n" +
        "и тогда вы увидите этот цвет в любых визуальных стилях.",
      "Colore diffuso del materiale. Puoi scrivere qualsiasi nome per il colore. Il programma proverà a riconoscerlo.\r\n" +
        "Scrivi una riga vuota per mostrare il colore solido ereditato (ByObject).\r\n" +
        "Quando si cambia questo colore, il programma cambierà anche il colore Ambient del materiale,\r\n" +
        "se non è ereditato dall'oggetto (non ByObject).\r\n" +
        "Lo stesso colore può essere assegnato a solidi e superfici quando si cambiano i materiali (vedi Impostazioni generali)\r\n" +
        "e poi vedrai questo colore in qualsiasi stile visivo.",
      "Diffuse Farbe des Materials. Sie können einen beliebigen Namen für die Farbe schreiben. Das Programm wird versuchen, es zu erkennen.\r\n" +
        "Schreiben Sie eine leere Zeile, um die geerbte Volltonfarbe (ByObject) anzuzeigen.\r\n" +
        "Wenn Sie diese Farbe ändern, ändert das Programm auch die Umgebungsfarbe des Materials,\r\n" +
        "wenn sie nicht vom Objekt (nicht von ByObject) geerbt wird.\r\n" +
        "Beim Materialwechsel kann Volumenkörpern und Flächen die gleiche Farbe zugewiesen werden (siehe Allgemeine Einstellungen)\r\n" +
        "und dann sehen Sie diese Farbe in jedem visuellen Stil.",
      "材料的漫反射颜色。 您可以为颜色写任何名称。 程序将尝试识别它。\r\n" +
         "写一个空行来显示继承的纯色(ByObject)。\r\n" +
         "当改变这个颜色时，程序也会改变材质的Ambient颜色，\r\n" +
         "如果不是继承自对象（不是 ByObject）。\r\n" +
         "更改材质时可以为实体和曲面分配相同的颜色（请参阅常规设置）\r\n" +
         "然后你会在任何视觉风格中看到这种颜色。",
      "Color difuso del material. Puede escribir cualquier nombre para el color. El programa intentará reconocerlo.\r\n" +
        "Escriba una línea vacía para mostrar el color sólido heredado (PorObjeto).\r\n" +
        "Al cambiar este color, el programa también cambiará el color Ambiente del material,\r\n" +
        "si no se hereda del objeto (no PorObjeto).\r\n" +
        "Se puede asignar el mismo color a sólidos y superficies al cambiar materiales (ver Configuración general)\r\n" +
        "y luego verá este color en cualquier estilo visual.",
      "Couleur diffuse du matériau. Vous pouvez écrire n'importe quel nom pour la couleur. Le programme essaiera de le reconnaître.\r\n" +
        "Écrivez une ligne vide pour afficher la couleur unie héritée (ParObjet).\r\n" +
        "Lors du changement de cette couleur, le programme changera également la couleur Ambient du matériau,\r\n" +
        "si elle n'est pas héritée de l'objet (pas ParObjet).\r\n" +
        "La même couleur peut être attribuée aux solides et aux surfaces lors du changement de matériaux (voir Paramètres généraux)\r\n" +
        "et vous verrez ensuite cette couleur dans n'importe quel style visuel.",
      "Malzemenin dağınık rengi. Renk için herhangi bir ad yazabilirsiniz. Program onu tanımaya çalışacaktır.\r\n" +
        "Devralınan düz rengi göstermek için boş bir satır yazın (NesneGöre).\r\n" +
        "Bu rengi değiştirirken, program malzemenin Ortam rengini de değiştirecektir,\r\n" +
        "eğer nesneden miras alınmamışsa (NesneGöre değilse).\r\n" +
        "Malzemeler değiştirilirken katılara ve yüzeylere aynı renk atanabilir (Genel ayarlara bakın)\r\n" +
        "ve ardından bu rengi herhangi bir görsel stilde göreceksiniz."};

    public static readonly string[] Density = {
      "Density",
      "Плотность",
      "Densità",
      "Dichte",
      "密度",
      "Densidad",
      "Densité",
      "Yoğunluk"};

    public static readonly string[] MaterialDensity = {
      "Material Density",
      "Материал - Плотность",
      "Materiale - Densità",
      "Materialdichte",
      "材料-密度",
      "Material - Densidad",
      "Matériau - Densité",
      "Malzeme - Yoğunluk"};

    public static readonly string[] DensityTip = {
      "Density of material to calculate the weight of products and assemblies.\r\n" +
        "It is important to choose the right units.\r\n" +
        "In a millimeter drawing you need to set the weight of one cubic meter of material.\r\n" +
        "In inches, the weight of one cubic inch.\r\n" +
        "A calculator for calculating mathematical expressions is built into this field.",
      "Плотность материала для расчета веса изделий и сборок.\r\n" +
        "Важно правильно выбрать единицы.\r\n" +
        "В миллиметровом чертеже требуется задавать плотность как вес одного кубометра материала.\r\n" +
        "В дюймовом -  вес одного кубического дюйма.\r\n" +
        "В поле встроен калькулятор для вычисления математических выражений.",
      "Densità del materiale per calcolare il peso di prodotti e assiemi.\r\n" +
        "È importante scegliere le unità giuste.\r\n" +
        "In un disegno millimetrico è necessario impostare il peso di un metro cubo di materiale.\r\n" +
        "In pollici, il peso di un pollice cubo.\r\n" +
        "In questo campo è integrato un calcolatore per il calcolo delle espressioni matematiche.",
      "Materialdichte zur Berechnung des Gewichts von Produkten und Baugruppen.\r\n" +
        "Es ist wichtig, die richtigen Einheiten zu wählen.\r\n" +
        "In einer Millimeterzeichnung müssen Sie das Gewicht von einem Kubikmeter Material angeben.\r\n" +
        "In Zoll, das Gewicht von einem Kubikzoll.\r\n" +
        "In dieses Feld ist ein Taschenrechner zur Berechnung mathematischer Ausdrücke integriert.",
      "用于计算产品和组件重量的材料密度。\r\n" +
         "选择正确的单位很重要。\r\n" +
         "在毫米单位图形中你需要设置一立方米材料的重量。\r\n" +
         "英寸，一立方英寸的重量。\r\n" +
         "此字段中内置了计算数学表达式的计算器。",
      "Densidad del material para calcular el peso de productos y ensamblajes.\r\n" +
        "Es importante elegir las unidades correctas.\r\n" +
        "En un dibujo milimétrico debe establecer el peso de un metro cúbico de material.\r\n" +
        "En pulgadas, el peso de una pulgada cúbica.\r\n" +
        "En este campo se integra una calculadora para calcular expresiones matemáticas.",
      "Densité du matériau pour calculer le poids des produits et des assemblages.\r\n" +
        "Il est important de choisir les bonnes unités.\r\n" +
        "Dans un dessin en millimètres, vous devez définir le poids d'un mètre cube de matériau.\r\n" +
        "En pouces, le poids d'un pouce cube.\r\n" +
        "Une calculatrice pour calculer des expressions mathématiques est intégrée dans ce champ.",
      "Ürün ve montajların ağırlığını hesaplamak için malzeme yoğunluğu.\r\n" +
        "Doğru birimleri seçmek önemlidir.\r\n" +
        "Milimetre çizimde bir metreküp malzemenin ağırlığını ayarlamanız gerekir.\r\n" +
        "İnç cinsinden, bir inç küpün ağırlığı.\r\n" +
        "Bu alana matematiksel ifadeleri hesaplamak için bir hesap makinesi yerleştirilmiştir."};

    public static readonly string[] MaterialDescription = {
      "Material Description",
      "Материал - Описание",
      "Materiale - Descrizione",
      "Materialbeschreibung",
      "材料-描述",
      "Material - Descripción",
      "Matériau - Description",
      "Malzeme - Açıklama"};

    public static readonly string[] Index = {
      "Index",
      "Индекс",
      "Indice",
      "Index",
      "索引",
      "Índice",
      "Index",
      "İndeks"};

    public static readonly string[] MaterialIndex = {
      "Material #",
      "Материал №",
      "Materiale #",
      "Material #",
      "材料-#",
      "Material #",
      "Matériau #",
      "Malzeme #"};

    public static readonly string[] MaterialIndexTip = {
      "Brief designation or material number for leaders and tables.\r\n" +
        "To avoid confusion, the index should not be repeated in the same drawing.\r\n" +
        "The program itself can come up with indexes for materials.",
      "Краткое обозначение или номер материала для выносок и таблиц.\r\n" +
        "Во избежании путаницы индекс не должен повторяться в одном чертеже.\r\n" +
        "Программа может сама придумать индексы материалам.",
      "Designazione breve o numero materiale per direttrice e tabelle.\r\n" +
        "Per evitare confusione, l'indice non deve essere ripetuto nello stesso disegno.\r\n" +
        "Il programma stesso può fornire indici per i materiali.",
      "Kurzbezeichnung oder Materialnummer für Führungslinie und Tabellen.\r\n" +
        "Um Verwirrung zu vermeiden, sollte der Index in derselben Zeichnung nicht wiederholt werden.\r\n" +
        "Das Programm selbst kann Indizes für Materialien erstellen.",
      "引线和表格的简要名称或材料编号。\r\n" +
         "为避免混淆，索引不应在同一图形中重复。\r\n" +
         "程序本身可以提供材料索引。",
      "Designación breve o número de material para líderes y tablas.\r\n" +
        "Para evitar confusiones, el índice no debe repetirse en el mismo dibujo.\r\n" +
        "El programa mismo puede proporcionar índices para materiales.",
      "Désignation brève ou numéro de matériau pour les lignes de repère et les tableaux.\r\n" +
        "Pour éviter toute confusion, l'index ne doit pas être répété dans le même dessin.\r\n" +
        "Le programme lui-même peut fournir des index pour les matériaux.",
      "Liderler ve tablolar için kısa tanımlama veya malzeme numarası.\r\n" +
        "Karışıklığı önlemek için, indeks aynı çizimde tekrarlanmamalıdır.\r\n" +
        "Programın kendisi malzemeler için indeksler sağlayabilir."};

    public static readonly string[] Grain = {
      "Grain|Texture",
      "Зернистость|Текстура",
      "Grano|Struttura",
      "Maserung|Textur",
      "粒度|质地",
      "Grano|Textura",
      "Grain|Texture",
      "Tane|Doku"};

    public static readonly string[] MaterialGrain = {
      "Material Grain",
      "Материал - С текстурой",
      "Materiale - Struttura",
      "Material - hat Textur",
      "材料-粮食",
      "Material - Grano",
      "Matériau - Grain",
      "Malzeme - Tane"};

    public static readonly string[] GrainTip = {
      "The material has a noticeable surface pattern (grain/texture) in a certain direction (usually along the sheet) \r\n" +
        "and for parts it is desirable to indicate the direction of this texture: along or across.",
      "Материал имеет заметный рисунок на поверхности (зернистость/текстуру) в определенном направлении (обычно вдоль листа) \r\n" +
        "и для деталей желательно указать направление этой текстуры: вдоль или поперек.",
      "Il materiale presenta una struttura superficiale (grana/struttura) evidente in una determinata direzione (solitamente lungo la lamiera) \r\n" +
        "e per i pezzi è opportuno indicare la direzione di questa struttura: lungo o trasversale.",
      "Das Material weist ein erkennbares Oberflächenmuster (Maserung/Textur) in einer bestimmten Richtung (normalerweise entlang der Platte) auf \r\n" +
        "und bei Teilen ist es wünschenswert, die Richtung dieser Textur anzugeben: entlang oder quer.",
      "该材料在某个方向（通常沿着板材）具有明显的表面图案（颗粒/纹理），\r\n" +
        "对于零件来说，需要指示该纹理的方向。",
      "El material tiene un patrón de superficie notable (grano/textura) en una dirección determinada (generalmente a lo largo de la lámina) \r\n" +
        "y para las piezas es deseable indicar la dirección de esta textura.",
      "Le matériau a un motif de surface notable (grain/texture) dans une certaine direction (généralement le long de la feuille) \r\n" +
        "et pour les pièces, il est souhaitable d'indiquer la direction de cette texture.",
      "Malzeme belirli bir yönde (genellikle levha boyunca) belirgin bir yüzey desenine (tane/doku) sahiptir \r\n" +
        "ve parçalar için bu dokunun yönünü belirtmek arzu edilir."};

    public static readonly string[] MaterialSweep = {
      "Material for bending",
      "Материал для гибки",
      "Materiale per piegatura",
      "Material für Biegung",
      "材料-弯曲",
      "Material para doblado",
      "Matériau pour pliage",
      "Bükme için malzeme"};

    public static readonly string[] MaterialSweepTip = {
      "All parts From this material will be marked for measurement as Sweep.",
      "Все детали из этого материала будут помечены для обмера как Развертка.",
      "Tutti i pezzi realizzati con questo materiale saranno contrassegnati per la misurazione come Scansione.",
      "Alle Teile aus diesem Material werden für die Messung als Sweep markiert.",
      "所有使用此材料制成的零件都将标记为展开测量。",
      "Todas las piezas de este material se marcarán para medición como Barrido.",
      "Toutes les pièces de ce matériau seront marquées pour la mesure comme Balayage.",
      "Bu malzemeden yapılan tüm parçalar ölçüm için Süpürme olarak işaretlenecektir."};

    public static readonly string[] MaterialLength = {
      "Material Length",
      "Материал - Длина",
      "Materiale - Lunghezza",
      "Materiallänge",
      "材料-长度",
      "Material - Longitud",
      "Matériau - Longueur",
      "Malzeme - Uzunluk"};

    public static readonly string[] MaterialLengthTip = {
      "The length of the original piece of material, blank, sheet, roll, rod.\r\n" +
        "The field has a built-in calculator for calculating mathematical expressions.",
      "Длина исходного куска материала, заготовки, листа, рулона, хлыста, погонажа.\r\n" +
        "В поле встроен калькулятор для вычисления математических выражений.",
      "La lunghezza del pezzo di materiale originale, bianco, foglio, rotolo, barra.\r\n" +
        "Il campo ha una calcolatrice incorporata per il calcolo delle espressioni matematiche.",
      "Die Länge des ursprünglichen Materialstücks, Zuschnitt, Bogen, Rolle, Stange.\r\n" +
        "Das Feld verfügt über einen integrierten Taschenrechner zur Berechnung mathematischer Ausdrücke.",
      "原始材料的长度，坯料、片材、卷材、线材。\r\n" +
         "该领域有一个用于计算数学表达式的内置计算器。",
      "La longitud de la pieza original de material, en blanco, lámina, rollo, barra.\r\n" +
        "El campo tiene una calculadora integrada para calcular expresiones matemáticas.",
      "La longueur du morceau de matériau d'origine, ébauche, feuille, rouleau, barre.\r\n" +
        "Le champ dispose d'une calculatrice intégrée pour calculer des expressions mathématiques.",
      "Orijinal malzeme parçasının uzunluğu, ham, levha, rulo, boy.\r\n" +
        "Alan, matematiksel ifadeleri hesaplamak için yerleşik bir hesap makinesine sahiptir."};

    public static readonly string[] MaterialNameTip = {
      "Name of selected material.\r\n" +
        "The name must be unique.\r\n" +
        "The following characters are not allowed in names\r\n" +
        ";,=\\|/:*?`\"<>",
      "Полное наименование выбранного материала.\r\n" +
        "Имя не может быть пустым и должно быть уникальным.\r\n" +
        "Следующие символы недопустимы в имени:\r\n" +
        ";,=\\|/:*?`\"<>",
      "Nome completo del materiale selezionato.\r\n" +
        "Il nome non può essere vuoto e deve essere univoco.\r\n" +
        "I seguenti caratteri non sono consentiti in un nome:\r\n" +
        ";,=\\|/:*?`\"<>",
      "Vollständiger Name des ausgewählten Materials.\r\n" +
        "Der Name darf nicht leer sein und muss eindeutig sein.\r\n" +
        "Die folgenden Zeichen sind in einem Namen nicht erlaubt:\r\n" +
        ";,=\\|/:*?`\"<>",
      "所选材料的名称。\r\n" +
         "名称必须是唯一的。\r\n" +
         "名称中不允许出现以下字符\r\n" +
         ";,=\\|/:*?`\"<>",
      "Nombre del material seleccionado.\r\n" +
        "El nombre debe ser único.\r\n" +
        "Los siguientes caracteres no están permitidos en los nombres\r\n" +
        ";,=\\|/:*?`\"<>",
      "Nom du matériau sélectionné.\r\n" +
        "Le nom doit être unique.\r\n" +
        "Les caractères suivants ne sont pas autorisés dans les noms\r\n" +
        ";,=\\|/:*?`\"<>",
      "Seçilen malzemenin adı.\r\n" +
        "Ad benzersiz olmalıdır.\r\n" +
        "Adlarda aşağıdaki karakterlere izin verilmez\r\n" +
        ";,=\\|/:*?`\"<>"};

    public static readonly string[] MaterialPiece = {
      "Material Piece",
      "Материал - Кусок",
      "Material - Pezzo",
      "Material - Stück",
      "材料-片",
      "Material - Pieza",
      "Matériau - Pièce",
      "Malzeme - Parça"};

    public static readonly string[] Price = {
      "Price",
      "Цена",
      "Prezzo",
      "Preis",
      "价格",
      "Precio",
      "Prix",
      "Fiyat"};

    public static readonly string[] PriceTip = {
      "Cost per unit of material. \r\n" +
        "It is important to choose the right units -\r\n" +
        "in a millimeter drawing you need to set the cost of one square meter of material.\r\n" +
        "In inches, the cost of one square inch.\r\n" +
        "For linear materials (rods) and edges - use the cost per linear meter or linear inch.\r\n" +
        "A calculator for calculating mathematical expressions is built into this field.",
      "Стоимость за единицу материала. \r\n" +
        "Важно правильно выбрать единицы.\r\n" +
        "В миллиметровом чертеже требуется задавать стоимость одного квадратного метра материала.\r\n" +
        "В дюймовом -  стоимость одного квадратного дюйма.\r\n" +
        "Для погонажных материалов и кромок - используйте стоимость за один погонный метр или дюйм.\r\n" +
        "В поле встроен калькулятор для вычисления математических выражений.",
      "Il costo per unità di materiale.\r\n" +
        "È importante scegliere le giuste unità di misura -\r\n" +
        "in un disegno millimetrico, è necessario impostare il costo di un metro quadrato di materiale.\r\n" +
        "In pollici è il costo di un pollice quadrato.\r\n" +
        "Per i materiali di linea (barre) e bordi, utilizzare il costo per metro lineare o pollice lineare.\r\n" +
        "Questo campo contiene una calcolatrice incorporata per il calcolo delle espressioni matematiche.",
      "Die Kosten pro Materialeinheit.\r\n" +
        "Es ist wichtig, die richtigen Maßeinheiten zu wählen -\r\n" +
        "In einer Millimeterzeichnung müssen Sie die Kosten für einen Quadratmeter Material festlegen.\r\n" +
        "In Zoll sind die Kosten für einen Quadratzoll angegeben.\r\n" +
        "Verwenden Sie für Linienmaterialien (Stäbe) und Kanten die Kosten pro Laufmeter oder Laufzoll.\r\n" +
        "Dieses Feld enthält einen integrierten Taschenrechner zum Berechnen mathematischer Ausdrücke.",
      "每单位材料的成本。 \r\n" +
         "选择正确的单位很重要 -\r\n" +
         "在毫米单位图形中，您需要设置一平方米材料的成本。\r\n" +
         "以英寸为单位，一平方英寸的成本。\r\n" +
         "对于线性材料（棒）和封边 - 使用每线性米或线性英寸的成本。\r\n" +
         "该领域内置了用于计算数学表达式的计算器。",
      "Costo por unidad de material. \r\n" +
        "Es importante elegir las unidades correctas -\r\n" +
        "en un dibujo milimétrico debe establecer el costo de un metro cuadrado de material.\r\n" +
        "En pulgadas, el costo de una pulgada cuadrada.\r\n" +
        "Para materiales lineales (varillas) y bordes - use el costo por metro lineal o pulgada lineal.\r\n" +
        "En este campo se integra una calculadora para calcular expresiones matemáticas.",
      "Coût par unité de matériau. \r\n" +
        "Il est important de choisir les bonnes unités -\r\n" +
        "dans un dessin en millimètres, vous devez définir le coût d'un mètre carré de matériau.\r\n" +
        "En pouces, le coût d'un pouce carré.\r\n" +
        "Pour les matériaux linéaires (tiges) et les bords - utilisez le coût par mètre linéaire ou pouce linéaire.\r\n" +
        "Une calculatrice pour calculer des expressions mathématiques est intégrée dans ce champ.",
      "Malzeme birimi başına maliyet. \r\n" +
        "Doğru birimleri seçmek önemlidir -\r\n" +
        "milimetre çizimde bir metrekare malzemenin maliyetini ayarlamanız gerekir.\r\n" +
        "İnç cinsinden, bir inç karenin maliyeti.\r\n" +
        "Doğrusal malzemeler (çubuklar) ve kenarlar için - doğrusal metre veya doğrusal inç başına maliyeti kullanın.\r\n" +
        "Bu alana matematiksel ifadeleri hesaplamak için bir hesap makinesi yerleştirilmiştir."};

    public static readonly string[] MaterialSize = {
      "Size: Length x Width x Thickness",
      "Размер: Длина х Ширина х Толщина",
      "Dimensioni: lunghezza x larghezza x spessore",
      "Größe: Länge x Breite x Dicke",
      "尺寸：长x宽x厚",
      "Tamaño: Largo x Ancho x Espesor",
      "Taille : Longueur x Largeur x Épaisseur",
      "Boyut: Uzunluk x Genişlik x Kalınlık"};

    public static readonly string[] MaterialThickness = {
      "Material Thickness",
      "Материал - Толщина",
      "Materiale - Spessore",
      "Materialstärke",
      "材料-厚度",
      "Material - Espesor",
      "Matériau - Épaisseur",
      "Malzeme - Kalınlık"};

    public static readonly string[] MaterialThicknessTip = {
      "Material thickness.\r\n" +
        "The field has a built-in calculator for calculating mathematical expressions.",
      "Толщина материала.\r\n" +
        "В поле встроен калькулятор для вычисления математических выражений.",
      "Spessore materiale.\r\n" +
        "Il campo ha una calcolatrice incorporata per il calcolo delle espressioni matematiche.",
      "Materialstärke.\r\n" +
        "Das Feld verfügt über einen integrierten Taschenrechner zur Berechnung mathematischer Ausdrücke.",
      "材料厚度。\r\n" +
         "该领域有一个用于计算数学表达式的内置计算器。",
      "Espesor del material.\r\n" +
        "El campo tiene una calculadora integrada para calcular expresiones matemáticas.",
      "Épaisseur du matériau.\r\n" +
        "Le champ dispose d'une calculatrice intégrée pour calculer des expressions mathématiques.",
      "Malzeme kalınlığı.\r\n" +
        "Alan, matematiksel ifadeleri hesaplamak için yerleşik bir hesap makinesine sahiptir."};

    public static readonly string[] MaterialUnits = {
      "Material Units",
      "Материал - Единицы",
      "Materiale - Unità",
      "Material - Einheiten",
      "材料-单位",
      "Material - Unidades",
      "Matériau - Unités",
      "Malzeme - Birimler"};

    public static readonly string[] Use = {
      "Use",
      "Использование",
      "Utilizzare",
      "Verwenden",
      "用法",
      "Uso",
      "Utilisation",
      "Kullanım"};

    public static readonly string[] MaterialUse = {
      "Material Use",
      "Материал - Использование",
      "Materiale - Utilizzare",
      "Material verwenden",
      "材料-用法",
      "Material - Uso",
      "Matériau - Utilisation",
      "Malzeme - Kullanım"};

    public static readonly string[] MaterialUseAbc = {
      "Material Use alphabetically",
      "Материал - Использование по алфавиту",
      "Materiale - Utilizzare in ordine alfabetico",
      "Material verwenden alphabetisch",
      "材料-按字母顺序使用",
      "Material - Uso alfabéticamente",
      "Matériau - Utilisation par ordre alphabétique",
      "Malzeme - Alfabetik olarak kullanım"};

    public static readonly string[] UseTip = {
      "The purpose of this type of material",
      "Предназначение данного типа материалов, способ использования",
      "Lo scopo di questo tipo di materiale",
      "Der Zweck dieser Art von Material",
      "此类材料的用途",
      "El propósito de este tipo de material",
      "L'objectif de ce type de matériau",
      "Bu malzeme türünün amacı"};

    public static readonly string[] MaterialWidth = {
      "Material Width",
      "Материал - Ширина",
      "Materiale - Larghezza",
      "Materialbreite",
      "材料-宽度",
      "Material - Ancho",
      "Matériau - Largeur",
      "Malzeme - Genişlik"};

    public static readonly string[] MaterialWidthTip = {
      "The width of the original piece of material, billet, sheet, roll, rod.\r\n" +
        "The field has a built-in calculator for calculating mathematical expressions.",
      "Ширина исходного куска материала, заготовки, листа, рулона, погонажа.\r\n" +
        "В поле встроен калькулятор для вычисления математических выражений.",
      "La larghezza del pezzo di materiale originale, billetta, foglio, rotolo, barra.\r\n" +
        "Il campo ha una calcolatrice incorporata per il calcolo delle espressioni matematiche.",
      "Die Breite des ursprünglichen Stoffstücks, Knüppel, Blech, Walze, Stange.\r\n" +
        "Das Feld verfügt über einen integrierten Taschenrechner zur Berechnung mathematischer Ausdrücke.",
      "原片材、坯料、片材、卷材、线材的宽度。\r\n" +
         "该领域有一个用于计算数学表达式的内置计算器。",
      "El ancho de la pieza original de material, palanquilla, lámina, rollo, barra.\r\n" +
        "El campo tiene una calculadora integrada para calcular expresiones matemáticas.",
      "La largeur du morceau de matériau d'origine, billette, feuille, rouleau, barre.\r\n" +
        "Le champ dispose d'une calculatrice intégrée pour calculer des expressions mathématiques.",
      "Orijinal malzeme parçasının genişliği, kütük, levha, rulo, boy.\r\n" +
        "Alan, matematiksel ifadeleri hesaplamak için yerleşik bir hesap makinesine sahiptir."};

    // MatUse (типы использования материала)
    public static readonly string[] UseVolume = {
      "Volume",
      "Массив",
      "Volume",
      "Volumen",
      "圈材",
      "Volumen",
      "Volume",
      "Hacim"};

    public static readonly string[] Sheet = {
      "Sheet",
      "Лист",
      "Foglio",
      "Blatt",
      "板材",
      "Lámina",
      "Feuille",
      "Levha"};

    public static readonly string[] Rod = {
      "Rod",
      "Погонаж",
      "Barra",
      "Stange",
      "线材",
      "Barra",
      "Barre",
      "Boy"};

    public static readonly string[] Banding = {
      "Banding",
      "Кромка",
      "Bordo",
      "Kante",
      "封边",
      "Canto",
      "Chant",
      "Kenar bandı"};

    public static readonly string[] Unknown = {
      "Unknown",
      "Неизвестно",
      "Sconosciuto",
      "Unbekannt",
      "未知",
      "Desconocido",
      "Inconnu",
      "Bilinmeyen"};

    public static readonly string[] UseUnknownTip = {
      "Unknown purpose. Left for compatibility with old versions; it is treated as Volume.",
      "Назначение неизвестно. Оставлено для совместимости со старыми версиями, учитывается как Массив.",
      "Scopo sconosciuto. Mantenuto per compatibilità con le versioni precedenti, viene considerato come Volume.",
      "Unbekannter Zweck. Aus Kompatibilitätsgründen mit alten Versionen beibehalten, wird wie Volumen behandelt.",
      "用途未知。为兼容旧版本而保留，按体积材料处理。",
      "Propósito desconocido. Se conserva por compatibilidad con versiones antiguas y se trata como Volumen.",
      "Objectif inconnu. Conservé pour la compatibilité avec les anciennes versions, traité comme Volume.",
      "Bilinmeyen amaç. Eski sürümlerle uyumluluk için korunmuştur, Hacim olarak değerlendirilir."};

    public static readonly string[] UseVolumeTip = {
      "Bulk material. Measured by the volume of parts, cubic meters | cubic inches. Default use when the purpose is unknown. Try not to use it.",
      "Массив. Учет по объему деталей, кубометры | кубические дюймы. Используется по умолчанию, если назначение неизвестно. Старайтесь не применять.",
      "Materiale massiccio. Misurato in base al volume delle parti, metri cubi | pollici cubi. Uso predefinito quando lo scopo è sconosciuto. Cercate di non usarlo.",
      "Massivmaterial. Abrechnung nach dem Volumen der Teile, Kubikmeter | Kubikzoll. Standardverwendung, wenn der Zweck unbekannt ist. Möglichst nicht verwenden.",
      "实体材料。按零件体积计量，立方米 | 立方英寸。用途未知时的默认值。尽量不要使用。",
      "Material macizo. Se mide por el volumen de las piezas, metros cúbicos | pulgadas cúbicas. Uso por defecto cuando el propósito es desconocido. Intente no usarlo.",
      "Matériau massif. Mesuré par le volume des pièces, mètres cubes | pouces cubes. Utilisation par défaut lorsque l'objectif est inconnu. Essayez de ne pas l'utiliser.",
      "Masif malzeme. Parçaların hacmine göre ölçülür, metreküp | inç küp. Amaç bilinmediğinde varsayılan kullanım. Kullanmamaya çalışın."};

    public static readonly string[] UseSheetTip = {
      "Flat sheet material for sawing or milling parts. Measured by the facade area of parts, square meters | square inches. The sheet size is used for nesting and for checking part thickness.",
      "Листовой материал для раскроя или фрезеровки деталей. Учет по площади фасада деталей, квадратные метры | квадратные дюймы. Размер листа используется для раскроя и проверки толщины деталей.",
      "Materiale in fogli per il taglio o la fresatura delle parti. Misurato in base all'area della facciata delle parti, metri quadrati | pollici quadrati. La dimensione del foglio è usata per il nesting e per il controllo dello spessore delle parti.",
      "Plattenmaterial zum Sägen oder Fräsen von Teilen. Abrechnung nach der Frontfläche der Teile, Quadratmeter | Quadratzoll. Die Plattengröße wird für die Verschachtelung und zur Prüfung der Teiledicke verwendet.",
      "用于锯切或铣削零件的板材。按零件正面面积计量，平方米 | 平方英寸。板材尺寸用于排料和检查零件厚度。",
      "Material en lámina para cortar o fresar piezas. Se mide por el área de la fachada de las piezas, metros cuadrados | pulgadas cuadradas. El tamaño de la lámina se usa para el anidado y para comprobar el espesor de las piezas.",
      "Matériau en feuille pour le sciage ou le fraisage des pièces. Mesuré par la surface de façade des pièces, mètres carrés | pouces carrés. La taille de la feuille sert à l'imbrication et à la vérification de l'épaisseur des pièces.",
      "Parçaların kesilmesi veya frezelenmesi için levha malzeme. Parçaların ön yüz alanına göre ölçülür, metrekare | inç kare. Levha boyutu yerleşim ve parça kalınlığının kontrolü için kullanılır."};

    public static readonly string[] UseRodTip = {
      "Linear material: bars, pipes, rods, profiles, moldings, cornices, baseboards. Measured by the length of parts, linear meters | inches.",
      "Погонаж: бруски, трубы, прутки, прокат, профили, молдинги, багеты, карнизы, плинтусы. Учет по длине деталей, погонные метры | дюймы.",
      "Materiale lineare: barre, tubi, tondini, profilati, modanature, cornici, battiscopa. Misurato in base alla lunghezza delle parti, metri lineari | pollici.",
      "Langmaterial: Stäbe, Rohre, Stangen, Profile, Leisten, Gesimse, Sockelleisten. Abrechnung nach der Länge der Teile, laufende Meter | Zoll.",
      "线材：棒材、管材、型材、线条、檐口、踢脚线。按零件长度计量，延米 | 英寸。",
      "Material lineal: barras, tubos, varillas, perfiles, molduras, cornisas, zócalos. Se mide por la longitud de las piezas, metros lineales | pulgadas.",
      "Matériau linéaire : barres, tubes, tiges, profilés, moulures, corniches, plinthes. Mesuré par la longueur des pièces, mètres linéaires | pouces.",
      "Boy malzeme: çubuklar, borular, profiller, pervazlar, kornişler, süpürgelikler. Parçaların uzunluğuna göre ölçülür, metre | inç."};

    public static readonly string[] UseCoverTip = {
      "Coating: paint, film, laminate. Parts cannot be made of it; it is assigned to the faces of parts. Measured by the face area, square meters | square inches.",
      "Покрытие: краска, пленка, ламинат. Из него нельзя сделать деталь, оно назначается граням деталей. Учет по площади граней, квадратные метры | квадратные дюймы.",
      "Rivestimento: vernice, pellicola, laminato. Non si possono realizzare parti con esso, viene assegnato alle facce delle parti. Misurato in base all'area delle facce, metri quadrati | pollici quadrati.",
      "Beschichtung: Farbe, Folie, Laminat. Daraus können keine Teile hergestellt werden, sie wird den Flächen der Teile zugewiesen. Abrechnung nach der Flächengröße, Quadratmeter | Quadratzoll.",
      "涂层：油漆、薄膜、层压板。不能用它制作零件，它被指定给零件的面。按面面积计量，平方米 | 平方英寸。",
      "Recubrimiento: pintura, película, laminado. No se pueden hacer piezas con él; se asigna a las caras de las piezas. Se mide por el área de las caras, metros cuadrados | pulgadas cuadradas.",
      "Revêtement : peinture, film, stratifié. On ne peut pas en faire de pièces ; il est attribué aux faces des pièces. Mesuré par la surface des faces, mètres carrés | pouces carrés.",
      "Kaplama: boya, film, laminat. Ondan parça yapılamaz; parçaların yüzlerine atanır. Yüz alanına göre ölçülür, metrekare | inç kare."};

    public static readonly string[] UseBandingTip = {
      "Edge banding. Parts cannot be made of it; it is assigned to the narrow end faces (edges) of parts. Measured by the length of the edge, linear meters | inches.",
      "Кромка. Из нее нельзя сделать деталь, она назначается узким торцам деталей. Учет по длине торца, погонные метры | дюймы.",
      "Bordo. Non si possono realizzare parti con esso, viene assegnato alle facce strette (bordi) delle parti. Misurato in base alla lunghezza del bordo, metri lineari | pollici.",
      "Kante. Daraus können keine Teile hergestellt werden, sie wird den schmalen Stirnflächen (Kanten) der Teile zugewiesen. Abrechnung nach der Kantenlänge, laufende Meter | Zoll.",
      "封边。不能用它制作零件，它被指定给零件的窄端面（边缘）。按边长计量，延米 | 英寸。",
      "Canto. No se pueden hacer piezas con él; se asigna a las caras estrechas (cantos) de las piezas. Se mide por la longitud del canto, metros lineales | pulgadas.",
      "Chant. On ne peut pas en faire de pièces ; il est attribué aux faces étroites (chants) des pièces. Mesuré par la longueur du chant, mètres linéaires | pouces.",
      "Kenar bandı. Ondan parça yapılamaz; parçaların dar uç yüzlerine (kenarlarına) atanır. Kenar uzunluğuna göre ölçülür, metre | inç."};

    public static readonly string[] UseVariesTip = {
      "The selected materials have different uses.",
      "У выбранных материалов разное использование.",
      "I materiali selezionati hanno usi diversi.",
      "Die ausgewählten Materialien haben unterschiedliche Verwendungen.",
      "所选材料的用途各不相同。",
      "Los materiales seleccionados tienen usos diferentes.",
      "Les matériaux sélectionnés ont des utilisations différentes.",
      "Seçilen malzemelerin kullanımları farklıdır."};

    // ============================================================================================================
    // MatQuantity для MatTable
    // ============================================================================================================

    public static readonly string[] Cost = {
      "Cost",
      "Стоимость",
      "Costo",
      "Kosten",
      "价格",
      "Costo",
      "Coût",
      "Maliyet"};

    public static readonly string[] Pieces = {
      "Pieces",
      "Кусков",
      "Pezzi",
      "Stücke",
      "件",
      "Piezas",
      "Pièces",
      "Parçalar"};

    //public static readonly string[] PiecesCeiling = {
    //  "Pieces (ceiling)",
    //  "Кусков (целых)",
    //  "Pezzi (arrotondati per eccesso)",
    //  "Stücke (aufgerundet)",
    //  "件（向上取整）",
    //  "Piezas (redondeadas hacia arriba)",
    //  "Pièces (arrondies vers le haut)",
    //  "Parçalar (yukarı yuvarlanmış)"};

    public static readonly string[] PiecesBuy = {
      "Buy (sheets,rods,packs)",
      "Купить (лист.,хлыст.,уп.)",
      "Acq.(fogli,barre,conf.)",
      "Kauf (Bl.,Stg.,Pck.)",
      "购买（片材、线材、包装）",
      "Comprar (hojas, barras, paq.)",
      "Achat (feuilles, barres, paq.)",
      "Alım (levha, boy, pk.)"};

    public static readonly string[] Weight = {
      "Weight",
      "Вес",
      "Peso",
      "Gewicht",
      "重量",
      "Peso",
      "Poids",
      "Ağırlık"};

    // ================================================================================================
    // Parameter
    // Параметр динамического блока
    // ================================================================================================

    public static readonly string[] Parameter = {
      "Parameter",
      "Параметр",
      "Parametro",
      "Parameter",
      "范围",
      "Parámetro",
      "Paramètre",
      "Parametre"};

    public static readonly string[] Parameters = {
      "Parameters",
      "Параметры",
      "Parametri",
      "Parameter",
      "范围",
      "Parámetros",
      "Paramètres",
      "Parametreler"};

    public static readonly string[] ParamNames = {
      "Parameters with names",
      "Параметры с именами",
      "Parametri con nomi",
      "Parameter mit Namen",
      "带名称的参数",
      "Parámetros con nombres",
      "Paramètres avec noms",
      "Adlı parametreler"};

    public static readonly string[] ParamString = {
      "Parameters Strings",
      "Параметры Текстовые",
      "Parametri con stringhe",
      "Parameter mit Zeichenfolgen",
      "带字符串的参数",
      "Parámetros con cadenas",
      "Paramètres avec chaînes",
      "Dize parametreler"};

    public static readonly string[] ParamDistance = {
      "Parameters Distance",
      "Параметры длинны",
      "Parametri con distanze",
      "Parameter mit Abständen",
      "带距离的参数",
      "Parámetros con distancias",
      "Paramètres avec distances",
      "Mesafe parametreleri"};

    public static readonly string[] Value = {
      "Value",
      "Значение",
      "Valore",
      "Wert",
      "价值",
      "Valor",
      "Valeur",
      "Değer"};

    public static readonly string[] ReadOnly = {
      "Read Only",
      "Только чтение",
      "Sola lettura",
      "Nur lesen",
      "只读",
      "Solo lectura",
      "Lecture seule",
      "Salt okunur"};

    public static readonly string[] DataType = {
      "Data Type",
      "Тип данных",
      "Tipo di dati",
      "Datentyp",
      "数据类型",
      "Tipo de datos",
      "Type de données",
      "Veri türü"};

    // ================================================================================================
    // Polyline
    // ================================================================================================

    public static readonly string[] Polyline = {
      "Polyline",
      "Полилиния",
      "Polilinea",
      "Polylinie",
      "多段线",
      "Polilínea",
      "Polyligne",
      "Çoklu çizgi"};

    public static readonly string[] Polylines = {
      "Polylines",
      "Полилинии",
      "Polilinee",
      "Polylinien",
      "多段线",
      "Polilíneas",
      "Polylignes",
      "Çoklu çizgiler"};

    public static readonly string[] Bypass = {
      "Bypass",
      "Обход",
      "Circonvallazione",
      "Bypass",
      "旁路",
      "Circunvalación",
      "Contournement",
      "Yön"};

    public static readonly string[] BypassTip = {
      "Closed Loop Direction",
      "Направление обхода замкнутого контура",
      "Direzione ad anello chiuso",
      "Closed-Loop-Richtung",
      "闭合方向",
      "Dirección de bucle cerrado",
      "Direction de boucle fermée",
      "Kapalı döngü yönü"};

    public static readonly string[] CW = {
      "Clockwise",
      "По часовой",
      "Senso orario",
      "Im Uhrzeigersinn",
      "顺时针",
      "Sentido horario",
      "Sens horaire",
      "Saat yönünde"};

    public static readonly string[] CCW = {
      "Counter-clockwise",
      "Против часовой",
      "Antiorario",
      "Gegen den Uhrzeigersinn",
      "逆时针",
      "Sentido antihorario",
      "Sens antihoraire",
      "Saat yönünün tersine"};

    public static readonly string[] Closed = {
      "Closed",
      "Замкнута",
      "Chiuso",
      "Geschlossen",
      "关闭",
      "Cerrado",
      "Fermé",
      "Kapalı"};

    public static readonly string[] ClosedTip = {
      "Start and end are the same and a 'closed' flag is set",
      "Начало и конец совпадают и установлена метка замкнутости",
      "L'inizio e la fine sono gli stessi e viene impostata un'etichetta chiusa",
      "Anfang und Ende sind gleich und es wird ein geschlossenes Label gesetzt",
      "开始和结束相同，并且设置了'关闭'标志",
      "El inicio y el final son los mismos y se establece una bandera 'cerrado'",
      "Le début et la fin sont identiques et un indicateur 'fermé' est défini",
      "Başlangıç ve bitiş aynıdır ve 'kapalı' bayrağı ayarlanmıştır"};

    public static readonly string[] NumberOfSegments = {
      "Segments",
      "Сегментов",
      "Segmenti",
      "Segmente",
      "分段",
      "Segmentos",
      "Segments",
      "Segmentler"};

    public static readonly string[] NumberOfSegmentsTip = {
      "Number of segments",
      "Число сегментов",
      "Numero di segmenti",
      "Anzahl der Segmente",
      "段数",
      "Número de segmentos",
      "Nombre de segments",
      "Segment sayısı"};

    public static readonly string[] PolylineWidth = {
      "Width",
      "Ширина",
      "Larghezza",
      "Breite",
      "宽度",
      "Ancho",
      "Largeur",
      "Genişlik"};

    public static readonly string[] PolylineWidthTip = {
      "Global width of the polyline across all segments. \r\n" +
        "Same as line weight, but you can set any values.",
      "Глобальная ширина полилинии по всем сегментам. \r\n" +
        "Тоже самое, что и вес линий, но можно задать любые значения.",
      "Larghezza globale della polilinea su tutti i segmenti. \r\n" +
        "Come per lo spessore della linea, ma è possibile impostare qualsiasi valore.",
      "Globale Breite der Polylinie über alle Segmente. \r\n" +
        "Entspricht der Linienstärke, Sie können jedoch beliebige Werte festlegen.",
      "折线所有线段的全局宽度。与线宽相同，但您可以设置任意值。",
      "Ancho global de la polilínea en todos los segmentos. \r\n" +
        "Igual que el grosor de línea, pero puede establecer cualquier valor.",
      "Largeur globale de la polyligne sur tous les segments. \r\n" +
        "Identique à l'épaisseur de ligne, mais vous pouvez définir n'importe quelle valeur.",
      "Tüm segmentlerde çoklu çizginin genel genişliği. \r\n" +
        "Çizgi kalınlığıyla aynıdır, ancak herhangi bir değer ayarlayabilirsiniz."};

    // ================================================================================================
    // Solid, Метрика
    // ================================================================================================

    public static readonly string[] Solid = {
      "Solid",
      "3D-тело",
      "Solido 3D",
      "Volumenkörper",
      "三维实体",
      "Sólido",           // ES
      "Solide",           // FR
      "Katı"};            // TR

    public static readonly string[] Solids = {
      "Solids",
      "3D-тела",
      "Solidi 3D",
      "Volumenkörper",
      "三维实体",
      "Sólidos",          // ES
      "Solides",          // FR
      "Katılar"};         // TR

    public static readonly string[] Metric = {
      "Metric",
      "Метрика",
      "Metrico",
      "Metrisch",
      "公制",
      "Métrica",          // ES
      "Métrique",         // FR
      "Metrik"};          // TR

    //public static readonly string[] MetricBlocked = { 
    //  "Solid blocked", 
    //  "Метрика заблокирована", 
    //  "Metrica bloccata", 
    //  "Messwert blockiert",
    //  "阻止计量" };

    public static readonly string[] MeteredSolid = {
      "Metered Solid",
      "Обмеренный солид",
      "Solido misurato",
      "Volumenkörper dosiert",
      "三维实体数据",
      "Sólido medido",    // ES
      "Solide mesuré",    // FR
      "Ölçülü katı"};     // TR

    public static readonly string[] MeteredSolids = {
      "Metered Solids",
      "Обмеренные солиды",
      "Solido misurato",
      "Volumenkörper dosiert",
      "三维实体数据",
      "Sólidos medidos",  // ES
      "Solides mesurés",  // FR
      "Ölçülü katılar"};  // TR

    public static readonly string[] Asymmetry = {
      "Asymmetry",
      "Асимметрия",
      "Asimmetria",
      "Asymmetrie",
      "不对称",
      "Asimetría",        // ES
      "Asymétrie",        // FR
      "Asimetri"};        // TR

    public static readonly string[] AsymmetryTip = {
      "Indicator asymmetrical: the distance From the boxing center to the center of mass.\r\n" +
        "It allows you to identify the offset holes, and others.",
      "Показатель асимметричности: расстояние от центра бокса до центра масс.\r\n" +
        "Позволяет выявить смещения отверстий и др.отличия тел при одинаковом объеме.",
      "Indice di asimmetria: distanza dal centro della scatola al centro di massa.\r\n" +
        "Consente di identificare lo spostamento di fori e altre differenze di corpi aventi lo stesso volume.",
      "Asymmetrieindex: Abstand von der Mitte des Kastens zum Massenmittelpunkt.\r\n" +
        "Ermöglicht es Ihnen, die Verschiebung von Löchern \r\n" +
        "und andere Unterschiede von Körpern mit demselben Volumen zu identifizieren.",
      "指示不对称：中心到质心的距离。\r\n" +
         "它允许您识别偏移孔等。",
      "Indicador asimétrico: la distancia desde el centro del cuadro hasta el centro de masa.\r\n" +
        "Permite identificar agujeros desplazados y otros.",
      "Indicateur asymétrique : la distance du centre de la boîte au centre de masse.\r\n" +
        "Il vous permet d'identifier les trous décalés et autres.",
      "Asimetri göstergesi: kutu merkezinden kütle merkezine uzaklık.\r\n" +
        "Ofset delikleri ve diğerlerini tanımlamanıza olanak tanır."};

    public static readonly string[] AsymVector = {
      "Asym.Vector",
      "Асим.Вектор",
      "Asim.Vettore",
      "Asym.Vektor",
      "不对称向量",
      "Vector asim.",      // ES
      "Vecteur asym.",    // FR
      "Asim.Vektör"};     // TR

    public static readonly string[] AsymVectorTip = {
      "Asymmetry vector.\r\n" +
        "Shows the direction of the shift of the center of gravity along three axes.\r\n" +
        "Used to calculate the specularity of parts to each other.",
      "Вектор асимметрии.\r\n" +
        "Направление от центра бокса к центру масс по трем координатам XYZ.\r\n" +
        "Отличается у зеркальных деталей",
      "Vettore di asimmetria.\r\n" +
        "Direzione dal centro della scatola al centro di massa in tre coordinate XYZ.\r\n" +
        "Differisce nelle parti dello specchio.",
      "Asymmetrie-Vektor.\r\n" +
        "Richtung vom Mittelpunkt der Box zum Massenmittelpunkt in drei XYZ-Koordinaten.\r\n" +
        "Unterscheidet sich in Spiegelteilen.",
      "不对称向量。\r\n" +
         "显示重心沿三个轴移动的方向。\r\n" +
         "用于计算零件之间的镜面反射度。",
      "Vector de asimetría.\r\n" +
        "Muestra la dirección del desplazamiento del centro de gravedad a lo largo de tres ejes.\r\n" +
        "Se utiliza para calcular la especularidad de las piezas entre sí.",
      "Vecteur d'asymétrie.\r\n" +
        "Indique la direction du déplacement du centre de gravité le long de trois axes.\r\n" +
        "Utilisé pour calculer la spécularité des pièces les unes par rapport aux autres.",
      "Asimetri vektörü.\r\n" +
        "Ağırlık merkezinin üç eksen boyunca kaymasının yönünü gösterir.\r\n" +
        "Parçaların birbirlerine göre aynalılığını hesaplamak için kullanılır."};

    public static readonly string[] VertexHash = {
      "Vertex Hash",
      "Код вершин",
      "Hash dei vertici",
      "Vertex-Hash",
      "顶点哈希",
      "Hash de vértice",   // ES
      "Hash de vertex",    // FR
      "Köşe Hash'i"};      // TR

    public static readonly string[] VertexHashTip = {
      "The hash code for the solid's vertex coordinates. Used to identify identical parts.\r\n" +
        "Any change to the solid's geometry changes this code.\r\n" +
        "Vertices on splines are not taken into account.",
      "Хэш-код координат вершин солида. Используется для идентификации одинаковых деталей.\r\n" +
        "Любое изменение геометрии солида вызывает изменение этого кода.\r\n" +
        "Вершины на сплайнах не учитываются.",
      "Il codice hash per le coordinate dei vertici del solido. Usato per identificare parti identiche.\r\n" +
        "Qualsiasi modifica alla geometria del solido cambia questo codice.\r\n" +
        "I vertici sulle spline non sono presi in considerazione.",
      "Der Hash-Code für die Vertex-Koordinaten des Volumenkörpers. \r\n" +
        "Wird verwendet, um identische Teile zu identifizieren.\r\n" +
        "Jede Änderung der Geometrie des Volumenkörpers ändert diesen Code.\r\n" +
        "Vertices auf Splines werden nicht berücksichtigt.",
      "实体顶点坐标的哈希代码。用于识别相同的零件。\r\n" +
         "对实体几何形状的任何更改都会更改此代码。\r\n" +
         "不考虑样条线上的顶点。",
      "El código hash para las coordenadas de los vértices del sólido. Se utiliza para identificar partes idénticas.\r\n" +
        "Cualquier cambio en la geometría del sólido cambia este código.\r\n" +
        "Los vértices en las splines no se tienen en cuenta.",
      "Le code de hachage pour les coordonnées des sommets du solide. Utilisé pour identifier les pièces identiques.\r\n" +
        "Tout changement de la géométrie du solide change ce code.\r\n" +
        "Les sommets sur les splines ne sont pas pris en compte.",
      "Katının köşe koordinatları için hash kodu. Aynı parçaları tanımlamak için kullanılır.\r\n" +
        "Katının geometrisindeki herhangi bir değişiklik bu kodu değiştirir.\r\n" +
        "Spline üzerindeki köşeler dikkate alınmaz."};

    public static readonly string[] VertexHashX = {
      "Mirror Vertex Hash",
      "Код вершин зеркальный",
      "Hash dei vertici speculare",
      "Spiegel-Vertex-Hash",
      "镜像顶点哈希",
      "Hash de vértice espejo",   // ES
      "Hash de vertex miroir",    // FR
      "Ayna köşe hash'i"};        // TR

    public static readonly string[] VertexHashXTip = {
      "The hash code for the vertex coordinates of the solid mirrored along X.\r\n" +
        "Used to find mirrored parts.\r\n" +
        "Zero if the part is symmetrical with respect to the YZ plane.",
      "Хэш-код координат вершин солида, отзеркаленного по X.\r\n" +
        "Используется для поиска зеркальных деталей.\r\n" +
        "Ноль, если деталь симметрична относительно плоскости YZ.",
      "Il codice hash delle coordinate dei vertici del solido specchiato lungo X.\r\n" +
        "Usato per trovare parti speculari.\r\n" +
        "Zero se la parte è simmetrica rispetto al piano YZ.",
      "Der Hash-Code der Vertex-Koordinaten des entlang X gespiegelten Volumenkörpers.\r\n" +
        "Wird verwendet, um gespiegelte Teile zu finden.\r\n" +
        "Null, wenn das Teil symmetrisch zur YZ-Ebene ist.",
      "沿 X 镜像的实体顶点坐标的哈希代码。\r\n" +
         "用于查找镜像零件。\r\n" +
         "如果零件相对于 YZ 平面对称，则为零。",
      "El código hash de las coordenadas de los vértices del sólido reflejado en X.\r\n" +
        "Se utiliza para encontrar piezas simétricas.\r\n" +
        "Cero si la pieza es simétrica respecto al plano YZ.",
      "Le code de hachage des coordonnées des sommets du solide en miroir selon X.\r\n" +
        "Utilisé pour trouver les pièces symétriques.\r\n" +
        "Zéro si la pièce est symétrique par rapport au plan YZ.",
      "X boyunca aynalanmış katının köşe koordinatları için hash kodu.\r\n" +
        "Ayna parçaları bulmak için kullanılır.\r\n" +
        "Parça YZ düzlemine göre simetrikse sıfırdır."};

    public static readonly string[] Chirality = {
      "Chirality",
      "Хиральность",
      "Chiralità",
      "Chiralität",
      "手性",
      "Quiralidad",
      "Chiralité",
      "Kiralılık"};
    public static readonly string[] ChiralityTip = {
      "Chiral parts are solids whose mirror image cannot be obtained by rotation, such as right and left hand.\r\n" +
        "When calculating chirality, the coatings on the six primary faces of the solid are taken into account.\r\n" +
        "However, the measurement program may make errors.",
      "Хиральные детали - это солиды, зеркальное отражение которых нельзя получить поворотами, как правая и левая рука.\r\n" +
        "При вычислении хиральности учитываются покрытия на шести основных поверхностях солида.\r\n" +
        "Однако программа обмера может ошибаться.",
      "Le parti chirali sono solidi la cui immagine speculare non può essere ottenuta mediante rotazione, come la mano destra e sinistra.\r\n" +
        "Quando si calcola la chiralità, vengono presi in considerazione i rivestimenti sulle sei facce principali del solido.\r\n" +
        "Tuttavia, il programma di misurazione può commettere errori.",
      "Chirale Teile sind Körper, deren Spiegelbild nicht durch Rotation, wie z. B. Rechts- oder Linksdrehung, erzeugt werden kann.\r\n" +
        "Bei der Berechnung der Chiralität werden die Beschichtungen auf den sechs primären Oberflächen des Körpers berücksichtigt.\r\n" +
        "Das Messprogramm kann jedoch Fehler verursachen.",
      "手性零件是其镜像无法通过旋转获得的实体，例如右手和左手。\r\n" +
        "在计算手性时，会考虑固体六个主要面的涂层。\r\n" +
        "但是，测量程序可能会出错。",
      "Las piezas quirales son sólidos cuya imagen especular no se puede obtener mediante rotación, como la mano derecha y la izquierda.\r\n" +
        "Al calcular la quiralidad, se tienen en cuenta los recubrimientos en las seis caras principales del sólido.\r\n" +
        "Sin embargo, el programa de medición puede cometer errores.",
      "Les pièces chirales sont des solides dont l'image miroir ne peut pas être obtenue par rotation, comme la main droite et la main gauche.\r\n" +
        "Lors du calcul de la chiralité, les revêtements sur les six faces principales du solide sont pris en compte.\r\n" +
        "Cependant, le programme de mesure peut faire des erreurs.",
      "Kiral parçalar, sağ ve sol el gibi, ayna görüntüsü döndürme ile elde edilemeyen katılardır.\r\n" +
        "Kiralite hesaplanırken, katının altı birincil yüzeyindeki kaplamalar dikkate alınır.\r\n" +
        "Ancak ölçüm programı hata yapabilir."};

    public static readonly string[] Bandings = {
      "Edge Bandings",
      "Кромки на торцы",
      "Materiale del bordo",
      "Kantenanleimungen",
      "封边条",
      "Cantos",           // ES
      "Chants",           // FR
      "Kenar bantları"};  // TR

    public static readonly string[] Box = {
      "Box",
      "Бокс",
      "Parallelepipedo",
      "Quader",
      "盒子",
      "Caja",             // ES
      "Boîte",            // FR
      "Kutu"};            // TR

    public static readonly string[] CostTip = {
      "Cost of material details.\r\n" +
        "Also, the cost of covers and edge-bandings will be added to the price.",
      "Стоимость материала детали.\r\n" +
        "Так же к цене будут добавлены стоимость покрытий и кромок.",
      "Costo del materiale della parte.\r\n" +
        "Inoltre, al prezzo verrà aggiunto il costo dei rivestimenti e dei bordi.",
      "Teile Materialkosten.\r\n" +
        "Außerdem werden die Kosten für Beschichtungen und Kanten zum Preis hinzugerechnet.",
      "材料成本明细。\r\n" +
         "此外，价格中还会增加面和封边条的成本。",
      "Costo de los detalles del material.\r\n" +
        "Además, se agregará al precio el costo de las cubiertas y los cantos.",
      "Coût des détails du matériau.\r\n" +
        "De plus, le coût des revêtements et des chants sera ajouté au prix.",
      "Malzeme detaylarının maliyeti.\r\n" +
        "Ayrıca fiyata kaplamalar ve kenar bantlarının maliyeti eklenecektir."};

    public static readonly string[] Edge = {
      "Edge",
      "Торец",
      "Bordo",
      "Kante",
      "边",
      "Borde",            // ES
      "Bord",             // FR
      "Kenar"};           // TR

    public static readonly string[] Face = {
      "Face",
      "Грань",
      "Faccia",
      "Fläche",
      "面",
      "Cara",             // ES
      "Face",             // FR
      "Yüz"};             // TR

    public static readonly string[] FaceCount = {
      "Faces",
      "Граней",
      "Facce",
      "Gesichter",
      "面",
      "Caras",            // ES
      "Faces",            // FR
      "Yüzler"};          // TR

    public static readonly string[] FaceCountTip = {
      "Number of faces of the solid",
      "Число граней солида",
      "Numero di facce solide",
      "Die Anzahl der Flächen des Volumenkörpers.",
      "三维实体的面数",
      "Número de caras del sólido",
      "Nombre de faces du solide",
      "Katının yüz sayısı"};

    public static readonly string[] LengthMM = {
      "Length,mm",
      "Длина,мм",
      "Lunghezza,mm",
      "Länge,mm",
      "长度 mm",
      "Longitud,mm",      // ES
      "Longueur,mm",      // FR
      "Uzunluk,mm"};      // TR

    public static readonly string[] BlankLength = {
      "Blank length with margin",
      "Длина заготовки с припуском",
      "Lunghezza del pezzo con margine",
      "Länge des Werkstücks mit Toleranz",
      "带余量的毛坯长度",
      "Longitud de la pieza en bruto con margen",
      "Longueur de la pièce brute avec marge",
      "Marj ile boş uzunluk"};

    public static readonly string[] BlankSize = {
      "Blank size",
      "Размер заготовки",
      "Dimensione del pezzo",
      "Größe des Werkstücks",
      "毛坯尺寸",
      "Tamaño de la pieza en bruto",
      "Taille de la pièce brute",
      "Boş boyut"};

    // общее свойство Material для солида требует отдельной подсказки
    public static readonly string[] SolidMaterialTip = {
      "Material of which the part is made.\r\n" +
        "You can write any name of the material. The program will find it in the drawing or template.\r\n" +
        "Or create new material. Press Enter after entering new material.",
      "Материал, из которого сделана эта деталь.\r\n" +
        "Можете написать любое название материала. Программа найдет его в чертеже или шаблоне.\r\n" +
        "Или создаст новый материал. Нажмите Enter после ввода нового материала.",
      "Materiale di cui è composta la parte.\r\n" +
        "Puoi scrivere qualsiasi nome del materiale. Il programma lo troverà nel disegno o nel modello.\r\n" +
        "Oppure crea nuovo materiale. Premi Invio dopo aver inserito il nuovo materiale.",
      "Material, aus dem das Teil besteht.\r\n" +
        "Sie können einen beliebigen Namen des Materials eingeben. Das Programm findet es in der Zeichnung oder Vorlage.\r\n" +
        "Oder erstellen Sie neues Material. Drücken Sie die Eingabetaste, nachdem Sie neues Material eingegeben haben.",
      "制造零件的材料。\r\n" +
         "您可以写任何材料的名称。程序会在图纸或模板中找到它。\r\n" +
         "或创建新材料。输入新材料后按回车键。",
      "Material del que está hecha la pieza.\r\n" +                                  // ES
        "Puede escribir cualquier nombre del material. El programa lo encontrará en el dibujo o plantilla.\r\n" +
        "O crear nuevo material. Presione Enter después de ingresar el nuevo material.",
      "Matériau dont la pièce est fabriquée.\r\n" +                                  // FR
        "Vous pouvez écrire n'importe quel nom du matériau. Le programme le trouvera dans le dessin ou le modèle.\r\n" +
        "Ou créer un nouveau matériau. Appuyez sur Entrée après avoir saisi le nouveau matériau.",
      "Parçanın yapıldığı malzeme.\r\n" +                                            // TR
        "Malzemenin herhangi bir adını yazabilirsiniz. Program onu çizimde veya şablonda bulacaktır.\r\n" +
        "Veya yeni malzeme oluşturun. Yeni malzemeyi girdikten sonra Enter'a basın."};

    // Общее с блоком свойство Mirror требует для солида отдельной подсказки
    public static readonly string[] SolidMirrorTip = {
      "The detail is mirror-symmetrical to other, similar details.\r\n" +
        "The 'Mirror' property is used when the same parts are grouped together.\r\n" +
        "If the parts are the same in size and additive, but colored differently from different sides,\r\n" +
        "or you need a neat cutter entry on one side, then you can pre-mark the mirrored parts yourself\r\n" +
        "by setting the Mirror = YES property to them.\r\n" +
        "Then the LAY command will be able to separately write the number of 'right' and 'mirror' parts in the part header.\r\n" +
        "You can configure the program so that the mirror details are laid out separately.",
      "Деталь зеркально-симметрична другим, похожим деталям.\r\n" +
        "Свойство Зеркальности используется, когда группируются одинаковые детали.\r\n" +
        "Если детали одинаковые по размерам и присадке, но окрашиваются по-разному с разных сторон\r\n" +
        "или требуется аккуратный вход фрезы с одной стороны, то вы можете сами заранее пометить отзеркаленные детали,\r\n" +
        "поставив им свойство Зеркальный = ДА.\r\n" +
        "Тогда в заголовке детали команда Выкладка (LAY) \r\n" +
        "сможет отдельно написать количество прямых и количество зеркальных деталей.\r\n" +
        "Можно настроить программу, чтоб зеркальные детали выкладывались отдельно.",
      "Il dettaglio è speculare ad altri dettagli simili.\r\n" +
        "La proprietà 'Specchio' viene utilizzata quando le stesse parti sono raggruppate insieme.\r\n" +
        "Se le parti hanno le stesse dimensioni e additivo, ma sono colorate in modo diverso da lati diversi,\r\n" +
        "o hai bisogno di un'entrata di taglio ordinata su un lato, puoi pre-marcare tu stesso le parti specchiate\r\n" +
        "impostando la proprietà Specchio = SÌ su di esse.\r\n" +
        "Quindi il comando LAY sarà in grado di scrivere separatamente\r\n" +
        "il numero di parti 'Corretti' e 'Specchio' nell'intestazione della parte.\r\n" +
        "È possibile configurare il programma in modo che i dettagli del mirror siano disposti separatamente.",
      "Das Detail ist spiegelsymmetrisch zu anderen, ähnlichen Details.\r\n" +
        "Die Specular-Eigenschaft wird verwendet, wenn dieselben Teile gruppiert werden.\r\n" +
        "Wenn die Teile in Größe und Additiv gleich, aber von verschiedenen Seiten unterschiedlich gefärbt sind,\r\n" +
        "oder Sie auf einer Seite einen sauberen Fräsereintritt benötigen,\r\n" +
        "dann können Sie die gespiegelten Teile selbst vormarkieren, indem Sie ihnen die Eigenschaft Mirror = YES setzen.\r\n" +
        "Dann kann der LAY-Befehl die Anzahl der geraden Richtige \r\n" +
        "und die Anzahl der Gespiegelte separat in den Teilekopf schreiben.\r\n" +
        "Sie können das Programm so konfigurieren, dass die Spiegeldetails separat angelegt werden.",
      "细节与其他类似细节镜像对称。\r\n" +
         "当相同的部分组合在一起时使用'Mirror'属性。\r\n" +
         "如果零件的大小和添加剂相同，但从不同的侧面颜色不同，\r\n" +
         "或者你需要在一侧有一个整齐的刀具入口，然后你可以自己预先标记镜像部分\r\n" +
         "通过将 Mirror = YES 属性设置为它们。\r\n" +
         "那么LAY命令就可以在part header中分别写入'right'和'mirror'部分的个数了。\r\n" +
         "您可以配置程序，以便单独布置镜像详细信息。",
      "El detalle es simétrico especular a otros detalles similares.\r\n" +                    // ES
        "La propiedad 'Espejo' se utiliza cuando las mismas piezas se agrupan juntas.\r\n" +
        "Si las piezas son del mismo tamaño y aditivo, pero coloreadas de manera diferente desde diferentes lados,\r\n" +
        "o necesita una entrada de fresa ordenada en un lado, entonces puede pre-marcar las piezas reflejadas usted mismo\r\n" +
        "estableciendo la propiedad Espejo = SÍ en ellas.\r\n" +
        "Entonces el comando LAY podrá escribir por separado el número de piezas 'derechas' y 'espejo' en el encabezado de la pieza.\r\n" +
        "Puede configurar el programa para que los detalles de espejo se dispongan por separado.",
      "Le détail est symétrique en miroir par rapport à d'autres détails similaires.\r\n" +      // FR
        "La propriété 'Miroir' est utilisée lorsque les mêmes pièces sont regroupées.\r\n" +
        "Si les pièces sont de même taille et additif, mais colorées différemment de différents côtés,\r\n" +
        "ou si vous avez besoin d'une entrée de fraise soignée d'un côté, vous pouvez pré-marquer les pièces en miroir vous-même\r\n" +
        "en leur définissant la propriété Miroir = OUI.\r\n" +
        "Ensuite, la commande LAY pourra écrire séparément le nombre de pièces 'droites' et 'miroir' dans l'en-tête de la pièce.\r\n" +
        "Vous pouvez configurer le programme pour que les détails du miroir soient disposés séparément.",
      "Detay, diğer benzer detaylara ayna simetrik olarak simetriktir.\r\n" +                   // TR
        "Aynı parçalar birlikte gruplandığında 'Ayna' özelliği kullanılır.\r\n" +
        "Parçalar boyut ve katkı maddesi açısından aynıysa, ancak farklı taraflardan farklı şekilde renklendirilmişse,\r\n" +
        "veya bir tarafta düzgün bir freze girişine ihtiyacınız varsa, aynalı parçaları kendiniz önceden işaretleyebilirsiniz\r\n" +
        "onlara Ayna = EVET özelliğini ayarlayarak.\r\n" +
        "Ardından LAY komutu, parça başlığında 'sağ' ve 'ayna' parça sayısını ayrı ayrı yazabilecektir.\r\n" +
        "Programı, ayna detaylarının ayrı ayrı düzenlenmesi için yapılandırabilirsiniz."};

    public static readonly string[] NotBox = {
      "Not box",
      "Не бокс",
      "Nessun parallelepipedo",
      "Nicht Quader",
      "不是盒子",
      "No es caja",       // ES
      "Pas boîte",        // FR
      "Kutu değil"};      // TR

    public static readonly string[] Technology = {
      "Technology",
      "Технология",
      "Tecnologia",
      "Technologie",
      "工艺",
      "Tecnología",       // ES
      "Technologie",      // FR
      "Teknoloji"};       // TR

    public static readonly string[] TechnologyTip = {
      "Method of manufacturing parts",
      "Технология, способ изготовления детали",
      "Tecnologia, metodo di fabbricazione di una parte.",
      "Technologie, Verfahren zur Herstellung eines Teils.",
      "零件制造方法",
      "Método de fabricación de piezas",
      "Méthode de fabrication des pièces",
      "Parça üretim yöntemi"};

    public static readonly string[] Thickness = {
      "Thickness",
      "Толщина",
      "Spessore",
      "Dicke",
      "厚度",
      "Espesor",          // ES
      "Épaisseur",        // FR
      "Kalınlık"};        // TR

    public static readonly string[] ThicknessTip = {
      "Thickness = minimum of the three overall dimensions",
      "Меньший из трех габаритных размер бокса в который влезает солид",
      "La più piccola delle tre dimensioni complessive della scatola in cui si inserisce il solido.",
      "Die kleinste der drei Gesamtabmessungen der Kiste, in die der Volumenkörper passt.",
      "厚度 = 三个整体尺寸中的最小值",
      "Espesor = mínimo de las tres dimensiones generales",
      "Épaisseur = minimum des trois dimensions globales",
      "Kalınlık = üç genel boyutun minimumu"};

    public static readonly string[] ThicknessMM = {
      "Thickness,mm",
      "Толщина,мм",
      "Spessore,mm",
      "Dicke,mm",
      "厚度 mm",
      "Espesor,mm",       // ES
      "Épaisseur,mm",     // FR
      "Kalınlık,mm"};     // TR

    public static readonly string[] FrontProcessing = {
      "Front processing",
      "Обработка лицевой стороны",
      "Lavorazione del lato anteriore",
      "Bearbeitung der Vorderseite",
      "正面加工",
      "Procesamiento frontal",  // ES
      "Traitement frontal",     // FR
      "Ön işleme"};             // TR

    public static readonly string[] RearProcessing = {
      "Rear processing",
      "Обработка задней стороны",
      "Lavorazione del lato posteriore",
      "Bearbeitung der Rückseite",
      "背面加工",
      "Procesamiento trasero",  // ES
      "Traitement arrière",     // FR
      "Arka işleme"};           // TR

    public static readonly string[] TopProcessing = {
      "Top processing",
      "Обработка верхней стороны",
      "Lavorazione del lato superiore",
      "Bearbeitung der Oberseite",
      "顶部加工",
      "Procesamiento superior",  // ES
      "Traitement supérieur",    // FR
      "Üst işleme"};             // TR

    public static readonly string[] BottomProcessing = {
      "Bottom processing",
      "Обработка нижней стороны",
      "Lavorazione del lato inferiore",
      "Bearbeitung der Unterseite",
      "底部加工",
      "Procesamiento inferior",  // ES
      "Traitement inférieur",    // FR
      "Alt işleme"};             // TR

    public static readonly string[] LateralProcessing = {
      "Lateral processing",
      "Обработка боковой стороны",
      "Lavorazione del lato laterale",
      "Bearbeitung der Seitenfläche",
      "侧面加工",
      "Procesamiento lateral",  // ES
      "Traitement latéral",     // FR
      "Yan işleme"};            // TR

    public static readonly string[] LeftProcessing = {
      "Left processing",
      "Обработка левой стороны",
      "Lavorazione del lato sinistro",
      "Bearbeitung der linken Seite",
      "左侧加工",
      "Procesamiento izquierdo", // ES
      "Traitement gauche",       // FR
      "Sol işleme"};             // TR

    public static readonly string[] RightProcessing = {
      "Right processing",
      "Обработка правой стороны",
      "Lavorazione del lato destro",
      "Bearbeitung der rechten Seite",
      "右侧加工",
      "Procesamiento derecho",  // ES
      "Traitement droit",       // FR
      "Sağ işleme"};            // TR

    public static readonly string[] TwoSideProcessing = {
      "Double-sided processing ",
      "Двусторонняя обработка ",
      "lavorazione su due lati ",
      "Doppelseitige Bearbeitung ",
      "双面加工",
      "Procesamiento de doble cara ",
      "Traitement double face ",
      "Çift taraflı işleme "};

    public static readonly string[] HasSlopes = {
      "Has slopes",
      "Спил",
      "Ha pendenze",
      "Hat Neigungen",
      "有斜坡",
      "Tiene pendientes",  // ES
      "A des pentes",      // FR
      "Eğimleri var"};     // TR}

    public static readonly string[] Problems = {
      "Problems",
      "Проблемы",
      "Problemi",
      "Probleme",
      "问题",
      "Problemas",         // ES
      "Problèmes",         // FR
      "Sorunlar"};         // TR

    public static readonly string[] Volume = {
      "Volume",
      "Объем",
      "Volume",
      "Volumen",
      "体积",
      "Volumen",          // ES
      "Volume",           // FR
      "Hacim"};           // TR

    public static readonly string[] VolumeTip = {
      "Real volume of solid, not product dimensions.\r\nIn a millimeter drawing, the volume will be converted to cubic meters.",
      "Реальный объем тела, а не габариты изделия.\r\nВ миллиметровом чертеже объем будет пересчитан в кубические метры.",
      "Volume reale del solido, non dimensioni del prodotto.\r\nIn un disegno millimetrico, il volume verrà convertito in metri cubi.",
      "Reales Volumen des Volumenkörpers, nicht Produktabmessungen.\r\nBei einer Millimeterzeichnung wird das Volumen in Kubikmeter umgerechnet.",
      "实体的实际体积，不是产品尺寸。\r\n在毫米图形中，体积将换算为立方米。",
      "Volumen real del sólido, no dimensiones del producto.\r\nEn un dibujo en milímetros, el volumen se convertirá a metros cúbicos.",
      "Volume réel du solide, pas les dimensions du produit.\r\nDans un dessin en millimètres, le volume sera converti en mètres cubes.",
      "Katının gerçek hacmi, ürün boyutları değil.\r\nMilimetre çiziminde hacim metreküpe dönüştürülür."};

    public static readonly string[] WeightTip = {
      "If a material is assigned to the part and the density is set for the material,\r\n" +
        "the program will calculate the weight as the product of density and volume.",
      "Если детали присвоен материал и у материала задана плотность,\r\n" +
        "то программа вычислит вес как произведение плотности на объем.",
      "Se alla parte è assegnato un materiale e il materiale ha una densità,\r\n" +
        "quindi il programma calcolerà il peso come prodotto di densità e volume.",
      "Wenn dem Teil ein Material zugeordnet ist und das Material eine Dichte hat,\r\n" +
        "dann berechnet das Programm das Gewicht als Produkt aus Dichte und Volumen.",
      "如果为零件分配了材料并为该材料设置了密度，\r\n" +
         "程序会将重量计算为密度和体积的乘积",
      "Si se asigna un material a la pieza y se establece la densidad para el material,\r\n" +
        "el programa calculará el peso como el producto de la densidad y el volumen.",
      "Si un matériau est attribué à la pièce et que la densité est définie pour le matériau,\r\n" +
        "le programme calculera le poids comme le produit de la densité et du volume.",
      "Parçaya bir malzeme atanmışsa ve malzeme için yoğunluk ayarlanmışsa,\r\n" +
        "program ağırlığı yoğunluk ve hacmin çarpımı olarak hesaplayacaktır."};

    public static readonly string[] Width = {
      "Width",
      "Ширина",
      "Larghezza",
      "Breite",
      "宽度",
      "Ancho",            // ES
      "Largeur",          // FR
      "Genişlik"};        // TR

    public static readonly string[] WidthTip = {
      "The second (average) of the three overall dimensions of the box into which the solid fits",
      "Средний из трех габаритных размер бокса в который влезает солид",
      "La media delle tre dimensioni complessive della scatola in cui si inserisce il solido",
      "Der Durchschnitt der drei Gesamtabmessungen des Kastens, in den der Volumenkörper passt",
      "三维实体包围盒的三个整体尺寸中的第二个（平均值）",
      "La segunda (promedio) de las tres dimensiones generales de la caja en la que cabe el sólido",
      "La deuxième (moyenne) des trois dimensions globales de la boîte dans laquelle le solide s'insère",
      "Katının sığdığı kutunun üç genel boyutunun ikincisi (ortalama)"};

    public static readonly string[] WidthMM = {
      "Width,mm",
      "Ширина,мм",
      "Larghezza,mm",
      "Breite,mm",
      "宽度 mm",
      "Ancho,mm",         // ES
      "Largeur,mm",       // FR
      "Genişlik,mm"};     // TR

    public static readonly string[] BlankWidth = {
      "Blank width with margin",
      "Ширина заготовки с припуском",
      "Larghezza del grezzo con margine",
      "Breite des Rohlings mit Rand",
      "带边距的毛坯宽度",
      "Ancho del blanco con margen",  // ES
      "Largeur du brut avec marge",      // FR
      "Marj ile boş genişlik"};          // TR

    public static readonly string[] Slopes = {
      "Slope ends",
      "Наклоны торцов",
      "La pendenza delle estremità",
      "Neigung der Enden",
      "斜坡末端",
      "Extremos inclinados",
      "Extrémités inclinées",
      "Eğimli uçlar"};

    public static readonly string[] Sweep = {
      "Sweep",
      "Развертка",
      "Scansione",
      "Sweep",
      "扫掠",
      "Barrido",          // ES
      "Balayage",         // FR
      "Süpürme"};         // TR

    public static readonly string[] SweepTip = {
      "Affects how other plugins will measure solid.\r\n" +
        "If you set the value YES, then the measurement program will attempt to measure this item,\r\n" +
        "as if it was made from a thin rectangle and smoothly (no fractures) curved in one plane.\r\n" +
        "Such measurement is suitable for the skins stretched on a cylinder\r\n" +
        "or combined cylindrical and flat faces without fractures.",
      "'Развертка' влияет на то, как другие плагины будут обмерять твердое тело.\r\n" +
        "Если вы поставите значение ДА, то программа будет пытаться обмерить эту деталь,\r\n" +
        "как будто она была изготовлена из тонкого прямоугольника и плавно (без изломов) изогнута в одной плоскости.\r\n" +
        "Такой обмер подходит для обшивок натянутых на цилиндр или сочетающий цилиндрические и плоские участки без изломов.",
      "'Scansione' influenza il modo in cui altri plugin misureranno un corpo solido.\r\n" +
        "Se si imposta il valore SÌ, il programma di misurazione tenterà di misurare questo articolo,\r\n" +
        "come se fosse fatto da un rettangolo sottile e senza intoppi (senza fratture) curva su un piano.\r\n" +
        "Tale misura è adatta per le pelli tese su un cilindro o combinate facce cilindriche e piatte senza fratture.",
      "'Sweep' beeinflusst, wie andere Plugins einen Volumenkörper messen.\r\n" +
        "Wenn Sie den Wert JA einstellen, dann das Messprogramm wird versuchen, diesen Gegenstand so zu messen,\r\n" +
        "als wäre er aus einem dünnen Rechteck und glatt (keine Brüche) in einer Ebene gekrümmt.\r\n" +
        "Eine solche Messung ist für auf einen Zylinder gespannte Häute geeignet\r\n" +
        "oder kombinierte zylindrische und flache Flächen ohne Brüche.",
      "影响其他插件如何测量实体。\r\n" +
         "如果你设置的值为YES，那么测量程序会尝试测量这个项目，\r\n" +
         "就好像它是由一个细长的矩形制成的，并且在一个平面上平滑地（没有断裂）弯曲。\r\n" +
         "这种测量适用于在圆柱体上拉伸的皮肤\r\n" +
         "或组合的圆柱面和平面没有断裂。",
      "Afecta cómo otros complementos medirán el sólido.\r\n" +                                 // ES
        "Si establece el valor SÍ, el programa de medición intentará medir este artículo,\r\n" +
        "como si estuviera hecho de un rectángulo delgado y curvado suavemente (sin fracturas) en un plano.\r\n" +
        "Tal medición es adecuada para las pieles estiradas sobre un cilindro\r\n" +
        "o caras cilíndricas y planas combinadas sin fracturas.",
      "Affecte la façon dont les autres plug-ins mesureront le solide.\r\n" +                  // FR
        "Si vous définissez la valeur OUI, le programme de mesure tentera de mesurer cet article,\r\n" +
        "comme s'il était fait d'un rectangle mince et courbé en douceur (sans fractures) dans un plan.\r\n" +
        "Une telle mesure convient aux peaux étirées sur un cylindre\r\n" +
        "ou faces cylindriques et plates combinées sans fractures.",
      "Diğer eklentilerin katıyı nasıl ölçeceğini etkiler.\r\n" +                              // TR
        "EVET değerini ayarlarsanız, ölçüm programı bu öğeyi ölçmeye çalışacaktır,\r\n" +
        "sanki ince bir dikdörtgenden yapılmış ve bir düzlemde pürüzsüz (kırık yok) şekilde kıvrılmış gibi.\r\n" +
        "Bu tür bir ölçüm, bir silindir üzerine gerilmiş deriler\r\n" +
        "veya kırık olmadan birleştirilmiş silindirik ve düz yüzler için uygundur."};

    public static readonly string[] Texture = {
      "Texture",
      "Текстура",
      "Struttura",
      "Textur",
      "纹理方向",
      "Textura",          // ES
      "Texture",          // FR
      "Doku"};            // TR

    public static readonly string[] TextureTip = {
      "Invented for marking parts made of wood or a wood pattern.\r\n" +
        "Use it when you it is important to flag as the texture should be placed.\r\n" +
        "There are three options: when no matter what the part is placed on a sheet of material - use the value No.\r\n" +
        "When the wood fiber should be placed on the long side parts - use the value Along.\r\n" +
        "And when on the short side – value Across.\r\n" +
        "At the moment, this setting is purely virtual, it does not affect the rendering of the material.",
      "Укажите вдоль какой стороны детали направлен рисунок материала (волокна дерева).\r\n" +
        "На данный момент эта настройка чисто виртуальная, она не влияет на рендеринг материала.",
      "Specificare lungo quale lato della parte è diretto il motivo del materiale (fibre di legno).\r\n" +
        "Al momento questa impostazione è puramente virtuale, non pregiudica la resa del materiale.",
      "Geben Sie an, entlang welcher Seite des Teils das Muster des Materials (Holzfasern) ausgerichtet ist.\r\n" +
        "Im Moment ist diese Einstellung rein virtuell, sie hat keinen Einfluss auf das Rendern des Materials.",
      "用于标记由木头或木纹制成的零件。\r\n" +
         "当你需要标记纹理时使用它。\r\n" +
         "有三种选择：任何方向都可行时- 使用值 No.\r\n" +
         "当木纹方向在长度时 - 使用值Along。\r\n" +
         "当木纹方向在宽度时– 使用值Across。\r\n" +
         "目前，这个设置是纯虚拟的，不影响材质的渲染。",
      "Inventado para marcar piezas de madera o con patrón de madera.\r\n" +                    // ES
        "Úselo cuando sea importante indicar cómo se debe colocar la textura.\r\n" +
        "Hay tres opciones: cuando no importa cómo se coloque la pieza en una lámina de material - use el valor No.\r\n" +
        "Cuando la fibra de madera debe colocarse en el lado largo de las piezas - use el valor Along (A lo largo).\r\n" +
        "Y cuando esté en el lado corto – valor Across (A través).\r\n" +
        "Por el momento, esta configuración es puramente virtual, no afecta la renderización del material.",
      "Inventé pour marquer les pièces en bois ou avec un motif de bois.\r\n" +                 // FR
        "Utilisez-le lorsqu'il est important d'indiquer comment la texture doit être placée.\r\n" +
        "Il y a trois options: lorsque peu importe comment la pièce est placée sur une feuille de matériau - utilisez la valeur No (Non).\r\n" +
        "Lorsque la fibre de bois doit être placée sur le côté long des pièces - utilisez la valeur Along (Le long).\r\n" +
        "Et lorsqu'elle est sur le côté court – valeur Across (En travers).\r\n" +
        "Pour le moment, ce réglage est purement virtuel, il n'affecte pas le rendu du matériau.",
      "Ahşap veya ahşap desenden yapılmış parçaları işaretlemek için icat edilmiştir.\r\n" +     // TR
        "Dokunun nasıl yerleştirilmesi gerektiğini işaretlemenin önemli olduğu durumlarda kullanın.\r\n" +
        "Üç seçenek vardır: parçanın malzeme levhasına nasıl yerleştirildiğinin önemli olmadığı durumlarda - No (Hayır) değerini kullanın.\r\n" +
        "Ahşap lifinin parçaların uzun tarafına yerleştirilmesi gerektiğinde - Along (Boyunca) değerini kullanın.\r\n" +
        "Ve kısa tarafta olduğunda – Across (Karşıdan) değerini kullanın.\r\n" +
        "Şu anda bu ayar tamamen sanal olup, malzemenin işlenmesini etkilemez."};

    public static readonly string[] Texture1 = {
      "Texture 1",
      "Есть текстура",
      "Struttura 1",
      "Textur 1",
      "纹理 1",
      "Textura 1",        // ES
      "Texture 1",        // FR
      "Doku 1"};          // TR

    public static readonly string[] Texture2 = {
      "Texture 2",
      "Текстура 2",
      "Struttura 2",
      "Textur 2",
      "纹理 2",
      "Textura 2",        // ES
      "Texture 2",        // FR
      "Doku 2"};          // TR

    public static readonly string[] TextureStar = {
      "Texture *",
      "Текстура *",
      "Struttura *",
      "Textur *",
      "纹理 *",
      "Textura *",        // ES
      "Texture *",        // FR
      "Doku *"};          // TR

    public static readonly string[] Letter = {
      "Letter",
      "Символ",
      "Lettera",
      "Buchstabe",
      "信",
      "Letra",            // ES
      "Lettre",           // FR
      "Harf"};            // TR

    public static readonly string[] OuterId = {
      "ID",
      "Код",
      "ID",
      "ID",
      "外部编号",
      "ID",               // ES
      "ID",               // FR
      "ID"};              // TR

    public static readonly string[] OuterIdTip = {
      "Part ID in external database, IMOS or Microvellum.",
      "Идентификатор детали во внешней базе данных, в IMOS или Microvellum.",
      "ID parte in database esterno, IMOS o Microvellum",
      "Teile-ID in externer Datenbank, IMOS oder Microvellum",
      "外部数据库、IMOS 或 Microvellum 中的零件 ID",
      "ID de pieza en base de datos externa, IMOS o Microvellum.",
      "ID de pièce dans une base de données externe, IMOS ou Microvellum.",
      "Harici veritabanında, IMOS veya Microvellum'da parça kimliği."};


    // ============================================================================================================
    // Solid Face
    // ============================================================================================================

    public static readonly string[] Solid_Face = {
      "Solid & Face",
      "Солид и Поверхность",
      "Solido e Faccia",
      "Volumenkörper & Fläche",
      "实体和面",
      "Sólido y Cara",        // ES
      "Solide et Face",       // FR
      "Katı ve Yüz"};         // TR

    public static readonly string[] Solids_Faces = {
      "Solids & Faces",
      "Солиды и Поверхности",
      "Solido e Facce",
      "Volumenkörper & Flächen",
      "实体和面",
      "Sólidos y Caras",      // ES
      "Solides et Faces",     // FR
      "Katılar ve Yüzler"};   // TR

    public static readonly string[] SelectedFace = {
      "Selected Face",
      "Выбранная поверхность",
      "Faccia selezionata",
      "Ausgewählte Fläche",
      "选定的面",
      "Cara seleccionada",    // ES
      "Face sélectionnée",    // FR
      "Seçili yüz"};          // TR

    public static readonly string[] All = {
      "All",
      "Все",
      "Tutti",
      "Alle",
      "全部",
      "Todos",               // ES
      "Tous",                // FR
      "Tümü"};               // TR

    public static readonly string[] FaceIntId = {
      "Id",
      "№",
      "ID",
      "Ausweis",
      "Id",
      "Id",                  // ES
      "Id",                  // FR
      "Id"};                 // TR

    public static readonly string[] FaceIntIdTip = {
      "The surface number in the public structure of the 3d-solid.",
      "Номер поверхности во внутренней структуре солида",
      "Il numero di superficie nella struttura interna del solido 3D.",
      "Die Flächenzahl in der inneren Struktur des Volumenkörpers.",
      "3d 实体内部结构中的表面编号。",
      "El número de superficie en la estructura interna del sólido 3D.",
      "Le numéro de surface dans la structure interne du solide 3D.",
      "3D katının iç yapısındaki yüzey numarası."};

    public static readonly string[] FaceAreaTip = {
      "Surface area. On a millimeter drawing - in square meters.",
      "Площадь поверхности. На миллиметровом чертеже - в квадратных метрах.",
      "L'area di questa superficie. Su un disegno millimetrico - in metri quadrati.",
      "Oberfläche. Auf einer Millimeterzeichnung - in Quadratmetern.",
      "表面积。 在毫米单位图形中 - 以平方米为单位。",
      "Área de superficie. En un dibujo milimétrico - en metros cuadrados.",
      "Surface. Sur un dessin en millimètres - en mètres carrés.",
      "Yüzey alanı. Milimetre çizimde - metrekare cinsinden."};

    public static readonly string[] FaceCoverTip = {
      "Material for coated surface.\r\n" +
        "Paint, film, laminate.\r\n" +
        "Enter any text. The program can create new materials.",
      "Материал покрытия поверхности.\r\n" +
        "Краска, пленка, ламинат.\r\n" +
        "Введите любой текст. Программа может создавать новые материалы.",
      "Materiale per superficie rivestita.\r\n" +
        "Vernice, pellicola, laminato.\r\n" +
        "Inserisci qualsiasi testo. Il programma può creare nuovi materiali.",
      "Material für beschichtete Oberfläche.\r\n" +
        "Lackieren, folieren, laminieren.\r\n" +
        "Geben Sie einen beliebigen Text ein. Das Programm kann neue Materialien erstellen.",
      "涂层表面材料。\r\n" +
         "油漆、胶片、层压板。\r\n" +
         "输入任何文本。程序可以创建新材料。",
      "Material para superficie recubierta.\r\n" +
        "Pintura, película, laminado.\r\n" +
        "Ingrese cualquier texto. El programa puede crear nuevos materiales.",
      "Matériau pour surface revêtue.\r\n" +
        "Peinture, film, stratifié.\r\n" +
        "Entrez n'importe quel texte. Le programme peut créer de nouveaux matériaux.",
      "Kaplamalı yüzey için malzeme.\r\n" +
        "Boya, film, laminat.\r\n" +
        "Herhangi bir metin girin. Program yeni malzemeler oluşturabilir."};

    public static readonly string[] LeftLetter = {
      "L",
      "Л",
      "S",
      "li",
      "左",
      "Iz",                  // ES (Izquierda)
      "G",                   // FR (Gauche)
      "Sol"};                // TR (Sol)

    public static readonly string[] TopLetter = {
      "T",
      "В",
      "A",
      "hi",
      "上",
      "Su",                  // ES (Superior)
      "H",                   // FR (Haut)
      "Üst"};                // TR (Üst)

    public static readonly string[] RightLetter = {
      "R",
      "П",
      "D",
      "re",
      "右",
      "De",                  // ES (Derecha)
      "D",                   // FR (Droite)
      "Sağ"};                // TR (Sağ)

    public static readonly string[] BottomLetter = {
      "B",
      "Н",
      "B",
      "vo",
      "下",
      "In",                  // ES (Inferior)
      "B",                   // FR (Bas)
      "Alt"};                // TR (Alt)

    public static readonly string[] LengthLetter = {
      "Len",
      "Д",
      "Lun",
      "lä",
      "长",
      "Lon",                 // ES (Longitud)
      "Lon",                 // FR (Longueur)
      "Uz"};                 // TR (Uzunluk)

    public static readonly string[] WidthLetter = {
      "W",
      "Ш",
      "Lar",
      "br",
      "宽",
      "An",                  // ES (Ancho)
      "Lar",                 // FR (Largeur)
      "Gen"};                // TR (Genişlik)

    public static readonly string[] FaceShape = {
      "Shape",
      "Форма",
      "Forma",
      "Gestalten",
      "形状",
      "Forma",               // ES
      "Forme",               // FR
      "Şekil"};              // TR

    public static readonly string[] FaceShapeTip = {
      "The geometric shape of the solid surface. Only planes can be used as front side",
      "Геометрическая форма поверхности солида. В качестве фасадной стороны могут быть использованы только плоскости (Plane)",
      "La forma geometrica della superficie solida. Solo gli aerei possono essere utilizzati come lato anteriore",
      "Die geometrische Form der festen Oberfläche. Als Vorderseite können nur Ebenen verwendet werden",
      "三维实体表面的几何形状。 只有平面可以用作正面",
      "La forma geométrica de la superficie sólida. Solo los planos se pueden usar como lado frontal",
      "La forme géométrique de la surface solide. Seuls les plans peuvent être utilisés comme face avant",
      "Katı yüzeyin geometrik şekli. Ön taraf olarak yalnızca düzlemler kullanılabilir"};

    public static readonly string[] FaceFrontColorMark = {
      "Marked as front",
      "Метка фасада",
      "Facciata",
      "Fassade",
      "标记为正面",
      "Marcado como frontal",  // ES
      "Marqué comme avant",    // FR
      "Ön olarak işaretli"};   // TR

    public static readonly string[] FaceFrontColorMarkTip = {
      "The color of the edge corresponds to the marking of the front side.\r\n" +
        "The color mark can be used by the program for measuring and layout solids.",
      "Цвет грани соответствует маркировке фасадной стороны.\r\n" +
        "Цветовая метка может быть использована программой обмера и выкладки солидов.",
      "Il colore di questa faccia indica il lato anteriore.\r\n" +
        "Il contrassegno colorato può essere utilizzato dal programma per la misurazione e la disposizione dei solidi.",
      "Die Farbe dieser Fläche zeigt die Vorderseite an.\r\n" +
        "Die Farbmarke kann vom Programm zum Messen und Anordnen von Volumenkörpern verwendet werden.",
      "边缘的颜色对应正面的标记。\r\n" +
         "程序可以使用颜色标记来测量和布局实体。",
      "El color del borde corresponde al marcado del lado frontal.\r\n" +
        "La marca de color puede ser utilizada por el programa para medir y distribuir sólidos.",
      "La couleur du bord correspond au marquage du côté avant.\r\n" +
        "La marque de couleur peut être utilisée par le programme pour mesurer et disposer les solides.",
      "Kenarın rengi ön tarafın işaretine karşılık gelir.\r\n" +
        "Renk işareti program tarafından katıları ölçmek ve düzenlemek için kullanılabilir."};

    public static readonly string[] FaceColor = {
      "Face color",
      "Цвет грани",
      "Colore di faccia",
      "Gesichtsfarbe",
      "边缘颜色",
      "Color de cara",       // ES
      "Couleur de face",     // FR
      "Yüz rengi"};          // TR

    public static readonly string[] FaceMaterial = {
      "Face material",
      "Материал грани",
      "Materiale di faccia",
      "Gesichtsmaterial",
      "面材",
      "Material de cara",    // ES
      "Matériau de face",    // FR
      "Yüz malzemesi"};      // TR

    // Covers
    public static readonly string[] CoversAllTip = {
      "Assign material to all surfaces at once.\n" +
        "Material will appear on the front, rear and all other surfaces\n" +
        "that previously already had a coating.\n" +
        "Press Enter after entering new material.",
      "Назначить материал для всех поверхностей сразу.\n" +
        "Материал появится у фасада, тыла и всех прочих поверхностей,\n" +
        "которые ранее уже имели покрытие.\n" +
        "Нажмите Enter после ввода нового материала.",
      "Assegna il materiale a tutte le superfici contemporaneamente.\n" +
        "Il materiale apparirà sulla facciata, sul posteriore\n" +
        "e su tutte le altre superfici che in precedenza avevano già un rivestimento.\n" +
        "Premi Enter dopo aver inserito il nuovo materiale.",
      "Ordnen Sie allen Oberflächen gleichzeitig Material zu.\n" +
        "Material erscheint auf der Fassade, der Rückseite \n" +
        "und allen anderen Oberflächen, die zuvor bereits beschichtet waren.\n" +
        "Drücken Sie Enter, nachdem Sie neues Material eingegeben haben.",
      "一次将材质分配给所有表面。\n" +
         "材质将出现在正面、背面和所有其他表面\n" +
         "以前已经有涂层了。\n" +
         "输入新材料后按 Enter。",
      "Asignar material a todas las superficies a la vez.\n" +           // ES
        "El material aparecerá en las superficies frontal, posterior y todas las demás\n" +
        "que previamente ya tenían un recubrimiento.\n" +
        "Presione Enter después de ingresar el nuevo material.",
      "Attribuer du matériau à toutes les surfaces à la fois.\n" +       // FR
        "Le matériau apparaîtra sur les surfaces avant, arrière et toutes les autres\n" +
        "qui avaient déjà un revêtement auparavant.\n" +
        "Appuyez sur Entrée après avoir saisi le nouveau matériau.",
      "Tüm yüzeylere aynı anda malzeme atayın.\n" +                      // TR
        "Malzeme ön, arka ve daha önce\n" +
        "kaplaması olan diğer tüm yüzeylerde görünecektir.\n" +
        "Yeni malzemeyi girdikten sonra Enter'a basın."};

    public static readonly string[] CoversIDTip = {
      "The surface number in the public structure of the 3d-solid.",
      "Номер поверхности во внутренней структуре солида.",
      "Il numero di superficie nella struttura interna del solido3d.",
      "Die Oberflächennummer in der inneren Struktur des Solid3D.",
      "实体内部结构中的表面数。",
      "El número de superficie en la estructura interna del sólido 3D.",  // ES
      "Le numéro de surface dans la structure interne du solide 3D.",    // FR
      "3D katının iç yapısındaki yüzey numarası."};                      // TR

    public static readonly string[] CoversAreaTip = {
      "Surface area.\n" +
        "In a millimeter drawing it is calculated in square meters.",
      "Площадь поверхности.\n" +
        "На миллиметровом чертеже - в квадратных метрах.",
      "Superficie.\n" +
        "In un disegno millimetrico viene calcolato in metri quadrati.",
      "Oberfläche.\n" +
        "In einer Millimeterzeichnung wird es in Quadratmetern berechnet.",
      "表面积。\n" +
        "在毫米单位图形中，它以平方米计算。",
      "Área de superficie.\n" +                                           // ES
        "En un dibujo milimétrico se calcula en metros cuadrados.",
      "Surface.\n" +                                                      // FR
        "Dans un dessin en millimètres, elle est calculée en mètres carrés.",
      "Yüzey alanı.\n" +                                                  // TR
        "Milimetre çizimde metrekare cinsinden hesaplanır."};

    public static readonly string[] CoversMaterialTip = {
      "Material for coated surface.\n" +
        "Paint, film, laminate.\n" +
        "Enter any text. The program can create new materials.\n" +
        "Press Enter after entering new material.",
      "Материал для поверхности с покрытием.\n" +
        "Краска, пленка, ламинат.\n" +
        "Введите любой текст. Программа может создавать новые материалы.\n" +
        "Нажмите Enter после ввода нового материала.",
      "Materiale per superficie rivestita.\n" +
        "Vernice, pellicola, laminato.\n" +
        "Inserisci qualsiasi testo. Il programma può creare nuovi materiali.\n" +
        "Premi Enter dopo aver inserito il nuovo materiale.",
      "Material für beschichtete Oberfläche.\n" +
        "Farbe, Film, Laminat.\n" +
        "Geben Sie einen beliebigen Text ein. Das Programm kann neue Materialien erstellen.\n" +
        "Drücken Sie Enter, nachdem Sie neues Material eingegeben haben.",
      "涂层表面材料。 " +
        "油漆，薄膜，层压板。 " +
        "输入任何文本。 " +
        "该程序可以创建新材料。 " +
        "输入新材料后按 Enter。",
      "Material para superficie recubierta.\n" +                          // ES
        "Pintura, película, laminado.\n" +
        "Ingrese cualquier texto. El programa puede crear nuevos materiales.\n" +
        "Presione Enter después de ingresar el nuevo material.",
      "Matériau pour surface revêtue.\n" +                               // FR
        "Peinture, film, stratifié.\n" +
        "Entrez n'importe quel texte. Le programme peut créer de nouveaux matériaux.\n" +
        "Appuyez sur Entrée après avoir saisi le nouveau matériau.",
      "Kaplamalı yüzey için malzeme.\n" +                                // TR
        "Boya, film, laminat.\n" +
        "Herhangi bir metin girin. Program yeni malzemeler oluşturabilir.\n" +
        "Yeni malzemeyi girdikten sonra Enter'a basın."};

    public static readonly string[] CoversOther = {
      "All other",
      "Все прочие",
      "Tutti gli altri",
      "Alles andere",
      "所有其他",
      "Todos los demás",          // ES
      "Tous les autres",          // FR
      "Diğer tümü"};              // TR

    public static readonly string[] CoversOtherTip = {
      "Material for all other surfaces covered with a coating.",
      "Материал для всех остальных поверхностей, имеющих покрытие.",
      "Materiale per tutte le altre superfici coperte da un rivestimento.",
      "Material für alle anderen mit einer Beschichtung bedeckten Oberflächen.",
      "覆盖有涂层的所有其他表面的材料。",
      "Material para todas las demás superficies cubiertas con recubrimiento.",  // ES
      "Matériau pour toutes les autres surfaces recouvertes d'un revêtement.",  // FR
      "Kaplamalı diğer tüm yüzeyler için malzeme."};                            // TR

    // Bandings
    public static readonly string[] BandingsAllTip = {
      "All edges",
      "Покрытие для всех торцов",
      "Copertura per tutte le estremità.",
      "Abdeckung für alle Zwecke.",
      "所有边缘",
      "Todos los bordes",         // ES
      "Tous les bords",           // FR
      "Tüm kenarlar"};            // TR

    public static readonly string[] BandingsIDTip = {
      "The number of the edge in the order of going around the front surface.\r\n" +
        "The numbers are set for the part laid out with the front down. \r\n" +
        "Starting From the lower left corner and going clockwise. \r\n" +
        "For a rectangular part, you can specify side names instead of a number.",
      "Номер торца по порядку обхода фасадной поверхности солида.\r\n" +
        "Номера задаются для детали, выложенной фасадом вниз. \r\n" +
        "Начиная с левого нижнего угла и далее по часовой стрелке.\r\n" +
        "Для четырехугольной детали можно задать названия сторон вместо номера.",
      "Il numero del bordo nell'ordine di andare attorno alla superficie anteriore.\r\n" +
        "I numeri sono impostati per la parte disposta con la facciata abbassata. \r\n" +
        "Partendo dall'angolo in basso a sinistra e procedendo in senso orario. \r\n" +
        "Per una parte rettangolare, puoi specificare i nomi dei lati invece di un numero.",
      "Die Nummer der Kante in der Reihenfolge, in der sie um die Vorderseite herum verläuft.\r\n" +
        "Die Nummern werden für den mit der Fassade nach unten ausgelegten Teil festgelegt. \r\n" +
        "Beginnend in der unteren linken Ecke und im Uhrzeigersinn. \r\n" +
        "Für ein rechteckiges Teil können Sie Seitennamen anstelle einer Nummer angeben.",
      "以围绕前表面的顺序排列的边数。 \r\n" +
        "这些数字是为立面向下布置的部分设置的。 \r\n" +
        "从左下角开始，顺时针方向。 \r\n" +
        "对于矩形零件，您可以指定边名而不是数字。",
      "El número del borde en el orden de rodear la superficie frontal.\r\n" +      // ES
        "Los números se establecen para la pieza dispuesta con el frente hacia abajo. \r\n" +
        "Comenzando desde la esquina inferior izquierda y en sentido horario. \r\n" +
        "Para una pieza rectangular, puede especificar nombres de lados en lugar de un número.",
      "Le numéro du bord dans l'ordre de faire le tour de la surface avant.\r\n" +   // FR
        "Les numéros sont définis pour la pièce disposée avec l'avant vers le bas. \r\n" +
        "En partant du coin inférieur gauche et dans le sens horaire. \r\n" +
        "Pour une pièce rectangulaire, vous pouvez spécifier des noms de côtés au lieu d'un numéro.",
      "Ön yüzeyin etrafında dolaşma sırasına göre kenarın numarası.\r\n" +           // TR
        "Numaralar, ön tarafı aşağı yerleştirilmiş parça için ayarlanır. \r\n" +
        "Sol alt köşeden başlayarak saat yönünde. \r\n" +
        "Dikdörtgen bir parça için, numara yerine kenar adlarını belirtebilirsiniz."};

    public static readonly string[] BandingsMaterialTip = {
      "The coating material of the end face of the part.\r\n" +
        "Enter any text. The program can create new materials.",
      "Материал покрытия или кромки на торец детали.\r\n" +
        "Введите любой текст. Программа может создавать новые материалы.",
      "Il materiale di rivestimento della faccia finale della parte.\r\n" +
        "Inserisci qualsiasi testo. Il programma può creare nuovi materiali.",
      "Das Beschichtungsmaterial der Stirnfläche des Teils.\r\n" +
        "Geben Sie einen beliebigen Text ein. Das Programm kann neue Materialien erstellen.",
      "零件端面的涂层材料。\r\n" +
         "输入任何文本。程序可以创建新材料。",
      "El material de recubrimiento de la cara final de la pieza.\r\n" +             // ES
        "Ingrese cualquier texto. El programa puede crear nuevos materiales.",
      "Le matériau de revêtement de la face d'extrémité de la pièce.\r\n" +          // FR
        "Entrez n'importe quel texte. Le programme peut créer de nouveaux matériaux.",
      "Parçanın uç yüzünün kaplama malzemesi.\r\n" +                                 // TR
        "Herhangi bir metin girin. Program yeni malzemeler oluşturabilir."};

    public static readonly string[] BandingsLength = {
      "The length of the banding.\r\n" +
        "It is calculated by the length of the edge of the front.",
      "Длина кромки. Рассчитывается по длине рёбра фасада.",
      "La lunghezza della fascia.\r\n" +
        "È calcolato dalla lunghezza del bordo anteriore.",
      "Die Länge der Banderole.\r\n" +
        "Sie berechnet sich aus der Länge der Vorderkante.",
      "封边的长度。\r\n" +
         "它是由前面边缘的长度计算的。",
      "La longitud del canto.\r\n" +                                                 // ES
        "Se calcula por la longitud del borde del frente.",
      "La longueur du chant.\r\n" +                                                  // FR
        "Elle est calculée par la longueur du bord avant.",
      "Kenar bandının uzunluğu.\r\n" +                                               // TR
        "Ön kenarın uzunluğuna göre hesaplanır."};

    public static readonly string[] BandingsAngle = {
      "Saw angle for flat ends.",
      "Угол наклона пилы для плоских торцов.",
      "Angolo di sega per estremità piatte.",
      "Sägewinkel für flache Enden.",
      "平端锯切角度。",
      "Ángulo de sierra para extremos planos.",                                      // ES
      "Angle de scie pour extrémités plates.",                                      // FR
      "Düz uçlar için testere açısı."};                                             // TR

    // ================================================================================================
    // Table
    // ================================================================================================

    public static readonly string[] Table = {
      "Table",
      "Таблица",
      "Tabella",
      "Tabelle",
      "表",
      "Tabla",            // ES
      "Tableau",          // FR
      "Tablo"};           // TR

    public static readonly string[] Tables = {
      "Tables",
      "Таблицы",
      "Tabelle",
      "Tabellen",
      "表",
      "Tablas",           // ES
      "Tableaux",         // FR
      "Tablolar"};        // TR

    public static readonly string[] TableNameTip = {
      "First row of the table",
      "Первая строка таблицы",
      "Prima riga della tabella",
      "Erste Zeile der Tabelle",
      "表格的第一行",
      "Primera fila de la tabla",      // ES
      "Première ligne du tableau",     // FR
      "Tablonun ilk satırı"};          // TR

    public static readonly string[] Section = {
      "Section",
      "Раздел",
      "Sezione",
      "Abschnitt",
      "部分",
      "Sección",          // ES
      "Section",          // FR
      "Bölüm"};           // TR

    public static readonly string[] SectionTip = {
      "Part of a table split into multiple sheets with the TableSplit command.",
      "Часть таблицы, разделенной на несколько листов командой TableSplit.",
      "Parte di una tabella divisa in più fogli con il comando Dividi tabella.",
      "Teil einer Tabelle, die mit dem Befehl TableSplit in mehrere Blätter aufgeteilt wurde.",
      "使用 TableSplit 命令将表格的一部分拆分为多个工作表。",
      "Parte de una tabla dividida en varias hojas con el comando TableSplit.",  // ES
      "Partie d'un tableau divisé en plusieurs feuilles avec la commande TableSplit.",  // FR
      "TableSplit komutuyla birden fazla sayfaya bölünmüş bir tablonun parçası."};  // TR

    public static readonly string[] Sources = {
      "Sources",
      "Источники",
      "Fonti",
      "Quellen",
      "来源",
      "Fuentes",          // ES
      "Sources",          // FR
      "Kaynaklar"};       // TR

    public static readonly string[] SourcesTip = {
      "The AVC program that populated this table and the data sources",
      "Программа AVC, заполнившая эту таблицу и источники данных",
      "Programma AVC che ha popolato questa tabella e origini dati",
      "AVC-Programm, das diese Tabelle und Datenquellen gefüllt hat",
      "填充此表和数据源的 AVC 程序",
      "El programa AVC que llenó esta tabla y las fuentes de datos",  // ES
      "Le programme AVC qui a rempli ce tableau et les sources de données",  // FR
      "Bu tabloyu ve veri kaynaklarını dolduran AVC programı"};  // TR

    // ================================================================================================
    // Text
    // ================================================================================================

    public static readonly string[] Text = {
      "Text",
      "Текст",
      "Testo",
      "Text",
      "文本",
      "Texto",            // ES
      "Texte",            // FR
      "Metin"};           // TR

    public static readonly string[] Contents = {
      "Contents",
      "Содержание",
      "Contenuti",
      "Inhalt",
      "内容",
      "Contenidos",       // ES
      "Contenu",          // FR
      "İçerik"};          // TR

    public static readonly string[] TextStringTip = {
      "Content displayed on the drawing",
      "Содержимое, выводимое на чертеж",
      "Contenuto visualizzato nel disegno",
      "In der Zeichnung angezeigter Inhalt",
      "图形上显示的内容",
      "Contenido mostrado en el dibujo",       // ES
      "Contenu affiché sur le dessin",         // FR
      "Çizimde görüntülenen içerik"};          // TR

    public static readonly string[] Texts = {
      "Texts",
      "Тексты",
      "Testi",
      "Texte",
      "文本",
      "Textos",           // ES
      "Textes",           // FR
      "Metinler"};        // TR

    public static readonly string[] TextHeight = {
      "Text Height",
      "Размер текста",
      "Altezza del testo",
      "Textgröße",
      "文字高度",
      "Altura del texto",      // ES
      "Hauteur du texte",      // FR
      "Metin yüksekliği"};     // TR

    public static readonly string[] TextHeightTip = {
      "Font size",
      "Размер шрифта",
      "Dimensione del font",
      "Schriftgröße",
      "字体大小",
      "Tamaño de fuente",      // ES
      "Taille de police",      // FR
      "Yazı tipi boyutu"};     // TR

    public static readonly string[] TextFrame = {
      "Text frame",
      "Рамка текста",
      "Cornice di testo",
      "Textrahmen",
      "文本框",
      "Marco de texto",        // ES
      "Cadre de texte",        // FR
      "Metin çerçevesi"};      // TR

    public static readonly string[] TextFrameTip = {
      "Create a rectangular frame around text",
      "Создавать прямоугольную рамку вокруг текста",
      "Crea una casella rettangolare attorno al testo",
      "Erstellen Sie einen rechteckigen Rahmen um den Text",
      "在文本周围创建一个矩形框",
      "Crear un marco rectangular alrededor del texto",     // ES
      "Créer un cadre rectangulaire autour du texte",      // FR
      "Metin etrafında dikdörtgen bir çerçeve oluşturun"}; // TR

    // ================================================================================================
    // Time
    // ================================================================================================

    public static readonly string[] Time = {
      "Time",
      "Время",
      "Tempo",
      "Zeit",
      "时间",
      "Tiempo",           // ES
      "Temps",            // FR
      "Zaman"};           // TR

    public static readonly string[] TimeTip = {
      "This point in time. Without date",
      "Данный момент времени. Без даты",
      "Questo momento. Senza data",
      "Dieser Zeitpunkt. Ohne Datum",
      "这个时间点。 无日期",
      "Este momento en el tiempo. Sin fecha",   // ES
      "Ce moment dans le temps. Sans date",     // FR
      "Bu zaman noktası. Tarih olmadan"};       // TR

    public static readonly string[] Today = {
      "Today",
      "Сегодня",
      "Oggi",
      "Heute",
      "今天",
      "Hoy",              // ES
      "Aujourd'hui",      // FR
      "Bugün"};           // TR

    public static readonly string[] TodayTip = {
      "Today is the day of the calendar. Without time.",
      "Сегодняшний день календаря. Без времени.",
      "Oggi è il giorno del calendario. Senza tempo.",
      "Heute ist der Kalendertag. Ohne Zeit.",
      "今天是日历中的日子。 没有时间。",
      "Hoy es el día del calendario. Sin hora.",       // ES
      "Aujourd'hui est le jour du calendrier. Sans heure.",  // FR
      "Bugün takvim günüdür. Saat olmadan."};          // TR

    public static readonly string[] Now = {
      "Now",
      "Сейчас",
      "Momento",
      "Jetzt",
      "现在",
      "Ahora",            // ES
      "Maintenant",       // FR
      "Şimdi"};           // TR

    public static readonly string[] NowTip = {
      "This point in time. Time and date.",
      "Данный момент времени. Время и дата.",
      "Questo momento. Ora e data.",
      "Dieser Zeitpunkt. Zeit und Datum.",
      "这个时间点。 时间和日期。",
      "Este momento en el tiempo. Fecha y hora.",      // ES
      "Ce moment dans le temps. Date et heure.",       // FR
      "Bu zaman noktası. Tarih ve saat."};             // TR

    public static readonly string[] TimeStamp = {
      "Time Stamp",
      "Метка времени",
      "Data e ora",
      "Zeitstempel",
      "时间戳",
      "Marca de tiempo",       // ES
      "Horodatage",            // FR
      "Zaman damgası"};        // TR

    public static readonly string[] TimeStampTip = {
      "The current moment in time in a format suitable for alphabetical sorting.",
      "Текущий момент времени в формате удобном для алфавитной сортировки.",
      "Il momento attuale in un formato adatto per l'ordinamento alfabetico.",
      "Der aktuelle Zeitpunkt in einem für die alphabetische Sortierung geeigneten Format.",
      "以适合字母排序的格式表示的当前时刻。",
      "El momento actual en un formato adecuado para la ordenación alfabética.",  // ES
      "Le moment actuel dans un format adapté au tri alphabétique.",  // FR
      "Alfabetik sıralama için uygun bir formatta geçerli zaman."};   // TR

    // ================================================================================================
    // Viewport, LAY view
    // ================================================================================================

    public static readonly string[] Viewport = {
      "Viewport",
      "Вид",
      "Viewport",
      "Viewport",
      "视口 Viewport",
      "Vista",           // ES
      "Fenêtre",         // FR
      "Görünüm"};        // TR

    public static readonly string[] Viewports = {
      "Viewports",
      "Виды",
      "Viewports",
      "Viewports",
      "视口 Viewports",
      "Vistas",          // ES
      "Fenêtres",        // FR
      "Görünümler"};     // TR

    public static readonly string[] Views = {
      "Views",
      "Виды",
      "Visualizzazioni",
      "Ansichten",
      "视图",
      "Vistas",          // ES
      "Vues",            // FR
      "Görünümler"};     // TR

    public static readonly string[] ViewportNumber = {
      "Viewport Number",
      "Номер вьюпорта",
      "Numero di viewport",
      "Ansichtsfensternummer",
      "视口数量",
      "Número de vista",      // ES
      "Numéro de fenêtre",    // FR
      "Görünüm numarası"};    // TR

    public static readonly string[] ViewportIndex = {
      "Viewport Index",
      "Индекс вьюпорта",
      "Indice di viewport",
      "Ansichtsfensterindex",
      "视口索引",
      "Índice de vista",      // ES
      "Index de fenêtre",     // FR
      "Görünüm indeksi"};     // TR

    public static readonly string[] ViewDirection = {
      "View Direction",
      "Направление вида",
      "Visualizza direzione",
      "Blickrichtung",
      "查看方向",
      "Dirección de vista",   // ES
      "Direction de vue",     // FR
      "Görünüm yönü"};        // TR

    public static readonly string[] ViewName = { // только для LAY
      "View Name",
      "Имя вида",
      "Visualizza nome",
      "Name anzeigen",
      "视图名称",
      "Nombre de vista",      // ES
      "Nom de vue",           // FR
      "Görünüm adı"};         // TR

    public static readonly string[] Locked = {
      "Locked",
      "Заблокирован",
      "Bloccato",
      "Gesperrt",
      "锁定",
      "Bloqueado",       // ES
      "Verrouillé",      // FR
      "Kilitli"};        // TR

    public static readonly string[] LockedTip = {
      "Lock model view and scale From accidental shift",
      "Заблокировать вид модели и масштаб от случайного сдвига",
      "Blocca la visualizzazione e la scala del modello da spostamenti accidentali",
      "Sperren Sie die Modellansicht und den Maßstab, damit diese nicht versehentlich verschoben werden.",
      "锁定模型视图和比例以防止意外移位",
      "Bloquear vista del modelo y escala contra desplazamientos accidentales",  // ES
      "Verrouiller la vue du modèle et l'échelle contre les déplacements accidentels",  // FR
      "Model görünümünü ve ölçeği kazara kaymaya karşı kilitle"};  // TR

    public static readonly string[] On = {
      "On",
      "Включен",
      "SU",
      "An",
      "在",
      "Activado",         // ES
      "Activé",           // FR
      "Açık"};            // TR

    public static readonly string[] OnTip = {
      "Enable display of model objects",
      "Включить отображение объектов модели",
      "Abilita la visualizzazione degli oggetti del modello",
      "Anzeige von Modellobjekten aktivieren",
      "启用模型对象的显示",
      "Habilitar visualización de objetos del modelo",  // ES
      "Activer l'affichage des objets du modèle",      // FR
      "Model nesnelerinin görüntülenmesini etkinleştir"};  // TR

    public static readonly string[] CustomScale = {
      "Scale",
      "Масштаб",
      "Scale",
      "Rahmen",
      "比例",
      "Escala",          // ES
      "Échelle",         // FR
      "Ölçek"};          // TR

    public static readonly string[] CustomScaleTip = {
      "Scale factor: The ratio of the dimensions in the model to the dimensions on paper.",
      "Масштабный коэффициент: отношение размеров в модели к размерам на бумаге.",
      "Fattore di scala: il rapporto tra le dimensioni nel modello e le dimensioni sulla carta.",
      "Skalierungsfaktor: Das Verhältnis der Abmessungen im Modell zu den Abmessungen auf dem Papier.",
      "比例因子：模型中的尺寸与纸上的尺寸之比。",
      "Factor de escala: La relación entre las dimensiones en el modelo y las dimensiones en papel.",  // ES
      "Facteur d'échelle: Le rapport entre les dimensions dans le modèle et les dimensions sur papier.",  // FR
      "Ölçek faktörü: Modeldeki boyutların kağıttaki boyutlara oranı."};  // TR

    public static readonly string[] VisualStyle = {
      "Visual Style",
      "Визуальный стиль",
      "Stili visivi",
      "Visuelle Stile",
      "视觉样式",
      "Estilo visual",   // ES
      "Style visuel",    // FR
      "Görsel stil"};    // TR

    public static readonly string[] VisualStyleTip = {
      "Visual style of the viewport",
      "Визуальный стиль вьюпорта",
      "Stile visivo della vista",
      "Visueller Stil des Ansichtsfensters",
      "视口的视觉样式",
      "Estilo visual de la vista",     // ES
      "Style visuel de la fenêtre",    // FR
      "Görünümün görsel stili"};       // TR

    public static readonly string[] FrontView4Lay = {
      "FRONT VIEW",
      "ВИД СПЕРЕДИ",
      "VISTA FRONTALE",
      "VORNE",
      "正视图",
      "VISTA FRONTAL",   // ES
      "VUE DE FACE",     // FR
      "ÖN GÖRÜNÜM"};     // TR

    public static readonly string[] RearView4Lay = {
      "REAR VIEW",
      "ВИД СЗАДИ",
      "VISTA POSTERIORE",
      "HINTEN",
      "后视图",
      "VISTA TRASERA",   // ES
      "VUE ARRIÈRE",     // FR
      "ARKA GÖRÜNÜM"};   // TR

    public static readonly string[] FrontSide = {
      "Front",
      "Фасад",
      "Facciata",
      "Fassade",
      "正面",
      "Frente",          // ES
      "Face",            // FR
      "Ön"};             // TR

    public static readonly string[] RearSide = {
      "Rear",
      "Тыл",
      "Posteriore",
      "Hinten",
      "反面",
      "Trasera",         // ES
      "Arrière",         // FR
      "Arka"};           // TR

    public static readonly string[] FrontView = {
      "FRONT",
      "СПЕРЕДИ",
      "FRONTALE",
      "VORNE",
      "正面",
      "FRONTAL",         // ES
      "AVANT",           // FR
      "ÖN"};             // TR

    public static readonly string[] RearView = {
      "REAR",
      "СЗАДИ",
      "POSTERIORE",
      "HINTEN",
      "后面",
      "TRASERA",         // ES
      "ARRIÈRE",         // FR
      "ARKA"};           // TR

    public static readonly string[] LeftView = {
      "LEFT",
      "СЛЕВА",
      "SINISTRA",
      "LINKS",
      "左侧",
      "IZQUIERDA",       // ES
      "GAUCHE",          // FR
      "SOL"};            // TR

    public static readonly string[] RightView = {
      "RIGHT",
      "СПРАВА",
      "GIUSTA",
      "RECHTS",
      "右侧",
      "DERECHA",         // ES
      "DROITE",          // FR
      "SAĞ"};            // TR

    public static readonly string[] TopView = {
      "TOP",
      "СВЕРХУ",
      "ALTO",
      "OBEN",
      "顶部",
      "SUPERIOR",        // ES
      "HAUT",            // FR
      "ÜST"};            // TR

    public static readonly string[] BottomView = {
      "BOTTOM",
      "СНИЗУ",
      "BASSO",
      "UNTEN",
      "底部",
      "INFERIOR",        // ES
      "BAS",             // FR
      "ALT"};            // TR

    public static readonly string[] SWView = {
      "SW",
      "ЮЗ",
      "SO",
      "SW",
      "西南",
      "SO",              // ES (Suroeste)
      "SO",              // FR (Sud-Ouest)
      "GB"};             // TR (Güneybatı)

    public static readonly string[] NWView = {
      "NW",
      "СЗ",
      "NO",
      "NW",
      "西北",
      "NO",              // ES (Noroeste)
      "NO",              // FR (Nord-Ouest)
      "KB"};             // TR (Kuzeybatı)

    public static readonly string[] SEView = {
      "SE",
      "ЮВ",
      "SE",
      "SE",
      "东南",
      "SE",              // ES (Sureste)
      "SE",              // FR (Sud-Est)
      "GD"};             // TR (Güneydoğu)

    public static readonly string[] NEView = {
      "NE",
      "СВ",
      "NE",
      "NE",
      "东北",
      "NE",              // ES (Noreste)
      "NE",              // FR (Nord-Est)
      "KD"};             // TR (Kuzeydoğu)

    public static readonly string[] Isometric = {
      "ISOMETRIC",
      "ИЗОМЕТРИЯ",
      "ISOMETRICO",
      "ISOMETRISCH",
      "等距",
      "ISOMÉTRICA",      // ES
      "ISOMÉTRIQUE",     // FR
      "İZOMETRİK"};      // TR

    public static readonly string[] PerspectiveOn = {
      "Perspective",
      "Перспектива",
      "Prospettiva",
      "Perspektive",
      "看法",
      "Perspectiva",     // ES
      "Perspective",     // FR
      "Perspektif"};     // TR

    public static readonly string[] PerspectiveOnTip = {
      "Perspective projection",
      "Перспективная проекция",
      "Proiezione prospettica",
      "Perspektivische Projektion",
      "透视投影",
      "Proyección en perspectiva",   // ES
      "Projection en perspective",   // FR
      "Perspektif projeksiyon"};     // TR

    public static readonly string[] ClipFront = {
      "Front",
      "Фронт",
      "Davanti",
      "Vorne",
      "前面",
      "Frontal",         // ES
      "Avant",           // FR
      "Ön"};             // TR

    public static readonly string[] ClipFrontTip = {
      "Distance From viewpoint to front clipping plane",
      "Дистанция от точки вида до передней отсекающей плоскости",
      "Distanza dal punto di vista al piano di ritaglio anteriore",
      "Abstand vom Blickpunkt zur vorderen Schnittebene",
      "视点到前剪裁平面的距离",
      "Distancia desde el punto de vista al plano de recorte frontal",  // ES
      "Distance du point de vue au plan de découpe avant",             // FR
      "Bakış noktasından ön kırpma düzlemine mesafe"};                 // TR

    public static readonly string[] ClipBack = {
      "Back",
      "Зад",
      "Indietro",
      "Zurück",
      "后退",
      "Trasero",         // ES
      "Arrière",         // FR
      "Arka"};           // TR

    public static readonly string[] ClipBackTip = {
      "Distance From viewpoint to back clipping plane",
      "Дистанция от точки вида до задней отсекающей плоскости",
      "Distanza dal punto di vista al piano di ritaglio posteriore",
      "Abstand vom Blickpunkt zur hinteren Schnittebene",
      "视点到后剪裁平面的距离",
      "Distancia desde el punto de vista al plano de recorte trasero",  // ES
      "Distance du point de vue au plan de découpe arrière",            // FR
      "Bakış noktasından arka kırpma düzlemine mesafe"};                // TR

    public static readonly string[] FrontClipOn = {
      "Clip Front",
      "Обрезать фронт",
      "Clip anteriore",
      "Clip vorne",
      "夹子正面",
      "Recortar frente",     // ES
      "Découper l'avant",    // FR
      "Önü kırp"};           // TR

    public static readonly string[] FrontClipOnTip = {
      "Enable front clipping plane and hide all objects in front of it",
      "Включить переднюю отсекающую плоскость и скрыть все объекты перед ней",
      "Abilita il piano di ritaglio anteriore e nascondi tutti gli oggetti davanti ad esso",
      "Aktivieren Sie die vordere Schnittebene und verbergen Sie alle Objekte davor",
      "启用前剪裁平面并隐藏其前面的所有对象",
      "Activar plano de recorte frontal y ocultar todos los objetos frente a él",  // ES
      "Activer le plan de découpe avant et masquer tous les objets devant",       // FR
      "Ön kırpma düzlemini etkinleştir ve önündeki tüm nesneleri gizle"};         // TR

    public static readonly string[] BackClipOn = {
      "Clip Back",
      "Обрезать зад",
      "Clip indietro",
      "Clip zurück",
      "夹回",
      "Recortar atrás",      // ES
      "Découper l'arrière",  // FR
      "Arkayı kırp"};        // TR

    public static readonly string[] BackClipOnTip = {
      "Enable back clipping plane and hide all objects behind it",
      "Включить заднюю отсекающую плоскость и скрыть все объекты за ней",
      "Abilita il piano di ritaglio posteriore e nascondi tutti gli oggetti dietro di esso",
      "Aktivieren Sie die hintere Schnittebene und verbergen Sie alle Objekte dahinter",
      "启用后剪裁平面并隐藏其后面的所有对象",
      "Activar plano de recorte trasero y ocultar todos los objetos detrás de él",  // ES
      "Activer le plan de découpe arrière et masquer tous les objets derrière",     // FR
      "Arka kırpma düzlemini etkinleştir ve arkasındaki tüm nesneleri gizle"};      // TR

    // =======================================================================================================
    // Layout 
    // =======================================================================================================

    public static readonly string[] Layout = {
      "Layout",
      "Лист",
      "Layout",
      "Layout",
      "布局",
      "Presentación",     // ES
      "Présentation",     // FR
      "Düzen"};           // TR

    public static readonly string[] Layouts = {
      "Layouts",
      "Листы",
      "Layout",
      "Layout",
      "布局",
      "Presentaciones",   // ES
      "Présentations",    // FR
      "Düzenler"};        // TR

    public static readonly string[] TabOrder = {
      "Tab order",
      "Номер закладки",
      "Ordine delle schede",
      "Tab-Reihenfolge",
      "标签顺序",
      "Orden de pestañas",    // ES
      "Ordre des onglets",    // FR
      "Sekme sırası"};        // TR

    public static readonly string[] VPCount = {
      "Number of viewports ",
      "Количество вьюпортов",
      "Numero di finestre",
      "Anzahl der Ansichtsfenster",
      "视口数量",
      "Número de ventanas gráficas ",   // ES
      "Nombre de fenêtres ",            // FR
      "Görünüm penceresi sayısı "};     // TR

    // =======================================================================================================
    // Layer 
    // =======================================================================================================

    public static string[] LayerFilters = {
      "Layer Filters",
      "Фильтры слоев",
      "Filtri di layer",
      "Ebenenfilter",
      "图层过滤器",
      "Filtros de capas",     // ES
      "Filtres de calques",   // FR
      "Katman filtreleri"};   // TR

    public static readonly string[] IsLocked = {
      "Locked",
      "Заблокирован",
      "Bloccato",
      "Gesperrt",
      "锁定",
      "Bloqueado",       // ES
      "Verrouillé",      // FR
      "Kilitli"};        // TR

    public static readonly string[] IsLockedTip = {
      "Layer objects cannot be edited",
      "Объекты слоя невозможно редактировать",
      "Gli oggetti livello non possono essere modificati",
      "Layer-Objekte können nicht bearbeitet werden",
      "图层对象无法编辑",
      "Los objetos de capa no se pueden editar",    // ES
      "Les objets du calque ne peuvent pas être modifiés",  // FR
      "Katman nesneleri düzenlenemez"};            // TR

    public static readonly string[] IsPlottable = {
      "Plottable",
      "Печатаемый",
      "Stampabile",
      "Plotbar",
      "可绘图",
      "Trazable",        // ES
      "Traçable",        // FR
      "Çizilebilir"};    // TR

    public static readonly string[] IsPlottableTip = {
      "Objects From this layer will be printed.",
      "Объекты этого слоя будут выводиться на печать.",
      "Gli oggetti di questo livello verranno stampati.",
      "Objekte aus dieser Ebene werden gedruckt.",
      "将打印该层中的对象。",
      "Los objetos de esta capa se imprimirán.",     // ES
      "Les objets de ce calque seront imprimés.",   // FR
      "Bu katmandaki nesneler yazdırılacaktır."};   // TR

    public static readonly string[] IsOff = {
      "Off",
      "Отключен",
      "Spento",
      "Aus",
      "已关闭",
      "Desactivado",     // ES
      "Désactivé",       // FR
      "Kapalı"};         // TR

    public static readonly string[] IsOffTip = {
      "The layer is disabled. Objects are not visible but can be selected",
      "Слой отключен. Объекты не видны, но могут быть выбраны",
      "Il livello è disabilitato. Gli oggetti non sono visibili ma possono essere selezionati",
      "Die Ebene ist deaktiviert. Objekte sind nicht sichtbar, können aber ausgewählt werden",
      "该层被禁用。 对象不可见但可以选择",
      "La capa está desactivada. Los objetos no son visibles pero se pueden seleccionar",  // ES
      "Le calque est désactivé. Les objets ne sont pas visibles mais peuvent être sélectionnés",  // FR
      "Katman devre dışı bırakıldı. Nesneler görünmez ancak seçilebilir"};  // TR

    public static readonly string[] IsFrozen = {
      "Frozen",
      "Заморожен",
      "Congelato",
      "Gefroren",
      "被冻结",
      "Congelado",       // ES
      "Gelé",            // FR
      "Dondurulmuş"};    // TR

    public static readonly string[] IsFrozenTip = {
      "The layer is frozen. Layer objects are not visible, cannot be selected, and do not participate in any calculations.",
      "Слой заморожен. Объекты слоя не видны, не могут быть выбраны и не участвуют ни в каких расчетах.",
      "Lo strato è congelato. Gli oggetti layer non sono visibili, non possono essere selezionati e non partecipano ad alcun calcolo.",
      "Die Schicht ist eingefroren. Layer-Objekte sind nicht sichtbar, können nicht ausgewählt werden und nehmen an keiner Berechnung teil.",
      "该层被冻结。 图层对象不可见、无法选择、不参与任何计算。",
      "La capa está congelada. Los objetos de capa no son visibles, no se pueden seleccionar y no participan en ningún cálculo.",  // ES
      "Le calque est gelé. Les objets du calque ne sont pas visibles, ne peuvent pas être sélectionnés et ne participent à aucun calcul.",  // FR
      "Katman donduruldu. Katman nesneleri görünmez, seçilemez ve herhangi bir hesaplamaya katılmaz."};  // TR

    public static readonly string[] LayerMaterialTip = {
      "The material From which the details of this layer are made. \r\n" +
        "The material will be applied to all parts that have the material set to By Layer.\r\n" +
        "You can write any name of the material. The program will find it in the drawing or template.\r\n" +
        "Or create new material. Press Enter after entering new material.",
      "Материал, из которого сделаны детали этого слоя. \r\n" +
        "Материал будет применяться ко всем деталям у которых материал назначен По Слою.\r\n" +
        "Можете написать любое название материала. Программа найдет его в чертеже или шаблоне.\r\n" +
        "Или создаст новый материал. Нажмите Enter после ввода нового материала.",
      "Il materiale con cui sono realizzati i dettagli di questo Layer. \r\n" +
        "Il materiale verrà applicato a tutte le parti che hanno il materiale impostato su Per Layer.\r\n" +
        "Puoi scrivere qualsiasi nome del materiale. Il programma lo troverà nel disegno o nel modello.\r\n" +
        "Oppure crea nuovo materiale. Premi Invio dopo aver inserito il nuovo materiale.",
      "Das Material, aus dem die Details dieser Schicht bestehen. \r\n" +
        "Das Material wird auf alle Teile angewendet, für die das Material auf 'Nach Ebene' eingestellt ist.\r\n" +
        "Sie können einen beliebigen Namen des Materials eingeben. Das Programm findet es in der Zeichnung oder Vorlage.\r\n" +
        "Oder erstellen Sie neues Material. Drücken Sie die Eingabetaste, nachdem Sie neues Material eingegeben haben.",
      "制作该层细节的材料。 该材质将应用于材质设置为“按层”的所有零件。\r\n" +
         "您可以写任何材料的名称。程序会在图纸或模板中找到它。\r\n" +
         "或创建新材料。输入新材料后按回车键。",
      "El material del que están hechos los detalles de esta capa. \r\n" +          // ES
        "El material se aplicará a todas las piezas que tengan el material establecido en PorCapa.\r\n" +
        "Puede escribir cualquier nombre del material. El programa lo encontrará en el dibujo o plantilla.\r\n" +
        "O crear nuevo material. Presione Enter después de ingresar el nuevo material.",
      "Le matériau à partir duquel les détails de ce calque sont fabriqués. \r\n" +  // FR
        "Le matériau sera appliqué à toutes les pièces dont le matériau est défini sur ParCalque.\r\n" +
        "Vous pouvez écrire n'importe quel nom du matériau. Le programme le trouvera dans le dessin ou le modèle.\r\n" +
        "Ou créer un nouveau matériau. Appuyez sur Entrée après avoir saisi le nouveau matériau.",
      "Bu katmanın detaylarının yapıldığı malzeme. \r\n" +                          // TR
        "Malzeme, malzemesi KatmanaGöre olarak ayarlanmış tüm parçalara uygulanacaktır.\r\n" +
        "Malzemenin herhangi bir adını yazabilirsiniz. Program onu çizimde veya şablonda bulacaktır.\r\n" +
        "Veya yeni malzeme oluşturun. Yeni malzemeyi girdikten sonra Enter'a basın."};

    public static readonly string[] IsReconciled = {
      "Reconciled",
      "Согласованный",
      "Riconciliato",
      "Versöhnt",
      "和解了",
      "Reconciliado",    // ES
      "Réconcilié",      // FR
      "Uzlaştırılmış"}; // TR

    public static readonly string[] IsReconciledTip = {
      "The xref layer is reconciled with its source file. \r\n" +
        "To match the layer, check the box and save the layer settings.",
      "Слой внешней ссылки согласован с его исходным файлом. \r\n" +
        "Чтоб согласовать слой, поставьте галочку и сохраните настройки слоя.",
      "Il layer xrif viene riconciliato con il relativo file di origine. \r\n" +
        "Per abbinare il livello, seleziona la casella e salva le impostazioni del livello.",
      "Der XRef-Layer wird mit seiner Quelldatei abgeglichen. \r\n" +
        "Um die Ebene anzupassen, aktivieren Sie das Kontrollkästchen und speichern Sie die Ebeneneinstellungen.",
      "外部参照图层与其源文件一致。要匹配图层，请选中该框并保存图层设置。",
      "La capa de referencia externa se reconcilia con su archivo de origen. \r\n" +  // ES
        "Para hacer coincidir la capa, marque la casilla y guarde la configuración de la capa.",
      "Le calque xréf est réconcilié avec son fichier source. \r\n" +               // FR
        "Pour faire correspondre le calque, cochez la case et enregistrez les paramètres du calque.",
      "Xref katmanı kaynak dosyasıyla uzlaştırılır. \r\n" +                         // TR
        "Katmanı eşleştirmek için kutuyu işaretleyin ve katman ayarlarını kaydedin."};

    public static readonly string[] IsUsed = {
      "Used",
      "Использован",
      "Usato",
      "Gebraucht",
      "用过的",
      "Usado",           // ES
      "Utilisé",         // FR
      "Kullanılmış"};    // TR

    public static readonly string[] IsUsedTip = {
      "There are objects belonging to this layer in the drawing. If the layer is not used, then the layer can be deleted with the _Purge command",
      "В чертеже существуют объекты принадлежащие этому слою. Если слой не использован, то слой можно удалить командой _Purge",
      "Nel disegno sono presenti oggetti appartenenti a questo layer. Se il layer non viene utilizzato, il layer può essere cancellato con il comando _Purge",
      "Zu dieser Ebene gehören in der Zeichnung Objekte. Wenn die Ebene nicht verwendet wird, kann die Ebene mit dem Befehl _Purge gelöscht werden",
      "绘图中存在属于该图层的对象。 如果不使用该图层，则可以使用_Purge命令删除该图层",
      "Hay objetos pertenecientes a esta capa en el dibujo. Si la capa no se usa, entonces la capa se puede eliminar con el comando _Purge",  // ES
      "Il existe des objets appartenant à ce calque dans le dessin. Si le calque n'est pas utilisé, le calque peut être supprimé avec la commande _Purge",  // FR
      "Çizimde bu katmana ait nesneler var. Katman kullanılmıyorsa, katman _Purge komutuyla silinebilir"};  // TR

    public static readonly string[] ViewportVisibilityDefault = {
      "Frozen in new viewports",
      "Заморожен в новых вьюпортах",
      "Congelato in nuove viewport",
      "Gefroren in neuen viewport",
      "冻结在新视口中",
      "Congelado en nuevas ventanas gráficas",   // ES
      "Gelé dans les nouvelles fenêtres",       // FR
      "Yeni görünüm pencerelerinde dondurulmuş"};  // TR

    public static readonly string[] ViewportVisibilityDefaultTip = {
      "Freeze layer in newly created viewports by default.",
      "Замораживать слой во вновь созданных вьюпортах (видовых экранах) по умолчанию.",
      "Blocca il layer nelle finestre appena create per impostazione predefinita.",
      "Ebene in neu erstellten Ansichtsfenstern standardmäßig einfrieren.",
      "默认情况下，冻结新创建的视口中的图层。",
      "Congelar capa en ventanas gráficas recién creadas por defecto.",    // ES
      "Geler le calque dans les fenêtres nouvellement créées par défaut.", // FR
      "Yeni oluşturulan görünüm pencerelerinde katmanı varsayılan olarak dondur."};  // TR

    // =======================================================================================================
    // Group  
    // =======================================================================================================
    public static readonly string[] Group = {
      "Group",
      "Группа",
      "Gruppo",
      "Gruppe",
      "团体",
      "Grupo",            // ES
      "Groupe",           // FR
      "Grup" };           // TR

    public static readonly string[] Groups = {
      "Groups",
      "Группы",
      "Gruppi",
      "Gruppen",
      "团体",
      "Grupos",           // ES
      "Groupes",          // FR
      "Gruplar" };        // TR

    public static readonly string[] NumEntities = {
      "Number of Entities",
      "Количество объектов",
      "Numero di entità",
      "Anzahl der Entitäten",
      "实体数量",
      "Número de entidades",     // ES
      "Nombre d'entités",        // FR
      "Varlık sayısı" };         // TR

    public static readonly string[] NumEntitiesTip = {
      "Number of objects in the group",
      "Количество объектов в группе",
      "Numero di oggetti nel gruppo",
      "Anzahl der Objekte in der Gruppe",
      "组中对象的数量",
      "Número de objetos en el grupo",        // ES
      "Nombre d'objets dans le groupe",       // FR
      "Gruptaki nesne sayısı" };              // TR

    public static readonly string[] Selectable = {
      "Selectable",
      "Выбираемая",
      "Selezionabile",
      "Wählbar",
      "可选",
      "Seleccionable",    // ES
      "Sélectionnable",   // FR
      "Seçilebilir" };    // TR

    public static readonly string[] SelectableTip = {
      "All group objects are selected simultaneously with one click",
      "Все объекты группы выбираются одновременно одним кликом",
      "Tutti gli oggetti del gruppo vengono selezionati contemporaneamente con un clic",
      "Mit einem Klick werden alle Gruppenobjekte gleichzeitig ausgewählt",
      "一键同时选择所有组对象",
      "Todos los objetos del grupo se seleccionan simultáneamente con un clic",  // ES
      "Tous les objets du groupe sont sélectionnés simultanément en un clic",   // FR
      "Tüm grup nesneleri tek bir tıklamayla aynı anda seçilir" };              // TR

    public static readonly string[] Anonymous = {
      "Anonymous",
      "Анонимная",
      "Anonimo",
      "Anonym",
      "匿名的",
      "Anónimo",          // ES
      "Anonyme",          // FR
      "Anonim" };         // TR


    // =======================================================================================================
    // Substitution Groups     
    // =======================================================================================================
    public static readonly string[] Owner = {
      "Owner",
      "Владелец",
      "Proprietario",
      "Inhaber",
      "所有者",
      "Propietario",      // ES
      "Propriétaire",     // FR
      "Sahip" };          // TR

    // ======================================================================================================
    // Other objects     
    // ======================================================================================================
    public static readonly string[] Mesh = {
      "Mesh",
      "Сеть",
      "Mesh",
      "Netz",
      "网格",
      "Malla",            // ES
      "Maillage",         // FR
      "Ağ"};              // TR

    public static readonly string[] Point = {
      "Point",
      "Точка",
      "Punto",
      "Punkt",
      "点",
      "Punto",            // ES
      "Point",            // FR
      "Nokta" };          // TR

    public static readonly string[] Region = {
      "Region",
      "Регион",
      "Regione",
      "Region",
      "区域",
      "Región",           // ES
      "Région",           // FR
      "Bölge" };          // TR

    public static readonly string[] Surface = {
      "Surface",
      "Поверхность",
      "Superficie",
      "Fläche",
      "表面",
      "Superficie",       // ES
      "Surface",          // FR
      "Yüzey" };          // TR

    public static readonly string[] Other = {
      "Other",
      "Прочее",
      "Altro",
      "Andere",
      "其他",
      "Otro",             // ES
      "Autre",            // FR
      "Diğer" };          // TR

    public static readonly string[] Height = {
      "Height",
      "Высота",
      "Altezza",
      "Höhe",
      "高度",
      "Altura",           // ES
      "Hauteur",          // FR
      "Yükseklik" };      // TR

    // ======================================================================================================
    // CAD styles
    // ======================================================================================================

    public static readonly string[] IsCurrent = {
      "Current",
      "Текущий",
      "Corrente",
      "Aktuell",
      "当前",
      "Actual",
      "Courant",
      "Geçerli"
    };

    public static readonly string[] IsCurrentTip = {
      "The style is current in the drawing: new objects are created with it",
      "Стиль текущий в чертеже: с ним создаются новые объекты",
      "Lo stile è corrente nel disegno: i nuovi oggetti vengono creati con esso",
      "Der Stil ist in der Zeichnung aktuell: neue Objekte werden damit erstellt",
      "该样式是图形中的当前样式：新对象使用它创建",
      "El estilo es el actual del dibujo: los objetos nuevos se crean con él",
      "Le style est courant dans le dessin : les nouveaux objets sont créés avec lui",
      "Stil çizimde geçerli: yeni nesneler bununla oluşturulur"
    };

    public static readonly string[] IsBuiltIn = {
      "Built-in",
      "Встроенный",
      "Predefinito",
      "Integriert",
      "内置",
      "Integrado",
      "Intégré",
      "Yerleşik"
    };

    public static readonly string[] IsBuiltInTip = {
      "Standard or system style: it cannot be renamed",
      "Стандартный или системный стиль: его нельзя переименовать",
      "Stile standard o di sistema: non può essere rinominato",
      "Standard- oder Systemstil: er kann nicht umbenannt werden",
      "标准或系统样式：不能重命名",
      "Estilo estándar o del sistema: no se puede cambiar el nombre",
      "Style standard ou système : il ne peut pas être renommé",
      "Standart veya sistem stili: yeniden adlandırılamaz"
    };

    public static readonly string[] LayerIsBuiltInTip = {
      "System layer (0, Defpoints): it cannot be renamed or deleted",
      "Системный слой (0, Defpoints): его нельзя переименовать и удалить",
      "Layer di sistema (0, Defpoints): non può essere rinominato o eliminato",
      "Systemlayer (0, Defpoints): er kann nicht umbenannt oder gelöscht werden",
      "系统图层 (0, Defpoints)：不能重命名或删除",
      "Capa del sistema (0, Defpoints): no se puede cambiar el nombre ni eliminar",
      "Calque système (0, Defpoints) : il ne peut pas être renommé ni supprimé",
      "Sistem katmanı (0, Defpoints): yeniden adlandırılamaz veya silinemez"
    };

    public static readonly string[] MaterialIsBuiltInTip = {
      "System material (Global, ByLayer, ByBlock): it cannot be renamed or deleted",
      "Системный материал (Global, ByLayer, ByBlock): его нельзя переименовать и удалить",
      "Materiale di sistema (Global, ByLayer, ByBlock): non può essere rinominato o eliminato",
      "Systemmaterial (Global, ByLayer, ByBlock): es kann nicht umbenannt oder gelöscht werden",
      "系统材质 (Global, ByLayer, ByBlock)：不能重命名或删除",
      "Material del sistema (Global, ByLayer, ByBlock): no se puede cambiar el nombre ni eliminar",
      "Matériau système (Global, ByLayer, ByBlock) : il ne peut pas être renommé ni supprimé",
      "Sistem malzemesi (Global, ByLayer, ByBlock): yeniden adlandırılamaz veya silinemez"
    };

    public static readonly string[] Description = {
      "Description",
      "Описание",
      "Descrizione",
      "Beschreibung",
      "说明",
      "Descripción",
      "Description",
      "Açıklama"
    };

    public static readonly string[] DescriptionTip = {
      "Style description",
      "Описание стиля",
      "Descrizione dello stile",
      "Beschreibung des Stils",
      "样式说明",
      "Descripción del estilo",
      "Description du style",
      "Stil açıklaması"
    };

    public static readonly string[] FontFile = {
      "Font file",
      "Файл шрифта",
      "File del font",
      "Schriftdatei",
      "字体文件",
      "Archivo de fuente",
      "Fichier de police",
      "Yazı tipi dosyası"
    };

    public static readonly string[] FontFileTip = {
      "SHX or TrueType (TTF) font file name. The file must be available to CAD",
      "Имя файла шрифта SHX или TrueType (TTF). Файл должен быть доступен CAD",
      "Nome del file del font SHX o TrueType (TTF). Il file deve essere disponibile per il CAD",
      "Name der SHX- oder TrueType-Schriftdatei (TTF). Die Datei muss für CAD verfügbar sein",
      "SHX 或 TrueType (TTF) 字体文件名。CAD 必须能找到该文件",
      "Nombre del archivo de fuente SHX o TrueType (TTF). El archivo debe estar disponible para el CAD",
      "Nom du fichier de police SHX ou TrueType (TTF). Le fichier doit être accessible au CAO",
      "SHX veya TrueType (TTF) yazı tipi dosya adı. Dosya CAD tarafından erişilebilir olmalıdır"
    };

    public static readonly string[] BigFontFile = {
      "Big font file",
      "Файл большого шрифта",
      "File big font",
      "Big-Font-Datei",
      "大字体文件",
      "Archivo de fuente grande",
      "Fichier de grande police",
      "Büyük yazı tipi dosyası"
    };

    public static readonly string[] BigFontFileTip = {
      "SHX big font for Asian characters. Only for SHX fonts",
      "Большой шрифт SHX для азиатских символов. Только для шрифтов SHX",
      "Big font SHX per i caratteri asiatici. Solo per font SHX",
      "SHX-Big-Font für asiatische Zeichen. Nur für SHX-Schriften",
      "用于亚洲字符的 SHX 大字体。仅适用于 SHX 字体",
      "Fuente grande SHX para caracteres asiáticos. Solo para fuentes SHX",
      "Grande police SHX pour les caractères asiatiques. Uniquement pour les polices SHX",
      "Asya karakterleri için SHX büyük yazı tipi. Yalnızca SHX yazı tipleri için"
    };

    public static readonly string[] TypeFace = {
      "Font name",
      "Имя шрифта",
      "Nome del font",
      "Schriftname",
      "字体名",
      "Nombre de fuente",
      "Nom de police",
      "Yazı tipi adı"
    };

    public static readonly string[] TypeFaceTip = {
      "TrueType font family name. Empty for SHX fonts",
      "Имя семейства шрифта TrueType. Пусто для шрифтов SHX",
      "Nome della famiglia del font TrueType. Vuoto per i font SHX",
      "Name der TrueType-Schriftfamilie. Leer für SHX-Schriften",
      "TrueType 字体族名称。SHX 字体为空",
      "Nombre de la familia de fuentes TrueType. Vacío para fuentes SHX",
      "Nom de la famille de polices TrueType. Vide pour les polices SHX",
      "TrueType yazı tipi ailesi adı. SHX yazı tipleri için boş"
    };

    public static readonly string[] Bold = {
      "Bold",
      "Полужирный",
      "Grassetto",
      "Fett",
      "粗体",
      "Negrita",
      "Gras",
      "Kalın"
    };

    public static readonly string[] BoldTip = {
      "Bold style of a TrueType font",
      "Полужирное начертание шрифта TrueType",
      "Stile grassetto del font TrueType",
      "Fettschrift der TrueType-Schrift",
      "TrueType 字体的粗体样式",
      "Estilo negrita de la fuente TrueType",
      "Style gras de la police TrueType",
      "TrueType yazı tipinin kalın stili"
    };

    public static readonly string[] Italic = {
      "Italic",
      "Курсив",
      "Corsivo",
      "Kursiv",
      "斜体",
      "Cursiva",
      "Italique",
      "İtalik"
    };

    public static readonly string[] ItalicTip = {
      "Italic style of a TrueType font",
      "Курсивное начертание шрифта TrueType",
      "Stile corsivo del font TrueType",
      "Kursivschrift der TrueType-Schrift",
      "TrueType 字体的斜体样式",
      "Estilo cursiva de la fuente TrueType",
      "Style italique de la police TrueType",
      "TrueType yazı tipinin italik stili"
    };

    public static readonly string[] WidthFactor = {
      "Width factor",
      "Степень растяжения",
      "Fattore di larghezza",
      "Breitenfaktor",
      "宽度因子",
      "Factor de anchura",
      "Facteur de largeur",
      "Genişlik faktörü"
    };

    public static readonly string[] WidthFactorTip = {
      "Character width relative to height (0.01..100)",
      "Ширина символов относительно высоты (0.01..100)",
      "Larghezza dei caratteri rispetto all'altezza (0.01..100)",
      "Zeichenbreite relativ zur Höhe (0.01..100)",
      "字符宽度与高度之比 (0.01..100)",
      "Anchura de los caracteres respecto a la altura (0.01..100)",
      "Largeur des caractères par rapport à la hauteur (0.01..100)",
      "Yüksekliğe göre karakter genişliği (0.01..100)"
    };

    public static readonly string[] ObliqueAngle = {
      "Oblique angle",
      "Угол наклона",
      "Angolo obliquo",
      "Neigungswinkel",
      "倾斜角度",
      "Ángulo oblicuo",
      "Angle d'inclinaison",
      "Eğim açısı"
    };

    public static readonly string[] ObliqueAngleTip = {
      "Character slant angle (-85°..85°)",
      "Угол наклона символов (-85°..85°)",
      "Angolo di inclinazione dei caratteri (-85°..85°)",
      "Neigungswinkel der Zeichen (-85°..85°)",
      "字符倾斜角度 (-85°..85°)",
      "Ángulo de inclinación de los caracteres (-85°..85°)",
      "Angle d'inclinaison des caractères (-85°..85°)",
      "Karakter eğim açısı (-85°..85°)"
    };

    public static readonly string[] Vertical = {
      "Vertical",
      "Вертикальный",
      "Verticale",
      "Vertikal",
      "垂直",
      "Vertical",
      "Vertical",
      "Dikey"
    };

    public static readonly string[] VerticalTip = {
      "Vertical text. Only for SHX fonts",
      "Вертикальный текст. Только для шрифтов SHX",
      "Testo verticale. Solo per font SHX",
      "Vertikaler Text. Nur für SHX-Schriften",
      "垂直文字。仅适用于 SHX 字体",
      "Texto vertical. Solo para fuentes SHX",
      "Texte vertical. Uniquement pour les polices SHX",
      "Dikey metin. Yalnızca SHX yazı tipleri için"
    };

    public static readonly string[] Backwards = {
      "Backwards",
      "Справа налево",
      "Al contrario",
      "Rückwärts",
      "反向",
      "Reflejado",
      "À l'envers",
      "Ters"
    };

    public static readonly string[] BackwardsTip = {
      "Mirrored single-line text",
      "Зеркальный однострочный текст",
      "Testo a riga singola specchiato",
      "Gespiegelter einzeiliger Text",
      "镜像单行文字",
      "Texto de una línea reflejado",
      "Texte sur une ligne inversé",
      "Aynalanmış tek satırlık metin"
    };

    public static readonly string[] UpsideDown = {
      "Upside down",
      "Перевернутый",
      "Capovolto",
      "Auf den Kopf gestellt",
      "颠倒",
      "Cabeza abajo",
      "Renversé",
      "Baş aşağı"
    };

    public static readonly string[] UpsideDownTip = {
      "Upside-down single-line text",
      "Перевернутый однострочный текст",
      "Testo a riga singola capovolto",
      "Auf den Kopf gestellter einzeiliger Text",
      "颠倒的单行文字",
      "Texto de una línea cabeza abajo",
      "Texte sur une ligne renversé",
      "Baş aşağı tek satırlık metin"
    };

    public static readonly string[] IsShapeFile = {
      "Shape file",
      "Файл форм",
      "File di forme",
      "Formdatei",
      "形文件",
      "Archivo de formas",
      "Fichier de formes",
      "Şekil dosyası"
    };

    public static readonly string[] IsShapeFileTip = {
      "The record stores a loaded shape file, not a text style. Read only",
      "Запись хранит загруженный файл форм, а не текстовый стиль. Только чтение",
      "Il record contiene un file di forme caricato, non uno stile di testo. Sola lettura",
      "Der Eintrag enthält eine geladene Formdatei, keinen Textstil. Schreibgeschützt",
      "该记录存储已加载的形文件，而不是文字样式。只读",
      "El registro contiene un archivo de formas cargado, no un estilo de texto. Solo lectura",
      "L'enregistrement contient un fichier de formes chargé, pas un style de texte. Lecture seule",
      "Kayıt metin stili değil, yüklenmiş bir şekil dosyası içerir. Salt okunur"
    };

    public static readonly string[] ParentStyle = {
      "Parent style",
      "Родительский стиль",
      "Stile padre",
      "Übergeordneter Stil",
      "父样式",
      "Estilo principal",
      "Style parent",
      "Üst stil"
    };

    public static readonly string[] ParentStyleTip = {
      "For a child style (name with $): the parent dimension style. Read only",
      "Для дочернего стиля (имя с $): родительский размерный стиль. Только чтение",
      "Per uno stile figlio (nome con $): lo stile di quota padre. Sola lettura",
      "Für einen untergeordneten Stil (Name mit $): der übergeordnete Bemaßungsstil. Schreibgeschützt",
      "对于子样式（名称含 $）：父标注样式。只读",
      "Para un estilo secundario (nombre con $): el estilo de cota principal. Solo lectura",
      "Pour un style enfant (nom avec $) : le style de cote parent. Lecture seule",
      "Alt stil için (adında $ olan): üst ölçü stili. Salt okunur"
    };

    public static readonly string[] Dimadec = {
      "Angular precision",
      "Точность углов",
      "Precisione angolare",
      "Winkelgenauigkeit",
      "角度精度",
      "Precisión angular",
      "Précision angulaire",
      "Açı hassasiyeti"
    };

    public static readonly string[] DimadecTip = {
      "Angular precision. -1..8. Dimension variable DIMADEC",
      "Точность углов. -1..8. Размерная переменная DIMADEC",
      "Precisione angolare. -1..8. Variabile di quota DIMADEC",
      "Winkelgenauigkeit. -1..8. Bemaßungsvariable DIMADEC",
      "角度精度. -1..8。 标注变量 DIMADEC",
      "Precisión angular. -1..8. Variable de cota DIMADEC",
      "Précision angulaire. -1..8. Variable de cotation DIMADEC",
      "Açı hassasiyeti. -1..8. Ölçü değişkeni DIMADEC"
    };

    public static readonly string[] Dimarcsym = {
      "Arc length symbol",
      "Символ длины дуги",
      "Simbolo lunghezza arco",
      "Bogenlängensymbol",
      "弧长符号",
      "Símbolo de longitud de arco",
      "Symbole de longueur d'arc",
      "Yay uzunluğu sembolü"
    };

    public static readonly string[] DimarcsymTip = {
      "Arc length symbol. Dimension variable DIMARCSYM",
      "Символ длины дуги. Размерная переменная DIMARCSYM",
      "Simbolo lunghezza arco. Variabile di quota DIMARCSYM",
      "Bogenlängensymbol. Bemaßungsvariable DIMARCSYM",
      "弧长符号. 标注变量 DIMARCSYM",
      "Símbolo de longitud de arco. Variable de cota DIMARCSYM",
      "Symbole de longueur d'arc. Variable de cotation DIMARCSYM",
      "Yay uzunluğu sembolü. Ölçü değişkeni DIMARCSYM"
    };

    public static readonly string[] Dimasz = {
      "Arrow size",
      "Размер стрелок",
      "Dimensione freccia",
      "Pfeilgröße",
      "箭头大小",
      "Tamaño de flecha",
      "Taille de flèche",
      "Ok boyutu"
    };

    public static readonly string[] DimaszTip = {
      "Arrow size. Dimension variable DIMASZ",
      "Размер стрелок. Размерная переменная DIMASZ",
      "Dimensione freccia. Variabile di quota DIMASZ",
      "Pfeilgröße. Bemaßungsvariable DIMASZ",
      "箭头大小. 标注变量 DIMASZ",
      "Tamaño de flecha. Variable de cota DIMASZ",
      "Taille de flèche. Variable de cotation DIMASZ",
      "Ok boyutu. Ölçü değişkeni DIMASZ"
    };

    public static readonly string[] Dimatfit = {
      "Text and arrows fit",
      "Размещение текста и стрелок",
      "Adattamento testo e frecce",
      "Text und Pfeile einpassen",
      "文字和箭头调整",
      "Ajuste de texto y flechas",
      "Ajustement texte et flèches",
      "Metin ve ok sığdırma"
    };

    public static readonly string[] DimatfitTip = {
      "Text and arrows fit. Dimension variable DIMATFIT",
      "Размещение текста и стрелок. Размерная переменная DIMATFIT",
      "Adattamento testo e frecce. Variabile di quota DIMATFIT",
      "Text und Pfeile einpassen. Bemaßungsvariable DIMATFIT",
      "文字和箭头调整. 标注变量 DIMATFIT",
      "Ajuste de texto y flechas. Variable de cota DIMATFIT",
      "Ajustement texte et flèches. Variable de cotation DIMATFIT",
      "Metin ve ok sığdırma. Ölçü değişkeni DIMATFIT"
    };

    public static readonly string[] Dimaunit = {
      "Angular units",
      "Единицы углов",
      "Unità angolari",
      "Winkeleinheiten",
      "角度单位",
      "Unidades angulares",
      "Unités angulaires",
      "Açı birimleri"
    };

    public static readonly string[] DimaunitTip = {
      "Angular units. Dimension variable DIMAUNIT",
      "Единицы углов. Размерная переменная DIMAUNIT",
      "Unità angolari. Variabile di quota DIMAUNIT",
      "Winkeleinheiten. Bemaßungsvariable DIMAUNIT",
      "角度单位. 标注变量 DIMAUNIT",
      "Unidades angulares. Variable de cota DIMAUNIT",
      "Unités angulaires. Variable de cotation DIMAUNIT",
      "Açı birimleri. Ölçü değişkeni DIMAUNIT"
    };

    public static readonly string[] Dimazin = {
      "Angular zero suppression",
      "Подавление нулей в углах",
      "Soppressione zeri angolari",
      "Nullunterdrückung Winkel",
      "角度消零",
      "Supresión de ceros angulares",
      "Suppression des zéros angulaires",
      "Açı sıfır gizleme"
    };

    public static readonly string[] DimazinTip = {
      "Angular zero suppression. Dimension variable DIMAZIN",
      "Подавление нулей в углах. Размерная переменная DIMAZIN",
      "Soppressione zeri angolari. Variabile di quota DIMAZIN",
      "Nullunterdrückung Winkel. Bemaßungsvariable DIMAZIN",
      "角度消零. 标注变量 DIMAZIN",
      "Supresión de ceros angulares. Variable de cota DIMAZIN",
      "Suppression des zéros angulaires. Variable de cotation DIMAZIN",
      "Açı sıfır gizleme. Ölçü değişkeni DIMAZIN"
    };

    public static readonly string[] Dimblk = {
      "Arrowhead",
      "Стрелка",
      "Freccia",
      "Pfeilspitze",
      "箭头",
      "Flecha",
      "Flèche",
      "Ok ucu"
    };

    public static readonly string[] DimblkTip = {
      "Arrowhead. Arrowhead block name, empty is closed filled. Dimension variable DIMBLK",
      "Стрелка. Имя блока стрелки, пусто - закрашенная замкнутая. Размерная переменная DIMBLK",
      "Freccia. Nome del blocco freccia, vuoto = chiusa piena. Variabile di quota DIMBLK",
      "Pfeilspitze. Name des Pfeilblocks, leer = geschlossen gefüllt. Bemaßungsvariable DIMBLK",
      "箭头. 箭头块名称，空为实心闭合。 标注变量 DIMBLK",
      "Flecha. Nombre del bloque de flecha, vacío = cerrada rellena. Variable de cota DIMBLK",
      "Flèche. Nom du bloc de flèche, vide = pleine fermée. Variable de cotation DIMBLK",
      "Ok ucu. Ok bloğu adı, boş = kapalı dolu. Ölçü değişkeni DIMBLK"
    };

    public static readonly string[] Dimblk1 = {
      "First arrowhead",
      "Первая стрелка",
      "Prima freccia",
      "Erster Pfeil",
      "第一个箭头",
      "Primera flecha",
      "Première flèche",
      "Birinci ok"
    };

    public static readonly string[] Dimblk1Tip = {
      "First arrowhead. Used if separate arrowheads are on. Dimension variable DIMBLK1",
      "Первая стрелка. Используется, если включены разные стрелки. Размерная переменная DIMBLK1",
      "Prima freccia. Usata se le frecce separate sono attive. Variabile di quota DIMBLK1",
      "Erster Pfeil. Wird bei separaten Pfeilen verwendet. Bemaßungsvariable DIMBLK1",
      "第一个箭头. 启用不同箭头时使用。 标注变量 DIMBLK1",
      "Primera flecha. Se usa si las flechas separadas están activadas. Variable de cota DIMBLK1",
      "Première flèche. Utilisée si les flèches distinctes sont activées. Variable de cotation DIMBLK1",
      "Birinci ok. Ayrı oklar açıksa kullanılır. Ölçü değişkeni DIMBLK1"
    };

    public static readonly string[] Dimblk2 = {
      "Second arrowhead",
      "Вторая стрелка",
      "Seconda freccia",
      "Zweiter Pfeil",
      "第二个箭头",
      "Segunda flecha",
      "Deuxième flèche",
      "İkinci ok"
    };

    public static readonly string[] Dimblk2Tip = {
      "Second arrowhead. Used if separate arrowheads are on. Dimension variable DIMBLK2",
      "Вторая стрелка. Используется, если включены разные стрелки. Размерная переменная DIMBLK2",
      "Seconda freccia. Usata se le frecce separate sono attive. Variabile di quota DIMBLK2",
      "Zweiter Pfeil. Wird bei separaten Pfeilen verwendet. Bemaßungsvariable DIMBLK2",
      "第二个箭头. 启用不同箭头时使用。 标注变量 DIMBLK2",
      "Segunda flecha. Se usa si las flechas separadas están activadas. Variable de cota DIMBLK2",
      "Deuxième flèche. Utilisée si les flèches distinctes sont activées. Variable de cotation DIMBLK2",
      "İkinci ok. Ayrı oklar açıksa kullanılır. Ölçü değişkeni DIMBLK2"
    };

    public static readonly string[] Dimcen = {
      "Center mark",
      "Маркер центра",
      "Contrassegno centro",
      "Mittelpunktmarkierung",
      "圆心标记",
      "Marca de centro",
      "Marque de centre",
      "Merkez işareti"
    };

    public static readonly string[] DimcenTip = {
      "Center mark. Negative value draws center lines. Dimension variable DIMCEN",
      "Маркер центра. Отрицательное значение рисует осевые линии. Размерная переменная DIMCEN",
      "Contrassegno centro. Un valore negativo disegna le linee d'asse. Variabile di quota DIMCEN",
      "Mittelpunktmarkierung. Negativer Wert zeichnet Mittellinien. Bemaßungsvariable DIMCEN",
      "圆心标记. 负值绘制中心线。 标注变量 DIMCEN",
      "Marca de centro. Un valor negativo dibuja líneas de centro. Variable de cota DIMCEN",
      "Marque de centre. Une valeur négative dessine des axes. Variable de cotation DIMCEN",
      "Merkez işareti. Negatif değer merkez çizgileri çizer. Ölçü değişkeni DIMCEN"
    };

    public static readonly string[] Dimclrd = {
      "Dimension line color",
      "Цвет размерной линии",
      "Colore linea di quota",
      "Farbe der Maßlinie",
      "尺寸线颜色",
      "Color de línea de cota",
      "Couleur de ligne de cote",
      "Ölçü çizgisi rengi"
    };

    public static readonly string[] DimclrdTip = {
      "Dimension line color. Dimension variable DIMCLRD",
      "Цвет размерной линии. Размерная переменная DIMCLRD",
      "Colore linea di quota. Variabile di quota DIMCLRD",
      "Farbe der Maßlinie. Bemaßungsvariable DIMCLRD",
      "尺寸线颜色. 标注变量 DIMCLRD",
      "Color de línea de cota. Variable de cota DIMCLRD",
      "Couleur de ligne de cote. Variable de cotation DIMCLRD",
      "Ölçü çizgisi rengi. Ölçü değişkeni DIMCLRD"
    };

    public static readonly string[] Dimclre = {
      "Extension line color",
      "Цвет выносных линий",
      "Colore linee di estensione",
      "Farbe der Hilfslinien",
      "尺寸界线颜色",
      "Color de líneas de extensión",
      "Couleur des lignes d'attache",
      "Uzatma çizgisi rengi"
    };

    public static readonly string[] DimclreTip = {
      "Extension line color. Dimension variable DIMCLRE",
      "Цвет выносных линий. Размерная переменная DIMCLRE",
      "Colore linee di estensione. Variabile di quota DIMCLRE",
      "Farbe der Hilfslinien. Bemaßungsvariable DIMCLRE",
      "尺寸界线颜色. 标注变量 DIMCLRE",
      "Color de líneas de extensión. Variable de cota DIMCLRE",
      "Couleur des lignes d'attache. Variable de cotation DIMCLRE",
      "Uzatma çizgisi rengi. Ölçü değişkeni DIMCLRE"
    };

    public static readonly string[] Dimclrt = {
      "Dimension text color",
      "Цвет размерного текста",
      "Colore testo di quota",
      "Farbe des Maßtextes",
      "标注文字颜色",
      "Color de texto de cota",
      "Couleur du texte de cote",
      "Ölçü metni rengi"
    };

    public static readonly string[] DimclrtTip = {
      "Dimension text color. Dimension variable DIMCLRT",
      "Цвет размерного текста. Размерная переменная DIMCLRT",
      "Colore testo di quota. Variabile di quota DIMCLRT",
      "Farbe des Maßtextes. Bemaßungsvariable DIMCLRT",
      "标注文字颜色. 标注变量 DIMCLRT",
      "Color de texto de cota. Variable de cota DIMCLRT",
      "Couleur du texte de cote. Variable de cotation DIMCLRT",
      "Ölçü metni rengi. Ölçü değişkeni DIMCLRT"
    };

    public static readonly string[] Dimdec = {
      "Precision",
      "Точность",
      "Precisione",
      "Genauigkeit",
      "精度",
      "Precisión",
      "Précision",
      "Hassasiyet"
    };

    public static readonly string[] DimdecTip = {
      "Precision. 0..8. Dimension variable DIMDEC",
      "Точность. 0..8. Размерная переменная DIMDEC",
      "Precisione. 0..8. Variabile di quota DIMDEC",
      "Genauigkeit. 0..8. Bemaßungsvariable DIMDEC",
      "精度. 0..8。 标注变量 DIMDEC",
      "Precisión. 0..8. Variable de cota DIMDEC",
      "Précision. 0..8. Variable de cotation DIMDEC",
      "Hassasiyet. 0..8. Ölçü değişkeni DIMDEC"
    };

    public static readonly string[] Dimdle = {
      "Dimension line extension",
      "Удлинение размерной линии",
      "Estensione linea di quota",
      "Maßlinienverlängerung",
      "尺寸线超出标记",
      "Prolongación de línea de cota",
      "Prolongement de ligne de cote",
      "Ölçü çizgisi uzatması"
    };

    public static readonly string[] DimdleTip = {
      "Dimension line extension. Dimension variable DIMDLE",
      "Удлинение размерной линии. Размерная переменная DIMDLE",
      "Estensione linea di quota. Variabile di quota DIMDLE",
      "Maßlinienverlängerung. Bemaßungsvariable DIMDLE",
      "尺寸线超出标记. 标注变量 DIMDLE",
      "Prolongación de línea de cota. Variable de cota DIMDLE",
      "Prolongement de ligne de cote. Variable de cotation DIMDLE",
      "Ölçü çizgisi uzatması. Ölçü değişkeni DIMDLE"
    };

    public static readonly string[] Dimdli = {
      "Baseline spacing",
      "Шаг в базовых размерах",
      "Spaziatura linea di base",
      "Basislinienabstand",
      "基线间距",
      "Espaciado de línea base",
      "Espacement de ligne de base",
      "Taban çizgisi aralığı"
    };

    public static readonly string[] DimdliTip = {
      "Baseline spacing. Dimension variable DIMDLI",
      "Шаг в базовых размерах. Размерная переменная DIMDLI",
      "Spaziatura linea di base. Variabile di quota DIMDLI",
      "Basislinienabstand. Bemaßungsvariable DIMDLI",
      "基线间距. 标注变量 DIMDLI",
      "Espaciado de línea base. Variable de cota DIMDLI",
      "Espacement de ligne de base. Variable de cotation DIMDLI",
      "Taban çizgisi aralığı. Ölçü değişkeni DIMDLI"
    };

    public static readonly string[] Dimdsep = {
      "Decimal separator",
      "Десятичный разделитель",
      "Separatore decimale",
      "Dezimaltrennzeichen",
      "小数分隔符",
      "Separador decimal",
      "Séparateur décimal",
      "Ondalık ayırıcı"
    };

    public static readonly string[] DimdsepTip = {
      "Decimal separator. Dimension variable DIMDSEP",
      "Десятичный разделитель. Размерная переменная DIMDSEP",
      "Separatore decimale. Variabile di quota DIMDSEP",
      "Dezimaltrennzeichen. Bemaßungsvariable DIMDSEP",
      "小数分隔符. 标注变量 DIMDSEP",
      "Separador decimal. Variable de cota DIMDSEP",
      "Séparateur décimal. Variable de cotation DIMDSEP",
      "Ondalık ayırıcı. Ölçü değişkeni DIMDSEP"
    };

    public static readonly string[] Dimexe = {
      "Extension beyond dimension lines",
      "Удлинение выносных линий",
      "Estensione oltre linee di quota",
      "Hilfslinienüberstand",
      "超出尺寸线",
      "Extensión más allá de cota",
      "Dépassement des lignes d'attache",
      "Uzatma çizgisi taşması"
    };

    public static readonly string[] DimexeTip = {
      "Extension beyond dimension lines. Dimension variable DIMEXE",
      "Удлинение выносных линий. Размерная переменная DIMEXE",
      "Estensione oltre linee di quota. Variabile di quota DIMEXE",
      "Hilfslinienüberstand. Bemaßungsvariable DIMEXE",
      "超出尺寸线. 标注变量 DIMEXE",
      "Extensión más allá de cota. Variable de cota DIMEXE",
      "Dépassement des lignes d'attache. Variable de cotation DIMEXE",
      "Uzatma çizgisi taşması. Ölçü değişkeni DIMEXE"
    };

    public static readonly string[] Dimexo = {
      "Extension line offset",
      "Отступ выносных линий от объекта",
      "Offset linee di estensione",
      "Hilfslinienabstand",
      "尺寸界线起点偏移",
      "Desfase de líneas de extensión",
      "Décalage des lignes d'attache",
      "Uzatma çizgisi ofseti"
    };

    public static readonly string[] DimexoTip = {
      "Extension line offset. Dimension variable DIMEXO",
      "Отступ выносных линий от объекта. Размерная переменная DIMEXO",
      "Offset linee di estensione. Variabile di quota DIMEXO",
      "Hilfslinienabstand. Bemaßungsvariable DIMEXO",
      "尺寸界线起点偏移. 标注变量 DIMEXO",
      "Desfase de líneas de extensión. Variable de cota DIMEXO",
      "Décalage des lignes d'attache. Variable de cotation DIMEXO",
      "Uzatma çizgisi ofseti. Ölçü değişkeni DIMEXO"
    };

    public static readonly string[] Dimfrac = {
      "Fraction format",
      "Формат дробей",
      "Formato frazione",
      "Bruchformat",
      "分数格式",
      "Formato de fracción",
      "Format de fraction",
      "Kesir biçimi"
    };

    public static readonly string[] DimfracTip = {
      "Fraction format. Dimension variable DIMFRAC",
      "Формат дробей. Размерная переменная DIMFRAC",
      "Formato frazione. Variabile di quota DIMFRAC",
      "Bruchformat. Bemaßungsvariable DIMFRAC",
      "分数格式. 标注变量 DIMFRAC",
      "Formato de fracción. Variable de cota DIMFRAC",
      "Format de fraction. Variable de cotation DIMFRAC",
      "Kesir biçimi. Ölçü değişkeni DIMFRAC"
    };

    public static readonly string[] Dimfxlen = {
      "Fixed extension line length",
      "Фиксированная длина выносных линий",
      "Lunghezza fissa linee di estensione",
      "Feste Hilfslinienlänge",
      "固定尺寸界线长度",
      "Longitud fija de líneas de extensión",
      "Longueur fixe des lignes d'attache",
      "Sabit uzatma çizgisi uzunluğu"
    };

    public static readonly string[] DimfxlenTip = {
      "Fixed extension line length. Dimension variable DIMFXLEN",
      "Фиксированная длина выносных линий. Размерная переменная DIMFXLEN",
      "Lunghezza fissa linee di estensione. Variabile di quota DIMFXLEN",
      "Feste Hilfslinienlänge. Bemaßungsvariable DIMFXLEN",
      "固定尺寸界线长度. 标注变量 DIMFXLEN",
      "Longitud fija de líneas de extensión. Variable de cota DIMFXLEN",
      "Longueur fixe des lignes d'attache. Variable de cotation DIMFXLEN",
      "Sabit uzatma çizgisi uzunluğu. Ölçü değişkeni DIMFXLEN"
    };

    public static readonly string[] DimfxlenOn = {
      "Fixed length extension lines",
      "Выносные линии фиксированной длины",
      "Linee di estensione a lunghezza fissa",
      "Hilfslinien mit fester Länge",
      "固定长度的尺寸界线",
      "Líneas de extensión de longitud fija",
      "Lignes d'attache de longueur fixe",
      "Sabit uzunlukta uzatma çizgileri"
    };

    public static readonly string[] DimfxlenOnTip = {
      "Fixed length extension lines. Dimension variable DIMFXLENON",
      "Выносные линии фиксированной длины. Размерная переменная DIMFXLENON",
      "Linee di estensione a lunghezza fissa. Variabile di quota DIMFXLENON",
      "Hilfslinien mit fester Länge. Bemaßungsvariable DIMFXLENON",
      "固定长度的尺寸界线. 标注变量 DIMFXLENON",
      "Líneas de extensión de longitud fija. Variable de cota DIMFXLENON",
      "Lignes d'attache de longueur fixe. Variable de cotation DIMFXLENON",
      "Sabit uzunlukta uzatma çizgileri. Ölçü değişkeni DIMFXLENON"
    };

    public static readonly string[] Dimgap = {
      "Text offset from dimension line",
      "Отступ текста от размерной линии",
      "Distanza testo da linea di quota",
      "Textabstand zur Maßlinie",
      "文字与尺寸线间距",
      "Desfase del texto desde línea de cota",
      "Décalage du texte par rapport à la cote",
      "Metnin ölçü çizgisinden uzaklığı"
    };

    public static readonly string[] DimgapTip = {
      "Text offset from dimension line. Negative value draws a box around text. Dimension variable DIMGAP",
      "Отступ текста от размерной линии. Отрицательное значение рисует рамку вокруг текста. Размерная переменная DIMGAP",
      "Distanza testo da linea di quota. Un valore negativo disegna un riquadro attorno al testo. Variabile di quota DIMGAP",
      "Textabstand zur Maßlinie. Negativer Wert zeichnet einen Rahmen um den Text. Bemaßungsvariable DIMGAP",
      "文字与尺寸线间距. 负值在文字周围绘制边框。 标注变量 DIMGAP",
      "Desfase del texto desde línea de cota. Un valor negativo dibuja un marco alrededor del texto. Variable de cota DIMGAP",
      "Décalage du texte par rapport à la cote. Une valeur négative dessine un cadre autour du texte. Variable de cotation DIMGAP",
      "Metnin ölçü çizgisinden uzaklığı. Negatif değer metnin etrafına çerçeve çizer. Ölçü değişkeni DIMGAP"
    };

    public static readonly string[] Dimjogang = {
      "Jog angle",
      "Угол излома",
      "Angolo di raccordo",
      "Verkürzungswinkel",
      "折弯角度",
      "Ángulo de recodo",
      "Angle de raccourci",
      "Kırılma açısı"
    };

    public static readonly string[] DimjogangTip = {
      "Jog angle. Dimension variable DIMJOGANG",
      "Угол излома. Размерная переменная DIMJOGANG",
      "Angolo di raccordo. Variabile di quota DIMJOGANG",
      "Verkürzungswinkel. Bemaßungsvariable DIMJOGANG",
      "折弯角度. 标注变量 DIMJOGANG",
      "Ángulo de recodo. Variable de cota DIMJOGANG",
      "Angle de raccourci. Variable de cotation DIMJOGANG",
      "Kırılma açısı. Ölçü değişkeni DIMJOGANG"
    };

    public static readonly string[] Dimjust = {
      "Horizontal text position",
      "Положение текста по горизонтали",
      "Posizione orizzontale testo",
      "Horizontale Textposition",
      "文字水平位置",
      "Posición horizontal del texto",
      "Position horizontale du texte",
      "Yatay metin konumu"
    };

    public static readonly string[] DimjustTip = {
      "Horizontal text position. Dimension variable DIMJUST",
      "Положение текста по горизонтали. Размерная переменная DIMJUST",
      "Posizione orizzontale testo. Variabile di quota DIMJUST",
      "Horizontale Textposition. Bemaßungsvariable DIMJUST",
      "文字水平位置. 标注变量 DIMJUST",
      "Posición horizontal del texto. Variable de cota DIMJUST",
      "Position horizontale du texte. Variable de cotation DIMJUST",
      "Yatay metin konumu. Ölçü değişkeni DIMJUST"
    };

    public static readonly string[] Dimldrblk = {
      "Leader arrowhead",
      "Стрелка выноски",
      "Freccia direttrice",
      "Führungspfeil",
      "引线箭头",
      "Flecha de directriz",
      "Flèche de ligne de repère",
      "Kılavuz oku"
    };

    public static readonly string[] DimldrblkTip = {
      "Leader arrowhead. Dimension variable DIMLDRBLK",
      "Стрелка выноски. Размерная переменная DIMLDRBLK",
      "Freccia direttrice. Variabile di quota DIMLDRBLK",
      "Führungspfeil. Bemaßungsvariable DIMLDRBLK",
      "引线箭头. 标注变量 DIMLDRBLK",
      "Flecha de directriz. Variable de cota DIMLDRBLK",
      "Flèche de ligne de repère. Variable de cotation DIMLDRBLK",
      "Kılavuz oku. Ölçü değişkeni DIMLDRBLK"
    };

    public static readonly string[] Dimlfac = {
      "Linear scale factor",
      "Масштаб линейных размеров",
      "Fattore di scala lineare",
      "Linearer Skalierfaktor",
      "线性比例因子",
      "Factor de escala lineal",
      "Facteur d'échelle linéaire",
      "Doğrusal ölçek faktörü"
    };

    public static readonly string[] DimlfacTip = {
      "Linear scale factor. Measured value multiplier. Dimension variable DIMLFAC",
      "Масштаб линейных размеров. Множитель измеренного значения. Размерная переменная DIMLFAC",
      "Fattore di scala lineare. Moltiplicatore del valore misurato. Variabile di quota DIMLFAC",
      "Linearer Skalierfaktor. Multiplikator des Messwerts. Bemaßungsvariable DIMLFAC",
      "线性比例因子. 测量值乘数。 标注变量 DIMLFAC",
      "Factor de escala lineal. Multiplicador del valor medido. Variable de cota DIMLFAC",
      "Facteur d'échelle linéaire. Multiplicateur de la valeur mesurée. Variable de cotation DIMLFAC",
      "Doğrusal ölçek faktörü. Ölçülen değer çarpanı. Ölçü değişkeni DIMLFAC"
    };

    public static readonly string[] Dimlim = {
      "Limits tolerance",
      "Предельные размеры",
      "Limiti di tolleranza",
      "Grenzmaße",
      "极限尺寸",
      "Límites de tolerancia",
      "Cotes limites",
      "Sınır toleransı"
    };

    public static readonly string[] DimlimTip = {
      "Limits tolerance. Dimension variable DIMLIM",
      "Предельные размеры. Размерная переменная DIMLIM",
      "Limiti di tolleranza. Variabile di quota DIMLIM",
      "Grenzmaße. Bemaßungsvariable DIMLIM",
      "极限尺寸. 标注变量 DIMLIM",
      "Límites de tolerancia. Variable de cota DIMLIM",
      "Cotes limites. Variable de cotation DIMLIM",
      "Sınır toleransı. Ölçü değişkeni DIMLIM"
    };

    public static readonly string[] Dimltex1 = {
      "First extension linetype",
      "Тип первой выносной линии",
      "Tipo linea prima linea di estensione",
      "Linientyp erste Hilfslinie",
      "第一条尺寸界线线型",
      "Tipo de línea de primera extensión",
      "Type de ligne d'attache 1",
      "Birinci uzatma çizgisi tipi"
    };

    public static readonly string[] Dimltex1Tip = {
      "First extension linetype. Dimension variable DIMLTEX1",
      "Тип первой выносной линии. Размерная переменная DIMLTEX1",
      "Tipo linea prima linea di estensione. Variabile di quota DIMLTEX1",
      "Linientyp erste Hilfslinie. Bemaßungsvariable DIMLTEX1",
      "第一条尺寸界线线型. 标注变量 DIMLTEX1",
      "Tipo de línea de primera extensión. Variable de cota DIMLTEX1",
      "Type de ligne d'attache 1. Variable de cotation DIMLTEX1",
      "Birinci uzatma çizgisi tipi. Ölçü değişkeni DIMLTEX1"
    };

    public static readonly string[] Dimltex2 = {
      "Second extension linetype",
      "Тип второй выносной линии",
      "Tipo linea seconda linea di estensione",
      "Linientyp zweite Hilfslinie",
      "第二条尺寸界线线型",
      "Tipo de línea de segunda extensión",
      "Type de ligne d'attache 2",
      "İkinci uzatma çizgisi tipi"
    };

    public static readonly string[] Dimltex2Tip = {
      "Second extension linetype. Dimension variable DIMLTEX2",
      "Тип второй выносной линии. Размерная переменная DIMLTEX2",
      "Tipo linea seconda linea di estensione. Variabile di quota DIMLTEX2",
      "Linientyp zweite Hilfslinie. Bemaßungsvariable DIMLTEX2",
      "第二条尺寸界线线型. 标注变量 DIMLTEX2",
      "Tipo de línea de segunda extensión. Variable de cota DIMLTEX2",
      "Type de ligne d'attache 2. Variable de cotation DIMLTEX2",
      "İkinci uzatma çizgisi tipi. Ölçü değişkeni DIMLTEX2"
    };

    public static readonly string[] Dimltype = {
      "Dimension linetype",
      "Тип размерной линии",
      "Tipo linea di quota",
      "Linientyp der Maßlinie",
      "尺寸线线型",
      "Tipo de línea de cota",
      "Type de ligne de cote",
      "Ölçü çizgisi tipi"
    };

    public static readonly string[] DimltypeTip = {
      "Dimension linetype. Dimension variable DIMLTYPE",
      "Тип размерной линии. Размерная переменная DIMLTYPE",
      "Tipo linea di quota. Variabile di quota DIMLTYPE",
      "Linientyp der Maßlinie. Bemaßungsvariable DIMLTYPE",
      "尺寸线线型. 标注变量 DIMLTYPE",
      "Tipo de línea de cota. Variable de cota DIMLTYPE",
      "Type de ligne de cote. Variable de cotation DIMLTYPE",
      "Ölçü çizgisi tipi. Ölçü değişkeni DIMLTYPE"
    };

    public static readonly string[] Dimlunit = {
      "Linear units",
      "Единицы линейных размеров",
      "Unità lineari",
      "Lineare Einheiten",
      "线性单位",
      "Unidades lineales",
      "Unités linéaires",
      "Doğrusal birimler"
    };

    public static readonly string[] DimlunitTip = {
      "Linear units. Dimension variable DIMLUNIT",
      "Единицы линейных размеров. Размерная переменная DIMLUNIT",
      "Unità lineari. Variabile di quota DIMLUNIT",
      "Lineare Einheiten. Bemaßungsvariable DIMLUNIT",
      "线性单位. 标注变量 DIMLUNIT",
      "Unidades lineales. Variable de cota DIMLUNIT",
      "Unités linéaires. Variable de cotation DIMLUNIT",
      "Doğrusal birimler. Ölçü değişkeni DIMLUNIT"
    };

    public static readonly string[] Dimlwd = {
      "Dimension lineweight",
      "Вес размерной линии",
      "Spessore linea di quota",
      "Linienstärke der Maßlinie",
      "尺寸线线宽",
      "Grosor de línea de cota",
      "Épaisseur de ligne de cote",
      "Ölçü çizgisi kalınlığı"
    };

    public static readonly string[] DimlwdTip = {
      "Dimension lineweight. Dimension variable DIMLWD",
      "Вес размерной линии. Размерная переменная DIMLWD",
      "Spessore linea di quota. Variabile di quota DIMLWD",
      "Linienstärke der Maßlinie. Bemaßungsvariable DIMLWD",
      "尺寸线线宽. 标注变量 DIMLWD",
      "Grosor de línea de cota. Variable de cota DIMLWD",
      "Épaisseur de ligne de cote. Variable de cotation DIMLWD",
      "Ölçü çizgisi kalınlığı. Ölçü değişkeni DIMLWD"
    };

    public static readonly string[] Dimlwe = {
      "Extension lineweight",
      "Вес выносных линий",
      "Spessore linee di estensione",
      "Linienstärke der Hilfslinien",
      "尺寸界线线宽",
      "Grosor de líneas de extensión",
      "Épaisseur des lignes d'attache",
      "Uzatma çizgisi kalınlığı"
    };

    public static readonly string[] DimlweTip = {
      "Extension lineweight. Dimension variable DIMLWE",
      "Вес выносных линий. Размерная переменная DIMLWE",
      "Spessore linee di estensione. Variabile di quota DIMLWE",
      "Linienstärke der Hilfslinien. Bemaßungsvariable DIMLWE",
      "尺寸界线线宽. 标注变量 DIMLWE",
      "Grosor de líneas de extensión. Variable de cota DIMLWE",
      "Épaisseur des lignes d'attache. Variable de cotation DIMLWE",
      "Uzatma çizgisi kalınlığı. Ölçü değişkeni DIMLWE"
    };

    public static readonly string[] Dimpost = {
      "Prefix and suffix",
      "Префикс и суффикс",
      "Prefisso e suffisso",
      "Präfix und Suffix",
      "前缀和后缀",
      "Prefijo y sufijo",
      "Préfixe et suffixe",
      "Önek ve sonek"
    };

    public static readonly string[] DimpostTip = {
      "Prefix and suffix. <> is replaced by the measurement. Dimension variable DIMPOST",
      "Префикс и суффикс. <> заменяется измеренным значением. Размерная переменная DIMPOST",
      "Prefisso e suffisso. <> viene sostituito dalla misura. Variabile di quota DIMPOST",
      "Präfix und Suffix. <> wird durch den Messwert ersetzt. Bemaßungsvariable DIMPOST",
      "前缀和后缀. <> 替换为测量值。 标注变量 DIMPOST",
      "Prefijo y sufijo. <> se sustituye por la medida. Variable de cota DIMPOST",
      "Préfixe et suffixe. <> est remplacé par la mesure. Variable de cotation DIMPOST",
      "Önek ve sonek. <> ölçü değeriyle değiştirilir. Ölçü değişkeni DIMPOST"
    };

    public static readonly string[] Dimrnd = {
      "Rounding",
      "Округление",
      "Arrotondamento",
      "Rundung",
      "舍入",
      "Redondeo",
      "Arrondi",
      "Yuvarlama"
    };

    public static readonly string[] DimrndTip = {
      "Rounding. Dimension variable DIMRND",
      "Округление. Размерная переменная DIMRND",
      "Arrotondamento. Variabile di quota DIMRND",
      "Rundung. Bemaßungsvariable DIMRND",
      "舍入. 标注变量 DIMRND",
      "Redondeo. Variable de cota DIMRND",
      "Arrondi. Variable de cotation DIMRND",
      "Yuvarlama. Ölçü değişkeni DIMRND"
    };

    public static readonly string[] Dimsah = {
      "Separate arrowheads",
      "Разные стрелки",
      "Frecce separate",
      "Separate Pfeile",
      "不同箭头",
      "Flechas separadas",
      "Flèches distinctes",
      "Ayrı oklar"
    };

    public static readonly string[] DimsahTip = {
      "Separate arrowheads. Dimension variable DIMSAH",
      "Разные стрелки. Размерная переменная DIMSAH",
      "Frecce separate. Variabile di quota DIMSAH",
      "Separate Pfeile. Bemaßungsvariable DIMSAH",
      "不同箭头. 标注变量 DIMSAH",
      "Flechas separadas. Variable de cota DIMSAH",
      "Flèches distinctes. Variable de cotation DIMSAH",
      "Ayrı oklar. Ölçü değişkeni DIMSAH"
    };

    public static readonly string[] Dimscale = {
      "Overall scale",
      "Общий масштаб",
      "Scala globale",
      "Globaler Maßstab",
      "全局比例",
      "Escala global",
      "Échelle globale",
      "Genel ölçek"
    };

    public static readonly string[] DimscaleTip = {
      "Overall scale. 0 scales to layout. Dimension variable DIMSCALE",
      "Общий масштаб. 0 - масштаб по листу. Размерная переменная DIMSCALE",
      "Scala globale. 0 = scala in base al layout. Variabile di quota DIMSCALE",
      "Globaler Maßstab. 0 = nach Layout skalieren. Bemaßungsvariable DIMSCALE",
      "全局比例. 0 按布局缩放。 标注变量 DIMSCALE",
      "Escala global. 0 = escala según presentación. Variable de cota DIMSCALE",
      "Échelle globale. 0 = échelle selon la présentation. Variable de cotation DIMSCALE",
      "Genel ölçek. 0 = düzene göre ölçekle. Ölçü değişkeni DIMSCALE"
    };

    public static readonly string[] Dimsd1 = {
      "Suppress first dimension line",
      "Скрыть первую размерную линию",
      "Sopprimi prima linea di quota",
      "Erste Maßlinie unterdrücken",
      "隐藏第一条尺寸线",
      "Suprimir primera línea de cota",
      "Supprimer la ligne de cote 1",
      "Birinci ölçü çizgisini gizle"
    };

    public static readonly string[] Dimsd1Tip = {
      "Suppress first dimension line. Dimension variable DIMSD1",
      "Скрыть первую размерную линию. Размерная переменная DIMSD1",
      "Sopprimi prima linea di quota. Variabile di quota DIMSD1",
      "Erste Maßlinie unterdrücken. Bemaßungsvariable DIMSD1",
      "隐藏第一条尺寸线. 标注变量 DIMSD1",
      "Suprimir primera línea de cota. Variable de cota DIMSD1",
      "Supprimer la ligne de cote 1. Variable de cotation DIMSD1",
      "Birinci ölçü çizgisini gizle. Ölçü değişkeni DIMSD1"
    };

    public static readonly string[] Dimsd2 = {
      "Suppress second dimension line",
      "Скрыть вторую размерную линию",
      "Sopprimi seconda linea di quota",
      "Zweite Maßlinie unterdrücken",
      "隐藏第二条尺寸线",
      "Suprimir segunda línea de cota",
      "Supprimer la ligne de cote 2",
      "İkinci ölçü çizgisini gizle"
    };

    public static readonly string[] Dimsd2Tip = {
      "Suppress second dimension line. Dimension variable DIMSD2",
      "Скрыть вторую размерную линию. Размерная переменная DIMSD2",
      "Sopprimi seconda linea di quota. Variabile di quota DIMSD2",
      "Zweite Maßlinie unterdrücken. Bemaßungsvariable DIMSD2",
      "隐藏第二条尺寸线. 标注变量 DIMSD2",
      "Suprimir segunda línea de cota. Variable de cota DIMSD2",
      "Supprimer la ligne de cote 2. Variable de cotation DIMSD2",
      "İkinci ölçü çizgisini gizle. Ölçü değişkeni DIMSD2"
    };

    public static readonly string[] Dimse1 = {
      "Suppress first extension line",
      "Скрыть первую выносную линию",
      "Sopprimi prima linea di estensione",
      "Erste Hilfslinie unterdrücken",
      "隐藏第一条尺寸界线",
      "Suprimir primera línea de extensión",
      "Supprimer la ligne d'attache 1",
      "Birinci uzatma çizgisini gizle"
    };

    public static readonly string[] Dimse1Tip = {
      "Suppress first extension line. Dimension variable DIMSE1",
      "Скрыть первую выносную линию. Размерная переменная DIMSE1",
      "Sopprimi prima linea di estensione. Variabile di quota DIMSE1",
      "Erste Hilfslinie unterdrücken. Bemaßungsvariable DIMSE1",
      "隐藏第一条尺寸界线. 标注变量 DIMSE1",
      "Suprimir primera línea de extensión. Variable de cota DIMSE1",
      "Supprimer la ligne d'attache 1. Variable de cotation DIMSE1",
      "Birinci uzatma çizgisini gizle. Ölçü değişkeni DIMSE1"
    };

    public static readonly string[] Dimse2 = {
      "Suppress second extension line",
      "Скрыть вторую выносную линию",
      "Sopprimi seconda linea di estensione",
      "Zweite Hilfslinie unterdrücken",
      "隐藏第二条尺寸界线",
      "Suprimir segunda línea de extensión",
      "Supprimer la ligne d'attache 2",
      "İkinci uzatma çizgisini gizle"
    };

    public static readonly string[] Dimse2Tip = {
      "Suppress second extension line. Dimension variable DIMSE2",
      "Скрыть вторую выносную линию. Размерная переменная DIMSE2",
      "Sopprimi seconda linea di estensione. Variabile di quota DIMSE2",
      "Zweite Hilfslinie unterdrücken. Bemaßungsvariable DIMSE2",
      "隐藏第二条尺寸界线. 标注变量 DIMSE2",
      "Suprimir segunda línea de extensión. Variable de cota DIMSE2",
      "Supprimer la ligne d'attache 2. Variable de cotation DIMSE2",
      "İkinci uzatma çizgisini gizle. Ölçü değişkeni DIMSE2"
    };

    public static readonly string[] Dimsoxd = {
      "Suppress outside dimension lines",
      "Скрыть размерные линии снаружи",
      "Sopprimi linee di quota esterne",
      "Äußere Maßlinien unterdrücken",
      "隐藏界线外的尺寸线",
      "Suprimir líneas de cota exteriores",
      "Supprimer les lignes de cote extérieures",
      "Dış ölçü çizgilerini gizle"
    };

    public static readonly string[] DimsoxdTip = {
      "Suppress outside dimension lines. Dimension variable DIMSOXD",
      "Скрыть размерные линии снаружи. Размерная переменная DIMSOXD",
      "Sopprimi linee di quota esterne. Variabile di quota DIMSOXD",
      "Äußere Maßlinien unterdrücken. Bemaßungsvariable DIMSOXD",
      "隐藏界线外的尺寸线. 标注变量 DIMSOXD",
      "Suprimir líneas de cota exteriores. Variable de cota DIMSOXD",
      "Supprimer les lignes de cote extérieures. Variable de cotation DIMSOXD",
      "Dış ölçü çizgilerini gizle. Ölçü değişkeni DIMSOXD"
    };

    public static readonly string[] Dimtad = {
      "Vertical text position",
      "Положение текста по вертикали",
      "Posizione verticale testo",
      "Vertikale Textposition",
      "文字垂直位置",
      "Posición vertical del texto",
      "Position verticale du texte",
      "Dikey metin konumu"
    };

    public static readonly string[] DimtadTip = {
      "Vertical text position. Dimension variable DIMTAD",
      "Положение текста по вертикали. Размерная переменная DIMTAD",
      "Posizione verticale testo. Variabile di quota DIMTAD",
      "Vertikale Textposition. Bemaßungsvariable DIMTAD",
      "文字垂直位置. 标注变量 DIMTAD",
      "Posición vertical del texto. Variable de cota DIMTAD",
      "Position verticale du texte. Variable de cotation DIMTAD",
      "Dikey metin konumu. Ölçü değişkeni DIMTAD"
    };

    public static readonly string[] Dimtfac = {
      "Tolerance text scale",
      "Масштаб текста допусков",
      "Scala testo tolleranza",
      "Skalierung Toleranztext",
      "公差文字比例",
      "Escala de texto de tolerancia",
      "Échelle du texte de tolérance",
      "Tolerans metni ölçeği"
    };

    public static readonly string[] DimtfacTip = {
      "Tolerance text scale. Dimension variable DIMTFAC",
      "Масштаб текста допусков. Размерная переменная DIMTFAC",
      "Scala testo tolleranza. Variabile di quota DIMTFAC",
      "Skalierung Toleranztext. Bemaßungsvariable DIMTFAC",
      "公差文字比例. 标注变量 DIMTFAC",
      "Escala de texto de tolerancia. Variable de cota DIMTFAC",
      "Échelle du texte de tolérance. Variable de cotation DIMTFAC",
      "Tolerans metni ölçeği. Ölçü değişkeni DIMTFAC"
    };

    public static readonly string[] Dimtfill = {
      "Text background",
      "Фон текста",
      "Sfondo testo",
      "Texthintergrund",
      "文字背景",
      "Fondo de texto",
      "Arrière-plan du texte",
      "Metin arka planı"
    };

    public static readonly string[] DimtfillTip = {
      "Text background. Dimension variable DIMTFILL",
      "Фон текста. Размерная переменная DIMTFILL",
      "Sfondo testo. Variabile di quota DIMTFILL",
      "Texthintergrund. Bemaßungsvariable DIMTFILL",
      "文字背景. 标注变量 DIMTFILL",
      "Fondo de texto. Variable de cota DIMTFILL",
      "Arrière-plan du texte. Variable de cotation DIMTFILL",
      "Metin arka planı. Ölçü değişkeni DIMTFILL"
    };

    public static readonly string[] Dimtfillclr = {
      "Text background color",
      "Цвет фона текста",
      "Colore sfondo testo",
      "Texthintergrundfarbe",
      "文字背景颜色",
      "Color de fondo de texto",
      "Couleur d'arrière-plan du texte",
      "Metin arka plan rengi"
    };

    public static readonly string[] DimtfillclrTip = {
      "Text background color. Dimension variable DIMTFILLCLR",
      "Цвет фона текста. Размерная переменная DIMTFILLCLR",
      "Colore sfondo testo. Variabile di quota DIMTFILLCLR",
      "Texthintergrundfarbe. Bemaßungsvariable DIMTFILLCLR",
      "文字背景颜色. 标注变量 DIMTFILLCLR",
      "Color de fondo de texto. Variable de cota DIMTFILLCLR",
      "Couleur d'arrière-plan du texte. Variable de cotation DIMTFILLCLR",
      "Metin arka plan rengi. Ölçü değişkeni DIMTFILLCLR"
    };

    public static readonly string[] Dimtih = {
      "Text inside horizontal",
      "Текст внутри горизонтально",
      "Testo interno orizzontale",
      "Text innen horizontal",
      "内部文字水平",
      "Texto interior horizontal",
      "Texte intérieur horizontal",
      "İç metin yatay"
    };

    public static readonly string[] DimtihTip = {
      "Text inside horizontal. Dimension variable DIMTIH",
      "Текст внутри горизонтально. Размерная переменная DIMTIH",
      "Testo interno orizzontale. Variabile di quota DIMTIH",
      "Text innen horizontal. Bemaßungsvariable DIMTIH",
      "内部文字水平. 标注变量 DIMTIH",
      "Texto interior horizontal. Variable de cota DIMTIH",
      "Texte intérieur horizontal. Variable de cotation DIMTIH",
      "İç metin yatay. Ölçü değişkeni DIMTIH"
    };

    public static readonly string[] Dimtix = {
      "Text inside extension lines",
      "Текст между выносными линиями",
      "Testo tra linee di estensione",
      "Text zwischen Hilfslinien",
      "文字在尺寸界线之间",
      "Texto entre líneas de extensión",
      "Texte entre lignes d'attache",
      "Metin uzatma çizgileri arasında"
    };

    public static readonly string[] DimtixTip = {
      "Text inside extension lines. Dimension variable DIMTIX",
      "Текст между выносными линиями. Размерная переменная DIMTIX",
      "Testo tra linee di estensione. Variabile di quota DIMTIX",
      "Text zwischen Hilfslinien. Bemaßungsvariable DIMTIX",
      "文字在尺寸界线之间. 标注变量 DIMTIX",
      "Texto entre líneas de extensión. Variable de cota DIMTIX",
      "Texte entre lignes d'attache. Variable de cotation DIMTIX",
      "Metin uzatma çizgileri arasında. Ölçü değişkeni DIMTIX"
    };

    public static readonly string[] Dimtm = {
      "Minus tolerance",
      "Нижнее отклонение",
      "Tolleranza inferiore",
      "Minustoleranz",
      "下偏差",
      "Tolerancia inferior",
      "Tolérance inférieure",
      "Alt tolerans"
    };

    public static readonly string[] DimtmTip = {
      "Minus tolerance. Dimension variable DIMTM",
      "Нижнее отклонение. Размерная переменная DIMTM",
      "Tolleranza inferiore. Variabile di quota DIMTM",
      "Minustoleranz. Bemaßungsvariable DIMTM",
      "下偏差. 标注变量 DIMTM",
      "Tolerancia inferior. Variable de cota DIMTM",
      "Tolérance inférieure. Variable de cotation DIMTM",
      "Alt tolerans. Ölçü değişkeni DIMTM"
    };

    public static readonly string[] Dimtmove = {
      "Text movement",
      "Перемещение текста",
      "Spostamento testo",
      "Textverschiebung",
      "文字移动",
      "Movimiento de texto",
      "Déplacement du texte",
      "Metin taşıma"
    };

    public static readonly string[] DimtmoveTip = {
      "Text movement. Dimension variable DIMTMOVE",
      "Перемещение текста. Размерная переменная DIMTMOVE",
      "Spostamento testo. Variabile di quota DIMTMOVE",
      "Textverschiebung. Bemaßungsvariable DIMTMOVE",
      "文字移动. 标注变量 DIMTMOVE",
      "Movimiento de texto. Variable de cota DIMTMOVE",
      "Déplacement du texte. Variable de cotation DIMTMOVE",
      "Metin taşıma. Ölçü değişkeni DIMTMOVE"
    };

    public static readonly string[] Dimtofl = {
      "Force dimension line inside",
      "Размерная линия между выносными",
      "Forza linea di quota interna",
      "Maßlinie innen erzwingen",
      "强制绘制内部尺寸线",
      "Forzar línea de cota interior",
      "Forcer la ligne de cote intérieure",
      "İç ölçü çizgisini zorla"
    };

    public static readonly string[] DimtoflTip = {
      "Force dimension line inside. Dimension variable DIMTOFL",
      "Размерная линия между выносными. Размерная переменная DIMTOFL",
      "Forza linea di quota interna. Variabile di quota DIMTOFL",
      "Maßlinie innen erzwingen. Bemaßungsvariable DIMTOFL",
      "强制绘制内部尺寸线. 标注变量 DIMTOFL",
      "Forzar línea de cota interior. Variable de cota DIMTOFL",
      "Forcer la ligne de cote intérieure. Variable de cotation DIMTOFL",
      "İç ölçü çizgisini zorla. Ölçü değişkeni DIMTOFL"
    };

    public static readonly string[] Dimtoh = {
      "Text outside horizontal",
      "Текст снаружи горизонтально",
      "Testo esterno orizzontale",
      "Text außen horizontal",
      "外部文字水平",
      "Texto exterior horizontal",
      "Texte extérieur horizontal",
      "Dış metin yatay"
    };

    public static readonly string[] DimtohTip = {
      "Text outside horizontal. Dimension variable DIMTOH",
      "Текст снаружи горизонтально. Размерная переменная DIMTOH",
      "Testo esterno orizzontale. Variabile di quota DIMTOH",
      "Text außen horizontal. Bemaßungsvariable DIMTOH",
      "外部文字水平. 标注变量 DIMTOH",
      "Texto exterior horizontal. Variable de cota DIMTOH",
      "Texte extérieur horizontal. Variable de cotation DIMTOH",
      "Dış metin yatay. Ölçü değişkeni DIMTOH"
    };

    public static readonly string[] Dimtol = {
      "Tolerances",
      "Допуски",
      "Tolleranze",
      "Toleranzen",
      "公差",
      "Tolerancias",
      "Tolérances",
      "Toleranslar"
    };

    public static readonly string[] DimtolTip = {
      "Tolerances. Dimension variable DIMTOL",
      "Допуски. Размерная переменная DIMTOL",
      "Tolleranze. Variabile di quota DIMTOL",
      "Toleranzen. Bemaßungsvariable DIMTOL",
      "公差. 标注变量 DIMTOL",
      "Tolerancias. Variable de cota DIMTOL",
      "Tolérances. Variable de cotation DIMTOL",
      "Toleranslar. Ölçü değişkeni DIMTOL"
    };

    public static readonly string[] Dimtp = {
      "Plus tolerance",
      "Верхнее отклонение",
      "Tolleranza superiore",
      "Plustoleranz",
      "上偏差",
      "Tolerancia superior",
      "Tolérance supérieure",
      "Üst tolerans"
    };

    public static readonly string[] DimtpTip = {
      "Plus tolerance. Dimension variable DIMTP",
      "Верхнее отклонение. Размерная переменная DIMTP",
      "Tolleranza superiore. Variabile di quota DIMTP",
      "Plustoleranz. Bemaßungsvariable DIMTP",
      "上偏差. 标注变量 DIMTP",
      "Tolerancia superior. Variable de cota DIMTP",
      "Tolérance supérieure. Variable de cotation DIMTP",
      "Üst tolerans. Ölçü değişkeni DIMTP"
    };

    public static readonly string[] Dimtsz = {
      "Tick size",
      "Размер засечек",
      "Dimensione tratto obliquo",
      "Schrägstrichgröße",
      "斜线大小",
      "Tamaño de trazo oblicuo",
      "Taille des traits obliques",
      "Eğik çizgi boyutu"
    };

    public static readonly string[] DimtszTip = {
      "Tick size. 0 draws arrowheads. Dimension variable DIMTSZ",
      "Размер засечек. 0 - рисуются стрелки. Размерная переменная DIMTSZ",
      "Dimensione tratto obliquo. 0 = disegna le frecce. Variabile di quota DIMTSZ",
      "Schrägstrichgröße. 0 = Pfeile zeichnen. Bemaßungsvariable DIMTSZ",
      "斜线大小. 0 绘制箭头。 标注变量 DIMTSZ",
      "Tamaño de trazo oblicuo. 0 = dibuja flechas. Variable de cota DIMTSZ",
      "Taille des traits obliques. 0 = dessine des flèches. Variable de cotation DIMTSZ",
      "Eğik çizgi boyutu. 0 = ok çizer. Ölçü değişkeni DIMTSZ"
    };

    public static readonly string[] Dimtvp = {
      "Text vertical offset",
      "Вертикальное смещение текста",
      "Spostamento verticale testo",
      "Vertikaler Textversatz",
      "文字垂直偏移",
      "Desfase vertical del texto",
      "Décalage vertical du texte",
      "Dikey metin ofseti"
    };

    public static readonly string[] DimtvpTip = {
      "Text vertical offset. Dimension variable DIMTVP",
      "Вертикальное смещение текста. Размерная переменная DIMTVP",
      "Spostamento verticale testo. Variabile di quota DIMTVP",
      "Vertikaler Textversatz. Bemaßungsvariable DIMTVP",
      "文字垂直偏移. 标注变量 DIMTVP",
      "Desfase vertical del texto. Variable de cota DIMTVP",
      "Décalage vertical du texte. Variable de cotation DIMTVP",
      "Dikey metin ofseti. Ölçü değişkeni DIMTVP"
    };

    public static readonly string[] Dimtxsty = {
      "Dimension text style",
      "Текстовый стиль размера",
      "Stile testo di quota",
      "Textstil der Bemaßung",
      "标注文字样式",
      "Estilo de texto de cota",
      "Style de texte de cote",
      "Ölçü metin stili"
    };

    public static readonly string[] DimtxstyTip = {
      "Dimension text style. Dimension variable DIMTXSTY",
      "Текстовый стиль размера. Размерная переменная DIMTXSTY",
      "Stile testo di quota. Variabile di quota DIMTXSTY",
      "Textstil der Bemaßung. Bemaßungsvariable DIMTXSTY",
      "标注文字样式. 标注变量 DIMTXSTY",
      "Estilo de texto de cota. Variable de cota DIMTXSTY",
      "Style de texte de cote. Variable de cotation DIMTXSTY",
      "Ölçü metin stili. Ölçü değişkeni DIMTXSTY"
    };

    public static readonly string[] Dimtxt = {
      "Dimension text height",
      "Высота размерного текста",
      "Altezza testo di quota",
      "Höhe des Maßtextes",
      "标注文字高度",
      "Altura de texto de cota",
      "Hauteur du texte de cote",
      "Ölçü metni yüksekliği"
    };

    public static readonly string[] DimtxtTip = {
      "Dimension text height. Dimension variable DIMTXT",
      "Высота размерного текста. Размерная переменная DIMTXT",
      "Altezza testo di quota. Variabile di quota DIMTXT",
      "Höhe des Maßtextes. Bemaßungsvariable DIMTXT",
      "标注文字高度. 标注变量 DIMTXT",
      "Altura de texto de cota. Variable de cota DIMTXT",
      "Hauteur du texte de cote. Variable de cotation DIMTXT",
      "Ölçü metni yüksekliği. Ölçü değişkeni DIMTXT"
    };

    public static readonly string[] Dimtxtdirection = {
      "Right-to-left text",
      "Текст справа налево",
      "Testo da destra a sinistra",
      "Text von rechts nach links",
      "从右到左的文字",
      "Texto de derecha a izquierda",
      "Texte de droite à gauche",
      "Sağdan sola metin"
    };

    public static readonly string[] DimtxtdirectionTip = {
      "Right-to-left text. Dimension variable DIMTXTDIRECTION",
      "Текст справа налево. Размерная переменная DIMTXTDIRECTION",
      "Testo da destra a sinistra. Variabile di quota DIMTXTDIRECTION",
      "Text von rechts nach links. Bemaßungsvariable DIMTXTDIRECTION",
      "从右到左的文字. 标注变量 DIMTXTDIRECTION",
      "Texto de derecha a izquierda. Variable de cota DIMTXTDIRECTION",
      "Texte de droite à gauche. Variable de cotation DIMTXTDIRECTION",
      "Sağdan sola metin. Ölçü değişkeni DIMTXTDIRECTION"
    };

    public static readonly string[] Dimupt = {
      "User positioned text",
      "Ручное размещение текста",
      "Testo posizionato dall'utente",
      "Benutzerpositionierter Text",
      "用户定位文字",
      "Texto situado por el usuario",
      "Texte positionné par l'utilisateur",
      "Kullanıcı konumlu metin"
    };

    public static readonly string[] DimuptTip = {
      "User positioned text. Dimension variable DIMUPT",
      "Ручное размещение текста. Размерная переменная DIMUPT",
      "Testo posizionato dall'utente. Variabile di quota DIMUPT",
      "Benutzerpositionierter Text. Bemaßungsvariable DIMUPT",
      "用户定位文字. 标注变量 DIMUPT",
      "Texto situado por el usuario. Variable de cota DIMUPT",
      "Texte positionné par l'utilisateur. Variable de cotation DIMUPT",
      "Kullanıcı konumlu metin. Ölçü değişkeni DIMUPT"
    };

    public static readonly string[] Dimzin = {
      "Zero suppression",
      "Подавление нулей",
      "Soppressione zeri",
      "Nullunterdrückung",
      "消零",
      "Supresión de ceros",
      "Suppression des zéros",
      "Sıfır gizleme"
    };

    public static readonly string[] DimzinTip = {
      "Zero suppression. Dimension variable DIMZIN",
      "Подавление нулей. Размерная переменная DIMZIN",
      "Soppressione zeri. Variabile di quota DIMZIN",
      "Nullunterdrückung. Bemaßungsvariable DIMZIN",
      "消零. 标注变量 DIMZIN",
      "Supresión de ceros. Variable de cota DIMZIN",
      "Suppression des zéros. Variable de cotation DIMZIN",
      "Sıfır gizleme. Ölçü değişkeni DIMZIN"
    };

    public static readonly string[] ContentType = {
      "Content type",
      "Тип содержимого",
      "Tipo di contenuto",
      "Inhaltstyp",
      "内容类型",
      "Tipo de contenido",
      "Type de contenu",
      "İçerik türü"
    };

    public static readonly string[] ContentTypeTip = {
      "MText, block or none. Text properties are editable only for MText content, block properties only for block content",
      "Мтекст, блок или нет. Свойства текста доступны только для содержимого Мтекст, свойства блока - только для блока",
      "Testo multilinea, blocco o nessuno. Le proprietà del testo sono modificabili solo per il contenuto testo, quelle del blocco solo per il blocco",
      "MText, Block oder keiner. Texteigenschaften nur bei MText-Inhalt, Blockeigenschaften nur bei Blockinhalt bearbeitbar",
      "多行文字、块或无。文字特性仅对多行文字内容可编辑，块特性仅对块内容可编辑",
      "Texto de líneas múltiples, bloque o ninguno. Las propiedades de texto solo se editan con contenido de texto, las de bloque solo con bloque",
      "Texte multiligne, bloc ou aucun. Les propriétés du texte ne sont modifiables que pour un contenu texte, celles du bloc que pour un bloc",
      "Çok satırlı metin, blok veya yok. Metin özellikleri yalnızca metin içeriğinde, blok özellikleri yalnızca blok içeriğinde düzenlenebilir"
    };

    public static readonly string[] LeaderLineType = {
      "Leader type",
      "Тип выноски",
      "Tipo di direttrice",
      "Führungstyp",
      "引线类型",
      "Tipo de directriz",
      "Type de ligne de repère",
      "Kılavuz türü"
    };

    public static readonly string[] LeaderLineTypeTip = {
      "Straight, spline or invisible",
      "Прямая, сплайн или невидимая",
      "Retta, spline o invisibile",
      "Gerade, Spline oder unsichtbar",
      "直线、样条曲线或不可见",
      "Recta, spline o invisible",
      "Droite, spline ou invisible",
      "Düz, spline veya görünmez"
    };

    public static readonly string[] LeaderLineColor = {
      "Leader color",
      "Выноска: цвет",
      "Direttrice: colore",
      "Führungslinie: Farbe",
      "引线颜色",
      "Directriz: color",
      "Ligne de repère : couleur",
      "Kılavuz: renk"
    };

    public static readonly string[] LeaderLineWeight = {
      "Leader lineweight",
      "Выноска: вес линий",
      "Direttrice: spessore",
      "Führungslinie: Linienstärke",
      "引线线宽",
      "Directriz: grosor de línea",
      "Ligne de repère : épaisseur",
      "Kılavuz: çizgi kalınlığı"
    };

    public static readonly string[] LeaderLineTypeId = {
      "Leader linetype",
      "Выноска: тип линий",
      "Direttrice: tipo di linea",
      "Führungslinie: Linientyp",
      "引线线型",
      "Directriz: tipo de línea",
      "Ligne de repère : type de ligne",
      "Kılavuz: çizgi tipi"
    };

    public static readonly string[] ArrowSymbolId = {
      "Arrowhead",
      "Стрелка",
      "Freccia",
      "Pfeilspitze",
      "箭头",
      "Punta de flecha",
      "Pointe de flèche",
      "Ok ucu"
    };

    public static readonly string[] ArrowSymbolIdTip = {
      "Arrowhead block name. Empty is closed filled",
      "Имя блока стрелки. Пусто - закрашенная замкнутая",
      "Nome del blocco freccia. Vuoto = chiusa piena",
      "Name des Pfeilblocks. Leer = geschlossen gefüllt",
      "箭头块名称。空为实心闭合",
      "Nombre del bloque de flecha. Vacío = cerrada rellena",
      "Nom du bloc de flèche. Vide = pleine fermée",
      "Ok bloğu adı. Boş = kapalı dolu"
    };

    public static readonly string[] ArrowSize = {
      "Arrow size",
      "Размер стрелки",
      "Dimensione freccia",
      "Pfeilgröße",
      "箭头大小",
      "Tamaño de flecha",
      "Taille de flèche",
      "Ok boyutu"
    };

    public static readonly string[] BreakSize = {
      "Break size",
      "Размер разрыва",
      "Dimensione interruzione",
      "Unterbrechungsgröße",
      "打断大小",
      "Tamaño de corte",
      "Taille de coupure",
      "Kesme boyutu"
    };

    public static readonly string[] BreakSizeTip = {
      "Gap size when the leader is broken by other objects",
      "Размер разрыва выноски при пересечении с другими объектами",
      "Dimensione dell'interruzione della direttrice con altri oggetti",
      "Größe der Unterbrechung der Führungslinie an anderen Objekten",
      "引线被其他对象打断时的间隙大小",
      "Tamaño del corte de la directriz con otros objetos",
      "Taille de la coupure de la ligne de repère par d'autres objets",
      "Kılavuz diğer nesnelerle kesildiğinde boşluk boyutu"
    };

    public static readonly string[] MaxLeaderSegmentsPoints = {
      "Max leader points",
      "Макс. точек выноски",
      "Punti max direttrice",
      "Max. Führungspunkte",
      "最大引线点数",
      "Puntos máx. de directriz",
      "Points max. de ligne de repère",
      "Maks. kılavuz noktası"
    };

    public static readonly string[] MaxLeaderSegmentsPointsTip = {
      "Maximum number of leader points (2..100)",
      "Максимальное число точек выноски (2..100)",
      "Numero massimo di punti della direttrice (2..100)",
      "Maximale Anzahl der Führungspunkte (2..100)",
      "引线点的最大数目 (2..100)",
      "Número máximo de puntos de directriz (2..100)",
      "Nombre maximal de points de ligne de repère (2..100)",
      "En fazla kılavuz noktası sayısı (2..100)"
    };

    public static readonly string[] EnableLanding = {
      "Landing",
      "Полка",
      "Approdo",
      "Anschluss",
      "基线",
      "Aterrizaje",
      "Palier",
      "İniş"
    };

    public static readonly string[] EnableLandingTip = {
      "The leader is connected to content through a horizontal landing",
      "Выноска присоединяется к содержимому через горизонтальную полку",
      "La direttrice si collega al contenuto tramite un approdo orizzontale",
      "Die Führungslinie ist über einen horizontalen Anschluss mit dem Inhalt verbunden",
      "引线通过水平基线连接到内容",
      "La directriz se une al contenido mediante un aterrizaje horizontal",
      "La ligne de repère est reliée au contenu par un palier horizontal",
      "Kılavuz içeriğe yatay iniş çizgisiyle bağlanır"
    };

    public static readonly string[] EnableDogleg = {
      "Landing line",
      "Линия полки",
      "Linea di approdo",
      "Anschlusslinie",
      "基线线段",
      "Línea de aterrizaje",
      "Ligne de palier",
      "İniş çizgisi"
    };

    public static readonly string[] EnableDoglegTip = {
      "Draw the landing line of the specified length",
      "Рисовать линию полки заданной длины",
      "Disegna la linea di approdo della lunghezza indicata",
      "Anschlusslinie mit angegebener Länge zeichnen",
      "绘制指定长度的基线",
      "Dibujar la línea de aterrizaje con la longitud indicada",
      "Dessiner la ligne de palier de la longueur indiquée",
      "Belirtilen uzunlukta iniş çizgisi çiz"
    };

    public static readonly string[] DoglegLength = {
      "Landing length",
      "Длина полки",
      "Lunghezza approdo",
      "Anschlusslänge",
      "基线长度",
      "Longitud de aterrizaje",
      "Longueur du palier",
      "İniş uzunluğu"
    };

    public static readonly string[] LandingGap = {
      "Landing gap",
      "Отступ от полки",
      "Distanza approdo",
      "Anschlussabstand",
      "基线间隙",
      "Separación de aterrizaje",
      "Écart du palier",
      "İniş boşluğu"
    };

    public static readonly string[] LandingGapTip = {
      "Gap between the landing and the text",
      "Расстояние между полкой и текстом",
      "Distanza tra approdo e testo",
      "Abstand zwischen Anschluss und Text",
      "基线与文字之间的距离",
      "Distancia entre aterrizaje y texto",
      "Distance entre le palier et le texte",
      "İniş ile metin arasındaki boşluk"
    };

    public static readonly string[] TextStyleId = {
      "Text style",
      "Текстовый стиль",
      "Stile di testo",
      "Textstil",
      "文字样式",
      "Estilo de texto",
      "Style de texte",
      "Metin stili"
    };

    public static readonly string[] TextColor = {
      "Text color",
      "Цвет текста",
      "Colore testo",
      "Textfarbe",
      "文字颜色",
      "Color de texto",
      "Couleur du texte",
      "Metin rengi"
    };

    public static readonly string[] EnableFrameText = {
      "Text frame",
      "Рамка текста",
      "Cornice testo",
      "Textrahmen",
      "文字边框",
      "Marco de texto",
      "Cadre du texte",
      "Metin çerçevesi"
    };

    public static readonly string[] TextAngleType = {
      "Text angle",
      "Угол текста",
      "Angolo testo",
      "Textwinkel",
      "文字角度",
      "Ángulo de texto",
      "Angle du texte",
      "Metin açısı"
    };

    public static readonly string[] TextAngleTypeTip = {
      "Text rotation relative to the leader",
      "Поворот текста относительно выноски",
      "Rotazione del testo rispetto alla direttrice",
      "Textdrehung relativ zur Führungslinie",
      "文字相对于引线的旋转",
      "Rotación del texto respecto a la directriz",
      "Rotation du texte par rapport à la ligne de repère",
      "Kılavuza göre metin dönüşü"
    };

    public static readonly string[] TextAlignmentType = {
      "Text alignment",
      "Выравнивание текста",
      "Allineamento testo",
      "Textausrichtung",
      "文字对齐",
      "Alineación de texto",
      "Alignement du texte",
      "Metin hizalama"
    };

    public static readonly string[] TextAlignAlwaysLeft = {
      "Always left justify",
      "Всегда выравнивать влево",
      "Giustifica sempre a sinistra",
      "Immer linksbündig",
      "始终左对正",
      "Justificar siempre a la izquierda",
      "Toujours justifier à gauche",
      "Her zaman sola yasla"
    };

    public static readonly string[] TextAttachmentDirection = {
      "Text attachment direction",
      "Направление присоединения текста",
      "Direzione collegamento testo",
      "Textanbindungsrichtung",
      "文字附着方向",
      "Dirección de enlace de texto",
      "Direction d'attache du texte",
      "Metin bağlantı yönü"
    };

    public static readonly string[] TextAttachmentDirectionTip = {
      "Horizontal or vertical attachment of the leader to the text",
      "Горизонтальное или вертикальное присоединение выноски к тексту",
      "Collegamento orizzontale o verticale della direttrice al testo",
      "Horizontale oder vertikale Anbindung der Führungslinie an den Text",
      "引线与文字的水平或垂直附着",
      "Enlace horizontal o vertical de la directriz al texto",
      "Attache horizontale ou verticale de la ligne de repère au texte",
      "Kılavuzun metne yatay veya dikey bağlantısı"
    };

    public static readonly string[] TextAttachmentType = {
      "Text attachment",
      "Присоединение текста",
      "Collegamento testo",
      "Textanbindung",
      "文字附着",
      "Enlace de texto",
      "Attache du texte",
      "Metin bağlantısı"
    };

    public static readonly string[] TextAttachmentTypeTip = {
      "Point of the text where the leader is attached",
      "Точка текста, к которой присоединяется выноска",
      "Punto del testo a cui si collega la direttrice",
      "Punkt des Textes, an dem die Führungslinie angebunden ist",
      "引线附着在文字上的位置",
      "Punto del texto donde se une la directriz",
      "Point du texte où s'attache la ligne de repère",
      "Kılavuzun metne bağlandığı nokta"
    };

    public static readonly string[] ExtendLeaderToText = {
      "Extend leader to text",
      "Продлить выноску до текста",
      "Estendi direttrice al testo",
      "Führung bis zum Text verlängern",
      "将引线延伸至文字",
      "Extender directriz al texto",
      "Prolonger la ligne de repère jusqu'au texte",
      "Kılavuzu metne uzat"
    };

    public static readonly string[] BlockId = {
      "Block",
      "Блок",
      "Blocco",
      "Block",
      "块",
      "Bloque",
      "Bloc",
      "Blok"
    };

    public static readonly string[] BlockIdTip = {
      "Block used as leader content",
      "Блок, используемый как содержимое выноски",
      "Blocco usato come contenuto della direttrice",
      "Als Führungsinhalt verwendeter Block",
      "用作引线内容的块",
      "Bloque usado como contenido de la directriz",
      "Bloc utilisé comme contenu de la ligne de repère",
      "Kılavuz içeriği olarak kullanılan blok"
    };

    public static readonly string[] BlockColor = {
      "Block color",
      "Цвет блока",
      "Colore blocco",
      "Blockfarbe",
      "块颜色",
      "Color de bloque",
      "Couleur du bloc",
      "Blok rengi"
    };

    public static readonly string[] BlockConnectionType = {
      "Block connection",
      "Присоединение блока",
      "Collegamento blocco",
      "Blockanbindung",
      "块连接",
      "Conexión de bloque",
      "Connexion du bloc",
      "Blok bağlantısı"
    };

    public static readonly string[] BlockConnectionTypeTip = {
      "The leader is attached to the block extents or to the insertion point",
      "Выноска присоединяется к габаритам блока или к точке вставки",
      "La direttrice si collega all'estensione del blocco o al punto di inserimento",
      "Die Führung wird an die Blockgrenzen oder den Einfügepunkt angebunden",
      "引线附着到块范围或插入点",
      "La directriz se une a la extensión del bloque o al punto de inserción",
      "La ligne de repère s'attache à l'étendue du bloc ou au point d'insertion",
      "Kılavuz blok sınırlarına veya ekleme noktasına bağlanır"
    };

    public static readonly string[] EnableBlockScale = {
      "Use block scale",
      "Масштаб блока включен",
      "Usa scala blocco",
      "Blockskalierung verwenden",
      "使用块比例",
      "Usar escala de bloque",
      "Utiliser l'échelle du bloc",
      "Blok ölçeğini kullan"
    };

    public static readonly string[] BlockScale = {
      "Block scale",
      "Масштаб блока",
      "Scala blocco",
      "Blockskalierung",
      "块比例",
      "Escala de bloque",
      "Échelle du bloc",
      "Blok ölçeği"
    };

    public static readonly string[] EnableBlockRotation = {
      "Use block rotation",
      "Поворот блока включен",
      "Usa rotazione blocco",
      "Blockdrehung verwenden",
      "使用块旋转",
      "Usar rotación de bloque",
      "Utiliser la rotation du bloc",
      "Blok dönüşünü kullan"
    };

    public static readonly string[] BlockRotation = {
      "Block rotation",
      "Поворот блока",
      "Rotazione blocco",
      "Blockdrehung",
      "块旋转",
      "Rotación de bloque",
      "Rotation du bloc",
      "Blok dönüşü"
    };

    public static readonly string[] FlowDirection = {
      "Table direction",
      "Направление таблицы",
      "Direzione tabella",
      "Tabellenrichtung",
      "表格方向",
      "Dirección de tabla",
      "Direction du tableau",
      "Tablo yönü"
    };

    public static readonly string[] FlowDirectionTip = {
      "Rows go down or up from the title",
      "Строки идут вниз или вверх от заголовка",
      "Le righe vanno in basso o in alto dal titolo",
      "Zeilen verlaufen vom Titel nach unten oder oben",
      "行从标题向下或向上排列",
      "Las filas van hacia abajo o arriba desde el título",
      "Les lignes vont vers le bas ou le haut depuis le titre",
      "Satırlar başlıktan aşağı veya yukarı gider"
    };

    public static readonly string[] HorizontalCellMargin = {
      "Horizontal cell margin",
      "Отступ в ячейках по горизонтали",
      "Margine orizzontale cella",
      "Horizontaler Zellenrand",
      "水平单元边距",
      "Margen horizontal de celda",
      "Marge horizontale de cellule",
      "Yatay hücre kenar boşluğu"
    };

    public static readonly string[] VerticalCellMargin = {
      "Vertical cell margin",
      "Отступ в ячейках по вертикали",
      "Margine verticale cella",
      "Vertikaler Zellenrand",
      "垂直单元边距",
      "Margen vertical de celda",
      "Marge verticale de cellule",
      "Dikey hücre kenar boşluğu"
    };

    public static readonly string[] IsTitleSuppressed = {
      "No title",
      "Без заголовка",
      "Senza titolo",
      "Ohne Titel",
      "无标题",
      "Sin título",
      "Sans titre",
      "Başlıksız"
    };

    public static readonly string[] IsTitleSuppressedTip = {
      "Tables of this style have no title row",
      "Таблицы этого стиля без строки заголовка",
      "Le tabelle di questo stile non hanno la riga del titolo",
      "Tabellen dieses Stils haben keine Titelzeile",
      "此样式的表格没有标题行",
      "Las tablas de este estilo no tienen fila de título",
      "Les tableaux de ce style n'ont pas de ligne de titre",
      "Bu stildeki tabloların başlık satırı yoktur"
    };

    public static readonly string[] IsHeaderSuppressed = {
      "No header",
      "Без шапки",
      "Senza intestazione",
      "Ohne Kopfzeile",
      "无表头",
      "Sin encabezado",
      "Sans en-tête",
      "Üst bilgisiz"
    };

    public static readonly string[] IsHeaderSuppressedTip = {
      "Tables of this style have no column header row",
      "Таблицы этого стиля без строки шапки столбцов",
      "Le tabelle di questo stile non hanno la riga di intestazione",
      "Tabellen dieses Stils haben keine Spaltenkopfzeile",
      "此样式的表格没有列标题行",
      "Las tablas de este estilo no tienen fila de encabezado",
      "Les tableaux de ce style n'ont pas de ligne d'en-tête",
      "Bu stildeki tabloların sütun üst bilgi satırı yoktur"
    };

    public static readonly string[] CellStyles = {
      "Cell styles",
      "Стили ячеек",
      "Stili di cella",
      "Zellenstile",
      "单元样式",
      "Estilos de celda",
      "Styles de cellule",
      "Hücre stilleri"
    };

    public static readonly string[] CellStylesTip = {
      "Cell styles of the table style. Read only, cell styles are edited separately",
      "Стили ячеек табличного стиля. Только чтение, стили ячеек редактируются отдельно",
      "Stili di cella dello stile tabella. Sola lettura, gli stili di cella si modificano separatamente",
      "Zellenstile des Tabellenstils. Schreibgeschützt, Zellenstile werden separat bearbeitet",
      "表格样式的单元样式。只读，单元样式单独编辑",
      "Estilos de celda del estilo de tabla. Solo lectura, los estilos de celda se editan por separado",
      "Styles de cellule du style de tableau. Lecture seule, les styles de cellule se modifient séparément",
      "Tablo stilinin hücre stilleri. Salt okunur, hücre stilleri ayrı düzenlenir"
    };

    public static readonly string[] CellStyle = {
      "Cell style",
      "Стиль ячеек",
      "Stile di cella",
      "Zellenstil",
      "单元样式",
      "Estilo de celda",
      "Style de cellule",
      "Hücre stili"
    };

    public static readonly string[] CellStyleTip = {
      "Cell style name: _TITLE, _HEADER, _DATA or user style",
      "Имя стиля ячеек: _TITLE, _HEADER, _DATA или пользовательский",
      "Nome dello stile di cella: _TITLE, _HEADER, _DATA o personalizzato",
      "Name des Zellenstils: _TITLE, _HEADER, _DATA oder benutzerdefiniert",
      "单元样式名称：_TITLE、_HEADER、_DATA 或用户样式",
      "Nombre del estilo de celda: _TITLE, _HEADER, _DATA o de usuario",
      "Nom du style de cellule : _TITLE, _HEADER, _DATA ou personnalisé",
      "Hücre stili adı: _TITLE, _HEADER, _DATA veya kullanıcı stili"
    };

    public static readonly string[] TextStyle = {
      "Text style",
      "Текстовый стиль",
      "Stile di testo",
      "Textstil",
      "文字样式",
      "Estilo de texto",
      "Style de texte",
      "Metin stili"
    };

    public static readonly string[] MarginTop = {
      "Top margin",
      "Отступ сверху",
      "Margine superiore",
      "Oberer Rand",
      "上边距",
      "Margen superior",
      "Marge supérieure",
      "Üst kenar boşluğu"
    };

    public static readonly string[] MarginLeft = {
      "Left margin",
      "Отступ слева",
      "Margine sinistro",
      "Linker Rand",
      "左边距",
      "Margen izquierdo",
      "Marge gauche",
      "Sol kenar boşluğu"
    };

    public static readonly string[] MarginBottom = {
      "Bottom margin",
      "Отступ снизу",
      "Margine inferiore",
      "Unterer Rand",
      "下边距",
      "Margen inferior",
      "Marge inférieure",
      "Alt kenar boşluğu"
    };

    public static readonly string[] MarginRight = {
      "Right margin",
      "Отступ справа",
      "Margine destro",
      "Rechter Rand",
      "右边距",
      "Margen derecho",
      "Marge droite",
      "Sağ kenar boşluğu"
    };

    public static readonly string[] CellClass = {
      "Cell class",
      "Класс ячеек",
      "Classe di cella",
      "Zellenklasse",
      "单元类别",
      "Clase de celda",
      "Classe de cellule",
      "Hücre sınıfı"
    };

    public static readonly string[] CellClassTip = {
      "Label (title, header) or data cells",
      "Ячейки-метки (заголовок, шапка) или ячейки данных",
      "Celle etichetta (titolo, intestazione) o dati",
      "Beschriftungszellen (Titel, Kopf) oder Datenzellen",
      "标签单元（标题、表头）或数据单元",
      "Celdas de etiqueta (título, encabezado) o de datos",
      "Cellules d'étiquette (titre, en-tête) ou de données",
      "Etiket (başlık, üst bilgi) veya veri hücreleri"
    };

    public static readonly string[] CellAlignment = {
      "Alignment",
      "Выравнивание",
      "Allineamento",
      "Ausrichtung",
      "对齐",
      "Alineación",
      "Alignement",
      "Hizalama"
    };

    public static readonly string[] CellAlignmentTip = {
      "Text alignment in cells. Only for the standard cell styles Title, Header, Data",
      "Выравнивание текста в ячейках. Только для стандартных стилей ячеек Заголовок, Шапка, Данные",
      "Allineamento del testo nelle celle. Solo per gli stili di cella standard Titolo, Intestazione, Dati",
      "Textausrichtung in Zellen. Nur für die Standardzellenstile Titel, Kopf, Daten",
      "单元格中文字的对齐方式。仅用于标准单元样式 标题、表头、数据",
      "Alineación del texto en las celdas. Solo para los estilos de celda estándar Título, Encabezado, Datos",
      "Alignement du texte dans les cellules. Uniquement pour les styles de cellule standard Titre, En-tête, Données",
      "Hücrelerde metin hizalaması. Yalnızca standart hücre stilleri Başlık, Üst bilgi, Veri için"
    };

    public static readonly string[] CellTextColor = {
      "Text color",
      "Цвет текста",
      "Colore testo",
      "Textfarbe",
      "文字颜色",
      "Color del texto",
      "Couleur du texte",
      "Metin rengi"
    };

    public static readonly string[] CellTextColorTip = {
      "Text color in cells. Only for the standard cell styles Title, Header, Data",
      "Цвет текста в ячейках. Только для стандартных стилей ячеек Заголовок, Шапка, Данные",
      "Colore del testo nelle celle. Solo per gli stili di cella standard Titolo, Intestazione, Dati",
      "Textfarbe in Zellen. Nur für die Standardzellenstile Titel, Kopf, Daten",
      "单元格中文字的颜色。仅用于标准单元样式 标题、表头、数据",
      "Color del texto en las celdas. Solo para los estilos de celda estándar Título, Encabezado, Datos",
      "Couleur du texte dans les cellules. Uniquement pour les styles de cellule standard Titre, En-tête, Données",
      "Hücrelerde metin rengi. Yalnızca standart hücre stilleri Başlık, Üst bilgi, Veri için"
    };

    public static readonly string[] CellFillNone = {
      "No fill",
      "Без заливки",
      "Nessun riempimento",
      "Keine Füllung",
      "无填充",
      "Sin relleno",
      "Sans remplissage",
      "Dolgu yok"
    };

    public static readonly string[] CellFillNoneTip = {
      "Cells without background fill. Only for the standard cell styles Title, Header, Data",
      "Ячейки без заливки фона. Только для стандартных стилей ячеек Заголовок, Шапка, Данные",
      "Celle senza riempimento dello sfondo. Solo per gli stili di cella standard Titolo, Intestazione, Dati",
      "Zellen ohne Hintergrundfüllung. Nur für die Standardzellenstile Titel, Kopf, Daten",
      "单元格无背景填充。仅用于标准单元样式 标题、表头、数据",
      "Celdas sin relleno de fondo. Solo para los estilos de celda estándar Título, Encabezado, Datos",
      "Cellules sans remplissage de fond. Uniquement pour les styles de cellule standard Titre, En-tête, Données",
      "Arka plan dolgusu olmayan hücreler. Yalnızca standart hücre stilleri Başlık, Üst bilgi, Veri için"
    };

    public static readonly string[] CellFillColor = {
      "Fill color",
      "Цвет заливки",
      "Colore di riempimento",
      "Füllfarbe",
      "填充颜色",
      "Color de relleno",
      "Couleur de remplissage",
      "Dolgu rengi"
    };

    public static readonly string[] CellFillColorTip = {
      "Background fill color of cells, used if 'No fill' is off. Only for the standard cell styles Title, Header, Data",
      "Цвет заливки фона ячеек, если выключено 'Без заливки'. Только для стандартных стилей ячеек Заголовок, Шапка, Данные",
      "Colore di riempimento dello sfondo delle celle, se 'Nessun riempimento' è disattivato. Solo per gli stili di cella standard Titolo, Intestazione, Dati",
      "Hintergrundfüllfarbe der Zellen, wenn 'Keine Füllung' aus ist. Nur für die Standardzellenstile Titel, Kopf, Daten",
      "单元格背景填充颜色（未启用“无填充”时）。仅用于标准单元样式 标题、表头、数据",
      "Color de relleno de fondo de las celdas, si 'Sin relleno' está desactivado. Solo para los estilos de celda estándar Título, Encabezado, Datos",
      "Couleur de remplissage du fond des cellules, si 'Sans remplissage' est désactivé. Uniquement pour les styles de cellule standard Titre, En-tête, Données",
      "'Dolgu yok' kapalıysa hücrelerin arka plan dolgu rengi. Yalnızca standart hücre stilleri Başlık, Üst bilgi, Veri için"
    };

    public static readonly string[] Filled = {
      "Fill",
      "Заливка",
      "Riempimento",
      "Füllung",
      "填充",
      "Relleno",
      "Remplissage",
      "Dolgu"
    };

    public static readonly string[] FillColor = {
      "Fill color",
      "Цвет заливки",
      "Colore riempimento",
      "Füllfarbe",
      "填充颜色",
      "Color de relleno",
      "Couleur de remplissage",
      "Dolgu rengi"
    };

    public static readonly string[] ShowMiters = {
      "Show joints",
      "Показывать стыки",
      "Mostra giunti",
      "Verbindungen anzeigen",
      "显示连接",
      "Mostrar juntas",
      "Afficher les joints",
      "Birleşimleri göster"
    };

    public static readonly string[] ShowMitersTip = {
      "Draw lines at the vertices of the multiline",
      "Рисовать линии в вершинах мультилинии",
      "Disegna linee ai vertici della multilinea",
      "Linien an den Scheitelpunkten der Multilinie zeichnen",
      "在多线顶点处绘制直线",
      "Dibujar líneas en los vértices de la multilínea",
      "Dessiner des lignes aux sommets de la multiligne",
      "Çoklu çizgi köşelerinde çizgi çiz"
    };

    public static readonly string[] StartSquareCap = {
      "Start: line cap",
      "Начало: торцевая линия",
      "Inizio: chiusura a linea",
      "Anfang: Linienabschluss",
      "起点直线封口",
      "Inicio: remate de línea",
      "Début : extrémité droite",
      "Başlangıç: çizgi kapak"
    };

    public static readonly string[] StartRoundCap = {
      "Start: outer arc",
      "Начало: внешняя дуга",
      "Inizio: arco esterno",
      "Anfang: äußerer Bogen",
      "起点外弧",
      "Inicio: arco exterior",
      "Début : arc extérieur",
      "Başlangıç: dış yay"
    };

    public static readonly string[] StartInnerArcs = {
      "Start: inner arcs",
      "Начало: внутренние дуги",
      "Inizio: archi interni",
      "Anfang: innere Bögen",
      "起点内弧",
      "Inicio: arcos interiores",
      "Début : arcs intérieurs",
      "Başlangıç: iç yaylar"
    };

    public static readonly string[] StartAngle = {
      "Start: angle",
      "Начало: угол",
      "Inizio: angolo",
      "Anfang: Winkel",
      "起点角度",
      "Inicio: ángulo",
      "Début : angle",
      "Başlangıç: açı"
    };

    public static readonly string[] StartAngleTip = {
      "10°..170°",
      "10°..170°",
      "10°..170°",
      "10°..170°",
      "10°..170°",
      "10°..170°",
      "10°..170°",
      "10°..170°"
    };

    public static readonly string[] EndSquareCap = {
      "End: line cap",
      "Конец: торцевая линия",
      "Fine: chiusura a linea",
      "Ende: Linienabschluss",
      "端点直线封口",
      "Final: remate de línea",
      "Fin : extrémité droite",
      "Bitiş: çizgi kapak"
    };

    public static readonly string[] EndRoundCap = {
      "End: outer arc",
      "Конец: внешняя дуга",
      "Fine: arco esterno",
      "Ende: äußerer Bogen",
      "端点外弧",
      "Final: arco exterior",
      "Fin : arc extérieur",
      "Bitiş: dış yay"
    };

    public static readonly string[] EndInnerArcs = {
      "End: inner arcs",
      "Конец: внутренние дуги",
      "Fine: archi interni",
      "Ende: innere Bögen",
      "端点内弧",
      "Final: arcos interiores",
      "Fin : arcs intérieurs",
      "Bitiş: iç yaylar"
    };

    public static readonly string[] EndAngle = {
      "End: angle",
      "Конец: угол",
      "Fine: angolo",
      "Ende: Winkel",
      "端点角度",
      "Final: ángulo",
      "Fin : angle",
      "Bitiş: açı"
    };

    public static readonly string[] EndAngleTip = {
      "10°..170°",
      "10°..170°",
      "10°..170°",
      "10°..170°",
      "10°..170°",
      "10°..170°",
      "10°..170°",
      "10°..170°"
    };

    public static readonly string[] Elements = {
      "Elements",
      "Элементы",
      "Elementi",
      "Elemente",
      "元素",
      "Elementos",
      "Éléments",
      "Öğeler"
    };

    public static readonly string[] ElementsTip = {
      "Lines of the multiline: offset, color, linetype. Cannot be changed if the style is used in the drawing",
      "Линии мультилинии: смещение, цвет, тип линий. Нельзя изменить, если стиль используется в чертеже",
      "Linee della multilinea: offset, colore, tipo di linea. Non modificabili se lo stile è usato nel disegno",
      "Linien der Multilinie: Versatz, Farbe, Linientyp. Nicht änderbar, wenn der Stil in der Zeichnung verwendet wird",
      "多线的直线：偏移、颜色、线型。如果样式已在图形中使用则无法更改",
      "Líneas de la multilínea: desfase, color, tipo de línea. No se pueden cambiar si el estilo se usa en el dibujo",
      "Lignes de la multiligne : décalage, couleur, type de ligne. Non modifiables si le style est utilisé dans le dessin",
      "Çoklu çizginin çizgileri: ofset, renk, çizgi tipi. Stil çizimde kullanılıyorsa değiştirilemez"
    };

    public static readonly string[] VisualStyleType = {
      "Visual style type",
      "Тип визуального стиля",
      "Tipo di stile di visualizzazione",
      "Typ des visuellen Stils",
      "视觉样式类型",
      "Tipo de estilo visual",
      "Type de style visuel",
      "Görsel stil türü"
    };

    public static readonly string[] VisualStyleTypeTip = {
      "Predefined type. Only Custom styles can be renamed",
      "Предопределенный тип. Переименовывать можно только пользовательские стили",
      "Tipo predefinito. Solo gli stili personalizzati possono essere rinominati",
      "Vordefinierter Typ. Nur benutzerdefinierte Stile können umbenannt werden",
      "预定义类型。只有自定义样式可以重命名",
      "Tipo predefinido. Solo los estilos personalizados se pueden renombrar",
      "Type prédéfini. Seuls les styles personnalisés peuvent être renommés",
      "Önceden tanımlı tür. Yalnızca özel stiller yeniden adlandırılabilir"
    };

    public static readonly string[] InternalUseOnly = {
      "Internal use only",
      "Только для внутреннего использования",
      "Solo uso interno",
      "Nur interne Verwendung",
      "仅限内部使用",
      "Solo uso interno",
      "Usage interne uniquement",
      "Yalnızca dahili kullanım"
    };

    public static readonly string[] InternalUseOnlyTip = {
      "System style that is not shown in the visual style manager. Read only",
      "Системный стиль, не показываемый в диспетчере визуальных стилей. Только чтение",
      "Stile di sistema non visualizzato nel gestore. Sola lettura",
      "Systemstil, der im Stil-Manager nicht angezeigt wird. Schreibgeschützt",
      "未在视觉样式管理器中显示的系统样式。只读",
      "Estilo del sistema que no se muestra en el administrador. Solo lectura",
      "Style système non affiché dans le gestionnaire. Lecture seule",
      "Görsel stil yöneticisinde gösterilmeyen sistem stili. Salt okunur"
    };

    public static readonly string[] FaceLightingModel = {
      "Face style",
      "Стиль граней",
      "Stile facce",
      "Flächenstil",
      "面样式",
      "Estilo de caras",
      "Style des faces",
      "Yüz stili"
    };

    public static readonly string[] FaceLightingModelTip = {
      "0 invisible, 1 constant, 2 Phong (realistic), 3 Gooch",
      "0 невидимые, 1 постоянный, 2 Фонг (реалистичный), 3 Гуч",
      "0 invisibile, 1 costante, 2 Phong (realistico), 3 Gooch",
      "0 unsichtbar, 1 konstant, 2 Phong (realistisch), 3 Gooch",
      "0 不可见，1 恒定，2 Phong（真实），3 Gooch",
      "0 invisible, 1 constante, 2 Phong (realista), 3 Gooch",
      "0 invisible, 1 constant, 2 Phong (réaliste), 3 Gooch",
      "0 görünmez, 1 sabit, 2 Phong (gerçekçi), 3 Gooch"
    };

    public static readonly string[] FaceLightingQuality = {
      "Lighting quality",
      "Качество освещения",
      "Qualità illuminazione",
      "Beleuchtungsqualität",
      "光源质量",
      "Calidad de iluminación",
      "Qualité de l'éclairage",
      "Aydınlatma kalitesi"
    };

    public static readonly string[] FaceLightingQualityTip = {
      "0 none, 1 faceted, 2 smooth, 3 per pixel",
      "0 нет, 1 фасеточное, 2 гладкое, 3 попиксельное",
      "0 nessuna, 1 sfaccettata, 2 uniforme, 3 per pixel",
      "0 keine, 1 facettiert, 2 glatt, 3 pro Pixel",
      "0 无，1 镶嵌面，2 平滑，3 逐像素",
      "0 ninguna, 1 facetada, 2 suave, 3 por píxel",
      "0 aucune, 1 à facettes, 2 lisse, 3 par pixel",
      "0 yok, 1 yüzeyli, 2 düzgün, 3 piksel başına"
    };

    public static readonly string[] FaceColorMode = {
      "Face color mode",
      "Режим цвета граней",
      "Modalità colore facce",
      "Flächenfarbmodus",
      "面颜色模式",
      "Modo de color de caras",
      "Mode de couleur des faces",
      "Yüz rengi modu"
    };

    public static readonly string[] FaceColorModeTip = {
      "0 no color, 1 object color, 2 background, 3 monochrome, 4 tint, 5 desaturate",
      "0 без цвета, 1 цвет объекта, 2 фон, 3 монохромный, 4 оттенок, 5 обесцвечивание",
      "0 nessun colore, 1 colore oggetto, 2 sfondo, 3 monocromatico, 4 tinta, 5 desaturazione",
      "0 keine Farbe, 1 Objektfarbe, 2 Hintergrund, 3 monochrom, 4 Tönung, 5 entsättigen",
      "0 无颜色，1 对象颜色，2 背景，3 单色，4 染色，5 降饱和度",
      "0 sin color, 1 color del objeto, 2 fondo, 3 monocromo, 4 matiz, 5 desaturar",
      "0 sans couleur, 1 couleur de l'objet, 2 arrière-plan, 3 monochrome, 4 teinte, 5 désaturation",
      "0 renksiz, 1 nesne rengi, 2 arka plan, 3 tek renk, 4 ton, 5 doygunluğu azalt"
    };

    public static readonly string[] FaceOpacityOn = {
      "Face opacity on",
      "Прозрачность граней вкл.",
      "Opacità facce attiva",
      "Flächendeckkraft ein",
      "面不透明度开",
      "Opacidad de caras activada",
      "Opacité des faces activée",
      "Yüz opaklığı açık"
    };

    public static readonly string[] FaceSpecularOn = {
      "Highlights on",
      "Блики вкл.",
      "Riflessi attivi",
      "Glanzlichter ein",
      "高光开",
      "Reflejos activados",
      "Reflets activés",
      "Parlaklık açık"
    };

    public static readonly string[] FaceOpacity = {
      "Face opacity",
      "Непрозрачность граней",
      "Opacità facce",
      "Flächendeckkraft",
      "面不透明度",
      "Opacidad de caras",
      "Opacité des faces",
      "Yüz opaklığı"
    };

    public static readonly string[] FaceOpacityTip = {
      "0..1",
      "0..1",
      "0..1",
      "0..1",
      "0..1",
      "0..1",
      "0..1",
      "0..1"
    };

    public static readonly string[] FaceSpecular = {
      "Highlight intensity",
      "Интенсивность бликов",
      "Intensità riflessi",
      "Glanzlichtintensität",
      "高光强度",
      "Intensidad de reflejos",
      "Intensité des reflets",
      "Parlaklık yoğunluğu"
    };

    public static readonly string[] FaceSpecularTip = {
      "0..100",
      "0..100",
      "0..100",
      "0..100",
      "0..100",
      "0..100",
      "0..100",
      "0..100"
    };

    public static readonly string[] FaceMonoColor = {
      "Monochrome color",
      "Монохромный цвет",
      "Colore monocromatico",
      "Monochrome Farbe",
      "单色",
      "Color monocromo",
      "Couleur monochrome",
      "Tek renk"
    };

    public static readonly string[] FaceMonoColorTip = {
      "Face color for monochrome and tint modes",
      "Цвет граней для режимов монохромный и оттенок",
      "Colore delle facce per le modalità monocromatico e tinta",
      "Flächenfarbe für die Modi monochrom und Tönung",
      "单色和染色模式下的面颜色",
      "Color de caras para los modos monocromo y matiz",
      "Couleur des faces pour les modes monochrome et teinte",
      "Tek renk ve ton modları için yüz rengi"
    };

    public static readonly string[] EdgeModel = {
      "Edge model",
      "Модель ребер",
      "Modello spigoli",
      "Kantenmodell",
      "边模式",
      "Modelo de aristas",
      "Modèle d'arêtes",
      "Kenar modeli"
    };

    public static readonly string[] EdgeModelTip = {
      "0 none, 1 isolines, 2 facet edges",
      "0 нет, 1 изолинии, 2 ребра граней",
      "0 nessuno, 1 isolinee, 2 spigoli delle facce",
      "0 keine, 1 Isolinien, 2 Facettenkanten",
      "0 无，1 素线，2 镶嵌面边",
      "0 ninguno, 1 isolíneas, 2 aristas de facetas",
      "0 aucun, 1 isolignes, 2 arêtes de facettes",
      "0 yok, 1 izo çizgiler, 2 yüzey kenarları"
    };

    public static readonly string[] EdgeVisible = {
      "Edges visible",
      "Ребра видимы",
      "Spigoli visibili",
      "Kanten sichtbar",
      "边可见",
      "Aristas visibles",
      "Arêtes visibles",
      "Kenarlar görünür"
    };

    public static readonly string[] EdgeSilhouette = {
      "Silhouette edges",
      "Силуэтные ребра",
      "Spigoli di contorno",
      "Silhouettenkanten",
      "轮廓边",
      "Aristas de silueta",
      "Arêtes de silhouette",
      "Siluet kenarları"
    };

    public static readonly string[] EdgeObscured = {
      "Obscured edges",
      "Скрытые ребра",
      "Spigoli nascosti",
      "Verdeckte Kanten",
      "遮挡边",
      "Aristas ocultas",
      "Arêtes masquées",
      "Gizli kenarlar"
    };

    public static readonly string[] EdgeIntersection = {
      "Intersection edges",
      "Ребра пересечения",
      "Spigoli di intersezione",
      "Schnittkanten",
      "相交边",
      "Aristas de intersección",
      "Arêtes d'intersection",
      "Kesişim kenarları"
    };

    public static readonly string[] EdgeColor = {
      "Edge color",
      "Цвет ребер",
      "Colore spigoli",
      "Kantenfarbe",
      "边颜色",
      "Color de aristas",
      "Couleur des arêtes",
      "Kenar rengi"
    };

    public static readonly string[] EdgeIntersectionColor = {
      "Intersection edge color",
      "Цвет ребер пересечения",
      "Colore spigoli di intersezione",
      "Farbe der Schnittkanten",
      "相交边颜色",
      "Color de aristas de intersección",
      "Couleur des arêtes d'intersection",
      "Kesişim kenarı rengi"
    };

    public static readonly string[] EdgeObscuredColor = {
      "Obscured edge color",
      "Цвет скрытых ребер",
      "Colore spigoli nascosti",
      "Farbe der verdeckten Kanten",
      "遮挡边颜色",
      "Color de aristas ocultas",
      "Couleur des arêtes masquées",
      "Gizli kenar rengi"
    };

    public static readonly string[] EdgeSilhouetteColor = {
      "Silhouette edge color",
      "Цвет силуэтных ребер",
      "Colore spigoli di contorno",
      "Farbe der Silhouettenkanten",
      "轮廓边颜色",
      "Color de aristas de silueta",
      "Couleur des arêtes de silhouette",
      "Siluet kenarı rengi"
    };

    public static readonly string[] EdgeSilhouetteWidth = {
      "Silhouette width",
      "Ширина силуэта",
      "Larghezza contorno",
      "Silhouettenbreite",
      "轮廓宽度",
      "Anchura de silueta",
      "Largeur de silhouette",
      "Siluet genişliği"
    };

    public static readonly string[] EdgeSilhouetteWidthTip = {
      "1..25 pixels",
      "1..25 пикселей",
      "1..25 pixel",
      "1..25 Pixel",
      "1..25 像素",
      "1..25 píxeles",
      "1..25 pixels",
      "1..25 piksel"
    };

    public static readonly string[] EdgeCreaseAngle = {
      "Crease angle",
      "Угол сгиба",
      "Angolo di piega",
      "Knickwinkel",
      "折痕角",
      "Ángulo de pliegue",
      "Angle de pli",
      "Kırışık açısı"
    };

    public static readonly string[] EdgeCreaseAngleTip = {
      "Facet edges are shown if the angle between faces is greater (0..180°)",
      "Ребра граней показываются, если угол между гранями больше (0..180°)",
      "Gli spigoli sono mostrati se l'angolo tra le facce è maggiore (0..180°)",
      "Facettenkanten werden angezeigt, wenn der Winkel zwischen Flächen größer ist (0..180°)",
      "面之间的角度大于此值时显示镶嵌面边 (0..180°)",
      "Las aristas se muestran si el ángulo entre caras es mayor (0..180°)",
      "Les arêtes sont affichées si l'angle entre les faces est supérieur (0..180°)",
      "Yüzler arası açı daha büyükse yüzey kenarları gösterilir (0..180°)"
    };

    public static readonly string[] EdgeIsolines = {
      "Isolines",
      "Число изолиний",
      "Isolinee",
      "Isolinien",
      "素线数",
      "Isolíneas",
      "Isolignes",
      "İzo çizgiler"
    };

    public static readonly string[] EdgeIsolinesTip = {
      "0..2047",
      "0..2047",
      "0..2047",
      "0..2047",
      "0..2047",
      "0..2047",
      "0..2047",
      "0..2047"
    };

    public static readonly string[] EdgeHidePrecision = {
      "Hide precision",
      "Точность скрытия",
      "Precisione occultamento",
      "Verdeckungsgenauigkeit",
      "隐藏精度",
      "Precisión de ocultación",
      "Précision de masquage",
      "Gizleme hassasiyeti"
    };

    public static readonly string[] EdgeColorOn = {
      "Edge color on",
      "Цвет ребер вкл.",
      "Colore spigoli attivo",
      "Kantenfarbe ein",
      "边颜色开",
      "Color de aristas activado",
      "Couleur des arêtes activée",
      "Kenar rengi açık"
    };

    public static readonly string[] EdgeOpacityOn = {
      "Edge opacity on",
      "Прозрачность ребер вкл.",
      "Opacità spigoli attiva",
      "Kantendeckkraft ein",
      "边不透明度开",
      "Opacidad de aristas activada",
      "Opacité des arêtes activée",
      "Kenar opaklığı açık"
    };

    public static readonly string[] EdgeOpacity = {
      "Edge opacity",
      "Непрозрачность ребер",
      "Opacità spigoli",
      "Kantendeckkraft",
      "边不透明度",
      "Opacidad de aristas",
      "Opacité des arêtes",
      "Kenar opaklığı"
    };

    public static readonly string[] EdgeOpacityTip = {
      "0..1",
      "0..1",
      "0..1",
      "0..1",
      "0..1",
      "0..1",
      "0..1",
      "0..1"
    };

    public static readonly string[] EdgeWidthOn = {
      "Edge width on",
      "Ширина ребер вкл.",
      "Larghezza spigoli attiva",
      "Kantenbreite ein",
      "边宽度开",
      "Anchura de aristas activada",
      "Largeur des arêtes activée",
      "Kenar genişliği açık"
    };

    public static readonly string[] EdgeWidth = {
      "Edge width",
      "Ширина ребер",
      "Larghezza spigoli",
      "Kantenbreite",
      "边宽度",
      "Anchura de aristas",
      "Largeur des arêtes",
      "Kenar genişliği"
    };

    public static readonly string[] EdgeWidthTip = {
      "1..25 pixels",
      "1..25 пикселей",
      "1..25 pixel",
      "1..25 Pixel",
      "1..25 像素",
      "1..25 píxeles",
      "1..25 pixels",
      "1..25 piksel"
    };

    public static readonly string[] EdgeOverhangOn = {
      "Line extensions on",
      "Выступы линий вкл.",
      "Estensioni linee attive",
      "Linienverlängerung ein",
      "直线延伸开",
      "Extensiones de línea activadas",
      "Prolongements des lignes activés",
      "Çizgi uzantıları açık"
    };

    public static readonly string[] EdgeOverhang = {
      "Line extensions",
      "Выступы линий",
      "Estensioni linee",
      "Linienverlängerung",
      "直线延伸",
      "Extensiones de línea",
      "Prolongements des lignes",
      "Çizgi uzantıları"
    };

    public static readonly string[] EdgeOverhangTip = {
      "0..100 pixels",
      "0..100 пикселей",
      "0..100 pixel",
      "0..100 Pixel",
      "0..100 像素",
      "0..100 píxeles",
      "0..100 pixels",
      "0..100 piksel"
    };

    public static readonly string[] EdgeJitterOn = {
      "Jitter on",
      "Дрожание вкл.",
      "Disturbo attivo",
      "Zittern ein",
      "抖动开",
      "Fluctuación activada",
      "Gigue activée",
      "Titreme açık"
    };

    public static readonly string[] EdgeJitterAmount = {
      "Jitter",
      "Дрожание",
      "Disturbo",
      "Zittern",
      "抖动",
      "Fluctuación",
      "Gigue",
      "Titreme"
    };

    public static readonly string[] EdgeJitterAmountTip = {
      "1 low, 2 medium, 3 high",
      "1 слабое, 2 среднее, 3 сильное",
      "1 basso, 2 medio, 3 alto",
      "1 niedrig, 2 mittel, 3 hoch",
      "1 低，2 中，3 高",
      "1 bajo, 2 medio, 3 alto",
      "1 faible, 2 moyen, 3 élevé",
      "1 düşük, 2 orta, 3 yüksek"
    };

    public static readonly string[] EdgeHaloGapOn = {
      "Halo gap on",
      "Зазор ореола вкл.",
      "Spazio alone attivo",
      "Halo-Abstand ein",
      "光晕间隔开",
      "Separación de halo activada",
      "Écart de halo activé",
      "Hale boşluğu açık"
    };

    public static readonly string[] EdgeHaloGap = {
      "Halo gap",
      "Зазор ореола",
      "Spazio alone",
      "Halo-Abstand",
      "光晕间隔",
      "Separación de halo",
      "Écart de halo",
      "Hale boşluğu"
    };

    public static readonly string[] EdgeHaloGapTip = {
      "0..100 pixels",
      "0..100 пикселей",
      "0..100 pixel",
      "0..100 Pixel",
      "0..100 像素",
      "0..100 píxeles",
      "0..100 pixels",
      "0..100 piksel"
    };

    public static readonly string[] DisplayBackgrounds = {
      "Backgrounds",
      "Фоны",
      "Sfondi",
      "Hintergründe",
      "背景",
      "Fondos",
      "Arrière-plans",
      "Arka planlar"
    };

    public static readonly string[] DisplayLighting = {
      "Lights",
      "Источники света",
      "Luci",
      "Lichter",
      "光源",
      "Luces",
      "Lumières",
      "Işıklar"
    };

    public static readonly string[] DisplayMaterials = {
      "Materials",
      "Материалы",
      "Materiali",
      "Materialien",
      "材质",
      "Materiales",
      "Matériaux",
      "Malzemeler"
    };

    public static readonly string[] DisplayTextures = {
      "Textures",
      "Текстуры",
      "Texture",
      "Texturen",
      "纹理",
      "Texturas",
      "Textures",
      "Dokular"
    };

    public static readonly string[] DisplayBrightness = {
      "Brightness",
      "Яркость",
      "Luminosità",
      "Helligkeit",
      "亮度",
      "Brillo",
      "Luminosité",
      "Parlaklık"
    };

    public static readonly string[] DisplayBrightnessTip = {
      "-10..10",
      "-10..10",
      "-10..10",
      "-10..10",
      "-10..10",
      "-10..10",
      "-10..10",
      "-10..10"
    };

    public static readonly string[] DisplayShadowType = {
      "Shadows",
      "Тени",
      "Ombre",
      "Schatten",
      "阴影",
      "Sombras",
      "Ombres",
      "Gölgeler"
    };

    public static readonly string[] DisplayShadowTypeTip = {
      "0 none, 1 ground shadow, 2 full, 3 full and ground",
      "0 нет, 1 на плоскость земли, 2 полные, 3 полные и на землю",
      "0 nessuna, 1 a terra, 2 complete, 3 complete e a terra",
      "0 keine, 1 Bodenschatten, 2 vollständig, 3 vollständig und Boden",
      "0 无，1 地面阴影，2 全阴影，3 全阴影和地面",
      "0 ninguna, 1 en el suelo, 2 completas, 3 completas y en el suelo",
      "0 aucune, 1 au sol, 2 complètes, 3 complètes et au sol",
      "0 yok, 1 zemin gölgesi, 2 tam, 3 tam ve zemin"
    };

    public static readonly string[] IsScaledToFit = {
      "Scale to fit",
      "Масштабировать по размеру",
      "Scala per adattare",
      "Zum Anpassen skalieren",
      "按比例缩放以适合",
      "Escalar para ajustar",
      "Mettre à l'échelle pour ajuster",
      "Sığdırmak için ölçekle"
    };

    public static readonly string[] IsScaledToFitTip = {
      "The pattern is scaled so that the line ends with a full dash",
      "Шаблон масштабируется, чтобы линия заканчивалась полным штрихом",
      "Il motivo viene scalato perché la linea termini con un tratto intero",
      "Das Muster wird skaliert, damit die Linie mit einem vollen Strich endet",
      "缩放图案使直线以完整的划线结束",
      "El patrón se escala para que la línea termine con un trazo completo",
      "Le motif est mis à l'échelle pour que la ligne se termine par un tiret complet",
      "Desen, çizgi tam bir tireyle bitecek şekilde ölçeklenir"
    };

    public static readonly string[] PatternLength = {
      "Pattern length",
      "Длина шаблона",
      "Lunghezza motivo",
      "Musterlänge",
      "图案长度",
      "Longitud del patrón",
      "Longueur du motif",
      "Desen uzunluğu"
    };

    public static readonly string[] NumDashes = {
      "Dash count",
      "Число штрихов",
      "Numero di tratti",
      "Anzahl der Striche",
      "划线数",
      "Número de trazos",
      "Nombre de tirets",
      "Tire sayısı"
    };

    public static readonly string[] NumDashesTip = {
      "Number of pattern elements. 0 for a continuous line",
      "Число элементов шаблона. 0 для сплошной линии",
      "Numero di elementi del motivo. 0 per linea continua",
      "Anzahl der Musterelemente. 0 für eine durchgehende Linie",
      "图案元素数。连续线为 0",
      "Número de elementos del patrón. 0 para línea continua",
      "Nombre d'éléments du motif. 0 pour une ligne continue",
      "Desen öğesi sayısı. Sürekli çizgi için 0"
    };

    public static readonly string[] PaperUnits = {
      "Paper units",
      "Единицы листа",
      "Unità carta",
      "Papiereinheiten",
      "图纸单位",
      "Unidades de papel",
      "Unités papier",
      "Kağıt birimleri"
    };

    public static readonly string[] DrawingUnits = {
      "Drawing units",
      "Единицы чертежа",
      "Unità disegno",
      "Zeichnungseinheiten",
      "图形单位",
      "Unidades de dibujo",
      "Unités de dessin",
      "Çizim birimleri"
    };

    public static readonly string[] IsTemporaryScale = {
      "Temporary scale",
      "Временный масштаб",
      "Scala temporanea",
      "Temporärer Maßstab",
      "临时比例",
      "Escala temporal",
      "Échelle temporaire",
      "Geçici ölçek"
    };

    public static readonly string[] IsTemporaryScaleTip = {
      "Scale added by an external reference",
      "Масштаб, добавленный внешней ссылкой",
      "Scala aggiunta da un riferimento esterno",
      "Von einer externen Referenz hinzugefügter Maßstab",
      "由外部参照添加的比例",
      "Escala añadida por una referencia externa",
      "Échelle ajoutée par une référence externe",
      "Dış başvuru tarafından eklenen ölçek"
    };

    public static readonly string[] IdentifierStyleId = {
      "Identifier text style",
      "Текстовый стиль обозначения",
      "Stile testo identificatore",
      "Textstil der Kennung",
      "标识符文字样式",
      "Estilo de texto del identificador",
      "Style de texte de l'identifiant",
      "Tanımlayıcı metin stili"
    };

    public static readonly string[] IdentifierColor = {
      "Identifier color",
      "Цвет обозначения",
      "Colore identificatore",
      "Farbe der Kennung",
      "标识符颜色",
      "Color del identificador",
      "Couleur de l'identifiant",
      "Tanımlayıcı rengi"
    };

    public static readonly string[] IdentifierHeight = {
      "Identifier height",
      "Высота обозначения",
      "Altezza identificatore",
      "Höhe der Kennung",
      "标识符高度",
      "Altura del identificador",
      "Hauteur de l'identifiant",
      "Tanımlayıcı yüksekliği"
    };

    public static readonly string[] IdentifierExcludeCharacters = {
      "Excluded characters",
      "Исключаемые символы",
      "Caratteri esclusi",
      "Ausgeschlossene Zeichen",
      "排除的字符",
      "Caracteres excluidos",
      "Caractères exclus",
      "Hariç tutulan karakterler"
    };

    public static readonly string[] IdentifierExcludeCharactersTip = {
      "Letters not used for identifiers, separated by commas, e.g. I, O, Q",
      "Буквы, не используемые в обозначениях, через запятую, например I, O, Q",
      "Lettere non usate negli identificatori, separate da virgole, ad es. I, O, Q",
      "Nicht für Kennungen verwendete Buchstaben, durch Kommas getrennt, z. B. I, O, Q",
      "标识符中不使用的字母，用逗号分隔，例如 I, O, Q",
      "Letras no usadas en identificadores, separadas por comas, p. ej. I, O, Q",
      "Lettres non utilisées dans les identifiants, séparées par des virgules, par ex. I, O, Q",
      "Tanımlayıcılarda kullanılmayan harfler, virgülle ayrılmış, örn. I, O, Q"
    };

    public static readonly string[] IsContinuousLabeling = {
      "Continuous labeling",
      "Сквозная нумерация",
      "Etichettatura continua",
      "Fortlaufende Beschriftung",
      "连续标注",
      "Etiquetado continuo",
      "Étiquetage continu",
      "Sürekli etiketleme"
    };

    public static readonly string[] IsContinuousLabelingTip = {
      "Identifiers continue the sequence of other views",
      "Обозначения продолжают последовательность других видов",
      "Gli identificatori continuano la sequenza delle altre viste",
      "Kennungen setzen die Folge anderer Ansichten fort",
      "标识符接续其他视图的序列",
      "Los identificadores continúan la secuencia de otras vistas",
      "Les identifiants continuent la séquence des autres vues",
      "Tanımlayıcılar diğer görünümlerin sırasını sürdürür"
    };

    public static readonly string[] IdentifierPosition = {
      "Identifier position",
      "Положение обозначения",
      "Posizione identificatore",
      "Position der Kennung",
      "标识符位置",
      "Posición del identificador",
      "Position de l'identifiant",
      "Tanımlayıcı konumu"
    };

    public static readonly string[] IdentifierOffset = {
      "Identifier offset",
      "Отступ обозначения",
      "Offset identificatore",
      "Abstand der Kennung",
      "标识符偏移",
      "Desfase del identificador",
      "Décalage de l'identifiant",
      "Tanımlayıcı ofseti"
    };

    public static readonly string[] IdentifierPlacement = {
      "Identifier placement",
      "Размещение обозначения",
      "Posizionamento identificatore",
      "Platzierung der Kennung",
      "标识符放置",
      "Colocación del identificador",
      "Placement de l'identifiant",
      "Tanımlayıcı yerleşimi"
    };

    public static readonly string[] ShowAllBendIndentifiers = {
      "Identifiers at all bends",
      "Обозначения на всех изломах",
      "Identificatori su tutte le pieghe",
      "Kennungen an allen Knicken",
      "所有折弯处显示标识符",
      "Identificadores en todos los quiebres",
      "Identifiants à tous les coudes",
      "Tüm kırılmalarda tanımlayıcılar"
    };

    public static readonly string[] ShowArrowheads = {
      "Show arrowheads",
      "Показывать стрелки",
      "Mostra frecce",
      "Pfeilspitzen anzeigen",
      "显示箭头",
      "Mostrar flechas",
      "Afficher les flèches",
      "Ok uçlarını göster"
    };

    public static readonly string[] ArrowStartSymbolId = {
      "Start arrowhead",
      "Начальная стрелка",
      "Freccia iniziale",
      "Startpfeil",
      "起点箭头",
      "Flecha inicial",
      "Flèche de début",
      "Başlangıç oku"
    };

    public static readonly string[] ArrowStartSymbolIdTip = {
      "Arrowhead block name. Empty is closed filled",
      "Имя блока стрелки. Пусто - закрашенная замкнутая",
      "Nome del blocco freccia. Vuoto = chiusa piena",
      "Name des Pfeilblocks. Leer = geschlossen gefüllt",
      "箭头块名称。空为实心闭合",
      "Nombre del bloque de flecha. Vacío = cerrada rellena",
      "Nom du bloc de flèche. Vide = pleine fermée",
      "Ok bloğu adı. Boş = kapalı dolu"
    };

    public static readonly string[] ArrowEndSymbolId = {
      "End arrowhead",
      "Конечная стрелка",
      "Freccia finale",
      "Endpfeil",
      "端点箭头",
      "Flecha final",
      "Flèche de fin",
      "Bitiş oku"
    };

    public static readonly string[] ArrowEndSymbolIdTip = {
      "Arrowhead block name. Empty is closed filled",
      "Имя блока стрелки. Пусто - закрашенная замкнутая",
      "Nome del blocco freccia. Vuoto = chiusa piena",
      "Name des Pfeilblocks. Leer = geschlossen gefüllt",
      "箭头块名称。空为实心闭合",
      "Nombre del bloque de flecha. Vacío = cerrada rellena",
      "Nom du bloc de flèche. Vide = pleine fermée",
      "Ok bloğu adı. Boş = kapalı dolu"
    };

    public static readonly string[] ArrowSymbolColor = {
      "Arrowhead color",
      "Цвет стрелок",
      "Colore frecce",
      "Pfeilfarbe",
      "箭头颜色",
      "Color de flechas",
      "Couleur des flèches",
      "Ok rengi"
    };

    public static readonly string[] ArrowSymbolSize = {
      "Arrowhead size",
      "Размер стрелок",
      "Dimensione frecce",
      "Pfeilgröße",
      "箭头大小",
      "Tamaño de flechas",
      "Taille des flèches",
      "Ok boyutu"
    };

    public static readonly string[] ArrowSymbolExtensionLength = {
      "Arrow extension length",
      "Длина хвоста стрелки",
      "Lunghezza estensione freccia",
      "Länge der Pfeilverlängerung",
      "箭头延伸长度",
      "Longitud de extensión de flecha",
      "Longueur du prolongement de flèche",
      "Ok uzantı uzunluğu"
    };

    public static readonly string[] ArrowPosition = {
      "Arrow direction",
      "Направление стрелок",
      "Direzione frecce",
      "Pfeilrichtung",
      "箭头方向",
      "Dirección de flechas",
      "Direction des flèches",
      "Ok yönü"
    };

    public static readonly string[] PlaneLineColor = {
      "Plane line color",
      "Линия сечения: цвет",
      "Linea piano: colore",
      "Ebenenlinie: Farbe",
      "平面线颜色",
      "Línea de plano: color",
      "Ligne de plan : couleur",
      "Düzlem çizgisi: renk"
    };

    public static readonly string[] PlaneLineTypeId = {
      "Plane line linetype",
      "Линия сечения: тип линий",
      "Linea piano: tipo di linea",
      "Ebenenlinie: Linientyp",
      "平面线线型",
      "Línea de plano: tipo de línea",
      "Ligne de plan : type de ligne",
      "Düzlem çizgisi: çizgi tipi"
    };

    public static readonly string[] PlaneLineWeight = {
      "Plane line lineweight",
      "Линия сечения: вес линий",
      "Linea piano: spessore",
      "Ebenenlinie: Linienstärke",
      "平面线线宽",
      "Línea de plano: grosor de línea",
      "Ligne de plan : épaisseur",
      "Düzlem çizgisi: çizgi kalınlığı"
    };

    public static readonly string[] ShowAllPlaneLines = {
      "Show all plane lines",
      "Показывать всю линию сечения",
      "Mostra tutte le linee piano",
      "Alle Ebenenlinien anzeigen",
      "显示所有平面线",
      "Mostrar todas las líneas de plano",
      "Afficher toutes les lignes de plan",
      "Tüm düzlem çizgilerini göster"
    };

    public static readonly string[] ShowEndAndBendLines = {
      "Show end and bend lines",
      "Показывать концевые линии и изломы",
      "Mostra linee finali e di piega",
      "End- und Knicklinien anzeigen",
      "显示端点线和折弯线",
      "Mostrar líneas finales y de quiebre",
      "Afficher les lignes d'extrémité et de coude",
      "Uç ve kırılma çizgilerini göster"
    };

    public static readonly string[] BendLineColor = {
      "Bend line color",
      "Линия излома: цвет",
      "Linea di piega: colore",
      "Knicklinie: Farbe",
      "折弯线颜色",
      "Línea de quiebre: color",
      "Ligne de coude : couleur",
      "Kırılma çizgisi: renk"
    };

    public static readonly string[] BendLineTypeId = {
      "Bend line linetype",
      "Линия излома: тип линий",
      "Linea di piega: tipo di linea",
      "Knicklinie: Linientyp",
      "折弯线线型",
      "Línea de quiebre: tipo de línea",
      "Ligne de coude : type de ligne",
      "Kırılma çizgisi: çizgi tipi"
    };

    public static readonly string[] BendLineWeight = {
      "Bend line lineweight",
      "Линия излома: вес линий",
      "Linea di piega: spessore",
      "Knicklinie: Linienstärke",
      "折弯线线宽",
      "Línea de quiebre: grosor de línea",
      "Ligne de coude : épaisseur",
      "Kırılma çizgisi: çizgi kalınlığı"
    };

    public static readonly string[] BendLineLength = {
      "Bend line length",
      "Длина линии излома",
      "Lunghezza linea di piega",
      "Länge der Knicklinie",
      "折弯线长度",
      "Longitud de línea de quiebre",
      "Longueur de ligne de coude",
      "Kırılma çizgisi uzunluğu"
    };

    public static readonly string[] EndLineLength = {
      "End line length",
      "Длина концевой линии",
      "Lunghezza linea finale",
      "Länge der Endlinie",
      "端点线长度",
      "Longitud de línea final",
      "Longueur de ligne d'extrémité",
      "Uç çizgisi uzunluğu"
    };

    public static readonly string[] EndLineOvershoot = {
      "End line overshoot",
      "Выступ концевой линии",
      "Sporgenza linea finale",
      "Überstand der Endlinie",
      "端点线超出量",
      "Prolongación de línea final",
      "Dépassement de ligne d'extrémité",
      "Uç çizgisi taşması"
    };

    public static readonly string[] BoundaryLineColor = {
      "Boundary color",
      "Граница: цвет",
      "Contorno: colore",
      "Begrenzung: Farbe",
      "边界颜色",
      "Contorno: color",
      "Contour : couleur",
      "Sınır: renk"
    };

    public static readonly string[] BoundaryLineTypeId = {
      "Boundary linetype",
      "Граница: тип линий",
      "Contorno: tipo di linea",
      "Begrenzung: Linientyp",
      "边界线型",
      "Contorno: tipo de línea",
      "Contour : type de ligne",
      "Sınır: çizgi tipi"
    };

    public static readonly string[] BoundaryLineWeight = {
      "Boundary lineweight",
      "Граница: вес линий",
      "Contorno: spessore",
      "Begrenzung: Linienstärke",
      "边界线宽",
      "Contorno: grosor de línea",
      "Contour : épaisseur",
      "Sınır: çizgi kalınlığı"
    };

    public static readonly string[] ConnectionLineColor = {
      "Connection line color",
      "Линия связи: цвет",
      "Linea di connessione: colore",
      "Verbindungslinie: Farbe",
      "连接线颜色",
      "Línea de conexión: color",
      "Ligne de connexion : couleur",
      "Bağlantı çizgisi: renk"
    };

    public static readonly string[] ConnectionLineTypeId = {
      "Connection line linetype",
      "Линия связи: тип линий",
      "Linea di connessione: tipo di linea",
      "Verbindungslinie: Linientyp",
      "连接线线型",
      "Línea de conexión: tipo de línea",
      "Ligne de connexion : type de ligne",
      "Bağlantı çizgisi: çizgi tipi"
    };

    public static readonly string[] ConnectionLineWeight = {
      "Connection line lineweight",
      "Линия связи: вес линий",
      "Linea di connessione: spessore",
      "Verbindungslinie: Linienstärke",
      "连接线线宽",
      "Línea de conexión: grosor de línea",
      "Ligne de connexion : épaisseur",
      "Bağlantı çizgisi: çizgi kalınlığı"
    };

    public static readonly string[] ModelEdge = {
      "Model edge",
      "Кромка модели",
      "Bordo modello",
      "Modellkante",
      "模型边",
      "Borde del modelo",
      "Bord du modèle",
      "Model kenarı"
    };

    public static readonly string[] ModelEdgeTip = {
      "Detail view boundary: smooth, smooth with border, smooth with connection line or jagged",
      "Граница выносного вида: гладкая, гладкая с рамкой, гладкая с линией связи или рваная",
      "Contorno della vista di dettaglio: uniforme, con bordo, con linea di connessione o frastagliato",
      "Begrenzung der Detailansicht: glatt, glatt mit Rahmen, glatt mit Verbindungslinie oder gezackt",
      "局部视图边界：平滑、带边框平滑、带连接线平滑或锯齿状",
      "Contorno de la vista de detalle: suave, suave con borde, suave con línea de conexión o dentado",
      "Contour de la vue de détail : lisse, lisse avec bordure, lisse avec ligne de connexion ou dentelé",
      "Ayrıntı görünümü sınırı: düzgün, çerçeveli, bağlantı çizgili veya tırtıklı"
    };

    public static readonly string[] BorderLineColor = {
      "Border color",
      "Рамка: цвет",
      "Bordo: colore",
      "Rahmen: Farbe",
      "边框颜色",
      "Borde: color",
      "Bordure : couleur",
      "Çerçeve: renk"
    };

    public static readonly string[] BorderLineTypeId = {
      "Border linetype",
      "Рамка: тип линий",
      "Bordo: tipo di linea",
      "Rahmen: Linientyp",
      "边框线型",
      "Borde: tipo de línea",
      "Bordure : type de ligne",
      "Çerçeve: çizgi tipi"
    };

    public static readonly string[] BorderLineWeight = {
      "Border lineweight",
      "Рамка: вес линий",
      "Bordo: spessore",
      "Rahmen: Linienstärke",
      "边框线宽",
      "Borde: grosor de línea",
      "Bordure : épaisseur",
      "Çerçeve: çizgi kalınlığı"
    };

    public static readonly string[] ShowViewLabel = {
      "Show view label",
      "Показывать метку вида",
      "Mostra etichetta vista",
      "Ansichtsbeschriftung anzeigen",
      "显示视图标签",
      "Mostrar etiqueta de vista",
      "Afficher l'étiquette de vue",
      "Görünüm etiketini göster"
    };

    public static readonly string[] ViewLabelTextStyleId = {
      "Label text style",
      "Текстовый стиль метки",
      "Stile testo etichetta",
      "Textstil der Beschriftung",
      "标签文字样式",
      "Estilo de texto de etiqueta",
      "Style de texte de l'étiquette",
      "Etiket metin stili"
    };

    public static readonly string[] ViewLabelTextColor = {
      "Label text color",
      "Цвет текста метки",
      "Colore testo etichetta",
      "Textfarbe der Beschriftung",
      "标签文字颜色",
      "Color de texto de etiqueta",
      "Couleur du texte de l'étiquette",
      "Etiket metin rengi"
    };

    public static readonly string[] ViewLabelTextHeight = {
      "Label text height",
      "Высота текста метки",
      "Altezza testo etichetta",
      "Texthöhe der Beschriftung",
      "标签文字高度",
      "Altura de texto de etiqueta",
      "Hauteur du texte de l'étiquette",
      "Etiket metin yüksekliği"
    };

    public static readonly string[] ViewLabelOffset = {
      "Label offset",
      "Отступ метки",
      "Offset etichetta",
      "Abstand der Beschriftung",
      "标签偏移",
      "Desfase de etiqueta",
      "Décalage de l'étiquette",
      "Etiket ofseti"
    };

    public static readonly string[] ViewLabelOffsetTip = {
      "Distance from the view to the label",
      "Расстояние от вида до метки",
      "Distanza dalla vista all'etichetta",
      "Abstand von der Ansicht zur Beschriftung",
      "视图到标签的距离",
      "Distancia de la vista a la etiqueta",
      "Distance de la vue à l'étiquette",
      "Görünümden etikete uzaklık"
    };

    public static readonly string[] ViewLabelAttachment = {
      "Label attachment",
      "Положение метки",
      "Posizione etichetta",
      "Position der Beschriftung",
      "标签附着",
      "Enlace de etiqueta",
      "Attache de l'étiquette",
      "Etiket ekleme"
    };

    public static readonly string[] ViewLabelAttachmentTip = {
      "Above or below the view",
      "Над или под видом",
      "Sopra o sotto la vista",
      "Über oder unter der Ansicht",
      "在视图上方或下方",
      "Encima o debajo de la vista",
      "Au-dessus ou au-dessous de la vue",
      "Görünümün üstünde veya altında"
    };

    public static readonly string[] ViewLabelAlignment = {
      "Label alignment",
      "Выравнивание метки",
      "Allineamento etichetta",
      "Ausrichtung der Beschriftung",
      "标签对齐",
      "Alineación de etiqueta",
      "Alignement de l'étiquette",
      "Etiket hizalama"
    };

    public static readonly string[] ViewLabelPattern = {
      "Label pattern",
      "Шаблон метки",
      "Modello etichetta",
      "Beschriftungsmuster",
      "标签模式",
      "Patrón de etiqueta",
      "Modèle d'étiquette",
      "Etiket deseni"
    };

    public static readonly string[] ViewLabelPatternTip = {
      "Label text with fields, e.g. identifier and scale",
      "Текст метки с полями, например обозначение и масштаб",
      "Testo dell'etichetta con campi, ad es. identificatore e scala",
      "Beschriftungstext mit Feldern, z. B. Kennung und Maßstab",
      "带字段的标签文字，例如标识符和比例",
      "Texto de etiqueta con campos, p. ej. identificador y escala",
      "Texte de l'étiquette avec champs, par ex. identifiant et échelle",
      "Alanlı etiket metni, örn. tanımlayıcı ve ölçek"
    };

    public static readonly string[] ShowHatching = {
      "Show hatching",
      "Показывать штриховку",
      "Mostra tratteggio",
      "Schraffur anzeigen",
      "显示填充",
      "Mostrar sombreado",
      "Afficher les hachures",
      "Taramayı göster"
    };

    public static readonly string[] HatchPattern = {
      "Hatch pattern",
      "Образец штриховки",
      "Modello tratteggio",
      "Schraffurmuster",
      "填充图案",
      "Patrón de sombreado",
      "Motif de hachures",
      "Tarama deseni"
    };

    public static readonly string[] HatchColor = {
      "Hatch color",
      "Цвет штриховки",
      "Colore tratteggio",
      "Schraffurfarbe",
      "填充颜色",
      "Color de sombreado",
      "Couleur des hachures",
      "Tarama rengi"
    };

    public static readonly string[] HatchBackgroundColor = {
      "Hatch background",
      "Фон штриховки",
      "Sfondo tratteggio",
      "Schraffurhintergrund",
      "填充背景",
      "Fondo de sombreado",
      "Arrière-plan des hachures",
      "Tarama arka planı"
    };

    public static readonly string[] HatchScale = {
      "Hatch scale",
      "Масштаб штриховки",
      "Scala tratteggio",
      "Schraffurmaßstab",
      "填充比例",
      "Escala de sombreado",
      "Échelle des hachures",
      "Tarama ölçeği"
    };

    public static readonly string[] HatchAngles = {
      "Hatch angles",
      "Углы штриховки",
      "Angoli tratteggio",
      "Schraffurwinkel",
      "填充角度",
      "Ángulos de sombreado",
      "Angles des hachures",
      "Tarama açıları"
    };

    public static readonly string[] HatchAnglesTip = {
      "Angles in degrees separated by ';'. Used in turn for adjacent sections",
      "Углы в градусах через ';'. Применяются по очереди для соседних сечений",
      "Angoli in gradi separati da ';'. Usati a turno per sezioni adiacenti",
      "Winkel in Grad, durch ';' getrennt. Abwechselnd für benachbarte Schnitte verwendet",
      "以度为单位的角度，用';'分隔。依次用于相邻截面",
      "Ángulos en grados separados por ';'. Se usan por turnos en secciones adyacentes",
      "Angles en degrés séparés par ';'. Utilisés à tour de rôle pour les coupes adjacentes",
      "';' ile ayrılmış derece cinsinden açılar. Bitişik kesitler için sırayla kullanılır"
    };

    public static readonly string[] HatchTransparency = {
      "Hatch transparency",
      "Прозрачность штриховки",
      "Trasparenza tratteggio",
      "Schraffurtransparenz",
      "填充透明度",
      "Transparencia de sombreado",
      "Transparence des hachures",
      "Tarama saydamlığı"
    };

    public static readonly string[] StyleAnnotativeTip = {
      "Objects of this style are annotative: their size depends on the annotation scale",
      "Объекты этого стиля аннотативные: их размер зависит от масштаба аннотаций",
      "Gli oggetti di questo stile sono annotativi: la loro dimensione dipende dalla scala di annotazione",
      "Objekte dieses Stils sind beschriftungsabhängig: ihre Größe hängt vom Beschriftungsmaßstab ab",
      "此样式的对象为注释性对象：其大小取决于注释比例",
      "Los objetos de este estilo son anotativos: su tamaño depende de la escala de anotación",
      "Les objets de ce style sont annotatifs : leur taille dépend de l'échelle d'annotation",
      "Bu stildeki nesneler açıklayıcıdır: boyutları açıklama ölçeğine bağlıdır"
    };

    public static readonly string[] MLeaderScaleTip = {
      "Overall scale of the multileader. Not used for annotative styles",
      "Общий масштаб мультивыноски. Не используется для аннотативных стилей",
      "Scala globale della multidirettrice. Non usata per gli stili annotativi",
      "Gesamtmaßstab der Multiführungslinie. Nicht für beschriftungsabhängige Stile verwendet",
      "多重引线的全局比例。不用于注释性样式",
      "Escala global de la directriz múltiple. No se usa en estilos anotativos",
      "Échelle globale de la ligne de repère multiple. Non utilisée pour les styles annotatifs",
      "Çoklu kılavuzun genel ölçeği. Açıklayıcı stiller için kullanılmaz"
    };

    public static readonly string[] AnnoScaleTip = {
      "Annotation scale ratio: paper units / drawing units",
      "Масштаб аннотаций: единицы листа / единицы чертежа",
      "Rapporto della scala di annotazione: unità carta / unità disegno",
      "Beschriftungsmaßstab: Papiereinheiten / Zeichnungseinheiten",
      "注释比例：图纸单位 / 图形单位",
      "Relación de escala de anotación: unidades de papel / unidades de dibujo",
      "Rapport de l'échelle d'annotation : unités papier / unités de dessin",
      "Açıklama ölçeği oranı: kağıt birimleri / çizim birimleri"
    };

    public static readonly string[] LinetypeCommentsTip = {
      "Linetype description, usually an ASCII picture of the pattern",
      "Описание типа линий, обычно ASCII-изображение шаблона",
      "Descrizione del tipo di linea, di solito un'immagine ASCII del motivo",
      "Beschreibung des Linientyps, meist ein ASCII-Bild des Musters",
      "线型说明，通常是图案的 ASCII 图示",
      "Descripción del tipo de línea, normalmente una imagen ASCII del patrón",
      "Description du type de ligne, généralement une image ASCII du motif",
      "Çizgi tipi açıklaması, genellikle desenin ASCII resmi"
    };

    //=========== Свойства объектов (Hatch, Dimension, Leader, Table, Layout, Viewport, ViewBorder, Wipeout) ===========

    public static readonly string[] Hatch = {
      "Hatch",
      "Штриховка",
      "Tratteggio",
      "Schraffur",
      "图案填充",
      "Sombreado",
      "Hachure",
      "Tarama"
    };

    public static readonly string[] Wipeout = {
      "Wipeout",
      "Маскировка",
      "Copertura",
      "Abdeckung",
      "区域覆盖",
      "Cobertura",
      "Nettoyage",
      "Silme"
    };

    public static readonly string[] ViewBorder = {
      "Drawing view",
      "Вид чертежа",
      "Vista del disegno",
      "Zeichnungsansicht",
      "工程视图",
      "Vista de dibujo",
      "Vue de dessin",
      "Çizim görünüşü"
    };

    public static readonly string[] ViewBorderTip = {
      "Model documentation drawing view (VIEWBASE)",
      "Вид чертежа, созданный по модели (ВИДБАЗ)",
      "Vista del disegno della documentazione del modello (VISTABASE)",
      "Zeichnungsansicht der Modelldokumentation (ANSICHTBASIS)",
      "模型文档工程视图 (VIEWBASE)",
      "Vista de dibujo de documentación de modelo (VISTABASE)",
      "Vue de dessin de la documentation de modèle (VUEBASE)",
      "Model dokümantasyonu çizim görünüşü (VIEWBASE)"
    };

    public static readonly string[] LegacyLeader = {
      "Leader (legacy)",
      "Выноска (старая)",
      "Direttrice (precedente)",
      "Führung (alt)",
      "引线 (旧版)",
      "Directriz (antigua)",
      "Ligne de repère (ancienne)",
      "Kılavuz (eski)"
    };

    public static readonly string[] LegacyLeaderTip = {
      "Leader created with LEADER or QLEADER (not a multileader)",
      "Выноска, созданная командой ВЫНОСКА или БВЫНОСКА (не мультивыноска)",
      "Direttrice creata con DIRETTRICE o DIRETTRICEV (non multidirettrice)",
      "Mit FÜHRUNG oder SFÜHRUNG erstellte Führung (keine Multiführung)",
      "用 LEADER 或 QLEADER 创建的引线（非多重引线）",
      "Directriz creada con DIRECTRIZ o DIRECTRIZR (no multidirectriz)",
      "Ligne de repère créée par LIGNEREP ou QLEADER (pas une ligne de repère multiple)",
      "LEADER veya QLEADER ile oluşturulan kılavuz (çoklu kılavuz değil)"
    };

    public static readonly string[] HatchObjectType = {
      "Hatch object type",
      "Тип объекта штриховки",
      "Tipo oggetto tratteggio",
      "Schraffurobjekttyp",
      "填充对象类型",
      "Tipo de objeto de sombreado",
      "Type d'objet hachure",
      "Tarama nesne tipi"
    };

    public static readonly string[] HatchObjectTypeTip = {
      "Hatch pattern or gradient fill",
      "Образец штриховки или градиентная заливка",
      "Modello di tratteggio o riempimento sfumato",
      "Schraffurmuster oder Verlaufsfüllung",
      "图案填充或渐变色填充",
      "Patrón de sombreado o relleno degradado",
      "Motif de hachures ou remplissage dégradé",
      "Tarama deseni veya gradyan dolgu"
    };

    public static readonly string[] PatternType = {
      "Pattern type",
      "Тип образца",
      "Tipo di modello",
      "Mustertyp",
      "图案类型",
      "Tipo de patrón",
      "Type de motif",
      "Desen tipi"
    };

    public static readonly string[] PatternTypeTip = {
      "Predefined, user defined or custom pattern",
      "Стандартный, из линий (пользовательский) или другой образец",
      "Modello predefinito, definito dall'utente o personalizzato",
      "Vordefiniertes, benutzerdefiniertes oder angepasstes Muster",
      "预定义、用户定义或自定义图案",
      "Patrón predefinido, definido por el usuario o personalizado",
      "Motif prédéfini, défini par l'utilisateur ou personnalisé",
      "Önceden tanımlı, kullanıcı tanımlı veya özel desen"
    };

    public static readonly string[] PatternName = {
      "Pattern name",
      "Имя образца",
      "Nome modello",
      "Mustername",
      "图案名",
      "Nombre de patrón",
      "Nom du motif",
      "Desen adı"
    };

    public static readonly string[] PatternNameTip = {
      "Name of the hatch pattern from the PAT file",
      "Имя образца штриховки из PAT-файла",
      "Nome del modello di tratteggio dal file PAT",
      "Name des Schraffurmusters aus der PAT-Datei",
      "PAT 文件中的填充图案名称",
      "Nombre del patrón de sombreado del archivo PAT",
      "Nom du motif de hachures du fichier PAT",
      "PAT dosyasındaki tarama deseni adı"
    };

    public static readonly string[] IsHatch = {
      "Is pattern",
      "Образец штриховки",
      "È un modello",
      "Ist Muster",
      "是图案",
      "Es patrón",
      "Est un motif",
      "Desen mi"
    };

    public static readonly string[] IsHatchTip = {
      "Object is a pattern hatch (not a gradient)",
      "Объект - штриховка образцом (не градиент)",
      "L'oggetto è un tratteggio a modello (non sfumato)",
      "Objekt ist eine Musterschraffur (kein Verlauf)",
      "对象是图案填充（非渐变）",
      "El objeto es un sombreado de patrón (no degradado)",
      "L'objet est une hachure à motif (pas un dégradé)",
      "Nesne desen taramasıdır (gradyan değil)"
    };

    public static readonly string[] IsGradient = {
      "Is gradient",
      "Градиент",
      "È sfumato",
      "Ist Verlauf",
      "是渐变",
      "Es degradado",
      "Est un dégradé",
      "Gradyan mı"
    };

    public static readonly string[] IsGradientTip = {
      "Object is a gradient fill",
      "Объект - градиентная заливка",
      "L'oggetto è un riempimento sfumato",
      "Objekt ist eine Verlaufsfüllung",
      "对象是渐变色填充",
      "El objeto es un relleno degradado",
      "L'objet est un remplissage dégradé",
      "Nesne gradyan dolgudur"
    };

    public static readonly string[] IsSolidFill = {
      "Is solid fill",
      "Сплошная заливка",
      "È riempimento solido",
      "Ist Volltonfüllung",
      "是实体填充",
      "Es relleno sólido",
      "Est un remplissage plein",
      "Düz dolgu mu"
    };

    public static readonly string[] IsSolidFillTip = {
      "Object is a SOLID fill",
      "Объект - сплошная заливка SOLID",
      "L'oggetto è un riempimento SOLID",
      "Objekt ist eine SOLID-Füllung",
      "对象是 SOLID 实体填充",
      "El objeto es un relleno SOLID",
      "L'objet est un remplissage SOLID",
      "Nesne SOLID dolgudur"
    };

    public static readonly string[] PatternAngle = {
      "Pattern angle",
      "Угол образца",
      "Angolo modello",
      "Musterwinkel",
      "图案角度",
      "Ángulo de patrón",
      "Angle du motif",
      "Desen açısı"
    };

    public static readonly string[] PatternAngleTip = {
      "Hatch pattern angle (HPANG)",
      "Угол поворота образца штриховки (HPANG)",
      "Angolo del modello di tratteggio (HPANG)",
      "Winkel des Schraffurmusters (HPANG)",
      "填充图案角度 (HPANG)",
      "Ángulo del patrón de sombreado (HPANG)",
      "Angle du motif de hachures (HPANG)",
      "Tarama deseni açısı (HPANG)"
    };

    public static readonly string[] PatternScale = {
      "Pattern scale",
      "Масштаб образца",
      "Scala modello",
      "Musterskalierung",
      "图案比例",
      "Escala de patrón",
      "Echelle du motif",
      "Desen ölçeği"
    };

    public static readonly string[] PatternScaleTip = {
      "Scale of a predefined or custom pattern (HPSCALE)",
      "Масштаб стандартного или другого образца (HPSCALE)",
      "Scala del modello predefinito o personalizzato (HPSCALE)",
      "Skalierung eines vordefinierten oder angepassten Musters (HPSCALE)",
      "预定义或自定义图案的比例 (HPSCALE)",
      "Escala del patrón predefinido o personalizado (HPSCALE)",
      "Echelle d'un motif prédéfini ou personnalisé (HPSCALE)",
      "Önceden tanımlı veya özel desen ölçeği (HPSCALE)"
    };

    public static readonly string[] PatternSpace = {
      "Spacing",
      "Интервал",
      "Spaziatura",
      "Abstand",
      "间距",
      "Espaciado",
      "Espacement",
      "Aralık"
    };

    public static readonly string[] PatternSpaceTip = {
      "Line spacing of a user-defined pattern (HPSPACE)",
      "Расстояние между линиями пользовательского образца (HPSPACE)",
      "Spaziatura delle linee del modello definito dall'utente (HPSPACE)",
      "Linienabstand eines benutzerdefinierten Musters (HPSPACE)",
      "用户定义图案的线间距 (HPSPACE)",
      "Espaciado de líneas del patrón definido por el usuario (HPSPACE)",
      "Espacement des lignes du motif défini par l'utilisateur (HPSPACE)",
      "Kullanıcı tanımlı desenin çizgi aralığı (HPSPACE)"
    };

    public static readonly string[] PatternDouble = {
      "Double",
      "Двойная",
      "Doppio",
      "Doppelt",
      "双向",
      "Doble",
      "Double",
      "Çift"
    };

    public static readonly string[] PatternDoubleTip = {
      "Crossed lines for a user-defined pattern (HPDOUBLE)",
      "Перекрестные линии для пользовательского образца (HPDOUBLE)",
      "Linee incrociate per il modello definito dall'utente (HPDOUBLE)",
      "Gekreuzte Linien für benutzerdefiniertes Muster (HPDOUBLE)",
      "用户定义图案的交叉线 (HPDOUBLE)",
      "Líneas cruzadas para patrón definido por el usuario (HPDOUBLE)",
      "Lignes croisées pour motif défini par l'utilisateur (HPDOUBLE)",
      "Kullanıcı tanımlı desen için çapraz çizgiler (HPDOUBLE)"
    };

    public static readonly string[] BackgroundColor = {
      "Background color",
      "Цвет фона",
      "Colore di sfondo",
      "Hintergrundfarbe",
      "背景色",
      "Color de fondo",
      "Couleur d'arrière-plan",
      "Arka plan rengi"
    };

    public static readonly string[] BackgroundColorTip = {
      "Hatch background color. ByBlock or None - no background (HPBACKGROUNDCOLOR)",
      "Цвет фона штриховки. ПоБлоку или Нет - без фона (HPBACKGROUNDCOLOR)",
      "Colore di sfondo del tratteggio. DaBlocco o Nessuno - senza sfondo (HPBACKGROUNDCOLOR)",
      "Hintergrundfarbe der Schraffur. VonBlock oder Keine - kein Hintergrund (HPBACKGROUNDCOLOR)",
      "填充背景色。ByBlock 或 无 - 无背景 (HPBACKGROUNDCOLOR)",
      "Color de fondo del sombreado. PorBloque o Ninguno - sin fondo (HPBACKGROUNDCOLOR)",
      "Couleur d'arrière-plan de la hachure. DuBloc ou Aucune - sans fond (HPBACKGROUNDCOLOR)",
      "Tarama arka plan rengi. BlokRengi veya Yok - arka plan yok (HPBACKGROUNDCOLOR)"
    };

    public static readonly string[] GradientType = {
      "Gradient type",
      "Тип градиента",
      "Tipo di sfumatura",
      "Verlaufstyp",
      "渐变类型",
      "Tipo de degradado",
      "Type de dégradé",
      "Gradyan tipi"
    };

    public static readonly string[] GradientTypeTip = {
      "Predefined or user-defined gradient",
      "Стандартный или пользовательский градиент",
      "Sfumatura predefinita o definita dall'utente",
      "Vordefinierter oder benutzerdefinierter Verlauf",
      "预定义或用户定义的渐变",
      "Degradado predefinido o definido por el usuario",
      "Dégradé prédéfini ou défini par l'utilisateur",
      "Önceden tanımlı veya kullanıcı tanımlı gradyan"
    };

    public static readonly string[] GradientName = {
      "Gradient name",
      "Имя градиента",
      "Nome sfumatura",
      "Verlaufsname",
      "渐变名称",
      "Nombre de degradado",
      "Nom du dégradé",
      "Gradyan adı"
    };

    public static readonly string[] GradientNameTip = {
      "LINEAR, CYLINDER, INVCYLINDER, SPHERICAL, HEMISPHERICAL, CURVED and INV* variants",
      "LINEAR, CYLINDER, INVCYLINDER, SPHERICAL, HEMISPHERICAL, CURVED и варианты INV*",
      "LINEAR, CYLINDER, INVCYLINDER, SPHERICAL, HEMISPHERICAL, CURVED e varianti INV*",
      "LINEAR, CYLINDER, INVCYLINDER, SPHERICAL, HEMISPHERICAL, CURVED und INV*-Varianten",
      "LINEAR、CYLINDER、INVCYLINDER、SPHERICAL、HEMISPHERICAL、CURVED 及 INV* 变体",
      "LINEAR, CYLINDER, INVCYLINDER, SPHERICAL, HEMISPHERICAL, CURVED y variantes INV*",
      "LINEAR, CYLINDER, INVCYLINDER, SPHERICAL, HEMISPHERICAL, CURVED et variantes INV*",
      "LINEAR, CYLINDER, INVCYLINDER, SPHERICAL, HEMISPHERICAL, CURVED ve INV* varyantları"
    };

    public static readonly string[] GradientAngle = {
      "Gradient angle",
      "Угол градиента",
      "Angolo sfumatura",
      "Verlaufswinkel",
      "渐变角度",
      "Ángulo de degradado",
      "Angle du dégradé",
      "Gradyan açısı"
    };

    public static readonly string[] GradientAngleTip = {
      "Gradient fill angle (HPANG)",
      "Угол градиентной заливки (HPANG)",
      "Angolo del riempimento sfumato (HPANG)",
      "Winkel der Verlaufsfüllung (HPANG)",
      "渐变填充角度 (HPANG)",
      "Ángulo del relleno degradado (HPANG)",
      "Angle du remplissage dégradé (HPANG)",
      "Gradyan dolgu açısı (HPANG)"
    };

    public static readonly string[] GradientShift = {
      "Gradient shift",
      "Смещение градиента",
      "Spostamento sfumatura",
      "Verlaufsverschiebung",
      "渐变偏移",
      "Desplazamiento de degradado",
      "Décalage du dégradé",
      "Gradyan kayması"
    };

    public static readonly string[] GradientShiftTip = {
      "0 - centered gradient, up to 1 - shifted (Centered = No)",
      "0 - центрированный градиент, до 1 - смещенный (Центрированный = Нет)",
      "0 - sfumatura centrata, fino a 1 - spostata (Centrata = No)",
      "0 - zentrierter Verlauf, bis 1 - verschoben (Zentriert = Nein)",
      "0 - 居中渐变，最大 1 - 偏移（居中 = 否）",
      "0 - degradado centrado, hasta 1 - desplazado (Centrado = No)",
      "0 - dégradé centré, jusqu'à 1 - décalé (Centré = Non)",
      "0 - ortalanmış gradyan, 1'e kadar - kaydırılmış (Ortalanmış = Hayır)"
    };

    public static readonly string[] GradientOneColorMode = {
      "One color",
      "Одноцветный",
      "Un colore",
      "Einfarbig",
      "单色",
      "Un color",
      "Une couleur",
      "Tek renk"
    };

    public static readonly string[] GradientOneColorModeTip = {
      "One-color gradient with tint instead of two colors",
      "Одноцветный градиент с оттенком вместо двух цветов",
      "Sfumatura a un colore con tinta invece di due colori",
      "Einfarbiger Verlauf mit Tönung statt zweier Farben",
      "使用色调的单色渐变，而不是双色",
      "Degradado de un color con matiz en lugar de dos colores",
      "Dégradé à une couleur avec teinte au lieu de deux couleurs",
      "İki renk yerine tonlu tek renkli gradyan"
    };

    public static readonly string[] ShadeTintValue = {
      "Tint",
      "Оттенок",
      "Tinta",
      "Tönung",
      "色调",
      "Matiz",
      "Teinte",
      "Ton"
    };

    public static readonly string[] ShadeTintValueTip = {
      "Tint of a one-color gradient: 0 - dark, 1 - light (GFCLRLUM)",
      "Оттенок одноцветного градиента: 0 - темный, 1 - светлый (GFCLRLUM)",
      "Tinta della sfumatura a un colore: 0 - scura, 1 - chiara (GFCLRLUM)",
      "Tönung des einfarbigen Verlaufs: 0 - dunkel, 1 - hell (GFCLRLUM)",
      "单色渐变的色调：0 - 暗，1 - 明 (GFCLRLUM)",
      "Matiz del degradado de un color: 0 - oscuro, 1 - claro (GFCLRLUM)",
      "Teinte du dégradé à une couleur : 0 - sombre, 1 - clair (GFCLRLUM)",
      "Tek renkli gradyan tonu: 0 - koyu, 1 - açık (GFCLRLUM)"
    };

    public static readonly string[] Associative = {
      "Associative",
      "Ассоциативная",
      "Associativo",
      "Assoziativ",
      "关联",
      "Asociativo",
      "Associative",
      "İlişkili"
    };

    public static readonly string[] AssociativeTip = {
      "Hatch is updated when its boundary changes",
      "Штриховка обновляется при изменении контура",
      "Il tratteggio si aggiorna al variare del contorno",
      "Schraffur wird bei Änderung der Umgrenzung aktualisiert",
      "边界改变时更新填充",
      "El sombreado se actualiza al cambiar el contorno",
      "La hachure est mise à jour lorsque son contour change",
      "Sınır değiştiğinde tarama güncellenir"
    };

    public static readonly string[] HatchStyle = {
      "Island detection style",
      "Стиль обнаружения островков",
      "Stile rilevamento isole",
      "Inselerkennungsstil",
      "孤岛检测样式",
      "Estilo de detección de islas",
      "Style de détection des îlots",
      "Ada algılama stili"
    };

    public static readonly string[] HatchStyleTip = {
      "Normal, Outer or Ignore (HPISLANDDETECTION)",
      "Нормальный, Внешний или Игнорировать (HPISLANDDETECTION)",
      "Normale, Esterno o Ignora (HPISLANDDETECTION)",
      "Normal, Außen oder Ignorieren (HPISLANDDETECTION)",
      "普通、外部或忽略 (HPISLANDDETECTION)",
      "Normal, Exterior u Omitir (HPISLANDDETECTION)",
      "Normal, Extérieur ou Ignorer (HPISLANDDETECTION)",
      "Normal, Dış veya Yoksay (HPISLANDDETECTION)"
    };

    public static readonly string[] Origin = {
      "Origin",
      "Исходная точка",
      "Origine",
      "Ursprung",
      "原点",
      "Origen",
      "Origine",
      "Başlangıç noktası"
    };

    public static readonly string[] OriginTip = {
      "Hatch pattern origin (HPORIGIN)",
      "Исходная точка образца штриховки (HPORIGIN)",
      "Origine del modello di tratteggio (HPORIGIN)",
      "Ursprung des Schraffurmusters (HPORIGIN)",
      "填充图案原点 (HPORIGIN)",
      "Origen del patrón de sombreado (HPORIGIN)",
      "Origine du motif de hachures (HPORIGIN)",
      "Tarama deseni başlangıç noktası (HPORIGIN)"
    };

    public static readonly string[] Elevation = {
      "Elevation",
      "Уровень",
      "Elevazione",
      "Erhebung",
      "标高",
      "Elevación",
      "Elévation",
      "Yükseklik"
    };

    public static readonly string[] ElevationTip = {
      "Z coordinate of the object plane",
      "Координата Z плоскости объекта",
      "Coordinata Z del piano dell'oggetto",
      "Z-Koordinate der Objektebene",
      "对象平面的 Z 坐标",
      "Coordenada Z del plano del objeto",
      "Coordonnée Z du plan de l'objet",
      "Nesne düzleminin Z koordinatı"
    };

    public static readonly string[] NumberOfLoops = {
      "Number of loops",
      "Число контуров",
      "Numero di contorni",
      "Anzahl der Umgrenzungen",
      "边界数",
      "Número de contornos",
      "Nombre de contours",
      "Sınır sayısı"
    };

    public static readonly string[] NumberOfLoopsTip = {
      "Number of boundary loops including islands",
      "Число контуров, включая островки",
      "Numero di contorni incluse le isole",
      "Anzahl der Umgrenzungen einschließlich Inseln",
      "包括孤岛在内的边界数",
      "Número de contornos incluidas las islas",
      "Nombre de contours, îlots compris",
      "Adalar dahil sınır sayısı"
    };

    public static readonly string[] NumberOfHatchLines = {
      "Number of hatch lines",
      "Число линий штриховки",
      "Numero di linee di tratteggio",
      "Anzahl der Schraffurlinien",
      "填充线数",
      "Número de líneas de sombreado",
      "Nombre de lignes de hachure",
      "Tarama çizgisi sayısı"
    };

    public static readonly string[] NumberOfHatchLinesTip = {
      "Number of computed pattern line segments. Large values slow down the drawing",
      "Число вычисленных отрезков образца. Большие значения замедляют работу с чертежом",
      "Numero di segmenti calcolati del modello. Valori elevati rallentano il disegno",
      "Anzahl berechneter Mustersegmente. Große Werte verlangsamen die Zeichnung",
      "计算出的图案线段数。数值大会降低图形速度",
      "Número de segmentos de patrón calculados. Valores grandes ralentizan el dibujo",
      "Nombre de segments de motif calculés. Les grandes valeurs ralentissent le dessin",
      "Hesaplanan desen çizgi parçası sayısı. Büyük değerler çizimi yavaşlatır"
    };

    public static readonly string[] NumberOfPatternDefinitions = {
      "Pattern definitions",
      "Строк в образце",
      "Definizioni del modello",
      "Musterdefinitionen",
      "图案定义数",
      "Definiciones de patrón",
      "Définitions du motif",
      "Desen tanımları"
    };

    public static readonly string[] NumberOfPatternDefinitionsTip = {
      "Number of line families in the pattern definition",
      "Число семейств линий в описании образца",
      "Numero di famiglie di linee nella definizione del modello",
      "Anzahl der Linienfamilien in der Musterdefinition",
      "图案定义中的线族数",
      "Número de familias de líneas en la definición del patrón",
      "Nombre de familles de lignes dans la définition du motif",
      "Desen tanımındaki çizgi ailesi sayısı"
    };

    public static readonly string[] HasFrame = {
      "Frame",
      "Рамка",
      "Cornice",
      "Rahmen",
      "边框",
      "Marco",
      "Cadre",
      "Çerçeve"
    };

    public static readonly string[] HasFrameTip = {
      "Wipeout frame is displayed (WIPEOUTFRAME)",
      "Отображается рамка маскировки (WIPEOUTFRAME)",
      "La cornice della copertura è visualizzata (WIPEOUTFRAME)",
      "Rahmen der Abdeckung wird angezeigt (WIPEOUTFRAME)",
      "显示区域覆盖边框 (WIPEOUTFRAME)",
      "Se muestra el marco de la cobertura (WIPEOUTFRAME)",
      "Le cadre du nettoyage est affiché (WIPEOUTFRAME)",
      "Silme çerçevesi görüntülenir (WIPEOUTFRAME)"
    };

    public static readonly string[] DimensionStyleName = {
      "Dim style",
      "Размерный стиль",
      "Stile di quota",
      "Bemaßungsstil",
      "标注样式",
      "Estilo de cota",
      "Style de cote",
      "Ölçü stili"
    };

    public static readonly string[] DimensionStyleNameTip = {
      "Dimension style name that controls the leader appearance",
      "Имя размерного стиля, определяющего вид выноски",
      "Nome dello stile di quota che controlla l'aspetto della direttrice",
      "Name des Bemaßungsstils, der das Aussehen der Führung steuert",
      "控制引线外观的标注样式名称",
      "Nombre del estilo de cota que controla el aspecto de la directriz",
      "Nom du style de cote qui contrôle l'aspect de la ligne de repère",
      "Kılavuz görünümünü belirleyen ölçü stili adı"
    };

    public static readonly string[] HasArrowHead = {
      "Arrowhead",
      "Стрелка",
      "Punta di freccia",
      "Pfeilspitze",
      "箭头",
      "Punta de flecha",
      "Pointe de flèche",
      "Ok ucu"
    };

    public static readonly string[] HasArrowHeadTip = {
      "Leader has an arrowhead",
      "Выноска имеет стрелку",
      "La direttrice ha la punta di freccia",
      "Führung hat eine Pfeilspitze",
      "引线带箭头",
      "La directriz tiene punta de flecha",
      "La ligne de repère a une pointe de flèche",
      "Kılavuzun ok ucu var"
    };

    public static readonly string[] IsSplined = {
      "Spline",
      "Сплайн",
      "Spline",
      "Spline",
      "样条曲线",
      "Spline",
      "Spline",
      "Spline"
    };

    public static readonly string[] IsSplinedTip = {
      "Leader line is a spline (otherwise straight segments)",
      "Линия выноски - сплайн (иначе прямые отрезки)",
      "La linea della direttrice è una spline (altrimenti segmenti retti)",
      "Führungslinie ist ein Spline (sonst gerade Segmente)",
      "引线为样条曲线（否则为直线段）",
      "La línea de directriz es spline (si no, segmentos rectos)",
      "La ligne de repère est une spline (sinon segments droits)",
      "Kılavuz çizgisi spline (aksi halde düz parçalar)"
    };

    public static readonly string[] HasHookLine = {
      "Hook line",
      "Полка",
      "Linea di aggancio",
      "Hakenlinie",
      "钩线",
      "Línea de conexión",
      "Ligne d'attache",
      "Kanca çizgisi"
    };

    public static readonly string[] HasHookLineTip = {
      "Leader has a horizontal hook line before the annotation",
      "Выноска имеет горизонтальную полку перед пояснением",
      "La direttrice ha una linea di aggancio orizzontale prima dell'annotazione",
      "Führung hat eine horizontale Hakenlinie vor der Beschriftung",
      "引线在注释前有水平钩线",
      "La directriz tiene una línea de conexión horizontal antes de la anotación",
      "La ligne de repère a une ligne d'attache horizontale avant l'annotation",
      "Kılavuzun açıklamadan önce yatay kanca çizgisi var"
    };

    public static readonly string[] NumVertices = {
      "Number of vertices",
      "Число вершин",
      "Numero di vertici",
      "Anzahl der Scheitelpunkte",
      "顶点数",
      "Número de vértices",
      "Nombre de sommets",
      "Köşe sayısı"
    };

    public static readonly string[] NumVerticesTip = {
      "Number of leader line vertices",
      "Число вершин линии выноски",
      "Numero di vertici della linea di direttrice",
      "Anzahl der Scheitelpunkte der Führungslinie",
      "引线顶点数",
      "Número de vértices de la línea de directriz",
      "Nombre de sommets de la ligne de repère",
      "Kılavuz çizgisi köşe sayısı"
    };

    public static readonly string[] FirstVertex = {
      "First vertex",
      "Первая вершина",
      "Primo vertice",
      "Erster Scheitelpunkt",
      "第一个顶点",
      "Primer vértice",
      "Premier sommet",
      "İlk köşe"
    };

    public static readonly string[] FirstVertexTip = {
      "Leader start point (arrowhead)",
      "Начальная точка выноски (стрелка)",
      "Punto iniziale della direttrice (freccia)",
      "Startpunkt der Führung (Pfeilspitze)",
      "引线起点（箭头）",
      "Punto inicial de la directriz (flecha)",
      "Point de départ de la ligne de repère (flèche)",
      "Kılavuz başlangıç noktası (ok ucu)"
    };

    public static readonly string[] LastVertex = {
      "Last vertex",
      "Последняя вершина",
      "Ultimo vertice",
      "Letzter Scheitelpunkt",
      "最后一个顶点",
      "Último vértice",
      "Dernier sommet",
      "Son köşe"
    };

    public static readonly string[] LastVertexTip = {
      "Leader end point (near the annotation)",
      "Конечная точка выноски (у пояснения)",
      "Punto finale della direttrice (vicino all'annotazione)",
      "Endpunkt der Führung (bei der Beschriftung)",
      "引线终点（靠近注释）",
      "Punto final de la directriz (junto a la anotación)",
      "Point final de la ligne de repère (près de l'annotation)",
      "Kılavuz bitiş noktası (açıklamanın yanında)"
    };

    public static readonly string[] Annotation = {
      "Annotation",
      "Пояснение",
      "Annotazione",
      "Beschriftung",
      "注释",
      "Anotación",
      "Annotation",
      "Açıklama"
    };

    public static readonly string[] AnnotationTip = {
      "Handle of the associated annotation object (text, block or tolerance)",
      "Handle связанного объекта пояснения (текст, блок или допуск)",
      "Handle dell'oggetto di annotazione associato (testo, blocco o tolleranza)",
      "Handle des zugehörigen Beschriftungsobjekts (Text, Block oder Toleranz)",
      "关联注释对象（文字、块或公差）的句柄",
      "Handle del objeto de anotación asociado (texto, bloque o tolerancia)",
      "Handle de l'objet d'annotation associé (texte, bloc ou tolérance)",
      "İlişkili açıklama nesnesinin tanıtıcısı (metin, blok veya tolerans)"
    };

    public static readonly string[] AnnoType = {
      "Annotation type",
      "Тип пояснения",
      "Tipo di annotazione",
      "Beschriftungstyp",
      "注释类型",
      "Tipo de anotación",
      "Type d'annotation",
      "Açıklama tipi"
    };

    public static readonly string[] AnnoTypeTip = {
      "MText, Tolerance, BlockReference or NoAnnotation",
      "Мтекст, допуск, блок или без пояснения",
      "Testo multilinea, tolleranza, blocco o nessuna annotazione",
      "MText, Toleranz, Block oder keine Beschriftung",
      "多行文字、公差、块或无注释",
      "Texto de líneas múltiples, tolerancia, bloque o sin anotación",
      "Texte multiligne, tolérance, bloc ou aucune annotation",
      "Çok satırlı metin, tolerans, blok veya açıklama yok"
    };

    public static readonly string[] AnnoHeight = {
      "Annotation height",
      "Высота пояснения",
      "Altezza annotazione",
      "Beschriftungshöhe",
      "注释高度",
      "Altura de anotación",
      "Hauteur d'annotation",
      "Açıklama yüksekliği"
    };

    public static readonly string[] AnnoWidth = {
      "Annotation width",
      "Ширина пояснения",
      "Larghezza annotazione",
      "Beschriftungsbreite",
      "注释宽度",
      "Anchura de anotación",
      "Largeur d'annotation",
      "Açıklama genişliği"
    };

    public static readonly string[] AnnotationOffset = {
      "Annotation offset",
      "Смещение пояснения",
      "Offset annotazione",
      "Beschriftungsversatz",
      "注释偏移",
      "Desfase de anotación",
      "Décalage d'annotation",
      "Açıklama ötelemesi"
    };

    public static readonly string[] AnnotationOffsetTip = {
      "Offset of the annotation from the leader end point",
      "Смещение пояснения от конечной точки выноски",
      "Offset dell'annotazione dal punto finale della direttrice",
      "Versatz der Beschriftung vom Endpunkt der Führung",
      "注释相对引线终点的偏移",
      "Desfase de la anotación desde el punto final de la directriz",
      "Décalage de l'annotation par rapport au point final de la ligne de repère",
      "Açıklamanın kılavuz bitiş noktasından ötelemesi"
    };

    public static readonly string[] NumRows = {
      "Rows",
      "Строки",
      "Righe",
      "Zeilen",
      "行数",
      "Filas",
      "Lignes",
      "Satırlar"
    };

    public static readonly string[] NumRowsTip = {
      "Number of table rows",
      "Число строк таблицы",
      "Numero di righe della tabella",
      "Anzahl der Tabellenzeilen",
      "表格行数",
      "Número de filas de la tabla",
      "Nombre de lignes du tableau",
      "Tablo satır sayısı"
    };

    public static readonly string[] NumColumns = {
      "Columns",
      "Столбцы",
      "Colonne",
      "Spalten",
      "列数",
      "Columnas",
      "Colonnes",
      "Sütunlar"
    };

    public static readonly string[] NumColumnsTip = {
      "Number of table columns",
      "Число столбцов таблицы",
      "Numero di colonne della tabella",
      "Anzahl der Tabellenspalten",
      "表格列数",
      "Número de columnas de la tabla",
      "Nombre de colonnes du tableau",
      "Tablo sütun sayısı"
    };

    public static readonly string[] MinimumTableWidth = {
      "Minimum table width",
      "Минимальная ширина таблицы",
      "Larghezza minima tabella",
      "Minimale Tabellenbreite",
      "最小表格宽度",
      "Anchura mínima de tabla",
      "Largeur minimale du tableau",
      "En küçük tablo genişliği"
    };

    public static readonly string[] MinimumTableHeight = {
      "Minimum table height",
      "Минимальная высота таблицы",
      "Altezza minima tabella",
      "Minimale Tabellenhöhe",
      "最小表格高度",
      "Altura mínima de tabla",
      "Hauteur minimale du tableau",
      "En küçük tablo yüksekliği"
    };

    public static readonly string[] Direction = {
      "Horizontal direction",
      "Горизонтальное направление",
      "Direzione orizzontale",
      "Horizontale Richtung",
      "水平方向",
      "Dirección horizontal",
      "Direction horizontale",
      "Yatay yön"
    };

    public static readonly string[] DirectionTip = {
      "Direction vector of the table X axis",
      "Вектор направления оси X таблицы",
      "Vettore di direzione dell'asse X della tabella",
      "Richtungsvektor der X-Achse der Tabelle",
      "表格 X 轴方向向量",
      "Vector de dirección del eje X de la tabla",
      "Vecteur de direction de l'axe X du tableau",
      "Tablo X ekseni yön vektörü"
    };

    public static readonly string[] BreakEnabled = {
      "Table breaks enabled",
      "Разрывы таблицы",
      "Interruzioni tabella attivate",
      "Tabellenumbrüche aktiviert",
      "启用表格打断",
      "Cortes de tabla activados",
      "Coupures de tableau activées",
      "Tablo kesmeleri etkin"
    };

    public static readonly string[] BreakEnabledTip = {
      "Table can be broken into several parts",
      "Таблицу можно разбить на несколько частей",
      "La tabella può essere divisa in più parti",
      "Tabelle kann in mehrere Teile umbrochen werden",
      "表格可以打断为多个部分",
      "La tabla se puede cortar en varias partes",
      "Le tableau peut être coupé en plusieurs parties",
      "Tablo birkaç parçaya bölünebilir"
    };

    public static readonly string[] BreakFlowDirection = {
      "Break direction",
      "Направление разрыва",
      "Direzione interruzione",
      "Umbruchrichtung",
      "打断方向",
      "Dirección de corte",
      "Direction de coupure",
      "Kesme yönü"
    };

    public static readonly string[] BreakFlowDirectionTip = {
      "Direction in which table parts are placed: right, left or down",
      "Направление размещения частей таблицы: вправо, влево или вниз",
      "Direzione in cui vengono disposte le parti della tabella: destra, sinistra o giù",
      "Richtung, in der Tabellenteile angeordnet werden: rechts, links oder unten",
      "表格各部分放置方向：右、左或下",
      "Dirección de colocación de las partes de la tabla: derecha, izquierda o abajo",
      "Direction de placement des parties du tableau : droite, gauche ou bas",
      "Tablo parçalarının yerleştirme yönü: sağ, sol veya aşağı"
    };

    public static readonly string[] BreakOptions = {
      "Break options",
      "Параметры разрыва",
      "Opzioni di interruzione",
      "Umbruchoptionen",
      "打断选项",
      "Opciones de corte",
      "Options de coupure",
      "Kesme seçenekleri"
    };

    public static readonly string[] BreakOptionsTip = {
      "Flags: 1 - enable breaks, 2 - repeat top labels, 4 - repeat bottom labels, 8 - allow manual positions, 16 - allow manual heights",
      "Флаги: 1 - разрешить разрывы, 2 - повторять заголовки сверху, 4 - повторять снизу, 8 - ручное положение частей, 16 - ручная высота частей",
      "Flag: 1 - interruzioni, 2 - ripeti etichette superiori, 4 - ripeti etichette inferiori, 8 - posizioni manuali, 16 - altezze manuali",
      "Flags: 1 - Umbrüche, 2 - obere Beschriftungen wiederholen, 4 - untere wiederholen, 8 - manuelle Positionen, 16 - manuelle Höhen",
      "标志：1 - 启用打断，2 - 重复上部标签，4 - 重复底部标签，8 - 允许手动位置，16 - 允许手动高度",
      "Indicadores: 1 - cortes, 2 - repetir etiquetas superiores, 4 - repetir inferiores, 8 - posiciones manuales, 16 - alturas manuales",
      "Indicateurs : 1 - coupures, 2 - répéter les étiquettes du haut, 4 - répéter celles du bas, 8 - positions manuelles, 16 - hauteurs manuelles",
      "Bayraklar: 1 - kesmeler, 2 - üst etiketleri tekrarla, 4 - alt etiketleri tekrarla, 8 - el ile konum, 16 - el ile yükseklik"
    };

    public static readonly string[] AnnoAllVisible = {
      "Show annotative objects",
      "Показать аннотативные объекты",
      "Mostra oggetti annotativi",
      "Beschriftungsobjekte anzeigen",
      "显示注释性对象",
      "Mostrar objetos anotativos",
      "Afficher les objets annotatifs",
      "Açıklayıcı nesneleri göster"
    };

    public static readonly string[] AnnoAllVisibleTip = {
      "Show annotative objects of all scales on the layout (ANNOALLVISIBLE)",
      "Показывать на листе аннотативные объекты всех масштабов (ANNOALLVISIBLE)",
      "Mostra nel layout gli oggetti annotativi di tutte le scale (ANNOALLVISIBLE)",
      "Beschriftungsobjekte aller Maßstäbe im Layout anzeigen (ANNOALLVISIBLE)",
      "在布局中显示所有比例的注释性对象 (ANNOALLVISIBLE)",
      "Mostrar en la presentación los objetos anotativos de todas las escalas (ANNOALLVISIBLE)",
      "Afficher dans la présentation les objets annotatifs de toutes les échelles (ANNOALLVISIBLE)",
      "Düzende tüm ölçeklerdeki açıklayıcı nesneleri göster (ANNOALLVISIBLE)"
    };

    public static readonly string[] CurrentViewport = {
      "Current viewport",
      "Текущий видовой экран",
      "Finestra corrente",
      "Aktuelles Ansichtsfenster",
      "当前视口",
      "Ventana gráfica actual",
      "Fenêtre courante",
      "Geçerli görünüm penceresi"
    };

    public static readonly string[] CurrentViewportTip = {
      "Handle of the active viewport of the layout",
      "Handle активного видового экрана листа",
      "Handle della finestra attiva del layout",
      "Handle des aktiven Ansichtsfensters des Layouts",
      "布局中活动视口的句柄",
      "Handle de la ventana gráfica activa de la presentación",
      "Handle de la fenêtre active de la présentation",
      "Düzenin etkin görünüm penceresi tanıtıcısı"
    };

    public static readonly string[] SourceType = {
      "Source",
      "Источник",
      "Origine",
      "Quelle",
      "源",
      "Origen",
      "Source",
      "Kaynak"
    };

    public static readonly string[] SourceTypeTip = {
      "Drawing view source: model space or Inventor model",
      "Источник вида: пространство модели или модель Inventor",
      "Origine della vista: spazio modello o modello Inventor",
      "Quelle der Ansicht: Modellbereich oder Inventor-Modell",
      "视图源：模型空间或 Inventor 模型",
      "Origen de la vista: espacio modelo o modelo de Inventor",
      "Source de la vue : espace objet ou modèle Inventor",
      "Görünüş kaynağı: model alanı veya Inventor modeli"
    };

    public static readonly string[] ViewStyle = {
      "Display style",
      "Стиль отображения",
      "Stile di visualizzazione",
      "Anzeigestil",
      "显示样式",
      "Estilo de visualización",
      "Style d'affichage",
      "Görüntü stili"
    };

    public static readonly string[] ViewStyleTip = {
      "Visible lines, visible and hidden lines, shaded",
      "Видимые линии, видимые и скрытые линии, тонирование",
      "Linee visibili, visibili e nascoste, ombreggiato",
      "Sichtbare Linien, sichtbare und verdeckte Linien, schattiert",
      "可见线、可见线和隐藏线、着色",
      "Líneas visibles, visibles y ocultas, sombreado",
      "Lignes visibles, visibles et cachées, ombré",
      "Görünür çizgiler, görünür ve gizli çizgiler, gölgeli"
    };

    public static readonly string[] InventorFileReference = {
      "Inventor file",
      "Файл Inventor",
      "File Inventor",
      "Inventor-Datei",
      "Inventor 文件",
      "Archivo de Inventor",
      "Fichier Inventor",
      "Inventor dosyası"
    };

    public static readonly string[] RotationAngle = {
      "Rotation",
      "Поворот",
      "Rotazione",
      "Drehung",
      "旋转",
      "Rotación",
      "Rotation",
      "Döndürme"
    };

    public static readonly string[] RotationAngleTip = {
      "Rotation angle of the drawing view",
      "Угол поворота вида",
      "Angolo di rotazione della vista",
      "Drehwinkel der Ansicht",
      "视图的旋转角度",
      "Ángulo de rotación de la vista",
      "Angle de rotation de la vue",
      "Görünüşün döndürme açısı"
    };

    public static readonly string[] InsertionPoint = {
      "Insertion point",
      "Точка вставки",
      "Punto di inserimento",
      "Einfügepunkt",
      "插入点",
      "Punto de inserción",
      "Point d'insertion",
      "Ekleme noktası"
    };

    public static readonly string[] IsFirstAngleProjection = {
      "First angle projection",
      "Проекция первого угла",
      "Proiezione primo diedro",
      "Projektion erster Winkel",
      "第一角投影",
      "Proyección del primer ángulo",
      "Projection du premier dièdre",
      "Birinci açı izdüşümü"
    };

    public static readonly string[] IsFirstAngleProjectionTip = {
      "First angle (ISO, European) or third angle (ANSI) projection",
      "Проекция первого угла (ISO, ЕСКД) или третьего угла (ANSI)",
      "Proiezione primo diedro (ISO, europea) o terzo diedro (ANSI)",
      "Projektion erster Winkel (ISO, europäisch) oder dritter Winkel (ANSI)",
      "第一角投影（ISO，欧洲）或第三角投影（ANSI）",
      "Proyección del primer ángulo (ISO, europea) o tercer ángulo (ANSI)",
      "Projection du premier dièdre (ISO, européenne) ou troisième dièdre (ANSI)",
      "Birinci açı (ISO, Avrupa) veya üçüncü açı (ANSI) izdüşümü"
    };

    public static readonly string[] ShadedDPI = {
      "Shaded DPI",
      "Разрешение тонирования, dpi",
      "DPI ombreggiato",
      "Schattierungs-DPI",
      "着色 DPI",
      "PPP de sombreado",
      "PPP ombré",
      "Gölgeli DPI"
    };

    public static readonly string[] ShadedDPITip = {
      "Resolution of shaded drawing views",
      "Разрешение тонированных видов",
      "Risoluzione delle viste ombreggiate",
      "Auflösung schattierter Ansichten",
      "着色视图的分辨率",
      "Resolución de las vistas sombreadas",
      "Résolution des vues ombrées",
      "Gölgeli görünüşlerin çözünürlüğü"
    };

    public static readonly string[] DynamicDimension = {
      "Dynamic dimension",
      "Динамический размер",
      "Quota dinamica",
      "Dynamische Bemaßung",
      "动态标注",
      "Cota dinámica",
      "Cote dynamique",
      "Dinamik ölçü"
    };

    public static readonly string[] DynamicDimensionTip = {
      "Temporary dimension used for dynamic input and grip editing",
      "Временный размер для динамического ввода и редактирования ручками",
      "Quota temporanea per l'input dinamico e la modifica con grip",
      "Temporäre Bemaßung für dynamische Eingabe und Griffbearbeitung",
      "用于动态输入和夹点编辑的临时标注",
      "Cota temporal para entrada dinámica y edición con pinzamientos",
      "Cote temporaire pour la saisie dynamique et l'édition par poignées",
      "Dinamik giriş ve tutamaç düzenleme için geçici ölçü"
    };

    public static readonly string[] DimBlock = {
      "Dimension block",
      "Блок размера",
      "Blocco quota",
      "Bemaßungsblock",
      "标注块",
      "Bloque de cota",
      "Bloc de cote",
      "Ölçü bloğu"
    };

    public static readonly string[] DimBlockTip = {
      "Handle of the anonymous block with dimension graphics",
      "Handle анонимного блока с графикой размера",
      "Handle del blocco anonimo con la grafica della quota",
      "Handle des anonymen Blocks mit der Bemaßungsgrafik",
      "包含标注图形的匿名块句柄",
      "Handle del bloque anónimo con los gráficos de la cota",
      "Handle du bloc anonyme contenant les graphismes de la cote",
      "Ölçü grafiklerini içeren anonim blok tanıtıcısı"
    };

    public static readonly string[] DimBlockPosition = {
      "Dimension block position",
      "Положение блока размера",
      "Posizione blocco quota",
      "Position des Bemaßungsblocks",
      "标注块位置",
      "Posición del bloque de cota",
      "Position du bloc de cote",
      "Ölçü bloğu konumu"
    };

    public static readonly string[] CenterMarkType = {
      "Center mark type",
      "Тип маркера центра",
      "Tipo contrassegno centro",
      "Mittelpunktmarkierungstyp",
      "圆心标记类型",
      "Tipo de marca de centro",
      "Type de marque de centre",
      "Merkez işareti tipi"
    };

    public static readonly string[] CenterMarkTypeTip = {
      "Mark, line or none (DIMCEN sign)",
      "Маркер, линия или нет (знак DIMCEN)",
      "Contrassegno, linea o nessuno (segno di DIMCEN)",
      "Markierung, Linie oder keine (Vorzeichen von DIMCEN)",
      "标记、直线或无（DIMCEN 的符号）",
      "Marca, línea o ninguna (signo de DIMCEN)",
      "Marque, ligne ou aucune (signe de DIMCEN)",
      "İşaret, çizgi veya yok (DIMCEN işareti)"
    };

    public static readonly string[] CenterMarkSize = {
      "Center mark size",
      "Размер маркера центра",
      "Dimensione contrassegno centro",
      "Größe der Mittelpunktmarkierung",
      "圆心标记大小",
      "Tamaño de marca de centro",
      "Taille de la marque de centre",
      "Merkez işareti boyutu"
    };

    public static readonly string[] CurrentMeasurement = {
      "Current measurement",
      "Текущее измерение",
      "Misura corrente",
      "Aktuelle Messung",
      "当前测量值",
      "Medición actual",
      "Mesure courante",
      "Geçerli ölçüm"
    };

    public static readonly string[] CurrentMeasurementTip = {
      "Measured value calculated from the current geometry (BricsCAD)",
      "Измеренное значение, вычисленное по текущей геометрии (BricsCAD)",
      "Valore misurato calcolato dalla geometria corrente (BricsCAD)",
      "Aus der aktuellen Geometrie berechneter Messwert (BricsCAD)",
      "根据当前几何图形计算的测量值 (BricsCAD)",
      "Valor medido calculado a partir de la geometría actual (BricsCAD)",
      "Valeur mesurée calculée à partir de la géométrie courante (BricsCAD)",
      "Geçerli geometriden hesaplanan ölçüm değeri (BricsCAD)"
    };

    public static readonly string[] Dimblks = {
      "Arrow block name",
      "Имя блока стрелок",
      "Nome blocco freccia",
      "Pfeilblockname",
      "箭头块名",
      "Nombre de bloque de flecha",
      "Nom du bloc de flèche",
      "Ok bloğu adı"
    };

    public static readonly string[] DimblksTip = {
      "Name of the arrowhead block (DIMBLK)",
      "Имя блока стрелок (DIMBLK)",
      "Nome del blocco della punta di freccia (DIMBLK)",
      "Name des Pfeilspitzenblocks (DIMBLK)",
      "箭头块的名称 (DIMBLK)",
      "Nombre del bloque de punta de flecha (DIMBLK)",
      "Nom du bloc de pointe de flèche (DIMBLK)",
      "Ok ucu bloğunun adı (DIMBLK)"
    };

    public static readonly string[] Dimblk1s = {
      "Arrow 1 block name",
      "Имя блока стрелки 1",
      "Nome blocco freccia 1",
      "Pfeil-1-Blockname",
      "箭头 1 块名",
      "Nombre de bloque de flecha 1",
      "Nom du bloc de flèche 1",
      "Ok 1 bloğu adı"
    };

    public static readonly string[] Dimblk1sTip = {
      "Name of the first arrowhead block (DIMBLK1)",
      "Имя блока первой стрелки (DIMBLK1)",
      "Nome del blocco della prima freccia (DIMBLK1)",
      "Name des ersten Pfeilspitzenblocks (DIMBLK1)",
      "第一个箭头块的名称 (DIMBLK1)",
      "Nombre del bloque de la primera flecha (DIMBLK1)",
      "Nom du bloc de la première flèche (DIMBLK1)",
      "Birinci ok ucu bloğunun adı (DIMBLK1)"
    };

    public static readonly string[] Dimblk2s = {
      "Arrow 2 block name",
      "Имя блока стрелки 2",
      "Nome blocco freccia 2",
      "Pfeil-2-Blockname",
      "箭头 2 块名",
      "Nombre de bloque de flecha 2",
      "Nom du bloc de flèche 2",
      "Ok 2 bloğu adı"
    };

    public static readonly string[] Dimblk2sTip = {
      "Name of the second arrowhead block (DIMBLK2)",
      "Имя блока второй стрелки (DIMBLK2)",
      "Nome del blocco della seconda freccia (DIMBLK2)",
      "Name des zweiten Pfeilspitzenblocks (DIMBLK2)",
      "第二个箭头块的名称 (DIMBLK2)",
      "Nombre del bloque de la segunda flecha (DIMBLK2)",
      "Nom du bloc de la deuxième flèche (DIMBLK2)",
      "İkinci ok ucu bloğunun adı (DIMBLK2)"
    };

    public static readonly string[] Dimldrblks = {
      "Leader arrow block name",
      "Имя блока стрелки выноски",
      "Nome blocco freccia direttrice",
      "Führungspfeil-Blockname",
      "引线箭头块名",
      "Nombre de bloque de flecha de directriz",
      "Nom du bloc de flèche de repère",
      "Kılavuz oku bloğu adı"
    };

    public static readonly string[] DimldrblksTip = {
      "Name of the leader arrowhead block (DIMLDRBLK)",
      "Имя блока стрелки выноски (DIMLDRBLK)",
      "Nome del blocco della freccia della direttrice (DIMLDRBLK)",
      "Name des Führungspfeilblocks (DIMLDRBLK)",
      "引线箭头块的名称 (DIMLDRBLK)",
      "Nombre del bloque de flecha de directriz (DIMLDRBLK)",
      "Nom du bloc de flèche de ligne de repère (DIMLDRBLK)",
      "Kılavuz ok ucu bloğunun adı (DIMLDRBLK)"
    };

    public static readonly string[] TextPosition = {
      "Text position",
      "Положение текста",
      "Posizione testo",
      "Textposition",
      "文字位置",
      "Posición de texto",
      "Position du texte",
      "Metin konumu"
    };

    public static readonly string[] TextPositionTip = {
      "Middle point of the dimension text",
      "Средняя точка размерного текста",
      "Punto medio del testo di quota",
      "Mittelpunkt des Bemaßungstexts",
      "标注文字的中点",
      "Punto medio del texto de cota",
      "Point milieu du texte de cote",
      "Ölçü metninin orta noktası"
    };

    public static readonly string[] UsingDefaultTextPosition = {
      "Default text position",
      "Положение текста по умолчанию",
      "Posizione testo predefinita",
      "Standard-Textposition",
      "默认文字位置",
      "Posición de texto por defecto",
      "Position de texte par défaut",
      "Varsayılan metin konumu"
    };

    public static readonly string[] UsingDefaultTextPositionTip = {
      "Text was not moved by the user and is placed by the dimension style",
      "Текст не перемещался пользователем и размещается по размерному стилю",
      "Il testo non è stato spostato dall'utente ed è posizionato dallo stile di quota",
      "Text wurde nicht verschoben und wird durch den Bemaßungsstil platziert",
      "文字未被用户移动，由标注样式放置",
      "El texto no fue movido por el usuario y lo coloca el estilo de cota",
      "Le texte n'a pas été déplacé par l'utilisateur et est placé par le style de cote",
      "Metin kullanıcı tarafından taşınmadı, ölçü stiline göre yerleştirilir"
    };

    public static readonly string[] TextRotation = {
      "Text rotation",
      "Поворот текста",
      "Rotazione testo",
      "Textdrehung",
      "文字旋转",
      "Rotación de texto",
      "Rotation du texte",
      "Metin döndürme"
    };

    public static readonly string[] TextRotationTip = {
      "Rotation angle of the dimension text",
      "Угол поворота размерного текста",
      "Angolo di rotazione del testo di quota",
      "Drehwinkel des Bemaßungstexts",
      "标注文字的旋转角度",
      "Ángulo de rotación del texto de cota",
      "Angle de rotation du texte de cote",
      "Ölçü metninin döndürme açısı"
    };

    public static readonly string[] HorizontalRotation = {
      "Horizontal rotation",
      "Горизонтальный поворот",
      "Rotazione orizzontale",
      "Horizontale Drehung",
      "水平旋转",
      "Rotación horizontal",
      "Rotation horizontale",
      "Yatay döndürme"
    };

    public static readonly string[] HorizontalRotationTip = {
      "Angle of the horizontal direction used for the dimension text",
      "Угол горизонтального направления для размерного текста",
      "Angolo della direzione orizzontale per il testo di quota",
      "Winkel der horizontalen Richtung für den Bemaßungstext",
      "用于标注文字的水平方向角度",
      "Ángulo de la dirección horizontal para el texto de cota",
      "Angle de la direction horizontale pour le texte de cote",
      "Ölçü metni için yatay yön açısı"
    };

    public static readonly string[] TextAttachment = {
      "Text attachment",
      "Привязка текста",
      "Collegamento testo",
      "Textausrichtung",
      "文字附着",
      "Enlace de texto",
      "Attache du texte",
      "Metin bağlantısı"
    };

    public static readonly string[] TextAttachmentTip = {
      "Attachment point of the multiline dimension text",
      "Точка привязки многострочного размерного текста",
      "Punto di collegamento del testo di quota multilinea",
      "Ausrichtungspunkt des mehrzeiligen Bemaßungstexts",
      "多行标注文字的附着点",
      "Punto de enlace del texto de cota de líneas múltiples",
      "Point d'attache du texte de cote multiligne",
      "Çok satırlı ölçü metninin bağlantı noktası"
    };

    public static readonly string[] TextLineSpacingStyle = {
      "Text line spacing style",
      "Стиль межстрочного интервала",
      "Stile interlinea testo",
      "Zeilenabstandsstil",
      "文字行距样式",
      "Estilo de interlineado",
      "Style d'interligne",
      "Satır aralığı stili"
    };

    public static readonly string[] TextLineSpacingStyleTip = {
      "At least or exactly",
      "Не менее или точно",
      "Almeno o esattamente",
      "Mindestens oder genau",
      "至少或精确",
      "Al menos o exactamente",
      "Au moins ou exactement",
      "En az veya tam"
    };

    public static readonly string[] TextLineSpacingFactor = {
      "Text line spacing factor",
      "Коэффициент межстрочного интервала",
      "Fattore interlinea testo",
      "Zeilenabstandsfaktor",
      "文字行距比例",
      "Factor de interlineado",
      "Facteur d'interligne",
      "Satır aralığı katsayısı"
    };

    public static readonly string[] TextLineSpacingFactorTip = {
      "Line spacing factor of the dimension text (0.25..4)",
      "Коэффициент межстрочного интервала размерного текста (0.25..4)",
      "Fattore di interlinea del testo di quota (0.25..4)",
      "Zeilenabstandsfaktor des Bemaßungstexts (0.25..4)",
      "标注文字的行距比例 (0.25..4)",
      "Factor de interlineado del texto de cota (0.25..4)",
      "Facteur d'interligne du texte de cote (0.25..4)",
      "Ölçü metninin satır aralığı katsayısı (0.25..4)"
    };

    public static readonly string[] TextDefinedSize = {
      "Text defined size",
      "Заданный размер текста",
      "Dimensione testo definita",
      "Definierte Textgröße",
      "文字定义尺寸",
      "Tamaño de texto definido",
      "Taille de texte définie",
      "Tanımlı metin boyutu"
    };

    public static readonly string[] TextDefinedSizeTip = {
      "Width and height of the dimension text frame (AutoCAD 2025+)",
      "Ширина и высота рамки размерного текста (AutoCAD 2025+)",
      "Larghezza e altezza della cornice del testo di quota (AutoCAD 2025+)",
      "Breite und Höhe des Bemaßungstextrahmens (AutoCAD 2025+)",
      "标注文字框的宽度和高度 (AutoCAD 2025+)",
      "Anchura y altura del marco del texto de cota (AutoCAD 2025+)",
      "Largeur et hauteur du cadre du texte de cote (AutoCAD 2025+)",
      "Ölçü metni çerçevesinin genişliği ve yüksekliği (AutoCAD 2025+)"
    };

    public static readonly string[] Prefix = {
      "Prefix",
      "Префикс",
      "Prefisso",
      "Präfix",
      "前缀",
      "Prefijo",
      "Préfixe",
      "Önek"
    };

    public static readonly string[] PrefixTip = {
      "Text before the measured value",
      "Текст перед измеренным значением",
      "Testo prima del valore misurato",
      "Text vor dem Messwert",
      "测量值前的文字",
      "Texto antes del valor medido",
      "Texte avant la valeur mesurée",
      "Ölçülen değerden önceki metin"
    };

    public static readonly string[] Suffix = {
      "Suffix",
      "Суффикс",
      "Suffisso",
      "Suffix",
      "后缀",
      "Sufijo",
      "Suffixe",
      "Sonek"
    };

    public static readonly string[] SuffixTip = {
      "Text after the measured value",
      "Текст после измеренного значения",
      "Testo dopo il valore misurato",
      "Text nach dem Messwert",
      "测量值后的文字",
      "Texto después del valor medido",
      "Texte après la valeur mesurée",
      "Ölçülen değerden sonraki metin"
    };

    public static readonly string[] SuppressLeadingZeros = {
      "Suppress leading zeros",
      "Подавлять ведущие нули",
      "Sopprimi zeri iniziali",
      "Führende Nullen unterdrücken",
      "消除前导零",
      "Suprimir ceros iniciales",
      "Supprimer les zéros de tête",
      "Baştaki sıfırları gizle"
    };

    public static readonly string[] SuppressTrailingZeros = {
      "Suppress trailing zeros",
      "Подавлять хвостовые нули",
      "Sopprimi zeri finali",
      "Nachkommanullen unterdrücken",
      "消除后续零",
      "Suprimir ceros finales",
      "Supprimer les zéros de fin",
      "Sondaki sıfırları gizle"
    };

    public static readonly string[] SuppressZeroFeet = {
      "Suppress zero feet",
      "Подавлять нулевые футы",
      "Sopprimi zero piedi",
      "Null Fuß unterdrücken",
      "消除零英尺",
      "Suprimir cero pies",
      "Supprimer zéro pied",
      "Sıfır fit gizle"
    };

    public static readonly string[] SuppressZeroInches = {
      "Suppress zero inches",
      "Подавлять нулевые дюймы",
      "Sopprimi zero pollici",
      "Null Zoll unterdrücken",
      "消除零英寸",
      "Suprimir cero pulgadas",
      "Supprimer zéro pouce",
      "Sıfır inç gizle"
    };

    public static readonly string[] Dimmzf = {
      "Sub-units factor",
      "Коэффициент дополнительных единиц",
      "Fattore sottounità",
      "Untereinheitenfaktor",
      "辅单位因子",
      "Factor de subunidades",
      "Facteur de sous-unités",
      "Alt birim çarpanı"
    };

    public static readonly string[] DimmzfTip = {
      "Multiplier for values below one unit, e.g. 100 for m to cm (DIMMZF)",
      "Множитель для значений меньше единицы, например 100 для м в см (DIMMZF)",
      "Moltiplicatore per valori inferiori a un'unità, ad es. 100 da m a cm (DIMMZF)",
      "Multiplikator für Werte unter einer Einheit, z. B. 100 für m in cm (DIMMZF)",
      "小于一个单位的值的乘数，例如米转厘米为 100 (DIMMZF)",
      "Multiplicador para valores menores que una unidad, p. ej. 100 de m a cm (DIMMZF)",
      "Multiplicateur pour les valeurs inférieures à une unité, p. ex. 100 de m en cm (DIMMZF)",
      "Bir birimden küçük değerler için çarpan, ör. m'den cm'ye 100 (DIMMZF)"
    };

    public static readonly string[] Dimmzs = {
      "Sub-unit suffix",
      "Суффикс дополнительных единиц",
      "Suffisso sottounità",
      "Untereinheitensuffix",
      "辅单位后缀",
      "Sufijo de subunidades",
      "Suffixe de sous-unités",
      "Alt birim soneki"
    };

    public static readonly string[] DimmzsTip = {
      "Suffix for values below one unit (DIMMZS)",
      "Суффикс для значений меньше единицы (DIMMZS)",
      "Suffisso per valori inferiori a un'unità (DIMMZS)",
      "Suffix für Werte unter einer Einheit (DIMMZS)",
      "小于一个单位的值的后缀 (DIMMZS)",
      "Sufijo para valores menores que una unidad (DIMMZS)",
      "Suffixe pour les valeurs inférieures à une unité (DIMMZS)",
      "Bir birimden küçük değerler için sonek (DIMMZS)"
    };

    public static readonly string[] SuppressAngularLeadingZeros = {
      "Angular suppress leading zeros",
      "Углы: подавлять ведущие нули",
      "Angoli: sopprimi zeri iniziali",
      "Winkel: führende Nullen unterdrücken",
      "角度：消除前导零",
      "Ángulos: suprimir ceros iniciales",
      "Angles : supprimer les zéros de tête",
      "Açı: baştaki sıfırları gizle"
    };

    public static readonly string[] SuppressAngularTrailingZeros = {
      "Angular suppress trailing zeros",
      "Углы: подавлять хвостовые нули",
      "Angoli: sopprimi zeri finali",
      "Winkel: Nachkommanullen unterdrücken",
      "角度：消除后续零",
      "Ángulos: suprimir ceros finales",
      "Angles : supprimer les zéros de fin",
      "Açı: sondaki sıfırları gizle"
    };

    public static readonly string[] Dimalt = {
      "Alt enabled",
      "Альтернативные единицы",
      "Unità alternative",
      "Alternativeinheiten",
      "启用换算单位",
      "Unidades alternativas",
      "Unités alternatives",
      "Alternatif birimler"
    };

    public static readonly string[] DimaltTip = {
      "Show alternate units (DIMALT)",
      "Показывать альтернативные единицы (DIMALT)",
      "Mostra unità alternative (DIMALT)",
      "Alternativeinheiten anzeigen (DIMALT)",
      "显示换算单位 (DIMALT)",
      "Mostrar unidades alternativas (DIMALT)",
      "Afficher les unités alternatives (DIMALT)",
      "Alternatif birimleri göster (DIMALT)"
    };

    public static readonly string[] Dimaltu = {
      "Alt format",
      "Альт. формат",
      "Formato alternativo",
      "Alternativformat",
      "换算单位格式",
      "Formato alternativo",
      "Format alternatif",
      "Alternatif biçim"
    };

    public static readonly string[] DimaltuTip = {
      "Alternate units format (DIMALTU)",
      "Формат альтернативных единиц (DIMALTU)",
      "Formato unità alternative (DIMALTU)",
      "Alternativeinheitenformat (DIMALTU)",
      "换算单位格式 (DIMALTU)",
      "Formato de unidades alternativas (DIMALTU)",
      "Format des unités alternatives (DIMALTU)",
      "Alternatif birim biçimi (DIMALTU)"
    };

    public static readonly string[] Dimaltd = {
      "Alt precision",
      "Альт. точность",
      "Precisione alternativa",
      "Alternativgenauigkeit",
      "换算单位精度",
      "Precisión alternativa",
      "Précision alternative",
      "Alternatif hassasiyet"
    };

    public static readonly string[] DimaltdTip = {
      "Number of decimal places of alternate units (DIMALTD)",
      "Число знаков после запятой альтернативных единиц (DIMALTD)",
      "Numero di decimali delle unità alternative (DIMALTD)",
      "Anzahl der Dezimalstellen der Alternativeinheiten (DIMALTD)",
      "换算单位的小数位数 (DIMALTD)",
      "Número de decimales de las unidades alternativas (DIMALTD)",
      "Nombre de décimales des unités alternatives (DIMALTD)",
      "Alternatif birimlerin ondalık basamak sayısı (DIMALTD)"
    };

    public static readonly string[] Dimaltf = {
      "Alt multiplier",
      "Альт. множитель",
      "Moltiplicatore alternativo",
      "Alternativmultiplikator",
      "换算单位乘数",
      "Multiplicador alternativo",
      "Multiplicateur alternatif",
      "Alternatif çarpan"
    };

    public static readonly string[] DimaltfTip = {
      "Multiplier for alternate units, 25.4 for inches to mm (DIMALTF)",
      "Множитель альтернативных единиц, 25.4 для дюймов в мм (DIMALTF)",
      "Moltiplicatore delle unità alternative, 25.4 da pollici a mm (DIMALTF)",
      "Multiplikator der Alternativeinheiten, 25.4 für Zoll in mm (DIMALTF)",
      "换算单位乘数，英寸转毫米为 25.4 (DIMALTF)",
      "Multiplicador de unidades alternativas, 25.4 de pulgadas a mm (DIMALTF)",
      "Multiplicateur des unités alternatives, 25.4 de pouces en mm (DIMALTF)",
      "Alternatif birim çarpanı, inçten mm'ye 25.4 (DIMALTF)"
    };

    public static readonly string[] Dimaltrnd = {
      "Alt round",
      "Альт. округление",
      "Arrotondamento alternativo",
      "Alternativrundung",
      "换算单位舍入",
      "Redondeo alternativo",
      "Arrondi alternatif",
      "Alternatif yuvarlama"
    };

    public static readonly string[] DimaltrndTip = {
      "Rounding of alternate units (DIMALTRND)",
      "Округление альтернативных единиц (DIMALTRND)",
      "Arrotondamento delle unità alternative (DIMALTRND)",
      "Rundung der Alternativeinheiten (DIMALTRND)",
      "换算单位的舍入 (DIMALTRND)",
      "Redondeo de las unidades alternativas (DIMALTRND)",
      "Arrondi des unités alternatives (DIMALTRND)",
      "Alternatif birimlerin yuvarlanması (DIMALTRND)"
    };

    public static readonly string[] Dimapost = {
      "Alt prefix and suffix",
      "Альт. префикс и суффикс",
      "Prefisso e suffisso alternativi",
      "Alternativpräfix und -suffix",
      "换算单位前后缀",
      "Prefijo y sufijo alternativos",
      "Préfixe et suffixe alternatifs",
      "Alternatif önek ve sonek"
    };

    public static readonly string[] DimapostTip = {
      "Prefix and suffix of alternate units, <> marks the value (DIMAPOST)",
      "Префикс и суффикс альтернативных единиц, [] обозначает значение (DIMAPOST)",
      "Prefisso e suffisso delle unità alternative, [] indica il valore (DIMAPOST)",
      "Präfix und Suffix der Alternativeinheiten, [] markiert den Wert (DIMAPOST)",
      "换算单位的前缀和后缀，[] 表示数值 (DIMAPOST)",
      "Prefijo y sufijo de unidades alternativas, [] indica el valor (DIMAPOST)",
      "Préfixe et suffixe des unités alternatives, [] indique la valeur (DIMAPOST)",
      "Alternatif birimlerin önek ve soneki, [] değeri gösterir (DIMAPOST)"
    };

    public static readonly string[] AlternatePrefix = {
      "Alt prefix",
      "Альт. префикс",
      "Prefisso alternativo",
      "Alternativpräfix",
      "换算单位前缀",
      "Prefijo alternativo",
      "Préfixe alternatif",
      "Alternatif önek"
    };

    public static readonly string[] AlternateSuffix = {
      "Alt suffix",
      "Альт. суффикс",
      "Suffisso alternativo",
      "Alternativsuffix",
      "换算单位后缀",
      "Sufijo alternativo",
      "Suffixe alternatif",
      "Alternatif sonek"
    };

    public static readonly string[] Dimaltz = {
      "Alt zero suppression",
      "Альт. подавление нулей",
      "Soppressione zeri alternativa",
      "Alternative Nullunterdrückung",
      "换算单位消零",
      "Supresión de ceros alternativa",
      "Suppression des zéros alternative",
      "Alternatif sıfır gizleme"
    };

    public static readonly string[] DimaltzTip = {
      "Flags of zero suppression for alternate units (DIMALTZ)",
      "Флаги подавления нулей альтернативных единиц (DIMALTZ)",
      "Flag di soppressione degli zeri delle unità alternative (DIMALTZ)",
      "Flags der Nullunterdrückung für Alternativeinheiten (DIMALTZ)",
      "换算单位消零标志 (DIMALTZ)",
      "Indicadores de supresión de ceros de unidades alternativas (DIMALTZ)",
      "Indicateurs de suppression des zéros des unités alternatives (DIMALTZ)",
      "Alternatif birimler için sıfır gizleme bayrakları (DIMALTZ)"
    };

    public static readonly string[] AltSuppressLeadingZeros = {
      "Alt suppress leading zeros",
      "Альт. подавлять ведущие нули",
      "Alt. sopprimi zeri iniziali",
      "Alt. führende Nullen unterdrücken",
      "换算单位消除前导零",
      "Alt. suprimir ceros iniciales",
      "Alt. supprimer les zéros de tête",
      "Alt. baştaki sıfırları gizle"
    };

    public static readonly string[] AltSuppressTrailingZeros = {
      "Alt suppress trailing zeros",
      "Альт. подавлять хвостовые нули",
      "Alt. sopprimi zeri finali",
      "Alt. Nachkommanullen unterdrücken",
      "换算单位消除后续零",
      "Alt. suprimir ceros finales",
      "Alt. supprimer les zéros de fin",
      "Alt. sondaki sıfırları gizle"
    };

    public static readonly string[] AltSuppressZeroFeet = {
      "Alt suppress zero feet",
      "Альт. подавлять нулевые футы",
      "Alt. sopprimi zero piedi",
      "Alt. Null Fuß unterdrücken",
      "换算单位消除零英尺",
      "Alt. suprimir cero pies",
      "Alt. supprimer zéro pied",
      "Alt. sıfır fit gizle"
    };

    public static readonly string[] AltSuppressZeroInches = {
      "Alt suppress zero inches",
      "Альт. подавлять нулевые дюймы",
      "Alt. sopprimi zero pollici",
      "Alt. Null Zoll unterdrücken",
      "换算单位消除零英寸",
      "Alt. suprimir cero pulgadas",
      "Alt. supprimer zéro pouce",
      "Alt. sıfır inç gizle"
    };

    public static readonly string[] Dimaltmzf = {
      "Alt sub-units factor",
      "Альт. коэффициент доп. единиц",
      "Fattore sottounità alternativo",
      "Alternativer Untereinheitenfaktor",
      "换算辅单位因子",
      "Factor de subunidades alternativo",
      "Facteur de sous-unités alternatif",
      "Alternatif alt birim çarpanı"
    };

    public static readonly string[] DimaltmzfTip = {
      "Multiplier of alternate units for values below one unit (DIMALTMZF)",
      "Множитель альтернативных единиц для значений меньше единицы (DIMALTMZF)",
      "Moltiplicatore delle unità alternative per valori inferiori a un'unità (DIMALTMZF)",
      "Multiplikator der Alternativeinheiten für Werte unter einer Einheit (DIMALTMZF)",
      "小于一个单位的换算单位乘数 (DIMALTMZF)",
      "Multiplicador de unidades alternativas para valores menores que una unidad (DIMALTMZF)",
      "Multiplicateur des unités alternatives pour les valeurs inférieures à une unité (DIMALTMZF)",
      "Bir birimden küçük değerler için alternatif birim çarpanı (DIMALTMZF)"
    };

    public static readonly string[] Dimaltmzs = {
      "Alt sub-unit suffix",
      "Альт. суффикс доп. единиц",
      "Suffisso sottounità alternativo",
      "Alternatives Untereinheitensuffix",
      "换算辅单位后缀",
      "Sufijo de subunidades alternativo",
      "Suffixe de sous-unités alternatif",
      "Alternatif alt birim soneki"
    };

    public static readonly string[] DimaltmzsTip = {
      "Suffix of alternate units for values below one unit (DIMALTMZS)",
      "Суффикс альтернативных единиц для значений меньше единицы (DIMALTMZS)",
      "Suffisso delle unità alternative per valori inferiori a un'unità (DIMALTMZS)",
      "Suffix der Alternativeinheiten für Werte unter einer Einheit (DIMALTMZS)",
      "小于一个单位的换算单位后缀 (DIMALTMZS)",
      "Sufijo de unidades alternativas para valores menores que una unidad (DIMALTMZS)",
      "Suffixe des unités alternatives pour les valeurs inférieures à une unité (DIMALTMZS)",
      "Bir birimden küçük değerler için alternatif birim soneki (DIMALTMZS)"
    };

    public static readonly string[] Dimtolj = {
      "Tolerance pos vert",
      "Выравнивание допуска",
      "Posizione verticale tolleranza",
      "Toleranz vertikale Position",
      "公差垂直位置",
      "Posición vertical de tolerancia",
      "Position verticale de la tolérance",
      "Tolerans dikey konumu"
    };

    public static readonly string[] DimtoljTip = {
      "Vertical justification of tolerances (DIMTOLJ)",
      "Вертикальное выравнивание допусков (DIMTOLJ)",
      "Giustificazione verticale delle tolleranze (DIMTOLJ)",
      "Vertikale Ausrichtung der Toleranzen (DIMTOLJ)",
      "公差垂直对齐 (DIMTOLJ)",
      "Justificación vertical de tolerancias (DIMTOLJ)",
      "Justification verticale des tolérances (DIMTOLJ)",
      "Toleransların dikey hizalanması (DIMTOLJ)"
    };

    public static readonly string[] Dimtdec = {
      "Tolerance precision",
      "Точность допуска",
      "Precisione tolleranza",
      "Toleranzgenauigkeit",
      "公差精度",
      "Precisión de tolerancia",
      "Précision de la tolérance",
      "Tolerans hassasiyeti"
    };

    public static readonly string[] DimtdecTip = {
      "Number of decimal places in tolerance values (DIMTDEC)",
      "Число знаков после запятой в значениях допуска (DIMTDEC)",
      "Numero di decimali nei valori di tolleranza (DIMTDEC)",
      "Anzahl der Dezimalstellen in Toleranzwerten (DIMTDEC)",
      "公差值的小数位数 (DIMTDEC)",
      "Número de decimales en los valores de tolerancia (DIMTDEC)",
      "Nombre de décimales des valeurs de tolérance (DIMTDEC)",
      "Tolerans değerlerindeki ondalık basamak sayısı (DIMTDEC)"
    };

    public static readonly string[] Dimtzin = {
      "Tolerance zero suppression",
      "Подавление нулей допуска",
      "Soppressione zeri tolleranza",
      "Toleranz-Nullunterdrückung",
      "公差消零",
      "Supresión de ceros de tolerancia",
      "Suppression des zéros de tolérance",
      "Tolerans sıfır gizleme"
    };

    public static readonly string[] DimtzinTip = {
      "Flags of zero suppression for tolerance values (DIMTZIN)",
      "Флаги подавления нулей в значениях допуска (DIMTZIN)",
      "Flag di soppressione degli zeri nei valori di tolleranza (DIMTZIN)",
      "Flags der Nullunterdrückung für Toleranzwerte (DIMTZIN)",
      "公差值消零标志 (DIMTZIN)",
      "Indicadores de supresión de ceros en valores de tolerancia (DIMTZIN)",
      "Indicateurs de suppression des zéros des valeurs de tolérance (DIMTZIN)",
      "Tolerans değerleri için sıfır gizleme bayrakları (DIMTZIN)"
    };

    public static readonly string[] ToleranceSuppressLeadingZeros = {
      "Tolerance suppress leading zeros",
      "Допуск: подавлять ведущие нули",
      "Tolleranza: sopprimi zeri iniziali",
      "Toleranz: führende Nullen unterdrücken",
      "公差消除前导零",
      "Tolerancia: suprimir ceros iniciales",
      "Tolérance : supprimer les zéros de tête",
      "Tolerans: baştaki sıfırları gizle"
    };

    public static readonly string[] ToleranceSuppressTrailingZeros = {
      "Tolerance suppress trailing zeros",
      "Допуск: подавлять хвостовые нули",
      "Tolleranza: sopprimi zeri finali",
      "Toleranz: Nachkommanullen unterdrücken",
      "公差消除后续零",
      "Tolerancia: suprimir ceros finales",
      "Tolérance : supprimer les zéros de fin",
      "Tolerans: sondaki sıfırları gizle"
    };

    public static readonly string[] ToleranceSuppressZeroFeet = {
      "Tolerance suppress zero feet",
      "Допуск: подавлять нулевые футы",
      "Tolleranza: sopprimi zero piedi",
      "Toleranz: Null Fuß unterdrücken",
      "公差消除零英尺",
      "Tolerancia: suprimir cero pies",
      "Tolérance : supprimer zéro pied",
      "Tolerans: sıfır fit gizle"
    };

    public static readonly string[] ToleranceSuppressZeroInches = {
      "Tolerance suppress zero inches",
      "Допуск: подавлять нулевые дюймы",
      "Tolleranza: sopprimi zero pollici",
      "Toleranz: Null Zoll unterdrücken",
      "公差消除零英寸",
      "Tolerancia: suprimir cero pulgadas",
      "Tolérance : supprimer zéro pouce",
      "Tolerans: sıfır inç gizle"
    };

    public static readonly string[] Dimalttd = {
      "Alt tolerance precision",
      "Альт. точность допуска",
      "Precisione tolleranza alternativa",
      "Alternative Toleranzgenauigkeit",
      "换算公差精度",
      "Precisión de tolerancia alternativa",
      "Précision de tolérance alternative",
      "Alternatif tolerans hassasiyeti"
    };

    public static readonly string[] DimalttdTip = {
      "Number of decimal places in alternate tolerance values (DIMALTTD)",
      "Число знаков после запятой в альтернативных значениях допуска (DIMALTTD)",
      "Numero di decimali nei valori di tolleranza alternativi (DIMALTTD)",
      "Anzahl der Dezimalstellen in alternativen Toleranzwerten (DIMALTTD)",
      "换算公差值的小数位数 (DIMALTTD)",
      "Número de decimales en los valores de tolerancia alternativos (DIMALTTD)",
      "Nombre de décimales des valeurs de tolérance alternatives (DIMALTTD)",
      "Alternatif tolerans değerlerindeki ondalık basamak sayısı (DIMALTTD)"
    };

    public static readonly string[] Dimalttz = {
      "Alt tolerance zero suppression",
      "Альт. подавление нулей допуска",
      "Soppressione zeri tolleranza alternativa",
      "Alternative Toleranz-Nullunterdrückung",
      "换算公差消零",
      "Supresión de ceros de tolerancia alternativa",
      "Suppression des zéros de tolérance alternative",
      "Alternatif tolerans sıfır gizleme"
    };

    public static readonly string[] DimalttzTip = {
      "Flags of zero suppression for alternate tolerance values (DIMALTTZ)",
      "Флаги подавления нулей альтернативных значений допуска (DIMALTTZ)",
      "Flag di soppressione degli zeri dei valori di tolleranza alternativi (DIMALTTZ)",
      "Flags der Nullunterdrückung für alternative Toleranzwerte (DIMALTTZ)",
      "换算公差值消零标志 (DIMALTTZ)",
      "Indicadores de supresión de ceros de valores de tolerancia alternativos (DIMALTTZ)",
      "Indicateurs de suppression des zéros des valeurs de tolérance alternatives (DIMALTTZ)",
      "Alternatif tolerans değerleri için sıfır gizleme bayrakları (DIMALTTZ)"
    };

    public static readonly string[] AltToleranceSuppressLeadingZeros = {
      "Alt tolerance suppress leading zeros",
      "Альт. допуск: подавлять ведущие нули",
      "Alt. tolleranza: sopprimi zeri iniziali",
      "Alt. Toleranz: führende Nullen unterdrücken",
      "换算公差消除前导零",
      "Alt. tolerancia: suprimir ceros iniciales",
      "Alt. tolérance : supprimer les zéros de tête",
      "Alt. tolerans: baştaki sıfırları gizle"
    };

    public static readonly string[] AltToleranceSuppressTrailingZeros = {
      "Alt tolerance suppress trailing zeros",
      "Альт. допуск: подавлять хвостовые нули",
      "Alt. tolleranza: sopprimi zeri finali",
      "Alt. Toleranz: Nachkommanullen unterdrücken",
      "换算公差消除后续零",
      "Alt. tolerancia: suprimir ceros finales",
      "Alt. tolérance : supprimer les zéros de fin",
      "Alt. tolerans: sondaki sıfırları gizle"
    };

    public static readonly string[] AltToleranceSuppressZeroFeet = {
      "Alt tolerance suppress zero feet",
      "Альт. допуск: подавлять нулевые футы",
      "Alt. tolleranza: sopprimi zero piedi",
      "Alt. Toleranz: Null Fuß unterdrücken",
      "换算公差消除零英尺",
      "Alt. tolerancia: suprimir cero pies",
      "Alt. tolérance : supprimer zéro pied",
      "Alt. tolerans: sıfır fit gizle"
    };

    public static readonly string[] AltToleranceSuppressZeroInches = {
      "Alt tolerance suppress zero inches",
      "Альт. допуск: подавлять нулевые дюймы",
      "Alt. tolleranza: sopprimi zero pollici",
      "Alt. Toleranz: Null Zoll unterdrücken",
      "换算公差消除零英寸",
      "Alt. tolerancia: suprimir cero pulgadas",
      "Alt. tolérance : supprimer zéro pouce",
      "Alt. tolerans: sıfır inç gizle"
    };

    public static readonly string[] CenterPoint = {
      "Center",
      "Центр",
      "Centro",
      "Mittelpunkt",
      "中心",
      "Centro",
      "Centre",
      "Merkez"
    };

    public static readonly string[] CenterPointTip = {
      "Viewport center point in paper space",
      "Центр видового экрана в пространстве листа",
      "Centro della finestra nello spazio carta",
      "Mittelpunkt des Ansichtsfensters im Papierbereich",
      "视口在图纸空间中的中心点",
      "Centro de la ventana gráfica en el espacio papel",
      "Centre de la fenêtre dans l'espace papier",
      "Görünüm penceresinin kağıt alanındaki merkezi"
    };

    public static readonly string[] AnnotationScale = {
      "Annotation scale",
      "Масштаб аннотаций",
      "Scala annotativa",
      "Beschriftungsmaßstab",
      "注释比例",
      "Escala de anotación",
      "Echelle d'annotation",
      "Açıklama ölçeği"
    };

    public static readonly string[] AnnotationScaleTip = {
      "Annotation scale of the viewport",
      "Масштаб аннотаций видового экрана",
      "Scala annotativa della finestra",
      "Beschriftungsmaßstab des Ansichtsfensters",
      "视口的注释比例",
      "Escala de anotación de la ventana gráfica",
      "Echelle d'annotation de la fenêtre",
      "Görünüm penceresinin açıklama ölçeği"
    };

    public static readonly string[] Transparent = {
      "Transparent",
      "Прозрачный",
      "Trasparente",
      "Transparent",
      "透明",
      "Transparente",
      "Transparent",
      "Saydam"
    };

    public static readonly string[] TransparentTip = {
      "Viewport background is transparent",
      "Фон видового экрана прозрачный",
      "Lo sfondo della finestra è trasparente",
      "Hintergrund des Ansichtsfensters ist transparent",
      "视口背景透明",
      "El fondo de la ventana gráfica es transparente",
      "L'arrière-plan de la fenêtre est transparent",
      "Görünüm penceresi arka planı saydam"
    };

    public static readonly string[] NonRectClipOn = {
      "Clipped",
      "Подрезан",
      "Ritagliata",
      "Zugeschnitten",
      "已剪裁",
      "Delimitada",
      "Découpée",
      "Kırpılmış"
    };

    public static readonly string[] NonRectClipOnTip = {
      "Viewport is clipped by a non-rectangular boundary",
      "Видовой экран подрезан непрямоугольным контуром",
      "La finestra è ritagliata da un contorno non rettangolare",
      "Ansichtsfenster ist durch eine nicht rechteckige Umgrenzung zugeschnitten",
      "视口由非矩形边界剪裁",
      "La ventana gráfica está delimitada por un contorno no rectangular",
      "La fenêtre est découpée par un contour non rectangulaire",
      "Görünüm penceresi dikdörtgen olmayan sınırla kırpılmış"
    };

    public static readonly string[] LinkedToSheetView = {
      "Linked to Sheet Set Mgr",
      "Связан с диспетчером подшивок",
      "Collegata a Gestione gruppo di fogli",
      "Mit Planungsmanager verknüpft",
      "链接到图纸集管理器",
      "Vinculada al Administrador de conjuntos de planos",
      "Liée au Gestionnaire du jeu de feuilles",
      "Sayfa Seti Yöneticisine bağlı"
    };

    public static readonly string[] FrontClipAtEyeOn = {
      "Front clip at eye",
      "Передняя секущая у глаза",
      "Ritaglio anteriore all'occhio",
      "Vordere Schnittebene am Auge",
      "前向剪裁在视点",
      "Delimitación frontal en el ojo",
      "Découpage avant à l'œil",
      "Ön kırpma gözde"
    };

    public static readonly string[] FrontClipAtEyeOnTip = {
      "Front clipping plane passes through the camera",
      "Передняя секущая плоскость проходит через камеру",
      "Il piano di ritaglio anteriore passa per la camera",
      "Vordere Schnittebene verläuft durch die Kamera",
      "前向剪裁平面通过相机",
      "El plano de delimitación frontal pasa por la cámara",
      "Le plan de découpage avant passe par la caméra",
      "Ön kırpma düzlemi kameradan geçer"
    };

    public static readonly string[] HiddenLinesRemoved = {
      "Hidden lines removed",
      "Скрытие линий",
      "Linee nascoste rimosse",
      "Verdeckte Linien entfernt",
      "消隐",
      "Líneas ocultas eliminadas",
      "Lignes cachées supprimées",
      "Gizli çizgiler kaldırıldı"
    };

    public static readonly string[] HiddenLinesRemovedTip = {
      "Hide hidden lines when plotting (legacy hide)",
      "Скрывать невидимые линии при печати (старый режим скрытия)",
      "Nascondi le linee nascoste in stampa (nascondi precedente)",
      "Verdeckte Linien beim Plotten ausblenden (altes Verdecken)",
      "打印时消隐（旧版消隐）",
      "Ocultar líneas ocultas al trazar (ocultación antigua)",
      "Masquer les lignes cachées au tracé (ancien masquage)",
      "Çizdirirken gizli çizgileri sakla (eski gizleme)"
    };

    public static readonly string[] RenderMode = {
      "Render mode",
      "Режим визуализации",
      "Modalità di rendering",
      "Rendermodus",
      "渲染模式",
      "Modo de render",
      "Mode de rendu",
      "Görselleştirme modu"
    };

    public static readonly string[] RenderModeTip = {
      "Legacy shading mode of the viewport (not in AutoCAD 2025+)",
      "Старый режим раскрашивания видового экрана (нет в AutoCAD 2025+)",
      "Modalità di ombreggiatura precedente della finestra (assente in AutoCAD 2025+)",
      "Alter Schattierungsmodus des Ansichtsfensters (nicht in AutoCAD 2025+)",
      "视口的旧版着色模式（AutoCAD 2025+ 中没有）",
      "Modo de sombreado antiguo de la ventana gráfica (no en AutoCAD 2025+)",
      "Ancien mode d'ombrage de la fenêtre (absent dans AutoCAD 2025+)",
      "Görünüm penceresinin eski gölgelendirme modu (AutoCAD 2025+ sürümünde yok)"
    };

    public static readonly string[] FastZoomOn = {
      "Fast zoom",
      "Быстрое зумирование",
      "Zoom rapido",
      "Schnellzoom",
      "快速缩放",
      "Zoom rápido",
      "Zoom rapide",
      "Hızlı yakınlaştırma"
    };

    public static readonly string[] CircleSides = {
      "Circle sides",
      "Число сторон окружности",
      "Lati del cerchio",
      "Kreisseiten",
      "圆的边数",
      "Lados del círculo",
      "Côtés du cercle",
      "Daire kenarları"
    };

    public static readonly string[] CircleSidesTip = {
      "Display resolution of circles and arcs in the viewport (VIEWRES)",
      "Точность отображения окружностей и дуг в видовом экране (VIEWRES)",
      "Risoluzione di visualizzazione di cerchi e archi nella finestra (VIEWRES)",
      "Anzeigeauflösung von Kreisen und Bögen im Ansichtsfenster (VIEWRES)",
      "视口中圆和圆弧的显示分辨率 (VIEWRES)",
      "Resolución de visualización de círculos y arcos en la ventana gráfica (VIEWRES)",
      "Résolution d'affichage des cercles et arcs dans la fenêtre (VIEWRES)",
      "Görünüm penceresinde daire ve yayların görüntü çözünürlüğü (VIEWRES)"
    };

    public static readonly string[] Brightness = {
      "Brightness",
      "Яркость",
      "Luminosità",
      "Helligkeit",
      "亮度",
      "Brillo",
      "Luminosité",
      "Parlaklık"
    };

    public static readonly string[] Contrast = {
      "Contrast",
      "Контраст",
      "Contrasto",
      "Kontrast",
      "对比度",
      "Contraste",
      "Contraste",
      "Kontrast"
    };

    public static readonly string[] AmbientLightColor = {
      "Ambient light color",
      "Цвет фонового освещения",
      "Colore luce ambiente",
      "Umgebungslichtfarbe",
      "环境光颜色",
      "Color de luz ambiental",
      "Couleur de lumière ambiante",
      "Ortam ışığı rengi"
    };

    public static readonly string[] DefaultLightingOn = {
      "Default lighting",
      "Освещение по умолчанию",
      "Illuminazione di default",
      "Standardbeleuchtung",
      "默认光源",
      "Iluminación por defecto",
      "Eclairage par défaut",
      "Varsayılan aydınlatma"
    };

    public static readonly string[] DefaultLightingType = {
      "Default lighting type",
      "Тип освещения по умолчанию",
      "Tipo illuminazione di default",
      "Standardbeleuchtungstyp",
      "默认光源类型",
      "Tipo de iluminación por defecto",
      "Type d'éclairage par défaut",
      "Varsayılan aydınlatma tipi"
    };

    public static readonly string[] DefaultLightingTypeTip = {
      "One distant light, two distant lights or back lighting",
      "Один удаленный источник, два удаленных источника или подсветка сзади",
      "Una luce distante, due luci distanti o retroilluminazione",
      "Ein entferntes Licht, zwei entfernte Lichter oder Hintergrundbeleuchtung",
      "一个平行光、两个平行光或背光",
      "Una luz distante, dos luces distantes o iluminación posterior",
      "Une lumière distante, deux lumières distantes ou éclairage arrière",
      "Bir uzak ışık, iki uzak ışık veya arka aydınlatma"
    };

    public static readonly string[] Background = {
      "Background",
      "Фон",
      "Sfondo",
      "Hintergrund",
      "背景",
      "Fondo",
      "Arrière-plan",
      "Arka plan"
    };

    public static readonly string[] BackgroundTip = {
      "Handle of the viewport background object",
      "Handle объекта фона видового экрана",
      "Handle dell'oggetto sfondo della finestra",
      "Handle des Hintergrundobjekts des Ansichtsfensters",
      "视口背景对象的句柄",
      "Handle del objeto de fondo de la ventana gráfica",
      "Handle de l'objet arrière-plan de la fenêtre",
      "Görünüm penceresi arka plan nesnesinin tanıtıcısı"
    };

    public static readonly string[] Sun = {
      "Sun",
      "Солнце",
      "Sole",
      "Sonne",
      "阳光",
      "Sol",
      "Soleil",
      "Güneş"
    };

    public static readonly string[] SunTip = {
      "Handle of the sun light object of the viewport",
      "Handle объекта солнечного света видового экрана",
      "Handle dell'oggetto luce solare della finestra",
      "Handle des Sonnenlichtobjekts des Ansichtsfensters",
      "视口阳光对象的句柄",
      "Handle del objeto de luz solar de la ventana gráfica",
      "Handle de l'objet lumière solaire de la fenêtre",
      "Görünüm penceresi güneş ışığı nesnesinin tanıtıcısı"
    };

    public static readonly string[] PlotStyleSheet = {
      "Plot style table",
      "Таблица стилей печати",
      "Tabella stili di stampa",
      "Plotstiltabelle",
      "打印样式表",
      "Tabla de estilos de trazado",
      "Table des styles de tracé",
      "Çizim stili tablosu"
    };

    public static readonly string[] PlotStyleSheetTip = {
      "Plot style table assigned to the viewport",
      "Таблица стилей печати, назначенная видовому экрану",
      "Tabella stili di stampa assegnata alla finestra",
      "Dem Ansichtsfenster zugewiesene Plotstiltabelle",
      "指定给视口的打印样式表",
      "Tabla de estilos de trazado asignada a la ventana gráfica",
      "Table des styles de tracé affectée à la fenêtre",
      "Görünüm penceresine atanan çizim stili tablosu"
    };

    public static readonly string[] EffectivePlotStyleSheet = {
      "Effective plot style table",
      "Действующая таблица стилей печати",
      "Tabella stili di stampa effettiva",
      "Wirksame Plotstiltabelle",
      "有效打印样式表",
      "Tabla de estilos de trazado efectiva",
      "Table des styles de tracé effective",
      "Geçerli çizim stili tablosu"
    };

    public static readonly string[] EffectivePlotStyleSheetTip = {
      "Plot style table of the viewport or of the layout",
      "Таблица стилей печати видового экрана или листа",
      "Tabella stili di stampa della finestra o del layout",
      "Plotstiltabelle des Ansichtsfensters oder des Layouts",
      "视口或布局的打印样式表",
      "Tabla de estilos de trazado de la ventana gráfica o de la presentación",
      "Table des styles de tracé de la fenêtre ou de la présentation",
      "Görünüm penceresinin veya düzenin çizim stili tablosu"
    };

    public static readonly string[] PlotAsRaster = {
      "Plot as raster",
      "Печать растром",
      "Stampa come raster",
      "Als Raster plotten",
      "按光栅打印",
      "Trazar como ráster",
      "Tracer en raster",
      "Raster olarak çizdir"
    };

    public static readonly string[] PlotWireframe = {
      "Plot wireframe",
      "Печать каркаса",
      "Stampa reticolo",
      "Drahtmodell plotten",
      "按线框打印",
      "Trazar alámbrico",
      "Tracer en filaire",
      "Tel kafes çizdir"
    };

    public static readonly string[] GridOn = {
      "Grid",
      "Сетка",
      "Griglia",
      "Raster",
      "栅格",
      "Rejilla",
      "Grille",
      "Izgara"
    };

    public static readonly string[] GridIncrement = {
      "Grid spacing",
      "Шаг сетки",
      "Spaziatura griglia",
      "Rasterabstand",
      "栅格间距",
      "Espaciado de rejilla",
      "Espacement de la grille",
      "Izgara aralığı"
    };

    public static readonly string[] GridMajor = {
      "Major line every",
      "Основная линия через",
      "Linea principale ogni",
      "Hauptlinie alle",
      "主线间隔",
      "Línea principal cada",
      "Ligne principale toutes les",
      "Ana çizgi her"
    };

    public static readonly string[] GridMajorTip = {
      "Frequency of major grid lines (GRIDMAJOR)",
      "Частота основных линий сетки (GRIDMAJOR)",
      "Frequenza delle linee principali della griglia (GRIDMAJOR)",
      "Häufigkeit der Hauptrasterlinien (GRIDMAJOR)",
      "主栅格线频率 (GRIDMAJOR)",
      "Frecuencia de las líneas principales de la rejilla (GRIDMAJOR)",
      "Fréquence des lignes principales de la grille (GRIDMAJOR)",
      "Ana ızgara çizgilerinin sıklığı (GRIDMAJOR)"
    };

    public static readonly string[] GridAdaptive = {
      "Adaptive grid",
      "Адаптивная сетка",
      "Griglia adattiva",
      "Adaptives Raster",
      "自适应栅格",
      "Rejilla adaptable",
      "Grille adaptative",
      "Uyarlanabilir ızgara"
    };

    public static readonly string[] GridSubdivisionRestricted = {
      "Restrict grid subdivision",
      "Ограничить деление сетки",
      "Limita suddivisione griglia",
      "Rasterunterteilung begrenzen",
      "限制栅格细分",
      "Restringir subdivisión de rejilla",
      "Restreindre la subdivision de la grille",
      "Izgara alt bölümünü sınırla"
    };

    public static readonly string[] GridBoundToLimits = {
      "Grid within limits",
      "Сетка в пределах лимитов",
      "Griglia entro i limiti",
      "Raster innerhalb der Limiten",
      "栅格在界限内",
      "Rejilla dentro de límites",
      "Grille dans les limites",
      "Izgara sınırlar içinde"
    };

    public static readonly string[] GridFollow = {
      "Grid follows dynamic UCS",
      "Сетка следует за динамической ПСК",
      "La griglia segue l'UCS dinamico",
      "Raster folgt dynamischem BKS",
      "栅格跟随动态 UCS",
      "La rejilla sigue al SCP dinámico",
      "La grille suit le SCU dynamique",
      "Izgara dinamik KKS'yi izler"
    };

    public static readonly string[] SnapOn = {
      "Snap",
      "Шаговая привязка",
      "Snap",
      "Fang",
      "捕捉",
      "Forzcursor",
      "Accrochage",
      "Kenetleme"
    };

    public static readonly string[] SnapIncrement = {
      "Snap spacing",
      "Шаг привязки",
      "Spaziatura snap",
      "Fangabstand",
      "捕捉间距",
      "Espaciado de forzcursor",
      "Espacement d'accrochage",
      "Kenetleme aralığı"
    };

    public static readonly string[] SnapBasePoint = {
      "Snap base point",
      "Базовая точка привязки",
      "Punto base snap",
      "Fangbasispunkt",
      "捕捉基点",
      "Punto base de forzcursor",
      "Point de base d'accrochage",
      "Kenetleme temel noktası"
    };

    public static readonly string[] SnapAngle = {
      "Snap angle",
      "Угол привязки",
      "Angolo snap",
      "Fangwinkel",
      "捕捉角度",
      "Ángulo de forzcursor",
      "Angle d'accrochage",
      "Kenetleme açısı"
    };

    public static readonly string[] SnapIsometric = {
      "Isometric snap",
      "Изометрическая привязка",
      "Snap isometrico",
      "Isometrischer Fang",
      "等轴测捕捉",
      "Forzcursor isométrico",
      "Accrochage isométrique",
      "İzometrik kenetleme"
    };

    public static readonly string[] SnapIsoPair = {
      "Isoplane",
      "Изоплоскость",
      "Piano isometrico",
      "Isoebene",
      "等轴测平面",
      "Isoplano",
      "Plan isométrique",
      "İzodüzlem"
    };

    public static readonly string[] SnapIsoPairTip = {
      "Current isometric plane: 0 left, 1 top, 2 right (ISOPLANE)",
      "Текущая изометрическая плоскость: 0 левая, 1 верхняя, 2 правая (ISOPLANE)",
      "Piano isometrico corrente: 0 sinistra, 1 superiore, 2 destra (ISOPLANE)",
      "Aktuelle Isoebene: 0 links, 1 oben, 2 rechts (ISOPLANE)",
      "当前等轴测平面：0 左，1 上，2 右 (ISOPLANE)",
      "Isoplano actual: 0 izquierdo, 1 superior, 2 derecho (ISOPLANE)",
      "Plan isométrique courant : 0 gauche, 1 dessus, 2 droit (ISOPLANE)",
      "Geçerli izodüzlem: 0 sol, 1 üst, 2 sağ (ISOPLANE)"
    };

    public static readonly string[] UcsName = {
      "UCS name",
      "Имя ПСК",
      "Nome UCS",
      "BKS-Name",
      "UCS 名称",
      "Nombre de SCP",
      "Nom du SCU",
      "KKS adı"
    };

    public static readonly string[] UcsNameTip = {
      "Named UCS of the viewport",
      "Именованная ПСК видового экрана",
      "UCS con nome della finestra",
      "Benanntes BKS des Ansichtsfensters",
      "视口的命名 UCS",
      "SCP guardado de la ventana gráfica",
      "SCU nommé de la fenêtre",
      "Görünüm penceresinin adlandırılmış KKS'si"
    };

    public static readonly string[] UcsOrthographic = {
      "UCS orthographic",
      "Ортогональная ПСК",
      "UCS ortogonale",
      "Orthogonales BKS",
      "正交 UCS",
      "SCP ortogonal",
      "SCU orthogonal",
      "Ortogonal KKS"
    };

    public static readonly string[] ViewOrthographic = {
      "View orthographic",
      "Ортогональный вид",
      "Vista ortogonale",
      "Orthogonale Ansicht",
      "正交视图",
      "Vista ortogonal",
      "Vue orthogonale",
      "Ortogonal görünüş"
    };

    public static readonly string[] ViewOrthographicTip = {
      "Standard orthographic view of the viewport or NonOrthoView",
      "Стандартный ортогональный вид видового экрана или NonOrthoView",
      "Vista ortogonale standard della finestra o NonOrthoView",
      "Orthogonale Standardansicht des Ansichtsfensters oder NonOrthoView",
      "视口的标准正交视图或 NonOrthoView",
      "Vista ortogonal estándar de la ventana gráfica o NonOrthoView",
      "Vue orthogonale standard de la fenêtre ou NonOrthoView",
      "Görünüm penceresinin standart ortogonal görünüşü veya NonOrthoView"
    };

    public static readonly string[] UcsPerViewport = {
      "UCS per viewport",
      "ПСК для видового экрана",
      "UCS per finestra",
      "BKS pro Ansichtsfenster",
      "每个视口都显示 UCS",
      "SCP por ventana",
      "SCU par fenêtre",
      "Görünüm penceresi başına KKS"
    };

    public static readonly string[] UcsPerViewportTip = {
      "UCS is saved with the viewport (UCSVP)",
      "ПСК сохраняется вместе с видовым экраном (UCSVP)",
      "L'UCS viene salvato con la finestra (UCSVP)",
      "BKS wird mit dem Ansichtsfenster gespeichert (UCSVP)",
      "UCS 与视口一起保存 (UCSVP)",
      "El SCP se guarda con la ventana gráfica (UCSVP)",
      "Le SCU est enregistré avec la fenêtre (UCSVP)",
      "KKS görünüm penceresiyle kaydedilir (UCSVP)"
    };

    public static readonly string[] UcsFollowModeOn = {
      "UCS follow",
      "Следование ПСК",
      "UCS segue",
      "BKS folgen",
      "UCS 跟随",
      "Seguir SCP",
      "Suivi du SCU",
      "KKS izleme"
    };

    public static readonly string[] UcsFollowModeOnTip = {
      "Plan view is generated when the UCS changes (UCSFOLLOW)",
      "При смене ПСК показывается вид в плане (UCSFOLLOW)",
      "Al cambio dell'UCS viene generata la vista in pianta (UCSFOLLOW)",
      "Bei BKS-Wechsel wird die Draufsicht erzeugt (UCSFOLLOW)",
      "UCS 改变时生成平面视图 (UCSFOLLOW)",
      "Al cambiar el SCP se genera la vista en planta (UCSFOLLOW)",
      "Une vue en plan est générée lorsque le SCU change (UCSFOLLOW)",
      "KKS değiştiğinde plan görünüşü oluşturulur (UCSFOLLOW)"
    };

    public static readonly string[] UcsIconVisible = {
      "UCS icon on",
      "Знак ПСК",
      "Icona UCS attiva",
      "BKS-Symbol ein",
      "UCS 图标开",
      "Icono SCP activado",
      "Icône SCU activée",
      "KKS simgesi açık"
    };

    public static readonly string[] UcsIconAtOrigin = {
      "UCS icon at origin",
      "Знак ПСК в начале координат",
      "Icona UCS sull'origine",
      "BKS-Symbol im Ursprung",
      "UCS 图标位于原点",
      "Icono SCP en el origen",
      "Icône SCU à l'origine",
      "KKS simgesi başlangıçta"
    };

    //=============================================================================================================================
    //============================================================================================================================

    public static Dictionary<string, string[]>
    PropNames = new(StringComparer.OrdinalIgnoreCase);

    public static Dictionary<string, string[]>
    PropTips = new(StringComparer.OrdinalIgnoreCase);

    static
    PropL()
    {
      Type th = typeof(PropL);
      foreach (FieldInfo fi in th.GetFields(BindingFlags.Static | BindingFlags.Public))
      {
        if (fi.FieldType == typeof(string[]))
          if (fi.Name.EndsWith("Tip")) PropTips.Add(fi.Name.Substring(0, fi.Name.Length - 3), (string[])fi.GetValue(null));
          else PropNames.Add(fi.Name, (string[])fi.GetValue(null));
      }
    }
  }
}
