using AutoGarage.Application.Outbox.Enums;
using AutoGarage.Application.Outbox.Models;
using AutoGarage.Domain.Common.Exceptions;
using Shouldly;

namespace AutoGarage.Application.UnitTests.Outbox.Models;

public class OutboxMessageTests
{
    private static readonly DateTime NowUtc = new(2026, 12, 28, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Create_ValidData_ShouldSetIdChannelAndCreatedAt()
    {
        var message = OutboxMessage.Create(OutboxChannel.EMAIL, "ana@autogarage.local", "titulo", "corpo", NowUtc);

        message.Id.ShouldNotBe(Guid.Empty);
        message.Channel.ShouldBe(OutboxChannel.EMAIL);
        message.Recipient.ShouldBe("ana@autogarage.local");
        message.Subject.ShouldBe("titulo");
        message.Body.ShouldBe("corpo");
        message.CreatedAtUtc.ShouldBe(NowUtc);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_EmptyRecipient_ShouldThrow(string recipient)
    {
        Should.Throw<ErrorOnValidationException>(() =>
            OutboxMessage.Create(OutboxChannel.EMAIL, recipient, "titulo", "corpo", NowUtc));
    }

    [Theory]
    [InlineData("", "corpo")]
    [InlineData("titulo", "")]
    public void Create_EmptySubjectOrBody_ShouldThrow(string subject, string body)
    {
        Should.Throw<ErrorOnValidationException>(() =>
            OutboxMessage.Create(OutboxChannel.EMAIL, "ana@autogarage.local", subject, body, NowUtc));
    }

    [Fact]
    public void Create_UndefinedChannel_ShouldThrow()
    {
        Should.Throw<ErrorOnValidationException>(() =>
            OutboxMessage.Create((OutboxChannel)99, "ana@autogarage.local", "titulo", "corpo", NowUtc));
    }
}
