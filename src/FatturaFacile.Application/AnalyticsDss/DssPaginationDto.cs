// <copyright file="DssPaginationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The page of a drill-down.</summary>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
/// <param name="Total">The number of records.</param>
/// <param name="LastPage">The last page.</param>
public sealed record DssPaginationDto(int Page, int PerPage, int Total, int LastPage);
