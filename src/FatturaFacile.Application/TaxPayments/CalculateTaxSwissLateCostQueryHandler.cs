// <copyright file="CalculateTaxSwissLateCostQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TaxPayments;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="CalculateTaxSwissLateCostQuery"/>.</summary>
/// <param name="store">The rules.</param>
public sealed class CalculateTaxSwissLateCostQueryHandler(TaxSwissSchedules store) : IRequestHandler<CalculateTaxSwissLateCostQuery, TaxSwissLateCostDto>
{
    /// <inheritdoc/>
    public Task<TaxSwissLateCostDto> Handle(CalculateTaxSwissLateCostQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxSwissLateCostDto> HandleCoreAsync(CalculateTaxSwissLateCostQuery request, CancellationToken cancellationToken)
    {
        var rule = await store.RuleAsync(request.AuthorityLevel!, request.CantonCode ?? string.Empty, request.VatMethod, request.TaxYear!.Value, cancellationToken).ConfigureAwait(false);
        var installment = new TaxSwissInstallment
        {
            DueDate = request.DueDate!.Value,
            BilledAmount = request.Amount!.Value,
            PaidAmount = request.Amount!.Value,
            PaymentDate = request.PaymentDate,
        };
        var interest = TaxSwissInterest.Calculate([installment], request.PaymentDate!.Value, rule);
        return new TaxSwissLateCostDto(rule.DefaultRate, rule.RemunerativeRate, rule.DayBasis, interest.Default, interest.Remunerative, interest.Lines);
    }
}
