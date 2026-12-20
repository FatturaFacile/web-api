// <copyright file="ListArubaDownloadsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Lists the download requests, newest first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListArubaDownloadsQuery(GridRequest Grid) : IRequest<GridResult<ArubaDownloadDto>>;
