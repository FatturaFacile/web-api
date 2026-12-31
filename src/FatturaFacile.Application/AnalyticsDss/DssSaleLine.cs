// <copyright file="DssSaleLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>One line of a posted sales invoice.</summary>
/// <param name="ProductId">The product.</param>
/// <param name="Quantity">The quantity, negative on a credit note.</param>
/// <param name="Amount">The share of the net amount of the invoice, in the reporting currency.</param>
public sealed record DssSaleLine(Guid? ProductId, decimal Quantity, decimal Amount);
