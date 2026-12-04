// A>V>C> avc.programming@gmail.com https://sites.google.com/site/avcplugins/

namespace AVC
{
  /// <summary>
  /// Тексты писем клиенту об окончании платной годовой лицензии. Порядок языков соответствует Language.ClientLanguages.
  /// {0} — название программы вместе с префиксом A>V>C> (OrderMail.ProgramName), {1} — дата окончания, {2} — сумма пополнения.
  /// </summary>
  public static class
  LicenseMailL
  {
    public static readonly string[] SoonSubject = {
      "Your {0} license expires on {1}", "Лицензия {0} истекает {1}", "La licenza {0} scade il {1}",
      "Ihre {0}-Lizenz läuft am {1} ab", "您的 {0} 许可证将于 {1} 到期", "Tu licencia de {0} vence el {1}",
      "Votre licence {0} expire le {1}", "{0} lisansınızın süresi {1} tarihinde doluyor" };

    public static readonly string[] ExpiredSubject = {
      "Your {0} license has expired", "Лицензия {0} истекла", "La licenza {0} è scaduta",
      "Ihre {0}-Lizenz ist abgelaufen", "您的 {0} 许可证已到期", "Tu licencia de {0} ha vencido",
      "Votre licence {0} a expiré", "{0} lisansınızın süresi doldu" };

    public static readonly string[] Soon = {
      "Your annual license for {0} expires on {1}, and your account balance is not enough for a new license. Top up your account with {2}, and you will be able to activate a new license in a couple of clicks.",
      "Годовая лицензия на {0} истекает {1}, а баланса аккаунта не хватает на новую лицензию. Пополните аккаунт на {2} — и вы сможете активировать новую лицензию в пару кликов.",
      "La licenza annuale di {0} scade il {1} e il saldo del tuo account non è sufficiente per una nuova licenza. Ricarica l'account di {2} e potrai attivare una nuova licenza in un paio di clic.",
      "Ihre Jahreslizenz für {0} läuft am {1} ab, und Ihr Kontoguthaben reicht für eine neue Lizenz nicht aus. Laden Sie Ihr Konto um {2} auf, dann können Sie mit wenigen Klicks eine neue Lizenz aktivieren.",
      "您的 {0} 年度许可证将于 {1} 到期，账户余额不足以购买新许可证。请为账户充值 {2}，只需点击几下即可激活新许可证。",
      "Tu licencia anual de {0} vence el {1} y el saldo de tu cuenta no es suficiente para una nueva licencia. Recarga tu cuenta con {2} y podrás activar una nueva licencia en un par de clics.",
      "Votre licence annuelle {0} expire le {1} et le solde de votre compte ne suffit pas pour une nouvelle licence. Rechargez votre compte de {2} et vous pourrez activer une nouvelle licence en quelques clics.",
      "{0} yıllık lisansınızın süresi {1} tarihinde doluyor ve hesap bakiyeniz yeni bir lisans için yeterli değil. Hesabınıza {2} yükleyin, yeni lisansı birkaç tıklamayla etkinleştirebilirsiniz." };

    public static readonly string[] Expired = {
      "Your annual license for {0} expired on {1}, and you have no other active license for this plugin. Top up your account with {2}, and you will be able to activate a new license in a couple of clicks.",
      "Годовая лицензия на {0} истекла {1}, и другой действующей лицензии на этот плагин у вас нет. Пополните аккаунт на {2} — и вы сможете активировать новую лицензию в пару кликов.",
      "La licenza annuale di {0} è scaduta il {1} e non hai altre licenze attive per questo plugin. Ricarica l'account di {2} e potrai attivare una nuova licenza in un paio di clic.",
      "Ihre Jahreslizenz für {0} ist am {1} abgelaufen, und Sie haben keine andere aktive Lizenz für dieses Plugin. Laden Sie Ihr Konto um {2} auf, dann können Sie mit wenigen Klicks eine neue Lizenz aktivieren.",
      "您的 {0} 年度许可证已于 {1} 到期，且您没有该插件的其他有效许可证。请为账户充值 {2}，只需点击几下即可激活新许可证。",
      "Tu licencia anual de {0} venció el {1} y no tienes otra licencia activa para este plugin. Recarga tu cuenta con {2} y podrás activar una nueva licencia en un par de clics.",
      "Votre licence annuelle {0} a expiré le {1} et vous n'avez aucune autre licence active pour ce plugin. Rechargez votre compte de {2} et vous pourrez activer une nouvelle licence en quelques clics.",
      "{0} yıllık lisansınızın süresi {1} tarihinde doldu ve bu eklenti için başka etkin lisansınız yok. Hesabınıza {2} yükleyin, yeni lisansı birkaç tıklamayla etkinleştirebilirsiniz." };

    public static readonly string[] License = {
      "License", "Лицензия", "Licenza", "Lizenz", "许可证", "Licencia", "Licence", "Lisans" };

    public static readonly string[] Workplaces = {
      "Workplaces", "Рабочих мест", "Postazioni", "Arbeitsplätze", "工作站数量", "Puestos de trabajo", "Postes de travail", "İş istasyonu sayısı" };

    public static readonly string[] Expiration = {
      "Expiration date", "Дата окончания", "Data di scadenza", "Ablaufdatum", "到期日期", "Fecha de vencimiento", "Date d'expiration", "Bitiş tarihi" };

    public static readonly string[] NewPrice = {
      "New license price", "Цена новой лицензии", "Prezzo della nuova licenza", "Preis der neuen Lizenz",
      "新许可证价格", "Precio de la nueva licencia", "Prix de la nouvelle licence", "Yeni lisans fiyatı" };

    public static readonly string[] TopUpAmount = {
      "Amount to top up", "Сумма пополнения", "Importo da ricaricare", "Aufzuladender Betrag",
      "充值金额", "Importe a recargar", "Montant à recharger", "Yüklenecek tutar" };

    public static readonly string[] TopUp = {
      "Top up account", "Пополнить аккаунт", "Ricarica l'account", "Konto aufladen",
      "为账户充值", "Recargar la cuenta", "Recharger le compte", "Hesaba yükle" };

    public static readonly string[] Buy = {
      "Buy a new license", "Купить новую лицензию", "Acquista una nuova licenza", "Neue Lizenz kaufen",
      "购买新许可证", "Comprar una nueva licencia", "Acheter une nouvelle licence", "Yeni lisans satın al" };

    public static readonly string[] AutoIssue = {
      "If you buy one license with the button above, it will be issued to your account automatically after the payment.",
      "Если купить одну лицензию по кнопке выше, она будет выдана на ваш аккаунт автоматически после оплаты.",
      "Se acquisti una licenza con il pulsante qui sopra, verrà emessa automaticamente sul tuo account dopo il pagamento.",
      "Wenn Sie über die Schaltfläche oben eine Lizenz kaufen, wird sie nach der Zahlung automatisch für Ihr Konto ausgestellt.",
      "如果通过上方按钮购买一个许可证，付款后将自动签发到您的账户。",
      "Si compras una licencia con el botón de arriba, se emitirá automáticamente en tu cuenta tras el pago.",
      "Si vous achetez une licence avec le bouton ci-dessus, elle sera émise automatiquement sur votre compte après le paiement.",
      "Yukarıdaki düğmeyle bir lisans satın alırsanız, ödemeden sonra hesabınıza otomatik olarak verilir." };

    public static readonly string[] PayHint = {
      "On the payment page, enter the email of your AVC account: {0}.",
      "На странице оплаты укажите email вашего аккаунта AVC: {0}.",
      "Nella pagina di pagamento inserisci l'email del tuo account AVC: {0}.",
      "Geben Sie auf der Zahlungsseite die E-Mail-Adresse Ihres AVC-Kontos ein: {0}.",
      "请在付款页面输入您的 AVC 账户邮箱：{0}。",
      "En la página de pago, introduce el email de tu cuenta AVC: {0}.",
      "Sur la page de paiement, saisissez l'adresse e-mail de votre compte AVC : {0}.",
      "Ödeme sayfasında AVC hesabınızın e-posta adresini girin: {0}." };

    public static readonly string[] OtherPayment = {
      "Other payment methods", "Другие способы оплаты", "Altri metodi di pagamento", "Weitere Zahlungsmethoden",
      "其他付款方式", "Otros métodos de pago", "Autres moyens de paiement", "Diğer ödeme yöntemleri" };
  }
}
