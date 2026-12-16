// <copyright file="MarginPageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>The paging of the explorer.</summary>
/// <param name="Total">The rows.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
/// <param name="LastPage">The last page.</param>
public sealed record MarginPageDto(int Total, int Page, int PerPage, int LastPage);
