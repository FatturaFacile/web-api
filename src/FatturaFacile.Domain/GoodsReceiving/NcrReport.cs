// <copyright file="NcrReport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.GoodsReceiving;

/// <summary>
/// A supplier-defect Non-Conformity Report raised from a goods receipt line.
/// </summary>
/// <param name="Id">The report.</param>
/// <param name="Number">The number of the report.</param>
/// <param name="Severity">The severity (see <see cref="NcrSeverities"/>).</param>
/// <param name="Title">The title.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The affected quantity.</param>
public sealed record NcrReport(Guid Id, string Number, string Severity, string Title, string? Description, decimal Quantity);
