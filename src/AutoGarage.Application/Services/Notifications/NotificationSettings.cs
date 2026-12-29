namespace AutoGarage.Application.Services.Notifications;

// Liga e desliga as notificações de status. Desligado, nenhuma mensagem entra na outbox.
// A decisão fica na API: a função de envio só envia o que a API gravou.
public record NotificationSettings(bool Enabled);
