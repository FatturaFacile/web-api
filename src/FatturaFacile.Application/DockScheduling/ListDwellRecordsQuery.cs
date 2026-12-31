// <copyright file="ListDwellRecordsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to list dwell records.</summary>
/// <param name="DateFrom">The date from.</param>
/// <param name="DateTo">The date to.</param>
/// <param name="Carrier">The carrier.</param>
/// <param name="Liability">The liability.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The per page.</param>
public sealed record ListDwellRecordsQuery(string? DateFrom, string? DateTo, string? Carrier, string? Liability, int? Page, int? PerPage) : IQuery<GridPagedResult<DockDwellRecordDto>>;
