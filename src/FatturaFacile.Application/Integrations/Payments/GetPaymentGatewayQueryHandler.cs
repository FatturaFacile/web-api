// <copyright file="GetPaymentGatewayQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>Handles <see cref="GetPaymentGatewayQuery"/>.</summary>
/// <param name="reader">The settings.</param>
public sealed class GetPaymentGatewayQueryHandler(PaymentGatewaySettingsReader reader)
    : IRequestHandler<GetPaymentGatewayQuery, PaymentGatewayDto>
{
    /// <inheritdoc/>
    public Task<PaymentGatewayDto> Handle(GetPaymentGatewayQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<PaymentGatewayDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var setting = await reader.FindAsync(cancellationToken).ConfigureAwait(false);
        return new PaymentGatewayDto(setting?.Provider ?? PaymentProviders.Local, setting?.ProtectedCredentials is not null, setting?.AllowedPaymentMethods);
    }
}
