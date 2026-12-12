// A>V>C> avc.programming@gmail.com https://sites.google.com/site/avcplugins/

namespace AVC
{
  /// <summary>
  /// Тексты MCP-сервера (доступ ИИ к настройкам A>V>C>)
  /// </summary>
  public static class
  McpL
  {
    public static readonly string[] Hint = {
      "The AI chat can read and change the settings of A>V>C> commands, system variables of the CAD and open drawings. \r\n" +
        "Copy the configuration below and import it into the MCP servers list of Cherry Studio. \r\n" +
        "All CAD windows with A>V>C> are available through one address.",
      "ИИ-чат сможет читать и менять настройки команд A>V>C>, системные переменные CAD и открывать чертежи. \r\n" +
        "Скопируйте конфигурацию ниже и импортируйте её в список MCP-серверов Cherry Studio. \r\n" +
        "Все окна CAD с A>V>C> доступны через один адрес.",
      "La chat IA potrà leggere e modificare le impostazioni dei comandi A>V>C>, le variabili di sistema del CAD e aprire disegni. \r\n" +
        "Copia la configurazione qui sotto e importala nell'elenco dei server MCP di Cherry Studio. \r\n" +
        "Tutte le finestre CAD con A>V>C> sono accessibili tramite un unico indirizzo.",
      "Der KI-Chat kann die Einstellungen der A>V>C>-Befehle und die Systemvariablen des CAD lesen und ändern sowie Zeichnungen öffnen. \r\n" +
        "Kopieren Sie die Konfiguration unten und importieren Sie sie in die MCP-Serverliste von Cherry Studio. \r\n" +
        "Alle CAD-Fenster mit A>V>C> sind über eine Adresse erreichbar.",
      "AI 聊天可以读取和更改 A>V>C> 命令的设置、CAD 系统变量并打开图纸。\r\n" +
        "复制下面的配置并将其导入 Cherry Studio 的 MCP 服务器列表。\r\n" +
        "所有带有 A>V>C> 的 CAD 窗口都可以通过一个地址访问。",
      "El chat de IA podrá leer y cambiar la configuración de los comandos A>V>C>, las variables de sistema del CAD y abrir dibujos. \r\n" +  // ES
        "Copie la configuración de abajo e impórtela en la lista de servidores MCP de Cherry Studio. \r\n" +
        "Todas las ventanas CAD con A>V>C> están disponibles a través de una sola dirección.",
      "Le chat IA pourra lire et modifier les paramètres des commandes A>V>C>, les variables système du CAO et ouvrir des dessins. \r\n" +  // FR
        "Copiez la configuration ci-dessous et importez-la dans la liste des serveurs MCP de Cherry Studio. \r\n" +
        "Toutes les fenêtres CAO avec A>V>C> sont accessibles via une seule adresse.",
      "Yapay zekâ sohbeti A>V>C> komutlarının ayarlarını ve CAD sistem değişkenlerini okuyup değiştirebilir, çizimleri açabilir. \r\n" +  // TR
        "Aşağıdaki yapılandırmayı kopyalayıp Cherry Studio'nun MCP sunucuları listesine aktarın. \r\n" +
        "A>V>C> yüklü tüm CAD pencerelerine tek bir adresten erişilebilir."};

    public static readonly string[] Enabled = {
      "Enable MCP server",
      "Включить MCP-сервер",
      "Abilita server MCP",
      "MCP-Server aktivieren",
      "启用 MCP 服务器",
      "Activar servidor MCP",        // ES
      "Activer le serveur MCP",      // FR
      "MCP sunucusunu etkinleştir"}; // TR

    public static readonly string[] EnabledTip = {
      "The server accepts requests only from this computer (localhost) and only with the access token",
      "Сервер принимает запросы только с этого компьютера (localhost) и только с токеном доступа",
      "Il server accetta richieste solo da questo computer (localhost) e solo con il token di accesso",
      "Der Server akzeptiert nur Anfragen von diesem Computer (localhost) und nur mit dem Zugriffstoken",
      "服务器仅接受来自本计算机 (localhost) 且带有访问令牌的请求",
      "El servidor solo acepta solicitudes de este equipo (localhost) y solo con el token de acceso",       // ES
      "Le serveur n'accepte que les requêtes de cet ordinateur (localhost) et uniquement avec le jeton d'accès", // FR
      "Sunucu yalnızca bu bilgisayardan (localhost) ve yalnızca erişim belirteciyle gelen istekleri kabul eder"}; // TR

    public static readonly string[] Port = {
      "Port",
      "Порт",
      "Porta",
      "Port",
      "端口",
      "Puerto",  // ES
      "Port",    // FR
      "Bağlantı noktası"}; // TR

    public static readonly string[] PortTip = {
      "TCP port of the server. Other CAD windows use the next ports and receive requests through this one",
      "TCP-порт сервера. Другие окна CAD занимают следующие порты и получают запросы через этот",
      "Porta TCP del server. Le altre finestre CAD usano le porte successive e ricevono le richieste tramite questa",
      "TCP-Port des Servers. Weitere CAD-Fenster belegen die folgenden Ports und erhalten Anfragen über diesen",
      "服务器的 TCP 端口。其他 CAD 窗口使用后续端口并通过此端口接收请求",
      "Puerto TCP del servidor. Otras ventanas CAD usan los puertos siguientes y reciben las solicitudes a través de este", // ES
      "Port TCP du serveur. Les autres fenêtres CAO utilisent les ports suivants et reçoivent les requêtes via celui-ci",   // FR
      "Sunucunun TCP bağlantı noktası. Diğer CAD pencereleri sonraki bağlantı noktalarını kullanır ve istekleri bunun üzerinden alır"}; // TR

    public static readonly string[] Token = {
      "Access token",
      "Токен доступа",
      "Token di accesso",
      "Zugriffstoken",
      "访问令牌",
      "Token de acceso",      // ES
      "Jeton d'accès",        // FR
      "Erişim belirteci"};    // TR

    public static readonly string[] TokenTip = {
      "Secret key that the AI chat sends in the Authorization header",
      "Секретный ключ, который ИИ-чат передаёт в заголовке Authorization",
      "Chiave segreta che la chat IA invia nell'intestazione Authorization",
      "Geheimer Schlüssel, den der KI-Chat im Authorization-Header sendet",
      "AI 聊天在 Authorization 标头中发送的密钥",
      "Clave secreta que el chat de IA envía en el encabezado Authorization",   // ES
      "Clé secrète que le chat IA envoie dans l'en-tête Authorization",         // FR
      "Yapay zekâ sohbetinin Authorization başlığında gönderdiği gizli anahtar"}; // TR

    public static readonly string[] NewTokenTip = {
      "Generate a new token. The configuration in the AI chat must be updated",
      "Создать новый токен. Конфигурацию в ИИ-чате нужно будет обновить",
      "Genera un nuovo token. La configurazione nella chat IA dovrà essere aggiornata",
      "Neues Token erzeugen. Die Konfiguration im KI-Chat muss aktualisiert werden",
      "生成新令牌。需要更新 AI 聊天中的配置",
      "Generar un token nuevo. Habrá que actualizar la configuración en el chat de IA", // ES
      "Générer un nouveau jeton. La configuration du chat IA devra être mise à jour",  // FR
      "Yeni belirteç oluştur. Yapay zekâ sohbetindeki yapılandırma güncellenmelidir"}; // TR

    public static readonly string[] Config = {
      "Configuration for Cherry Studio",
      "Конфигурация для Cherry Studio",
      "Configurazione per Cherry Studio",
      "Konfiguration für Cherry Studio",
      "Cherry Studio 配置",
      "Configuración para Cherry Studio",     // ES
      "Configuration pour Cherry Studio",     // FR
      "Cherry Studio için yapılandırma"};     // TR

    public static readonly string[] CopyTip = {
      "Copy the configuration to the clipboard",
      "Скопировать конфигурацию в буфер обмена",
      "Copia la configurazione negli appunti",
      "Konfiguration in die Zwischenablage kopieren",
      "将配置复制到剪贴板",
      "Copiar la configuración al portapapeles",        // ES
      "Copier la configuration dans le presse-papiers", // FR
      "Yapılandırmayı panoya kopyala"};                 // TR

    public static readonly string[] Running = {
      "✅ Server is running: {0}",
      "✅ Сервер работает: {0}",
      "✅ Il server è in esecuzione: {0}",
      "✅ Server läuft: {0}",
      "✅ 服务器正在运行: {0}",
      "✅ El servidor está funcionando: {0}",   // ES
      "✅ Le serveur fonctionne : {0}",         // FR
      "✅ Sunucu çalışıyor: {0}"};              // TR

    public static readonly string[] RunningSecondary = {
      "✅ Server is running on port {0}. Requests come through port {1} of another CAD window",
      "✅ Сервер работает на порту {0}. Запросы приходят через порт {1} другого окна CAD",
      "✅ Il server è in esecuzione sulla porta {0}. Le richieste arrivano tramite la porta {1} di un'altra finestra CAD",
      "✅ Server läuft auf Port {0}. Anfragen kommen über Port {1} eines anderen CAD-Fensters",
      "✅ 服务器在端口 {0} 上运行。请求通过另一个 CAD 窗口的端口 {1} 传入",
      "✅ El servidor funciona en el puerto {0}. Las solicitudes llegan por el puerto {1} de otra ventana CAD", // ES
      "✅ Le serveur fonctionne sur le port {0}. Les requêtes arrivent par le port {1} d'une autre fenêtre CAO", // FR
      "✅ Sunucu {0} bağlantı noktasında çalışıyor. İstekler başka bir CAD penceresinin {1} bağlantı noktasından gelir"}; // TR

    public static readonly string[] Stopped = {
      "🚫 Server is off",
      "🚫 Сервер выключен",
      "🚫 Il server è spento",
      "🚫 Server ist aus",
      "🚫 服务器已关闭",
      "🚫 El servidor está apagado",   // ES
      "🚫 Le serveur est arrêté",      // FR
      "🚫 Sunucu kapalı"};             // TR

    public static readonly string[] PortBusy = {
      "❌ Ports {0}-{1} are busy. Choose another port",
      "❌ Порты {0}-{1} заняты. Выберите другой порт",
      "❌ Le porte {0}-{1} sono occupate. Scegli un'altra porta",
      "❌ Ports {0}-{1} sind belegt. Wählen Sie einen anderen Port",
      "❌ 端口 {0}-{1} 已被占用。请选择其他端口",
      "❌ Los puertos {0}-{1} están ocupados. Elija otro puerto",     // ES
      "❌ Les ports {0}-{1} sont occupés. Choisissez un autre port",  // FR
      "❌ {0}-{1} bağlantı noktaları meşgul. Başka bir bağlantı noktası seçin"}; // TR

    public static readonly string[] StartError = {
      "❌ MCP server did not start: {0}",
      "❌ MCP-сервер не запущен: {0}",
      "❌ Il server MCP non è stato avviato: {0}",
      "❌ MCP-Server wurde nicht gestartet: {0}",
      "❌ MCP 服务器未启动: {0}",
      "❌ El servidor MCP no se inició: {0}",     // ES
      "❌ Le serveur MCP n'a pas démarré : {0}",  // FR
      "❌ MCP sunucusu başlatılamadı: {0}"};      // TR

    public static readonly string[] CallStats = {
      "{0}: ≈{1} tokens, {2} ms",
      "{0}: ≈{1} токенов, {2} мс",
      "{0}: ≈{1} token, {2} ms",
      "{0}: ≈{1} Token, {2} ms",
      "{0}: 约 {1} 个 token, {2} 毫秒",
      "{0}: ≈{1} tokens, {2} ms",    // ES
      "{0} : ≈{1} jetons, {2} ms",   // FR
      "{0}: ≈{1} token, {2} ms"};    // TR

    public static readonly string[] TotalStats = {
      "Since {0}: {1} calls, ≈{2} tokens\r\nTool list: ≈{3} tokens",
      "С {0}: вызовов {1}, ≈{2} токенов\r\nСписок инструментов: ≈{3} токенов",
      "Dalle {0}: {1} chiamate, ≈{2} token\r\nElenco strumenti: ≈{3} token",
      "Seit {0}: {1} Aufrufe, ≈{2} Token\r\nWerkzeugliste: ≈{3} Token",
      "自 {0} 起: {1} 次调用, 约 {2} 个 token\r\n工具列表: 约 {3} 个 token",
      "Desde las {0}: {1} llamadas, ≈{2} tokens\r\nLista de herramientas: ≈{3} tokens",   // ES
      "Depuis {0} : {1} appels, ≈{2} jetons\r\nListe des outils : ≈{3} jetons",          // FR
      "{0} itibarıyla: {1} çağrı, ≈{2} token\r\nAraç listesi: ≈{3} token"};             // TR

    public static readonly string[] StatsTip = {
      "Approximate estimate of the tokens that passed through MCP only:\r\n" +
        "• last request: time, tool, size of its arguments and result, duration;\r\n" +
        "• since the given time: number of calls and total size of their arguments and results;\r\n" +
        "• tool list: sent to the model in every AI request.\r\n" +
        "The AI also spends tokens on the system prompt, the chat history and its own reasoning.\r\n" +
        "At every step the whole history is sent to the model again together with the tool list\r\n" +
        "and previous results, so the real consumption is several times higher.\r\n" +
        "Exact figures are shown by the AI client (for example, Cherry Studio).",
      "Примерная оценка только тех токенов, что прошли через MCP:\r\n" +
        "• последний запрос: время, инструмент, размер аргументов и результата, длительность;\r\n" +
        "• с указанного времени: число вызовов и сумма их аргументов и результатов;\r\n" +
        "• список инструментов: отправляется модели в каждом запросе к ИИ.\r\n" +
        "ИИ тратит токены ещё на системный промпт, историю чата и свои рассуждения.\r\n" +
        "На каждом шаге модели заново отправляется вся история вместе со списком инструментов\r\n" +
        "и прежними результатами, поэтому реальный расход в несколько раз больше.\r\n" +
        "Точные цифры показывает ИИ-клиент (например, Cherry Studio).",
      "Stima approssimativa dei soli token passati attraverso MCP:\r\n" +
        "• ultima richiesta: ora, strumento, dimensione di argomenti e risultato, durata;\r\n" +
        "• dall'ora indicata: numero di chiamate e totale dei loro argomenti e risultati;\r\n" +
        "• elenco strumenti: inviato al modello in ogni richiesta all'IA.\r\n" +
        "L'IA spende token anche per il prompt di sistema, la cronologia della chat e il proprio ragionamento.\r\n" +
        "A ogni passo l'intera cronologia viene inviata di nuovo al modello insieme all'elenco degli strumenti\r\n" +
        "e ai risultati precedenti, quindi il consumo reale è molte volte maggiore.\r\n" +
        "I valori esatti sono mostrati dal client IA (ad esempio Cherry Studio).",
      "Ungefähre Schätzung nur der Token, die über MCP gelaufen sind:\r\n" +
        "• letzte Anfrage: Uhrzeit, Werkzeug, Größe der Argumente und des Ergebnisses, Dauer;\r\n" +
        "• seit der angegebenen Zeit: Anzahl der Aufrufe und Summe ihrer Argumente und Ergebnisse;\r\n" +
        "• Werkzeugliste: wird bei jeder KI-Anfrage an das Modell gesendet.\r\n" +
        "Die KI verbraucht außerdem Token für den Systemprompt, den Chatverlauf und ihre eigenen Überlegungen.\r\n" +
        "Bei jedem Schritt wird der gesamte Verlauf zusammen mit der Werkzeugliste und den bisherigen\r\n" +
        "Ergebnissen erneut an das Modell gesendet, daher ist der tatsächliche Verbrauch um ein Mehrfaches höher.\r\n" +
        "Genaue Werte zeigt der KI-Client (zum Beispiel Cherry Studio).",
      "仅为经过 MCP 的 token 的大致估算:\r\n" +
        "• 最后请求: 时间、工具、参数和结果的大小、耗时;\r\n" +
        "• 自指定时间起: 调用次数及其参数和结果的总大小;\r\n" +
        "• 工具列表: 每次 AI 请求都会发送给模型。\r\n" +
        "AI 还会在系统提示、聊天记录和自身推理上消耗 token。\r\n" +
        "每一步都会把完整的历史记录连同工具列表和之前的结果重新发送给模型，\r\n" +
        "因此实际消耗要高出数倍。准确数字由 AI 客户端（例如 Cherry Studio）显示。",
      "Estimación aproximada solo de los tokens que pasaron por MCP:\r\n" +
        "• última solicitud: hora, herramienta, tamaño de argumentos y resultado, duración;\r\n" +
        "• desde la hora indicada: número de llamadas y total de sus argumentos y resultados;\r\n" +
        "• lista de herramientas: se envía al modelo en cada solicitud a la IA.\r\n" +
        "La IA también gasta tokens en el prompt del sistema, el historial del chat y su propio razonamiento.\r\n" +
        "En cada paso se vuelve a enviar al modelo todo el historial junto con la lista de herramientas\r\n" +
        "y los resultados anteriores, por lo que el consumo real es varias veces mayor.\r\n" +
        "Las cifras exactas las muestra el cliente de IA (por ejemplo, Cherry Studio).",  // ES
      "Estimation approximative des seuls jetons passés par MCP :\r\n" +
        "• dernière requête : heure, outil, taille des arguments et du résultat, durée ;\r\n" +
        "• depuis l'heure indiquée : nombre d'appels et total de leurs arguments et résultats ;\r\n" +
        "• liste des outils : envoyée au modèle à chaque requête à l'IA.\r\n" +
        "L'IA dépense aussi des jetons pour le prompt système, l'historique de la conversation et son propre raisonnement.\r\n" +
        "À chaque étape, tout l'historique est renvoyé au modèle avec la liste des outils et les résultats précédents,\r\n" +
        "la consommation réelle est donc plusieurs fois plus élevée.\r\n" +
        "Les chiffres exacts sont affichés par le client IA (par exemple Cherry Studio).", // FR
      "Yalnızca MCP üzerinden geçen token'ların yaklaşık tahmini:\r\n" +
        "• son istek: saat, araç, argüman ve sonuç boyutu, süre;\r\n" +
        "• belirtilen saatten beri: çağrı sayısı ve argüman ile sonuçlarının toplamı;\r\n" +
        "• araç listesi: her yapay zeka isteğinde modele gönderilir.\r\n" +
        "Yapay zeka ayrıca sistem istemi, sohbet geçmişi ve kendi akıl yürütmesi için de token harcar.\r\n" +
        "Her adımda tüm geçmiş, araç listesi ve önceki sonuçlarla birlikte modele yeniden gönderilir,\r\n" +
        "bu nedenle gerçek tüketim birkaç kat daha fazladır.\r\n" +
        "Kesin sayıları yapay zeka istemcisi (örneğin Cherry Studio) gösterir."}; // TR

    public static readonly string[] Working = {
      "⏳ Working: {0}",
      "⏳ Выполняется: {0}",
      "⏳ In esecuzione: {0}",
      "⏳ Wird ausgeführt: {0}",
      "⏳ 正在执行: {0}",
      "⏳ En ejecución: {0}",    // ES
      "⏳ En cours : {0}",       // FR
      "⏳ Yürütülüyor: {0}"};    // TR

    public static readonly string[] NoDrawing = {
      "❌ No open drawing",
      "❌ Нет открытого чертежа",
      "❌ Nessun disegno aperto",
      "❌ Keine geöffnete Zeichnung",
      "❌ 没有打开的图纸",
      "❌ No hay ningún dibujo abierto",   // ES
      "❌ Aucun dessin ouvert",            // FR
      "❌ Açık çizim yok"};                // TR

    public static readonly string[] CadBusy = {
      "❌ CAD is busy: a command or dialog is active. Finish it and repeat the request",
      "❌ CAD занят: выполняется команда или открыт диалог. Завершите их и повторите запрос",
      "❌ Il CAD è occupato: è attivo un comando o una finestra di dialogo. Terminali e ripeti la richiesta",
      "❌ CAD ist beschäftigt: ein Befehl oder Dialog ist aktiv. Beenden Sie ihn und wiederholen Sie die Anfrage",
      "❌ CAD 忙: 正在执行命令或打开了对话框。请完成后重试",
      "❌ El CAD está ocupado: hay un comando o un diálogo activo. Termínelo y repita la solicitud",       // ES
      "❌ La CAO est occupée : une commande ou une boîte de dialogue est active. Terminez-la et réessayez", // FR
      "❌ CAD meşgul: bir komut veya iletişim kutusu etkin. Bitirip isteği tekrarlayın"};                  // TR

    public static readonly string[] NotActivated = {
      "❌ Command {0} is not activated. Its settings can be read but not changed",
      "❌ Команда {0} не активирована. Её настройки можно читать, но не менять",
      "❌ Il comando {0} non è attivato. Le sue impostazioni possono essere lette ma non modificate",
      "❌ Befehl {0} ist nicht aktiviert. Seine Einstellungen können gelesen, aber nicht geändert werden",
      "❌ 命令 {0} 未激活。可以读取其设置但不能更改",
      "❌ El comando {0} no está activado. Su configuración se puede leer pero no cambiar",       // ES
      "❌ La commande {0} n'est pas activée. Ses paramètres peuvent être lus mais pas modifiés",  // FR
      "❌ {0} komutu etkinleştirilmemiş. Ayarları okunabilir ancak değiştirilemez"};             // TR
  }
}
