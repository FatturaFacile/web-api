// <copyright file="UsStateTaxInfo.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The reference data of a US state: its name, the state level base rate in percent and whether the shipping charge is taxed.
/// </summary>
/// <param name="Name">The name.</param>
/// <param name="RatePercent">The base rate in percent.</param>
/// <param name="TaxesShipping">Whether the rate applies to the shipping charge.</param>
public sealed record UsStateTaxInfo(string Name, decimal RatePercent, bool TaxesShipping);
