// <copyright file="OriginalReceiptReference.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>The tuple an RT needs to name a reversed document.</summary>
/// <param name="EmissionId">The reversed document.</param>
/// <param name="MatricolaRt">The RT serial number.</param>
/// <param name="EmissionDate">The business date.</param>
/// <param name="ZClosureNumber">The Z closure.</param>
/// <param name="ReceiptNumber">The number within the day.</param>
public sealed record OriginalReceiptReference(Guid EmissionId, string? MatricolaRt, DateOnly? EmissionDate, int? ZClosureNumber, int? ReceiptNumber);
