// <copyright file="ListDeclarationsOfIntentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.DeclarationsOfIntent;

/// <summary>
/// Lists the declarations of intent, most recently received first ("GET /api/v1/invoicing/declarations-of-intent").
/// </summary>
/// <param name="Grid">The grid parameters.</param>
/// <param name="ContactId">Restricts the declarations to a customer or supplier.</param>
/// <param name="Direction">The exact direction filter.</param>
/// <param name="Year">The exact year filter, as sent (validated by <see cref="ListDeclarationsOfIntentQueryValidator"/>).</param>
public sealed record ListDeclarationsOfIntentQuery(GridRequest Grid, Guid? ContactId = null, string? Direction = null, string? Year = null)
    : IQuery<GridResult<DeclarationOfIntentDto>>;
