// <copyright file="PortfolioDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.BillsPortfolio.Dashboard;

/// <summary>The KPI cards of the vault (Laravel "PortfolioQueries::dashboard").</summary>
public sealed record PortfolioDashboardDto
{
    /// <summary>Gets the receivables in the vault.</summary>
    public required PortfolioCardDto InVault { get; init; }

    /// <summary>Gets the endorsed effects.</summary>
    public required PortfolioCardDto Endorsed { get; init; }

    /// <summary>Gets the effects presented for discount, SBF or after collection.</summary>
    public required PortfolioCardDto PresentedDiscountSbf { get; init; }

    /// <summary>Gets the deposited cheques.</summary>
    public required PortfolioCardDto DepositedChecks { get; init; }

    /// <summary>Gets the receivables maturing within 30 days.</summary>
    [JsonPropertyName("maturing_30_days")]
    public required PortfolioCardDto MaturingSoon { get; init; }

    /// <summary>Gets the unpaid and protested receivables.</summary>
    public required PortfolioCardDto DishonoredProtested { get; init; }

    /// <summary>Gets the payable bills still due.</summary>
    public required PortfolioCardDto PayableBills { get; init; }

    /// <summary>Gets the payable bills maturing within 30 days.</summary>
    [JsonPropertyName("payable_maturing_30_days")]
    public required PortfolioCardDto PayableMaturingSoon { get; init; }

    /// <summary>Gets the effects whose stamp duty must be regularised.</summary>
    public required CountCardDto StampIrregular { get; init; }

    /// <summary>Gets the castelletto.</summary>
    public required CastellettoSummaryDto Castelletto { get; init; }

    /// <summary>Gets the protest cases.</summary>
    public required CasesSummaryDto Cases { get; init; }
}
