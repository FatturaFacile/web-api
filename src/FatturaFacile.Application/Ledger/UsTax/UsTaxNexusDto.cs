// <copyright file="UsTaxNexusDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// A sales tax nexus as the API returns it: the sales threshold is a fixed-decimal text and the days are "Y-m-d".
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="State">The state code.</param>
/// <param name="NexusType">The nexus type.</param>
/// <param name="EstablishedOn">The day the nexus started.</param>
/// <param name="EndedOn">The day the nexus ended, or <see langword="null"/>.</param>
/// <param name="RegistrationNumber">The registration number.</param>
/// <param name="SalesThreshold">The sales threshold.</param>
/// <param name="TransactionsThreshold">The transactions threshold.</param>
public sealed record UsTaxNexusDto(
    Guid Id,
    string State,
    string NexusType,
    string EstablishedOn,
    string? EndedOn,
    string? RegistrationNumber,
    string? SalesThreshold,
    int? TransactionsThreshold)
{
    /// <summary>
    /// Builds the DTO of a nexus.
    /// </summary>
    /// <param name="nexus">The nexus.</param>
    /// <returns>The DTO.</returns>
    public static UsTaxNexusDto From(UsTaxNexus nexus)
    {
        ArgumentNullException.ThrowIfNull(nexus);
        return new UsTaxNexusDto(
            nexus.Id,
            nexus.State,
            nexus.NexusType,
            LedgerDateFormat.Day(nexus.EstablishedOn),
            nexus.EndedOn is { } end ? LedgerDateFormat.Day(end) : null,
            nexus.RegistrationNumber,
            nexus.SalesThreshold is { } sales ? VatSettlementDto.Two(sales) : null,
            nexus.TransactionsThreshold);
    }
}
