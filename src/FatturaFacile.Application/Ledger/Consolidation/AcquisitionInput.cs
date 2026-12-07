// <copyright file="AcquisitionInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// An acquisition with its fair value adjustments and impairments and the rate that turns its amounts into the group currency.
/// </summary>
/// <param name="Acquisition">The acquisition.</param>
/// <param name="Adjustments">The fair value adjustments.</param>
/// <param name="Impairments">The goodwill impairments.</param>
/// <param name="Rate">The rate into the group currency (1 for the group currency): the rate of the acquisition date, or the closing rate when the group translates the goodwill at the closing rate.</param>
public sealed record AcquisitionInput(
    ConsolidationAcquisition Acquisition,
    IReadOnlyList<ConsolidationFairValueAdjustment> Adjustments,
    IReadOnlyList<ConsolidationGoodwillImpairment> Impairments,
    decimal Rate);
