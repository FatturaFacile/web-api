// <copyright file="KpiDrillDownDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>The source documents behind a figure.</summary>
/// <param name="KpiCode">The indicator.</param>
/// <param name="DocumentType">The document type.</param>
/// <param name="Breadcrumb">The path to the figure.</param>
/// <param name="Columns">The columns.</param>
/// <param name="Rows">The records of the page.</param>
/// <param name="Pagination">The page.</param>
/// <param name="DeepLink">The link into the application.</param>
public sealed record KpiDrillDownDto(string KpiCode, string DocumentType, IReadOnlyList<string> Breadcrumb, IReadOnlyList<string> Columns, IReadOnlyList<IReadOnlyDictionary<string, object?>> Rows, KpiPaginationDto Pagination, KpiDeepLinkDto DeepLink);
