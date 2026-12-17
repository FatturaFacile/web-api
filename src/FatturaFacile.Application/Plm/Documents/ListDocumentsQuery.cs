// <copyright file="ListDocumentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Lists the documents by code.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="MfgItemId">The item.</param>
/// <param name="RevisionId">The revision.</param>
/// <param name="Category">The category.</param>
/// <param name="Status">The status.</param>
/// <param name="Search">The text contained in the code or title.</param>
public sealed record ListDocumentsQuery(GridRequest Grid, string? MfgItemId, string? RevisionId, string? Category, string? Status, string? Search)
    : IQuery<GridResult<DocumentDto>>;
