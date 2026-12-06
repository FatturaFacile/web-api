// <copyright file="CheckCreditQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Receivables;
using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Handles <see cref="CheckCreditQuery"/> (Laravel "CreditEnforcementService::evaluate"); nothing is changed.
/// </summary>
/// <param name="enforcement">The credit policy.</param>
public sealed class CheckCreditQueryHandler(CreditEnforcement enforcement)
    : IRequestHandler<CheckCreditQuery, CreditDecisionDto>
{
    /// <inheritdoc/>
    public Task<CreditDecisionDto> Handle(CheckCreditQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CreditDecisionDto> HandleCoreAsync(CheckCreditQuery query, CancellationToken cancellationToken)
    {
        var scope = string.IsNullOrWhiteSpace(query.Scope) ? CreditScope.Order : ReceivablesWire.ParseScope(query.Scope);
        _ = CheckCreditQueryValidator.TryParseAmount(query.Amount, out var amount);
        var decision = await enforcement.EvaluateAsync(query.CustomerId!.Value, scope, amount, excludeOrderId: null, cancellationToken).ConfigureAwait(false);
        return ReceivableProjection.ToDto(decision);
    }
}
