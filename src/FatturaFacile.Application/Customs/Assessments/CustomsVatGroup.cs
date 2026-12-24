// <copyright file="CustomsVatGroup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>The base and the tax of the goods items of one VAT rate.</summary>
/// <param name="Rate">The rate in percent.</param>
/// <param name="Base">The taxable base.</param>
/// <param name="Amount">The tax.</param>
public sealed record CustomsVatGroup(decimal Rate, decimal Base, decimal Amount);
