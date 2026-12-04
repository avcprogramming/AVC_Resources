// A>V>C> avc.programming@gmail.com https://sites.google.com/site/avcplugins/

namespace AVC
{
  /// <summary>
  /// Тексты писем клиенту об оплате заказа. Порядок языков соответствует Language.ClientLanguages.
  /// </summary>
  public static class
  OrderMailL
  {
    public static readonly string[] CreditedSubject = {
      "Payment credited", "Платёж зачислен", "Pagamento accreditato", "Zahlung gutgeschrieben",
      "付款已入账", "Pago acreditado", "Paiement crédité", "Ödeme hesaba aktarıldı" };

    public static readonly string[] LicensedSubject = {
      "Annual license issued", "Годовая лицензия выдана", "Licenza annuale emessa", "Jahreslizenz ausgestellt",
      "年度许可证已签发", "Licencia anual emitida", "Licence annuelle émise", "Yıllık lisans verildi" };

    public static readonly string[] CancelledSubject = {
      "Payment cancelled", "Платёж отменён", "Pagamento annullato", "Zahlung storniert",
      "付款已取消", "Pago cancelado", "Paiement annulé", "Ödeme iptal edildi" };

    public static readonly string[] Credited = {
      "Your payment has been credited to your A>V>C> account. You can use the balance to purchase plugins. You can now select a plugin and license to activate.",
      "Ваш платёж зачислен на аккаунт A>V>C>. Вы можете использовать баланс для покупки плагинов. Теперь вы можете выбрать плагин и лицензию для активации.",
      "Il pagamento è stato accreditato sul tuo account A>V>C>. Puoi usare il saldo per acquistare i plugin. Ora puoi selezionare un plugin e una licenza da attivare.",
      "Ihre Zahlung wurde Ihrem A>V>C>-Konto gutgeschrieben. Sie können das Guthaben für Plugins verwenden. Sie können jetzt ein Plugin und eine Lizenz zur Aktivierung auswählen.",
      "您的付款已存入 A>V>C> 账户。您可以使用余额购买插件。现在您可以选择要激活的插件和许可证。",
      "Tu pago se ha acreditado en tu cuenta A>V>C>. Puedes usar el saldo para comprar plugins. Ahora puedes seleccionar un plugin y una licencia para activar.",
      "Votre paiement a été crédité sur votre compte A>V>C>. Vous pouvez utiliser le solde pour acheter des plugins. Vous pouvez maintenant choisir un plugin et une licence à activer.",
      "Ödemeniz A>V>C> hesabınıza aktarıldı. Bakiyenizi eklenti satın almak için kullanabilirsiniz. Artık etkinleştirmek için bir eklenti ve lisans seçebilirsiniz." };

    public static readonly string[] Licensed = {
      "An annual license has been issued to your account. In AVCOptions, select this account, restart CAD and run a command from the plugin to activate it. No license number is required.",
      "На ваш аккаунт выдана годовая лицензия. Укажите этот аккаунт в AVCOptions, перезапустите CAD и выполните команду плагина для активации. Номер лицензии не требуется.",
      "È stata emessa una licenza annuale per il tuo account. Seleziona questo account in AVCOptions, riavvia CAD ed esegui un comando del plugin per attivarlo. Non serve un numero di licenza.",
      "Für Ihr Konto wurde eine Jahreslizenz ausgestellt. Wählen Sie dieses Konto in AVCOptions, starten Sie CAD neu und führen Sie einen Plugin-Befehl zur Aktivierung aus. Eine Lizenznummer ist nicht erforderlich.",
      "您的账户已获得年度许可证。在 AVCOptions 中选择此账户，重新启动 CAD，然后运行插件命令以激活。无需输入许可证号码。",
      "Se ha emitido una licencia anual para tu cuenta. Selecciona esta cuenta en AVCOptions, reinicia CAD y ejecuta un comando del plugin para activarlo. No necesitas un número de licencia.",
      "Une licence annuelle a été émise pour votre compte. Sélectionnez ce compte dans AVCOptions, redémarrez CAD et lancez une commande du plugin pour l'activer. Aucun numéro de licence n'est nécessaire.",
      "Hesabınıza yıllık lisans verildi. AVCOptions içinde bu hesabı seçin, CAD'i yeniden başlatın ve etkinleştirmek için eklentiden bir komut çalıştırın. Lisans numarası gerekmez." };

    public static readonly string[] Cancelled = {
      "Your payment has been cancelled and the credited amount has been deducted from your account balance. Your current balance is shown below.",
      "Ваш платёж отменён, а зачисленная сумма списана с баланса аккаунта. Текущий баланс указан ниже.",
      "Il pagamento è stato annullato e l'importo accreditato è stato detratto dal saldo del tuo account. Il saldo attuale è indicato qui sotto.",
      "Ihre Zahlung wurde storniert und der gutgeschriebene Betrag von Ihrem Kontoguthaben abgezogen. Ihr aktuelles Guthaben finden Sie unten.",
      "您的付款已取消，已入账金额已从账户余额中扣除。当前余额如下。",
      "Tu pago ha sido cancelado y el importe acreditado se ha descontado del saldo de tu cuenta. El saldo actual aparece abajo.",
      "Votre paiement a été annulé et le montant crédité a été déduit du solde de votre compte. Le solde actuel figure ci-dessous.",
      "Ödemeniz iptal edildi ve hesabınıza aktarılan tutar bakiyenizden düşüldü. Güncel bakiyeniz aşağıda gösterilmiştir." };

    public static readonly string[] Order = {
      "Order", "Заказ", "Ordine", "Bestellung", "订单", "Pedido", "Commande", "Sipariş" };

    public static readonly string[] Date = {
      "Date", "Дата", "Data", "Datum", "日期", "Fecha", "Date", "Tarih" };

    public static readonly string[] Account = {
      "Account", "Аккаунт", "Account", "Konto", "账户", "Cuenta", "Compte", "Hesap" };

    public static readonly string[] Amount = {
      "Amount", "Сумма", "Importo", "Betrag", "金额", "Importe", "Montant", "Tutar" };

    public static readonly string[] Balance = {
      "Balance", "Баланс", "Saldo", "Guthaben", "余额", "Saldo", "Solde", "Bakiye" };

    public static readonly string[] Program = {
      "Program", "Программа", "Programma", "Programm", "程序", "Programa", "Programme", "Program" };

    public static readonly string[] Quantity = {
      "Quantity", "Количество", "Quantità", "Anzahl", "数量", "Cantidad", "Quantité", "Adet" };

    public static readonly string[] Annual = {
      "Annual license", "Годовая лицензия", "Licenza annuale", "Jahreslizenz",
      "年度许可证", "Licencia anual", "Licence annuelle", "Yıllık lisans" };

    public static readonly string[] Activation = {
      "Activation instructions", "Инструкция по активации", "Istruzioni di attivazione", "Aktivierungsanleitung",
      "激活说明", "Instrucciones de activación", "Instructions d'activation", "Etkinleştirme talimatları" };

    public static readonly string[] Support = {
      "Questions? Contact support:", "Вопросы? Напишите в поддержку:", "Domande? Contatta il supporto:", "Fragen? Kontaktieren Sie den Support:",
      "有疑问？请联系支持：", "¿Preguntas? Contacta con soporte:", "Des questions ? Contactez le support :", "Sorularınız mı var? Desteğe ulaşın:" };

    public static readonly string[] Signature = {
      "The A>V>C> team", "Команда A>V>C>", "Il team A>V>C>", "Das A>V>C>-Team",
      "A>V>C> 团队", "El equipo A>V>C>", "L'équipe A>V>C>", "A>V>C> ekibi" };

    /// <summary>Пояснение в копии письма для менеджера клиента. {0} — аккаунт клиента.</summary>
    public static readonly string[] ManagerCopy = {
      "You are receiving this copy as the manager of the A>V>C> account {0}. The letter below concerns this account.",
      "Вы получили эту копию как менеджер аккаунта A>V>C> {0}. Письмо ниже относится к этому аккаунту.",
      "Ricevi questa copia come manager dell'account A>V>C> {0}. La lettera seguente riguarda questo account.",
      "Sie erhalten diese Kopie als Manager des A>V>C>-Kontos {0}. Das folgende Schreiben betrifft dieses Konto.",
      "您作为 A>V>C> 账户 {0} 的管理员收到此副本。以下内容涉及该账户。",
      "Recibes esta copia como gestor de la cuenta A>V>C> {0}. La siguiente carta se refiere a esta cuenta.",
      "Vous recevez cette copie en tant que gestionnaire du compte A>V>C> {0}. Le message ci-dessous concerne ce compte.",
      "Bu kopyayı A>V>C> {0} hesabının yöneticisi olarak alıyorsunuz. Aşağıdaki mektup bu hesapla ilgilidir." };
  }
}
