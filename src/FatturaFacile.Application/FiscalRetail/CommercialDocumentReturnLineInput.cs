// <copyright file="CommercialDocumentReturnLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>A quantity given back.</summary>
/// <param name="LineId">The sale line.</param>
/// <param name="Quantity">The quantity.</param>
public sealed record CommercialDocumentReturnLineInput(Guid? LineId, decimal? Quantity);
