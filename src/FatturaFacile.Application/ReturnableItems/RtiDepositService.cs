// <copyright file="RtiDepositService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ReturnableItems;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The deposit ledger: charged on shipment outside the VAT base (art. 15), refunded on return, forfeited on loss.</summary>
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
    /// <returns>The result.</returns>
    public static decimal OrdinaryRate(string currency) => string.Equals(currency, "CHF", StringComparison.OrdinalIgnoreCase) ? 8.1m : 22m;

    /// <summary>Posts the charges, refunds and forfeits that a set of movements implies.</summary>
    /// <param name="movements">The movements.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task ApplyAsync(IReadOnlyList<RtiCustodyMovement> movements, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(movements);
        var tenant = await tenants.GetByIdAsync(tenantProvider.TenantId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
        var italian = string.Equals(tenant?.Country, "IT", StringComparison.Ordinal);
        foreach (var movement in movements)
        {
            if (movement.CounterpartyId is null)
            {
                continue;
            }

            if (movement.MovementType == RtiVocabulary.OutboundToCustomer)
            {
                var type = await views.TypeAsync(movement.ContainerTypeId, cancellationToken).ConfigureAwait(false);
                if (type.DepositAmount > 0m)
                {
                    await PostAsync(RtiVocabulary.Charge, movement, movement.Quantity, type.DepositAmount, movement.Currency, null, italian, cancellationToken).ConfigureAwait(false);
                }
            }
            else if (movement.MovementType is RtiVocabulary.ReturnFromCustomer or RtiVocabulary.DeclaredLostBuyout)
            {
                var kind = movement.MovementType == RtiVocabulary.ReturnFromCustomer ? RtiVocabulary.Refund : RtiVocabulary.Forfeit;
                await SettleAsync(kind, movement, italian, cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private async Task SettleAsync(string kind, RtiCustodyMovement movement, bool italian, CancellationToken cancellationToken)
    {
        var ledger = await entries.ListAsync(
            e => e.CounterpartyId == movement.CounterpartyId && e.CounterpartyType == movement.CounterpartyType && e.ContainerTypeId == movement.ContainerTypeId,
            cancellationToken).ConfigureAwait(false);
        var remaining = movement.Quantity;
        foreach (var charge in ledger.Where(e => e.EntryType == RtiVocabulary.Charge).OrderBy(e => e.EntryDate).ThenBy(e => e.EntryNumber, StringComparer.Ordinal))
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
        var forfeit = kind == RtiVocabulary.Forfeit;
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
}
