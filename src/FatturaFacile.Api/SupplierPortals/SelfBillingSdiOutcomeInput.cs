// <copyright file="SelfBillingSdiOutcomeInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.SupplierPortals;

/// <summary>What SDI answered.</summary>
/// <param name="Outcome">DELIVERED, ACCEPTED or REJECTED.</param>
/// <param name="Message">The reason of a rejection.</param>
public sealed record SelfBillingSdiOutcomeInput(string? Outcome, string? Message);
