// <copyright file="TaxPaymentCodeRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>A codice tributo of the seed catalogue.</summary>
/// <param name="Code">The code.</param>
/// <param name="Section">The F24 section.</param>
/// <param name="Group">The tax group.</param>
/// <param name="Flags">R instalment/region, M month/period, A year, E office code, X registration number, D debit allowed, C credit allowed.</param>
/// <param name="Penalty">The related penalty code.</param>
/// <param name="Interest">The related interest code.</param>
public sealed record TaxPaymentCodeRow(string Code, string Section, string Group, string Flags, string? Penalty = null, string? Interest = null);
