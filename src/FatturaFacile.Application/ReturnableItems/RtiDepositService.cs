// <copyright file="RtiDepositService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ReturnableItems;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The deposit ledger: charged on shipment outside the VAT base (art. 15), refunded on return, forfeited on loss.</summary>
/// <param name="entries">The entries.</param>
/// <param name="tenants">Companies, to read the country of the active one.</param>
/// <param name="tenantProvider">Holds the company of the request.</param>
/// <param name="numbers">Issues the document numbers.</param>
/// <param name="views">Builds the read models.</param>
/// <param name="unitOfWork">Saves the changes.</param>
public sealed class RtiDepositService(
    IRepository<RtiDepositEntry> entries,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    RtiNumbers numbers,
    RtiViews views,
    IUnitOfWork unitOfWork)
{
    /// <summary>The ordinary VAT rate of a currency.</summary>
    /// <param name="currency">The currency.</param>
    /// <returns>The ordinary VAT rate in percent: 8.1 for CHF, 22 otherwise.</returns>
    public static decimal OrdinaryRate(string currency) => string.Equals(currency, "CHF", StringComparison.OrdinalIgnoreCase) ? 8.1m : 22m;

    /// <summary>Posts the charges, refunds and forfeits that a set of movements implies.</summary>
    /// <param name="movements">Custody movements of the company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that ends when the work is done.</returns>
    public Task ApplyAsync(IReadOnlyList<RtiCustodyMovement> movements, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(movements);
        return ApplyCoreAsync(movements, cancellationToken);
    }

    private async Task SettleAsync(string kind, RtiCustodyMovement movement, bool italian, CancellationToken cancellationToken)
    {
        var ledger = await entries.ListAsync(
            e => e.CounterpartyId == movement.CounterpartyId && e.CounterpartyType == movement.CounterpartyType && e.ContainerTypeId == movement.ContainerTypeId,
            cancellationToken).ConfigureAwait(false);
        var remaining = movement.Quantity;
        foreach (var charge in ledger.Where(e => string.Equals(e.EntryType, RtiVocabulary.Charge, StringComparison.Ordinal)).OrderBy(e => e.EntryDate).ThenBy(e => e.EntryNumber, StringComparer.Ordinal))
        {
            var open = charge.Quantity - ledger.Where(e => e.SettlesEntryId == charge.Id).Sum(e => e.Quantity);
            var quantity = Math.Min(open, remaining);
            if (quantity <= 0m)
            {
                continue;
            }

            await PostAsync(kind, movement, quantity, charge.UnitAmount, charge.Currency, charge.Id, italian, cancellationToken).ConfigureAwait(false);
            remaining -= quantity;
        }
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The values of one record.")]
    private async Task PostAsync(
        string kind,
        RtiCustodyMovement movement,
        decimal quantity,
        decimal unitAmount,
        string currency,
        Guid? settles,
        bool italian,
        CancellationToken cancellationToken)
    {
        var forfeit = string.Equals(kind, RtiVocabulary.Forfeit, StringComparison.Ordinal);
        var amount = Math.Round(quantity * unitAmount, 2, MidpointRounding.AwayFromZero);
        var rate = forfeit ? OrdinaryRate(currency) : 0m;
        await entries.AddAsync(
            new RtiDepositEntry
            {
                EntryNumber = await numbers.NextAsync("rtd", cancellationToken).ConfigureAwait(false),
                EntryType = kind,
                ContainerTypeId = movement.ContainerTypeId,
                MovementId = movement.Id,
                SettlesEntryId = settles,
                CounterpartyType = movement.CounterpartyType!,
                CounterpartyId = movement.CounterpartyId!.Value,
                Quantity = quantity,
                UnitAmount = unitAmount,
                Amount = amount,
                Currency = currency,
                VatNature = !forfeit && italian ? "N1" : null,
                VatRate = rate,
                VatAmount = Math.Round(amount * rate / 100m, 2, MidpointRounding.AwayFromZero),
                EntryDate = movement.MovementDate,
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task ApplyCoreAsync(IReadOnlyList<RtiCustodyMovement> movements, CancellationToken cancellationToken)
    {
        var tenant = await tenants.GetByIdAsync(tenantProvider.TenantId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
        var italian = string.Equals(tenant?.Country, "IT", StringComparison.Ordinal);
        foreach (var movement in movements)
        {
            if (movement.CounterpartyId is null)
            {
                continue;
            }

            if (string.Equals(movement.MovementType, RtiVocabulary.OutboundToCustomer, StringComparison.Ordinal))
            {
                var type = await views.TypeAsync(movement.ContainerTypeId, cancellationToken).ConfigureAwait(false);
                if (type.DepositAmount > 0m)
                {
                    await PostAsync(RtiVocabulary.Charge, movement, movement.Quantity, type.DepositAmount, movement.Currency, settles: null, italian, cancellationToken).ConfigureAwait(false);
                }
            }
            else if (RtiVocabulary.Among(movement.MovementType, RtiVocabulary.ReturnFromCustomer, RtiVocabulary.DeclaredLostBuyout))
            {
                var kind = string.Equals(movement.MovementType, RtiVocabulary.ReturnFromCustomer, StringComparison.Ordinal) ? RtiVocabulary.Refund : RtiVocabulary.Forfeit;
                await SettleAsync(kind, movement, italian, cancellationToken).ConfigureAwait(false);
            }
        }
    }
}
