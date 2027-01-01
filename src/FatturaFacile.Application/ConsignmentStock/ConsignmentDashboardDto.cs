// <copyright file="ConsignmentDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// The figures of the consignment dashboard.
/// </summary>
public sealed record ConsignmentDashboardDto
{
    /// <summary>Gets the currency.</summary>
    public required string Currency { get; init; }

    /// <summary>Gets the value of our goods at third parties.</summary>
    public required decimal OurStockAtThirdPartiesValue { get; init; }

    /// <summary>Gets the value of third party goods at our premises.</summary>
    public required decimal ThirdPartyStockAtOurPremisesValue { get; init; }

    /// <summary>Gets the balance sheet value.</summary>
    public required decimal BalanceSheetValue { get; init; }

    /// <summary>Gets the insurance only value.</summary>
    public required decimal InsuranceOnlyValue { get; init; }

    /// <summary>Gets the lots expiring within thirty days.</summary>
    public required int ExpiringSoonCount { get; init; }

    /// <summary>Gets their value.</summary>
    public required decimal ExpiringSoonValue { get; init; }

    /// <summary>Gets the lots past the deadline.</summary>
    public required int OverdueCount { get; init; }

    /// <summary>Gets the lots invoiced at the deadline.</summary>
    public required int AutoInvoicedCount { get; init; }

    /// <summary>Gets the open lots.</summary>
    public required int OpenLotsCount { get; init; }

    /// <summary>Gets the figures per agreement.</summary>
    public required IReadOnlyList<ConsignmentDashboardAgreementDto> ByAgreement { get; init; }
}
