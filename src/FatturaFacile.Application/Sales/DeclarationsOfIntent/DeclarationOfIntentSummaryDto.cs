// <copyright file="DeclarationOfIntentSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.DeclarationsOfIntent;

/// <summary>
/// The annual summary of the declarations of intent ("GET /api/v1/invoicing/declarations-of-intent/summary").
/// </summary>
/// <param name="Year">The year.</param>
/// <param name="Received">The declarations received from customers.</param>
/// <param name="Issued">The declarations issued to suppliers.</param>
public sealed record DeclarationOfIntentSummaryDto(int Year, DeclarationTotalsDto Received, DeclarationTotalsDto Issued);
