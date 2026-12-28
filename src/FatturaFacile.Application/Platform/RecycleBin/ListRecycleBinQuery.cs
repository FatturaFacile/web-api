// <copyright file="ListRecycleBinQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Platform.RecycleBin;

/// <summary>Lists the deleted records of one type.</summary>
/// <param name="Type">The type.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListRecycleBinQuery(string? Type, int? Page, int? PerPage) : IRequest<GridPagedResult<RecycleBinRecordDto>>;
