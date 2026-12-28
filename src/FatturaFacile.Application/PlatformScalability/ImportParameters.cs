// <copyright file="ImportParameters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>The stored parameters of an import.</summary>
/// <param name="Target">The imported dataset.</param>
/// <param name="OriginalName">The uploaded file name.</param>
public sealed record ImportParameters(string Target, string OriginalName);
