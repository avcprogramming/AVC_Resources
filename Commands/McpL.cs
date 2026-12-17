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
      "Connect an AI chat, and it will be able to configure A>V>C> commands, adjust drawing settings, system variables, and styles, open drawings, and execute commands. \r\n" +
        "Copy the configuration below and import it into the MCP servers list of Cherry Studio. \r\n" +
        "All CAD windows with A>V>C> are available through one address.",
      "Подключите ИИ-чат и он сможет настраивать команды A>V>C>, настраивать чертеж, системные переменные и стили, открывать чертежи, запускать команды. \r\n" +
        "Скопируйте конфигурацию ниже и импортируйте её в список MCP-серверов Cherry Studio. \r\n" +
        "Все окна CAD с A>V>C> доступны через один адрес.",
      "Collega una chat IA e sarà in grado di configurare i comandi A>V>C>, regolare il disegno, le variabili di sistema e gli stili, aprire disegni ed eseguire comandi. \r\n" +
        "Copia la configurazione qui sotto e importala nell'elenco dei server MCP di Cherry Studio. \r\n" +
        "Tutte le finestre CAD con A>V>C> sono disponibili tramite un unico indirizzo.",
      "Verbinden Sie einen KI-Chat, und er kann A>V>C>-Befehle konfigurieren, Zeichnungen, Systemvariablen und Stile anpassen, Zeichnungen öffnen und Befehle ausführen. \r\n" +
        "Kopieren Sie die unten stehende Konfiguration und importieren Sie sie in die MCP-Serverliste von Cherry Studio. \r\n" +
        "Alle CAD-Fenster mit A>V>C> sind über eine Adresse verfügbar.",
      "连接 AI 聊天，它将能够配置 A>V>C> 命令、调整图纸、系统变量和样式、打开图纸并执行命令。 \r\n" +
        "复制下面的配置并将其导入 Cherry Studio 的 MCP 服务器列表中。 \r\n" +
        "所有带有 A>V>C> 的 CAD 窗口都可以通过一个地址访问。",
      "Conecte un chat de IA y podrá configurar los comandos A>V>C>, ajustar el dibujo, las variables del sistema y los estilos, abrir dibujos y ejecutar comandos. \r\n" +
        "Copie la configuración a continuación e impórtela en la lista de servidores MCP de Cherry Studio. \r\n" +
        "Todas las ventanas CAD con A>V>C> están disponibles a través de una dirección.", // ES
      "Connectez un chat IA et il pourra configurer les commandes A>V>C>, ajuster le dessin, les variables système et les styles, ouvrir des dessins et exécuter des commandes. \r\n" +
        "Copiez la configuration ci-dessous et importez-la dans la liste des serveurs MCP de Cherry Studio. \r\n" +
        "Toutes les fenêtres CAO avec A>V>C> sont disponibles via une adresse.", // FR
      "Bir YZ sohbetini bağlayın ve A>V>C> komutlarını yapılandırabilir, çizimi, sistem değişkenlerini ve stilleri ayarlayabilir, çizimleri açabilir ve komutları çalıştırabilir. \r\n" +
        "Aşağıdaki yapılandırmayı kopyalayın ve Cherry Studio'nun MCP sunucuları listesine aktarın. \r\n" +
        "A>V>C> ile tüm CAD pencereleri tek bir adres üzerinden kullanılabilir." }; // TR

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

    public static readonly string[] Log = {
      "Log the exchange with the AI client",
      "Журнал обмена с ИИ-клиентом",
      "Registro degli scambi con il client IA",
      "Protokoll des Austauschs mit dem KI-Client",
      "记录与 AI 客户端的交互",
      "Registro del intercambio con el cliente de IA",  // ES
      "Journal des échanges avec le client IA",        // FR
      "YZ istemcisiyle alışveriş günlüğü"};          // TR

    /// <summary>
    /// {0} - путь к файлу журнала
    /// </summary>
    public static readonly string[] LogTip = {
      "For troubleshooting: write requests of AI clients, server responses, connections and AI status changes to the file\r\n{0}\r\n" +
        "The log is shared by all CAD windows; over 5 MB it is renamed to .old. Turn it off when not needed",
      "Для поиска проблем: записывать запросы ИИ-клиентов, ответы сервера, подключения и смену состояния ИИ в файл\r\n{0}\r\n" +
        "Журнал общий для всех окон CAD; больше 5 МБ - переименовывается в .old. Выключайте, когда не нужен",
      "Per la diagnostica: scrivere le richieste dei client IA, le risposte del server, le connessioni e i cambi di stato dell'IA nel file\r\n{0}\r\n" +
        "Il registro è comune a tutte le finestre CAD; oltre 5 MB viene rinominato in .old. Disattivarlo quando non serve",
      "Zur Fehlersuche: Anfragen der KI-Clients, Serverantworten, Verbindungen und KI-Statusänderungen in die Datei schreiben\r\n{0}\r\n" +
        "Das Protokoll gilt für alle CAD-Fenster; ab 5 MB wird es in .old umbenannt. Ausschalten, wenn nicht benötigt",
      "用于排查问题：将 AI 客户端的请求、服务器响应、连接和 AI 状态变化写入文件\r\n{0}\r\n" +
        "所有 CAD 窗口共用一个日志；超过 5 MB 时重命名为 .old。不需要时请关闭",
      "Para diagnóstico: escribir las solicitudes de los clientes de IA, las respuestas del servidor, las conexiones y los cambios de estado de la IA en el archivo\r\n{0}\r\n" +
        "El registro es común para todas las ventanas CAD; a partir de 5 MB se renombra a .old. Desactívelo cuando no lo necesite",  // ES
      "Pour le diagnostic : écrire les requêtes des clients IA, les réponses du serveur, les connexions et les changements d'état de l'IA dans le fichier\r\n{0}\r\n" +
        "Le journal est commun à toutes les fenêtres CAO ; au-delà de 5 Mo il est renommé en .old. Désactivez-le s'il n'est pas utile",  // FR
      "Sorun giderme için: YZ istemcilerinin isteklerini, sunucu yanıtlarını, bağlantıları ve YZ durum değişikliklerini dosyaya yaz\r\n{0}\r\n" +
        "Günlük tüm CAD pencereleri için ortaktır; 5 MB'ı aşınca .old olarak yeniden adlandırılır. Gerekmediğinde kapatın"};  // TR

    public static readonly string[] OpenLogTip = {
      "Open the log",
      "Открыть журнал",
      "Apri il registro",
      "Protokoll öffnen",
      "打开日志",
      "Abrir el registro",       // ES
      "Ouvrir le journal",       // FR
      "Günlüğü aç"};            // TR

    /// <summary>
    /// {0} - путь к файлу журнала
    /// </summary>
    public static readonly string[] LogMissing = {
      "⚠️ The log is empty yet: {0}",
      "⚠️ Журнал пока пуст: {0}",
      "⚠️ Il registro è ancora vuoto: {0}",
      "⚠️ Das Protokoll ist noch leer: {0}",
      "⚠️ 日志暂时为空：{0}",
      "⚠️ El registro aún está vacío: {0}",   // ES
      "⚠️ Le journal est encore vide : {0}",     // FR
      "⚠️ Günlük henüz boş: {0}"};              // TR

    public static readonly string[] Running = {
      "✅ Server is running",
      "✅ Сервер работает",
      "✅ Il server è in esecuzione",
      "✅ Server läuft",
      "✅ 服务器正在运行",
      "✅ El servidor está funcionando",   // ES
      "✅ Le serveur fonctionne",          // FR
      "✅ Sunucu çalışıyor"};              // TR

    public static readonly string[] RunningSecondary = {
      "✅ Server is running via another CAD",
      "✅ Сервер работает через другой CAD",
      "✅ Il server funziona tramite un altro CAD",
      "✅ Server läuft über ein anderes CAD",
      "✅ 服务器通过另一个 CAD 运行",
      "✅ El servidor funciona a través de otro CAD", // ES
      "✅ Le serveur fonctionne via une autre CAO",   // FR
      "✅ Sunucu başka bir CAD üzerinden çalışıyor"};  // TR

    public static readonly string[] StatusTip = {
      "State of the MCP web service in this CAD window (not of the AI client).\r\nAddress for the AI client: {0}",
      "Состояние веб-сервиса MCP в этом окне CAD (а не ИИ-клиента).\r\nАдрес для ИИ-клиента: {0}",
      "Stato del servizio web MCP in questa finestra CAD (non del client IA).\r\nIndirizzo per il client IA: {0}",
      "Zustand des MCP-Webdienstes in diesem CAD-Fenster (nicht des KI-Clients).\r\nAdresse für den KI-Client: {0}",
      "此 CAD 窗口中 MCP Web 服务的状态（不是 AI 客户端的状态）。\r\nAI 客户端地址: {0}",
      "Estado del servicio web MCP en esta ventana de CAD (no del cliente de IA).\r\nDirección para el cliente de IA: {0}", // ES
      "État du service web MCP dans cette fenêtre CAO (et non du client IA).\r\nAdresse pour le client IA : {0}",     // FR
      "Bu CAD penceresindeki MCP web hizmetinin durumu (yapay zeka istemcisinin değil).\r\nYapay zeka istemcisi adresi: {0}"}; // TR

    public static readonly string[] StatusTipSecondary = {
      "This CAD window listens on {0}: requests come through port {1} of another CAD window",
      "Это окно CAD слушает {0}: запросы приходят через порт {1} другого окна CAD",
      "Questa finestra CAD ascolta {0}: le richieste arrivano tramite la porta {1} di un'altra finestra CAD",
      "Dieses CAD-Fenster lauscht auf {0}: Anfragen kommen über Port {1} eines anderen CAD-Fensters",
      "此 CAD 窗口监听 {0}: 请求通过另一个 CAD 窗口的端口 {1} 传入",
      "Esta ventana de CAD escucha en {0}: las solicitudes llegan por el puerto {1} de otra ventana de CAD", // ES
      "Cette fenêtre CAO écoute {0} : les requêtes arrivent par le port {1} d'une autre fenêtre CAO",       // FR
      "Bu CAD penceresi {0} adresini dinliyor: istekler başka bir CAD penceresinin {1} bağlantı noktasından gelir"}; // TR

    public static readonly string[] ServerStarted = {
      "🌐 MCP server started: {0}",
      "🌐 MCP-сервер запущен: {0}",
      "🌐 Server MCP avviato: {0}",
      "🌐 MCP-Server gestartet: {0}",
      "🌐 MCP 服务器已启动: {0}",
      "🌐 Servidor MCP iniciado: {0}",     // ES
      "🌐 Serveur MCP démarré : {0}",      // FR
      "🌐 MCP sunucusu başlatıldı: {0}"};  // TR

    public static readonly string[] ServerStartedSecondary = {
      "🌐 MCP server started: {0}. AI client requests come through port {1} of another CAD window",
      "🌐 MCP-сервер запущен: {0}. Запросы ИИ-клиента приходят через порт {1} другого окна CAD",
      "🌐 Server MCP avviato: {0}. Le richieste del client IA arrivano tramite la porta {1} di un'altra finestra CAD",
      "🌐 MCP-Server gestartet: {0}. Anfragen des KI-Clients kommen über Port {1} eines anderen CAD-Fensters",
      "🌐 MCP 服务器已启动: {0}。AI 客户端的请求通过另一个 CAD 窗口的端口 {1} 传入",
      "🌐 Servidor MCP iniciado: {0}. Las solicitudes del cliente de IA llegan por el puerto {1} de otra ventana de CAD", // ES
      "🌐 Serveur MCP démarré : {0}. Les requêtes du client IA arrivent par le port {1} d'une autre fenêtre CAO",       // FR
      "🌐 MCP sunucusu başlatıldı: {0}. Yapay zeka istemcisinin istekleri başka bir CAD penceresinin {1} bağlantı noktasından gelir"}; // TR

    public static readonly string[] ServerStopped = {
      "🌐 MCP server stopped: {0}",
      "🌐 MCP-сервер остановлен: {0}",
      "🌐 Server MCP arrestato: {0}",
      "🌐 MCP-Server gestoppt: {0}",
      "🌐 MCP 服务器已停止: {0}",
      "🌐 Servidor MCP detenido: {0}",     // ES
      "🌐 Serveur MCP arrêté : {0}",       // FR
      "🌐 MCP sunucusu durduruldu: {0}"};  // TR

    public static readonly string[] ServerMoved = {
      "🌐 MCP server moved to {0}",
      "🌐 MCP-сервер перешёл на адрес {0}",
      "🌐 Il server MCP è passato a {0}",
      "🌐 MCP-Server ist auf {0} umgezogen",
      "🌐 MCP 服务器已切换到 {0}",
      "🌐 El servidor MCP pasó a {0}",       // ES
      "🌐 Le serveur MCP est passé à {0}",   // FR
      "🌐 MCP sunucusu {0} adresine geçti"}; // TR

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

    public static readonly string[] SessionStats = {
      "Session since {0}: {1} calls, ≈{2} tokens",
      "Сеанс с {0}: вызовов {1}, ≈{2} токенов",
      "Sessione dalle {0}: {1} chiamate, ≈{2} token",
      "Sitzung seit {0}: {1} Aufrufe, ≈{2} Token",
      "本次会话（自 {0} 起）: {1} 次调用, 约 {2} 个 token",
      "Sesión desde las {0}: {1} llamadas, ≈{2} tokens",   // ES
      "Session depuis {0} : {1} appels, ≈{2} jetons",      // FR
      "{0} itibarıyla oturum: {1} çağrı, ≈{2} token"};     // TR

    public static readonly string[] DayStats = {
      "Today: {0} calls, ≈{1} tokens",
      "Сегодня: вызовов {0}, ≈{1} токенов",
      "Oggi: {0} chiamate, ≈{1} token",
      "Heute: {0} Aufrufe, ≈{1} Token",
      "今天: {0} 次调用, 约 {1} 个 token",
      "Hoy: {0} llamadas, ≈{1} tokens",          // ES
      "Aujourd'hui : {0} appels, ≈{1} jetons",   // FR
      "Bugün: {0} çağrı, ≈{1} token"};           // TR

    public static readonly string[] StatsTip = {
      "AI client, connection with it and what the AI is doing.\r\n" +
        "Approximate estimate of the tokens that passed through MCP only:\r\n" +
        "• last request: time, tool, size of its arguments and result, duration;\r\n" +
        "• session: calls and tokens since the AI client connected;\r\n" +
        "• today: calls and tokens since CAD started (but not before midnight).\r\n" +
        "The AI also spends tokens on the system prompt, the tool list, the chat history and its own reasoning.\r\n" +
        "At every step the whole history is sent to the model again together with the tool list\r\n" +
        "and previous results, so the real consumption is several times higher.\r\n" +
        "Exact figures are shown by the AI client (for example, Cherry Studio).",
      "ИИ-клиент, связь с ним и что делает ИИ.\r\n" +
        "Примерная оценка только тех токенов, что прошли через MCP:\r\n" +
        "• последний запрос: время, инструмент, размер аргументов и результата, длительность;\r\n" +
        "• сеанс: вызовы и токены с подключения ИИ-клиента;\r\n" +
        "• сегодня: вызовы и токены с запуска CAD (но не раньше полуночи).\r\n" +
        "ИИ тратит токены ещё на системный промпт, список инструментов, историю чата и свои рассуждения.\r\n" +
        "На каждом шаге модели заново отправляется вся история вместе со списком инструментов\r\n" +
        "и прежними результатами, поэтому реальный расход в несколько раз больше.\r\n" +
        "Точные цифры показывает ИИ-клиент (например, Cherry Studio).",
      "Client IA, connessione con esso e cosa sta facendo l'IA.\r\n" +
        "Stima approssimativa dei soli token passati attraverso MCP:\r\n" +
        "• ultima richiesta: ora, strumento, dimensione di argomenti e risultato, durata;\r\n" +
        "• sessione: chiamate e token dalla connessione del client IA;\r\n" +
        "• oggi: chiamate e token dall'avvio del CAD (ma non prima di mezzanotte).\r\n" +
        "L'IA spende token anche per il prompt di sistema, l'elenco strumenti, la cronologia della chat e il proprio ragionamento.\r\n" +
        "A ogni passo l'intera cronologia viene inviata di nuovo al modello insieme all'elenco degli strumenti\r\n" +
        "e ai risultati precedenti, quindi il consumo reale è molte volte maggiore.\r\n" +
        "I valori esatti sono mostrati dal client IA (ad esempio Cherry Studio).",
      "KI-Client, Verbindung mit ihm und was die KI gerade tut.\r\n" +
        "Ungefähre Schätzung nur der Token, die über MCP gelaufen sind:\r\n" +
        "• letzte Anfrage: Uhrzeit, Werkzeug, Größe der Argumente und des Ergebnisses, Dauer;\r\n" +
        "• Sitzung: Aufrufe und Token seit der Verbindung des KI-Clients;\r\n" +
        "• heute: Aufrufe und Token seit dem Start von CAD (aber nicht vor Mitternacht).\r\n" +
        "Die KI verbraucht außerdem Token für den Systemprompt, die Werkzeugliste, den Chatverlauf und ihre eigenen Überlegungen.\r\n" +
        "Bei jedem Schritt wird der gesamte Verlauf zusammen mit der Werkzeugliste und den bisherigen\r\n" +
        "Ergebnissen erneut an das Modell gesendet, daher ist der tatsächliche Verbrauch um ein Mehrfaches höher.\r\n" +
        "Genaue Werte zeigt der KI-Client (zum Beispiel Cherry Studio).",
      "AI 客户端、与其的连接以及 AI 正在做什么。\r\n" +
        "仅为经过 MCP 的 token 的大致估算:\r\n" +
        "• 最后请求: 时间、工具、参数和结果的大小、耗时;\r\n" +
        "• 会话: 自 AI 客户端连接以来的调用和 token;\r\n" +
        "• 今天: 自 CAD 启动以来（但不早于午夜）的调用和 token。\r\n" +
        "AI 还会在系统提示、工具列表、聊天记录和自身推理上消耗 token。\r\n" +
        "每一步都会把完整的历史记录连同工具列表和之前的结果重新发送给模型，\r\n" +
        "因此实际消耗要高出数倍。准确数字由 AI 客户端（例如 Cherry Studio）显示。",
      "Cliente de IA, conexión con él y lo que está haciendo la IA.\r\n" +
        "Estimación aproximada solo de los tokens que pasaron por MCP:\r\n" +
        "• última solicitud: hora, herramienta, tamaño de argumentos y resultado, duración;\r\n" +
        "• sesión: llamadas y tokens desde que se conectó el cliente de IA;\r\n" +
        "• hoy: llamadas y tokens desde el inicio del CAD (pero no antes de medianoche).\r\n" +
        "La IA también gasta tokens en el prompt del sistema, la lista de herramientas, el historial del chat y su propio razonamiento.\r\n" +
        "En cada paso se vuelve a enviar al modelo todo el historial junto con la lista de herramientas\r\n" +
        "y los resultados anteriores, por lo que el consumo real es varias veces mayor.\r\n" +
        "Las cifras exactas las muestra el cliente de IA (por ejemplo, Cherry Studio).",  // ES
      "Client IA, connexion avec lui et ce que fait l'IA.\r\n" +
        "Estimation approximative des seuls jetons passés par MCP :\r\n" +
        "• dernière requête : heure, outil, taille des arguments et du résultat, durée ;\r\n" +
        "• session : appels et jetons depuis la connexion du client IA ;\r\n" +
        "• aujourd'hui : appels et jetons depuis le démarrage de la CAO (mais pas avant minuit).\r\n" +
        "L'IA dépense aussi des jetons pour le prompt système, la liste des outils, l'historique de la conversation et son propre raisonnement.\r\n" +
        "À chaque étape, tout l'historique est renvoyé au modèle avec la liste des outils et les résultats précédents,\r\n" +
        "la consommation réelle est donc plusieurs fois plus élevée.\r\n" +
        "Les chiffres exacts sont affichés par le client IA (par exemple Cherry Studio).", // FR
      "Yapay zeka istemcisi, onunla bağlantı ve yapay zekanın ne yaptığı.\r\n" +
        "Yalnızca MCP üzerinden geçen token'ların yaklaşık tahmini:\r\n" +
        "• son istek: saat, araç, argüman ve sonuç boyutu, süre;\r\n" +
        "• oturum: yapay zeka istemcisi bağlandığından beri çağrılar ve token'lar;\r\n" +
        "• bugün: CAD başlatıldığından beri (ancak gece yarısından önce değil) çağrılar ve token'lar.\r\n" +
        "Yapay zeka ayrıca sistem istemi, araç listesi, sohbet geçmişi ve kendi akıl yürütmesi için de token harcar.\r\n" +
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

    public static readonly string[] AgentOff = {
      "🔌 AI not connected",
      "🔌 ИИ не подключён",
      "🔌 IA non connessa",
      "🔌 KI nicht verbunden",
      "🔌 AI 未连接",
      "🔌 IA no conectada",       // ES
      "🔌 IA non connectée",      // FR
      "🔌 YZ bağlı değil"};       // TR

    public static readonly string[] AgentIdle = {
      "✅ AI connected",
      "✅ ИИ подключён",
      "✅ IA connessa",
      "✅ KI verbunden",
      "✅ AI 已连接",
      "✅ IA conectada",          // ES
      "✅ IA connectée",          // FR
      "✅ YZ bağlı"};             // TR

    public static readonly string[] AgentThinking = {
      "💭 AI thinking",
      "💭 ИИ думает",
      "💭 IA pensa",
      "💭 KI denkt",
      "💭 AI 思考中",
      "💭 IA pensando",          // ES
      "💭 IA réfléchit",         // FR
      "💭 YZ düşünüyor"};       // TR

    public static readonly string[] AgentBusy = {
      "✋ AI working",
      "✋ ИИ работает",
      "✋ IA lavora",
      "✋ KI arbeitet",
      "✋ AI 工作中",
      "✋ IA trabajando",         // ES
      "✋ IA travaille",          // FR
      "✋ YZ çalışıyor"};         // TR

    public static readonly string[] AgentOther = {
      "🔀 AI in other CAD",
      "🔀 ИИ в другом CAD",
      "🔀 IA in altro CAD",
      "🔀 KI in anderem CAD",
      "🔀 AI 在其他 CAD",
      "🔀 IA en otro CAD",          // ES
      "🔀 IA dans une autre CAO",  // FR
      "🔀 YZ başka CAD'de"};       // TR

    public static readonly string[] AgentClient = {
      "AI client",
      "ИИ-клиент",
      "Client IA",
      "KI-Client",
      "AI 客户端",
      "Cliente de IA",          // ES
      "Client IA",              // FR
      "Yapay zeka istemcisi"};  // TR

    public static readonly string[] AgentWaiting = {
      "Waiting for an AI client to connect",
      "Ожидание подключения ИИ-клиента",
      "In attesa della connessione di un client IA",
      "Warten auf die Verbindung eines KI-Clients",
      "等待 AI 客户端连接",
      "Esperando la conexión de un cliente de IA",        // ES
      "En attente de la connexion d'un client IA",        // FR
      "Yapay zeka istemcisinin bağlanması bekleniyor"};  // TR

    public static readonly string[] AgentCall = {
      "Running {0}. Don't touch the drawing",
      "Выполняется {0}. Не трогайте чертёж",
      "In esecuzione {0}. Non toccare il disegno",
      "{0} wird ausgeführt. Zeichnung nicht berühren",
      "正在执行 {0}。请勿操作图纸",
      "Ejecutando {0}. No toque el dibujo",          // ES
      "Exécution de {0}. Ne touchez pas au dessin",  // FR
      "{0} çalışıyor. Çizime dokunmayın"};            // TR

    public static readonly string[] AgentWork = {
      "{0}. Calls: {1} since {2}. Don't touch the drawing",
      "{0}. Вызовов: {1} с {2}. Не трогайте чертёж",
      "{0}. Chiamate: {1} dalle {2}. Non toccare il disegno",
      "{0}. Aufrufe: {1} seit {2}. Zeichnung nicht berühren",
      "{0}。自 {2} 起调用: {1}。请勿操作图纸",
      "{0}. Llamadas: {1} desde las {2}. No toque el dibujo",   // ES
      "{0}. Appels : {1} depuis {2}. Ne touchez pas au dessin", // FR
      "{0}. {2} itibarıyla çağrı: {1}. Çizime dokunmayın"};     // TR

    public static readonly string[] AgentOtherCad = {
      "Working with: {0}",
      "Работает с окном: {0}",
      "Lavora con: {0}",
      "Arbeitet mit: {0}",
      "正在使用: {0}",
      "Trabaja con: {0}",          // ES
      "Travaille avec : {0}",      // FR
      "Çalıştığı pencere: {0}"};   // TR

    public static readonly string[] AgentTip = {
      "State of the AI assistant for this CAD window:\r\n" +
        "🔌 not connected;\r\n" +
        "🔀 working with another CAD window;\r\n" +
        "✅ connected, not active;\r\n" +
        "💭 thinking about the next step: a tool was called less than 20 seconds ago;\r\n" +
        "✋ running a tool or announced work with the drawing: don't touch the drawing.\r\n" +
        "The connection is seen exactly while the AI client keeps the MCP connection open,\r\n" +
        "otherwise by the time of its last request. A client minimized to the tray stays connected.\r\n" +
        "Details are below and in the tooltip of the icon in the CAD status bar.\r\n" +
        "Connection, start and end of work with the drawing are reported in the command line.",
      "Состояние ИИ-ассистента для этого окна CAD:\r\n" +
        "🔌 не подключён;\r\n" +
        "🔀 работает с другим окном CAD;\r\n" +
        "✅ подключён, не активен;\r\n" +
        "💭 думает над следующим шагом: инструмент вызывался меньше 20 секунд назад;\r\n" +
        "✋ выполняет инструмент или объявил работу с чертежом: не трогайте чертёж.\r\n" +
        "Подключение видно точно, пока ИИ-клиент держит открытым соединение MCP,\r\n" +
        "иначе - по времени его последнего запроса. Свёрнутый в трей клиент остаётся подключённым.\r\n" +
        "Подробности - ниже и во всплывающей подсказке значка в строке состояния CAD.\r\n" +
        "О подключении, начале и окончании работы с чертежом сообщается в командной строке.",
      "Stato dell'assistente IA per questa finestra CAD:\r\n" +
        "🔌 non connesso;\r\n" +
        "🔀 al lavoro con un'altra finestra CAD;\r\n" +
        "✅ connesso, non attivo;\r\n" +
        "💭 pensa al prossimo passo: uno strumento è stato chiamato meno di 20 secondi fa;\r\n" +
        "✋ esegue uno strumento o ha annunciato il lavoro sul disegno: non toccare il disegno.\r\n" +
        "La connessione è rilevata con precisione finché il client IA tiene aperta la connessione MCP,\r\n" +
        "altrimenti in base all'ora della sua ultima richiesta. Un client ridotto a icona nell'area di notifica resta connesso.\r\n" +
        "I dettagli sono sotto e nel suggerimento dell'icona nella barra di stato del CAD.\r\n" +
        "Connessione, inizio e fine del lavoro sul disegno sono indicati nella riga di comando.",
      "Zustand des KI-Assistenten für dieses CAD-Fenster:\r\n" +
        "🔌 nicht verbunden;\r\n" +
        "🔀 arbeitet mit einem anderen CAD-Fenster;\r\n" +
        "✅ verbunden, nicht aktiv;\r\n" +
        "💭 überlegt den nächsten Schritt: ein Werkzeug wurde vor weniger als 20 Sekunden aufgerufen;\r\n" +
        "✋ führt ein Werkzeug aus oder hat Arbeit an der Zeichnung angekündigt: Zeichnung nicht berühren.\r\n" +
        "Die Verbindung wird genau erkannt, solange der KI-Client die MCP-Verbindung offen hält,\r\n" +
        "sonst anhand der Zeit seiner letzten Anfrage. Ein in den Infobereich minimierter Client bleibt verbunden.\r\n" +
        "Details stehen darunter und im Tooltip des Symbols in der CAD-Statusleiste.\r\n" +
        "Verbindung, Beginn und Ende der Arbeit an der Zeichnung werden in der Befehlszeile gemeldet.",
      "此 CAD 窗口的 AI 助手状态:\r\n" +
        "🔌 未连接;\r\n" +
        "🔀 正在使用另一个 CAD 窗口;\r\n" +
        "✅ 已连接，未在工作;\r\n" +
        "💭 正在思考下一步: 不到 20 秒前调用过工具;\r\n" +
        "✋ 正在执行工具或已声明正在处理图纸: 请勿操作图纸。\r\n" +
        "当 AI 客户端保持 MCP 连接打开时可准确判断连接，\r\n" +
        "否则按其最后一次请求的时间判断。最小化到托盘的客户端仍保持连接。\r\n" +
        "详细信息显示在下方以及 CAD 状态栏图标的提示中。\r\n" +
        "连接以及处理图纸的开始和结束会显示在命令行中。",
      "Estado del asistente de IA para esta ventana de CAD:\r\n" +
        "🔌 no conectado;\r\n" +
        "🔀 trabajando con otra ventana de CAD;\r\n" +
        "✅ conectado, inactivo;\r\n" +
        "💭 pensando el siguiente paso: se llamó a una herramienta hace menos de 20 segundos;\r\n" +
        "✋ ejecutando una herramienta o anunció trabajo con el dibujo: no toque el dibujo.\r\n" +
        "La conexión se detecta con exactitud mientras el cliente de IA mantiene abierta la conexión MCP,\r\n" +
        "si no, por la hora de su última solicitud. Un cliente minimizado en la bandeja sigue conectado.\r\n" +
        "Los detalles están debajo y en la información del icono en la barra de estado del CAD.\r\n" +
        "La conexión, el inicio y el fin del trabajo con el dibujo se indican en la línea de comandos.",  // ES
      "État de l'assistant IA pour cette fenêtre CAO :\r\n" +
        "🔌 non connecté ;\r\n" +
        "🔀 travaille avec une autre fenêtre CAO ;\r\n" +
        "✅ connecté, inactif ;\r\n" +
        "💭 réfléchit à l'étape suivante : un outil a été appelé il y a moins de 20 secondes ;\r\n" +
        "✋ exécute un outil ou a annoncé un travail sur le dessin : ne touchez pas au dessin.\r\n" +
        "La connexion est détectée avec précision tant que le client IA garde ouverte la connexion MCP,\r\n" +
        "sinon d'après l'heure de sa dernière requête. Un client réduit dans la zone de notification reste connecté.\r\n" +
        "Les détails sont ci-dessous et dans l'info-bulle de l'icône de la barre d'état de la CAO.\r\n" +
        "La connexion, le début et la fin du travail sur le dessin sont signalés dans la ligne de commande.",  // FR
      "Bu CAD penceresi için yapay zeka asistanının durumu:\r\n" +
        "🔌 bağlı değil;\r\n" +
        "🔀 başka bir CAD penceresiyle çalışıyor;\r\n" +
        "✅ bağlı, etkin değil;\r\n" +
        "💭 sonraki adımı düşünüyor: 20 saniyeden kısa süre önce bir araç çağrıldı;\r\n" +
        "✋ bir araç çalıştırıyor veya çizim üzerinde çalıştığını bildirdi: çizime dokunmayın.\r\n" +
        "Bağlantı, yapay zeka istemcisi MCP bağlantısını açık tuttuğu sürece kesin olarak görülür,\r\n" +
        "aksi halde son isteğinin zamanına göre belirlenir. Sistem tepsisine küçültülen istemci bağlı kalır.\r\n" +
        "Ayrıntılar aşağıda ve CAD durum çubuğundaki simgenin ipucundadır.\r\n" +
        "Bağlantı, çizim üzerindeki çalışmanın başlangıcı ve sonu komut satırında bildirilir."};  // TR

    public static readonly string[] AgentConnected = {
      "🤖 AI assistant connected: {0}",
      "🤖 ИИ-ассистент подключился: {0}",
      "🤖 Assistente IA connesso: {0}",
      "🤖 KI-Assistent verbunden: {0}",
      "🤖 AI 助手已连接: {0}",
      "🤖 Asistente de IA conectado: {0}",    // ES
      "🤖 Assistant IA connecté : {0}",      // FR
      "🤖 Yapay zeka asistanı bağlandı: {0}"}; // TR

    public static readonly string[] AgentDisconnected = {
      "🤖 AI assistant disconnected: {0}. Session: {1} calls, ≈{2} tokens, time {3}",
      "🤖 ИИ-ассистент отключился: {0}. За сеанс: вызовов {1}, ≈{2} токенов, время {3}",
      "🤖 Assistente IA disconnesso: {0}. Sessione: {1} chiamate, ≈{2} token, tempo {3}",
      "🤖 KI-Assistent getrennt: {0}. Sitzung: {1} Aufrufe, ≈{2} Token, Zeit {3}",
      "🤖 AI 助手已断开: {0}。本次会话: {1} 次调用, 约 {2} 个 token, 用时 {3}",
      "🤖 Asistente de IA desconectado: {0}. Sesión: {1} llamadas, ≈{2} tokens, tiempo {3}",   // ES
      "🤖 Assistant IA déconnecté : {0}. Session : {1} appels, ≈{2} jetons, durée {3}",        // FR
      "🤖 Yapay zeka asistanının bağlantısı kesildi: {0}. Oturum: {1} çağrı, ≈{2} token, süre {3}"}; // TR

    public static readonly string[] AgentStarted = {
      "🤖 AI assistant started working: {0}. Don't touch the drawing until it finishes",
      "🤖 ИИ-ассистент начал работу: {0}. Не трогайте чертёж до её окончания",
      "🤖 L'assistente IA ha iniziato a lavorare: {0}. Non toccare il disegno finché non ha finito",
      "🤖 KI-Assistent hat mit der Arbeit begonnen: {0}. Zeichnung bis zum Ende nicht berühren",
      "🤖 AI 助手开始工作: {0}。完成前请勿操作图纸",
      "🤖 El asistente de IA empezó a trabajar: {0}. No toque el dibujo hasta que termine",        // ES
      "🤖 L'assistant IA a commencé à travailler : {0}. Ne touchez pas au dessin avant la fin",    // FR
      "🤖 Yapay zeka asistanı çalışmaya başladı: {0}. Bitene kadar çizime dokunmayın"};           // TR

    public static readonly string[] AgentFinished = {
      "🤖 AI assistant finished working. Tool calls: {0}, time: {1}{2}",
      "🤖 ИИ-ассистент закончил работу. Вызовов инструментов: {0}, время: {1}{2}",
      "🤖 L'assistente IA ha finito di lavorare. Chiamate di strumenti: {0}, tempo: {1}{2}",
      "🤖 KI-Assistent hat die Arbeit beendet. Werkzeugaufrufe: {0}, Zeit: {1}{2}",
      "🤖 AI 助手已完成工作。工具调用: {0}，用时: {1}{2}",
      "🤖 El asistente de IA terminó de trabajar. Llamadas a herramientas: {0}, tiempo: {1}{2}",  // ES
      "🤖 L'assistant IA a terminé son travail. Appels d'outils : {0}, durée : {1}{2}",           // FR
      "🤖 Yapay zeka asistanı çalışmayı bitirdi. Araç çağrıları: {0}, süre: {1}{2}"};             // TR

    public static readonly string[] AgentTimeout = {
      "⚠️ AI assistant did not report the end of work and has made no calls since {0}. Tool calls: {1}",
      "⚠️ ИИ-ассистент не сообщил об окончании работы и ничего не вызывал с {0}. Вызовов инструментов: {1}",
      "⚠️ L'assistente IA non ha segnalato la fine del lavoro e non ha fatto chiamate dalle {0}. Chiamate di strumenti: {1}",
      "⚠️ KI-Assistent hat das Ende der Arbeit nicht gemeldet und seit {0} nichts aufgerufen. Werkzeugaufrufe: {1}",
      "⚠️ AI 助手未报告工作结束，自 {0} 起没有任何调用。工具调用: {1}",
      "⚠️ El asistente de IA no informó del fin del trabajo y no ha hecho llamadas desde las {0}. Llamadas a herramientas: {1}",  // ES
      "⚠️ L'assistant IA n'a pas signalé la fin du travail et n'a fait aucun appel depuis {0}. Appels d'outils : {1}",           // FR
      "⚠️ Yapay zeka asistanı işin bittiğini bildirmedi ve {0} saatinden beri çağrı yapmadı. Araç çağrıları: {1}"};             // TR

    public static readonly string[] AgentLost = {
      "⚠️ AI assistant disconnected before finishing the work. Tool calls: {0}",
      "⚠️ ИИ-ассистент отключился, не закончив работу. Вызовов инструментов: {0}",
      "⚠️ L'assistente IA si è disconnesso prima di finire il lavoro. Chiamate di strumenti: {0}",
      "⚠️ KI-Assistent hat die Verbindung vor dem Ende der Arbeit getrennt. Werkzeugaufrufe: {0}",
      "⚠️ AI 助手在完成工作前断开了连接。工具调用: {0}",
      "⚠️ El asistente de IA se desconectó antes de terminar el trabajo. Llamadas a herramientas: {0}",  // ES
      "⚠️ L'assistant IA s'est déconnecté avant la fin du travail. Appels d'outils : {0}",               // FR
      "⚠️ Yapay zeka asistanı işi bitirmeden bağlantıyı kesti. Araç çağrıları: {0}"};                    // TR
  }
}
