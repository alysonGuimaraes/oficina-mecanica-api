namespace AutoGarage.Domain.Common.Exceptions;

// Um registro foi alterado por outra operação entre a leitura e a gravação.
public class ConcurrencyConflictException : ConflictDomainException
{
    public ConcurrencyConflictException()
        : base("The data was changed by another operation. Try again.", "concurrency-conflict")
    {
    }
}
