using AutoGarage.Domain.Common.Exceptions;

namespace AutoGarage.Domain.Exceptions.Auth.Exceptions;

public class MissingCustomerIdentityException : UnauthorizedDomainException
{
    public MissingCustomerIdentityException()
        : base("The access token does not identify a customer.", "missing-customer-identity")
    {
    }
}
