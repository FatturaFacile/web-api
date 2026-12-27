// <copyright file="ExportParameters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>The stored parameters of an export.</summary>
/// <param name="Resource">The dataset.</param>
/// <param name="Format">The format.</param>
/// <param name="Filter">The filters.</param>
public sealed record ExportParameters(string Resource, string Format, DataFilter Filter);
