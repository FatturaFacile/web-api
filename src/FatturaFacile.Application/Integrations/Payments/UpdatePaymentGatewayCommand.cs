// <copyright file="UpdatePaymentGatewayCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>Chooses the provider; members that are not sent keep their stored value.</summary>
/// <param name="Provider">The provider.</param>
public sealed record UpdatePaymentGatewayCommand(string? Provider) : ICommand<PaymentGatewayDto>, ITransactionalRequest
{
    /// <summary>Gets the new credentials; null or empty removes them.</summary>
    public PaymentGatewayCredentials? Credentials
    {
        get;
        init => (field, HasCredentials) = (value, true);
    }

    /// <summary>Gets the methods offered to payers; null offers all.</summary>
    public IReadOnlyList<string>? AllowedPaymentMethods
    {
        get;
        init => (field, HasAllowedPaymentMethods) = (value, true);
    }

    /// <summary>Gets a value indicating whether credentials were sent.</summary>
    [JsonIgnore]
    public bool HasCredentials { get; private init; }

    /// <summary>Gets a value indicating whether the methods were sent.</summary>
    [JsonIgnore]
    public bool HasAllowedPaymentMethods { get; private init; }
}
