// <copyright file="SaveStatutoryDossierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Creates a dossier, or changes one; a field that is not sent keeps its value.</summary>
public sealed record SaveStatutoryDossierCommand : ICommand<DossierSummaryDto>, ITransactionalRequest
{
    /// <summary>Gets the dossier to change; <see langword="null"/> to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the fiscal year, on creation only.</summary>
    public Optional<Guid?> FiscalYearId { get; init; }

    /// <summary>Gets the comparative fiscal year.</summary>
    public Optional<Guid?> ComparativePriorYearId { get; init; }

    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the accounting standard.</summary>
    public Optional<string?> AccountingStandard { get; init; }

    /// <summary>Gets the rounding mode.</summary>
    public Optional<string?> RoundingToUnitMode { get; init; }

    /// <summary>Gets the income statement method.</summary>
    public Optional<string?> IncomeStatementMethod { get; init; }

    /// <summary>Gets the cash flow method.</summary>
    public Optional<string?> CashFlowMethod { get; init; }

    /// <summary>Gets the language.</summary>
    public Optional<string?> Locale { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the share capital.</summary>
    public Optional<decimal?> ShareCapital { get; init; }

    /// <summary>Gets the options.</summary>
    public Optional<JsonElement?> Options { get; init; }

    /// <summary>Gets the dividends.</summary>
    public Optional<decimal?> Dividends { get; init; }

    /// <summary>Gets the allocation to other reserves.</summary>
    public Optional<decimal?> OtherReserves { get; init; }

    /// <summary>Gets the result carried forward from before.</summary>
    public Optional<decimal?> CarriedForward { get; init; }

    /// <summary>Gets the hidden reserves configuration.</summary>
    public Optional<JsonElement?> HiddenReservesConfig { get; init; }
}
