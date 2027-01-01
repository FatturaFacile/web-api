// <copyright file="RtiDepositEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ReturnableItems;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>A deposit ledger entry.</summary>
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
    /// <returns>The result.</returns>
    public static RtiDepositEntryDto From(RtiDepositEntry e)
    {
        ArgumentNullException.ThrowIfNull(e);
        return new(e.Id, e.EntryNumber, e.EntryType, e.ContainerTypeId, e.MovementId, e.SettlesEntryId, e.CounterpartyType, e.CounterpartyId, e.Quantity, e.UnitAmount, e.Amount, e.Currency, e.VatNature, e.VatRate, e.VatAmount, e.EntryDate, e.BillingId);
    }
}
