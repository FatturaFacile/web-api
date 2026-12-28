// <copyright file="ListDossiersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Lists the dossiers.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="FiscalYear">The fiscal year.</param>
/// <param name="Status">The status.</param>
public sealed record ListDossiersQuery(GridRequest Grid, int? FiscalYear, string? Status) : IQuery<GridResult<DossierDto>>;
