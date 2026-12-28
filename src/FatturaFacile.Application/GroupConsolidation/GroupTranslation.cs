// <copyright file="GroupTranslation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The translated balances of an entity.</summary>
public sealed record GroupTranslation
{
    /// <summary>Gets the entity.</summary>
    public required Guid NodeId { get; init; }

    /// <summary>Gets the functional currency.</summary>
    public required string LocalCurrency { get; init; }

    /// <summary>Gets the presentation currency.</summary>
    public required string PresentationCurrency { get; init; }

    /// <summary>Gets the rates.</summary>
    public required GroupRates Rates { get; init; }

    /// <summary>Gets the rows.</summary>
    public required IReadOnlyList<GroupTranslatedLine> Lines { get; init; }

    /// <summary>Gets the opening rows.</summary>
    public required IReadOnlyList<GroupTranslatedLine> OpeningLines { get; init; }

    /// <summary>Gets the assets.</summary>
    public required decimal Assets { get; init; }

    /// <summary>Gets the liabilities.</summary>
    public required decimal Liabilities { get; init; }

    /// <summary>Gets the equity.</summary>
    public required decimal Equity { get; init; }

    /// <summary>Gets the result.</summary>
    public required decimal NetIncome { get; init; }

    /// <summary>Gets the net assets.</summary>
    public required decimal NetAssetsClosing { get; init; }

    /// <summary>Gets the translation difference.</summary>
    public required decimal Cta { get; init; }
}
