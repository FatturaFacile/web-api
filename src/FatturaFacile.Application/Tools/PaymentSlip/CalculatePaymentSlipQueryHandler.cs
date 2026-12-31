// <copyright file="CalculatePaymentSlipQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools.PaymentSlip;

/// <summary>Handles <see cref="CalculatePaymentSlipQuery"/>.</summary>
public sealed class CalculatePaymentSlipQueryHandler : IRequestHandler<CalculatePaymentSlipQuery, PaymentSlipDto>
{
    /// <inheritdoc/>
    public Task<PaymentSlipDto> Handle(CalculatePaymentSlipQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(PaymentSlipBuilder.Build(request.Input).Slip);
    }
}
