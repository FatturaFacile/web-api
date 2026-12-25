// <copyright file="PreviewTaxVstQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="PreviewTaxVstQuery"/>.</summary>
/// <param name="rules">The fiscal rules.</param>
public sealed class PreviewTaxVstQueryHandler(TaxVstRules rules)
    : IRequestHandler<PreviewTaxVstQuery, TaxVstPreviewDto>
{
    /// <inheritdoc/>
    public Task<TaxVstPreviewDto> Handle(PreviewTaxVstQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxVstPreviewDto> HandleCoreAsync(PreviewTaxVstQuery request, CancellationToken cancellationToken)
    {
        var due = request.DueDate!.Value;
        var gross = TaxVstCalculator.Cents(request.GrossAmount!.Value);
        var rate = await rules.RateAsync(due, cancellationToken).ConfigureAwait(false);
        var tax = TaxVstCalculator.Tax(gross, rate);
        return new TaxVstPreviewDto
        {
            Gross = gross,
            Rate = rate,
            Tax = tax,
            Net = gross - tax,
            DueDate = due,
            PaymentDeadline = await rules.PaymentDeadlineAsync(due, cancellationToken).ConfigureAwait(false),
            ClaimDeadline = await rules.ClaimDeadlineAsync(due, cancellationToken).ConfigureAwait(false),
        };
    }
}
