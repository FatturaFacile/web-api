// <copyright file="ListPendingInvoiceLinesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Assets;

/// <summary>Lists the supplier invoice lines that are not an asset yet, latest first.</summary>
/// <param name="Grid">The paging and column filters.</param>
/// <param name="OnlyCapital">Whether only the lines flagged as capital goods are listed.</param>
/// <param name="Search">The text to find in the description, or <see langword="null"/>.</param>
public sealed record ListPendingInvoiceLinesQuery(GridRequest Grid, bool OnlyCapital, string? Search) : IQuery<GridResult<PendingInvoiceLineDto>>;
