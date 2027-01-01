// <copyright file="RtiDepositEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ReturnableItems;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A deposit ledger entry.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="EntryNumber">The entry number.</param>
/// <param name="EntryType">The entry type.</param>
/// <param name="RtiContainerTypeId">The rti container type identifier.</param>
/// <param name="MovementId">The movement identifier.</param>
/// <param name="SettlesEntryId">The settles entry identifier.</param>
/// <param name="CounterpartyType">The counterparty type.</param>
/// <param name="CounterpartyId">The counterparty identifier.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitAmount">The unit amount.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Currency">The currency.</param>
/// <param name="VatNature">The vat nature.</param>
/// <param name="VatRate">The vat rate.</param>
/// <param name="VatAmount">The vat amount.</param>
/// <param name="EntryDate">The entry date.</param>
/// <param name="BillingId">The billing identifier.</param>
public sealed record RtiDepositEntryDto(
    Guid Id,
    string EntryNumber,
    string EntryType,
    Guid RtiContainerTypeId,
    Guid? MovementId,
    Guid? SettlesEntryId,
    string CounterpartyType,
    Guid CounterpartyId,
    decimal Quantity,
    decimal UnitAmount,
    decimal Amount,
    string Currency,
    string? VatNature,
    decimal VatRate,
    decimal VatAmount,
    DateOnly EntryDate,
    Guid? BillingId)
{
    /// <summary>The view of an entry.</summary>
    /// <param name="e">The e.</param>
    /// <returns>The deposit entry.</returns>
    public static RtiDepositEntryDto From(RtiDepositEntry e)
    {
        ArgumentNullException.ThrowIfNull(e);
        return new(e.Id, e.EntryNumber, e.EntryType, e.ContainerTypeId, e.MovementId, e.SettlesEntryId, e.CounterpartyType, e.CounterpartyId, e.Quantity, e.UnitAmount, e.Amount, e.Currency, e.VatNature, e.VatRate, e.VatAmount, e.EntryDate, e.BillingId);
    }
}
