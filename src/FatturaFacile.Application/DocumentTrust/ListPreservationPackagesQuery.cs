// <copyright file="ListPreservationPackagesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Lists the preservation packages and writes the reading in the access log.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="DocumentClass">Only this class of document.</param>
/// <param name="Status">Only this state: open or closed.</param>
/// <param name="IpAddress">The address the request came from.</param>
public sealed record ListPreservationPackagesQuery(GridRequest Grid, string? DocumentClass, string? Status, string? IpAddress) : IRequest<GridResult<PreservationPackageDto>>;
