// <copyright file="DocumentNumber.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Documents;

/// <summary>
/// A number reserved from a document series.
/// </summary>
/// <param name="Number">The formatted number, for example "QT-2026-0007".</param>
/// <param name="SequentialNumber">The sequential number inside the series.</param>
/// <param name="FiscalYear">The fiscal year of the series.</param>
public sealed record DocumentNumber(string Number, int SequentialNumber, int FiscalYear);
