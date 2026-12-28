// <copyright file="ListFiscalDevicesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Lists the fiscal devices by name.</summary>
/// <param name="CountryCode">The country.</param>
/// <param name="Status">The state.</param>
/// <param name="Search">Part of the name, serial number or address.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListFiscalDevicesQuery(string? CountryCode, string? Status, string? Search, int? Page, int? PerPage) : IRequest<GridPagedResult<FiscalDeviceDto>>;
