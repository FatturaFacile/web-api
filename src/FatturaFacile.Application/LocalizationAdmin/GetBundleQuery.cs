// <copyright file="GetBundleQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ValueObjects;
using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The merged dictionary of a locale for the company of the caller, or the system one for guests.</summary>
/// <param name="Locale">The locale.</param>
/// <param name="SinceVersion">The version the client holds.</param>
/// <param name="SinceTimestamp">Unix time or ISO 8601 date of the last synchronisation.</param>
/// <param name="IncludeMetadata">Adds the details of customised and protected texts.</param>
public sealed record GetBundleQuery(LocaleCode Locale, string? SinceVersion = null, string? SinceTimestamp = null, bool IncludeMetadata = false) : IRequest<BundleDto>;
