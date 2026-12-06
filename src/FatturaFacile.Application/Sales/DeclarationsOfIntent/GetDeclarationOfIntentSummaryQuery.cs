// <copyright file="GetDeclarationOfIntentSummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.DeclarationsOfIntent;

/// <summary>
/// Totals the declarations of intent of a year per direction ("GET /api/v1/invoicing/declarations-of-intent/summary").
/// </summary>
/// <param name="Year">The year, as sent (required, validated by <see cref="GetDeclarationOfIntentSummaryQueryValidator"/>).</param>
public sealed record GetDeclarationOfIntentSummaryQuery(string? Year) : IQuery<DeclarationOfIntentSummaryDto>;
