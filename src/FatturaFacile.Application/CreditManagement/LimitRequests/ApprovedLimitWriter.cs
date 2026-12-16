// <copyright file="ApprovedLimitWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Application.Sales.Receivables.Credit;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.CreditManagement.LimitRequests;

/// <summary>
/// Puts an approved limit where the sales credit check reads it (Laravel "ReceivablesLookupInterface::applyCreditLimit"): a
/// dated credit limit that replaces the one in force and keeps its insurance terms, which also updates the credit profile.
/// </summary>
/// <param name="catalog">The credit limits.</param>
/// <param name="service">The credit limit service of the sales credit check.</param>
public sealed class ApprovedLimitWriter(CreditLimitCatalog catalog, CreditLimitService service)
{
    /// <summary>Applies the limit an approved request grants.</summary>
    /// <param name="request">The request.</param>
    /// <param name="approved">The limit granted.</param>
    /// <param name="today">The day the limit starts.</param>
    /// <param name="validUntil">The last day the limit is valid, or <see langword="null"/> for none.</param>
    /// <param name="note">The note of the decision.</param>
    /// <param name="userId">The approver.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the limit is in force.</returns>
    public Task ApplyAsync(CreditLimitRequest request, decimal approved, DateOnly today, DateOnly? validUntil, string? note, Guid? userId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ApplyCoreAsync(request, approved, today, validUntil, note, userId, cancellationToken);
    }

    private static CreditLimitTerms Change(CreditLimitTerms terms, string currency, decimal approved, DateOnly? validUntil, string? note) =>
        terms with { Currency = currency, GrantedLimit = approved, ValidTo = validUntil, IsActive = true, Notes = note ?? terms.Notes };

    private async Task ApplyCoreAsync(CreditLimitRequest request, decimal approved, DateOnly today, DateOnly? validUntil, string? note, Guid? userId, CancellationToken cancellationToken)
    {
        var current = await catalog.EffectiveAsync(request.CustomerId, today, cancellationToken).ConfigureAwait(false);
        if (current is not null && current.ValidFrom == today)
        {
            _ = await service.UpdateAsync(current.Id, terms => Change(terms, request.Currency, approved, validUntil, note), userId, cancellationToken).ConfigureAwait(false);
            return;
        }

        var start = current?.ToTerms() ?? new CreditLimitTerms(request.Currency, approved, 0m, InsurerName: null, PolicyNumber: null, 0m, MaxOverdueDays: null, 0m, CreditReactionPolicy.Warning, today, validUntil, IsActive: true, Notes: null);
        _ = await service.CreateAsync(request.CustomerId, Change(start, request.Currency, approved, validUntil, note) with { ValidFrom = today }, userId, cancellationToken).ConfigureAwait(false);
    }
}
