namespace AutoGarage.Application.Commands.ServiceOrders;

public record CustomerServiceOrderApprovalCommand(string ServiceOrderId, bool? Approved, Guid CustomerId);
