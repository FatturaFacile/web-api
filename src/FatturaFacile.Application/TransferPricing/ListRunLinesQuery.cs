// <copyright file="ListRunLinesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Lists the audit lines of a run.</summary>
/// <param name="RunId">The run.</param>
/// <param name="Grid">The grid request.</param>
/// <param name="AgreementId">The agreement filter.</param>
/// <param name="CostClassification">The treatment filter.</param>
/// <param name="Search">The text to find.</param>
public sealed record ListRunLinesQuery(Guid RunId, GridRequest Grid, Guid? AgreementId, string? CostClassification, string? Search) : IQuery<GridResult<RunLineDto>>;
