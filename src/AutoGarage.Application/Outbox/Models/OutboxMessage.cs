using AutoGarage.Application.Outbox.Enums;
using AutoGarage.Domain.Common.Exceptions;

namespace AutoGarage.Application.Outbox.Models;

public sealed record OutboxMessage(
    Guid Id,
    OutboxChannel Channel,
    string Recipient,
    string Subject,
    string Body,
    DateTime CreatedAtUtc)
{
    public static OutboxMessage Create(OutboxChannel channel, string recipient, string subject, string body, DateTime nowUtc)
    {
        var errors = new List<string>();

        if (!Enum.IsDefined(channel))
        {
            errors.Add("Outbox channel is not defined.");
        }

        if (string.IsNullOrWhiteSpace(recipient))
        {
            errors.Add("Outbox recipient is required.");
        }

        if (string.IsNullOrWhiteSpace(subject))
        {
            errors.Add("Outbox subject is required.");
        }

        if (string.IsNullOrWhiteSpace(body))
        {
            errors.Add("Outbox body is required.");
        }

        if (errors.Count > 0)
        {
            throw new ErrorOnValidationException(errors);
        }

        return new OutboxMessage(Guid.NewGuid(), channel, recipient, subject, body, nowUtc);
    }
}
