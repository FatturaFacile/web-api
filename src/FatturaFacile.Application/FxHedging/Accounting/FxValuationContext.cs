// <copyright file="FxValuationContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Accounting;

/// <summary>
/// The change of one valuation of a derivative in the reporting currency (Laravel "DerivativeAccountingContext"). The carrying amount is what the
/// books show; the effective and ineffective changes add up to the change of the carrying amount.
/// </summary>
/// <param name="Purpose">The accounting designation.</param>
/// <param name="PreviousCarrying">The carrying amount before the valuation.</param>
/// <param name="NewCarrying">The carrying amount after the valuation.</param>
/// <param name="EffectiveChange">The change of the effective portion.</param>
/// <param name="IneffectiveChange">The change of the ineffective portion.</param>
/// <param name="Description">The description of the lines.</param>
public sealed record FxValuationContext(string Purpose, decimal PreviousCarrying, decimal NewCarrying, decimal EffectiveChange, decimal IneffectiveChange, string Description);
