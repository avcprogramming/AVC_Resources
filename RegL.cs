// A>V>C> avc.programming@gmail.com https://sites.google.com/site/avcplugins/
namespace AVC
{
  public static class
  RegL
  {
    public static readonly string[] AccessErr = {
      "Registry access deny to LM\\",
      "Нет доступа к разделу реестра LM\\",
      "Nessun accesso al registro di sistema sezione LM\\",
      "Kein Zugriff auf den Registrierungsschlüssel LM\\",
      "无法访问注册表项 LM\\",
      "Acceso denegado al registro LM\\",
      "Accès refusé au registre LM\\",
      "Kayıt defteri LM\\ erişimi reddedildi"};

    public static readonly string[] SectionErr = {
      "Reg file error. Invalid registry key {0}",
      "Ошибка в Reg-файле. Неверный раздел реестра {0}",
      "Errore del file di registro. Chiave di registro {0} non valida",
      "Fehler in der Reg-Datei. Ungültiger Registrierungsschlüssel {0}",
      "注册文件错误。 无效的注册表项 {0}",
      "Error en el archivo Reg. Clave de registro {0} no válida",
      "Erreur dans le fichier Reg. Clé de registre {0} invalide",
      "Reg dosyası hatası. Geçersiz kayıt defteri anahtarı {0}"};

    public static readonly string[] ValueErr = {
      "Reg file error. Wrong value {0}",
      "Ошибка в Reg-файле. Ошибочная запись {0}",
      "Errore del file di registro. Immissione errata {0}",
      "Fehler in der Reg-Datei. Falscher Eintrag {0}",
      "注册文件错误。 输入错误 {0}",
      "Error en el archivo Reg. Valor incorrecto {0}",
      "Erreur dans le fichier Reg. Valeur incorrecte {0}",
      "Reg dosyası hatası. Yanlış değer {0}"};

    public static readonly string[] LineErr = {
      "Reg file error in line {0}. Wrong entry: {1}",
      "Ошибка в Reg-файле в строке {0}. Ошибочная запись: {1}",
      "Errore del file di registro alla riga {0}. Voce errata: {1}",
      "Fehler in der Reg-Datei in Zeile {0}. Falscher Eintrag: {1}",
      "注册文件第 {0} 行错误。错误的条目：{1}",
      "Error en el archivo Reg en la línea {0}. Entrada incorrecta: {1}",
      "Erreur dans le fichier Reg à la ligne {0}. Entrée incorrecte : {1}",
      "Reg dosyasında {0}. satırda hata. Yanlış giriş: {1}"};

    public static readonly string[] DeleteErr = {
      "Reg file error in line {0}. Deleting registry keys and values ([-key], \"name\"=-) is not supported: {1}",
      "Ошибка в Reg-файле в строке {0}. Удаление разделов и значений реестра ([-раздел], \"имя\"=-) не поддерживается: {1}",
      "Errore del file di registro alla riga {0}. L'eliminazione di chiavi e valori ([-chiave], \"nome\"=-) non è supportata: {1}",
      "Fehler in der Reg-Datei in Zeile {0}. Das Löschen von Schlüsseln und Werten ([-Schlüssel], \"Name\"=-) wird nicht unterstützt: {1}",
      "注册文件第 {0} 行错误。不支持删除注册表项和值（[-项]、\"名称\"=-）：{1}",
      "Error en el archivo Reg en la línea {0}. No se admite eliminar claves y valores ([-clave], \"nombre\"=-): {1}",
      "Erreur dans le fichier Reg à la ligne {0}. La suppression de clés et de valeurs ([-clé], \"nom\"=-) n'est pas prise en charge : {1}",
      "Reg dosyasında {0}. satırda hata. Anahtar ve değer silme ([-anahtar], \"ad\"=-) desteklenmiyor: {1}"};

    public static readonly string[] SectionImportErr = {
      "⚠️ Registry section {0} is not imported or imported partially: {1}",
      "⚠️ Раздел реестра {0} не импортирован или импортирован частично: {1}",
      "⚠️ La sezione del registro {0} non è stata importata o è stata importata parzialmente: {1}",
      "⚠️ Der Registrierungsschlüssel {0} wurde nicht oder nur teilweise importiert: {1}",
      "⚠️ 注册表项 {0} 未导入或仅部分导入：{1}",
      "⚠️ La sección del registro {0} no se importó o se importó parcialmente: {1}",
      "⚠️ La section du registre {0} n'a pas été importée ou l'a été partiellement : {1}",
      "⚠️ {0} kayıt defteri bölümü içe aktarılmadı veya kısmen aktarıldı: {1}"};
  }
}