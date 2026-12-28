// <copyright file="DownloadIntercompanyPackageQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Downloads a package.
/// </summary>
/// <param name="Id">The package.</param>
/// <param name="Format">"csv" or "xlsx"; anything else gives JSON.</param>
public sealed record DownloadIntercompanyPackageQuery(Guid Id, string? Format) : IRequest<IntercompanyFileDto>;
