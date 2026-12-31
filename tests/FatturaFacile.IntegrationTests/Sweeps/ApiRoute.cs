// <copyright file="ApiRoute.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Sweeps;

/// <summary>A route of the API, with its parameters filled by values that match no record.</summary>
/// <param name="Method">The HTTP method.</param>
/// <param name="Pattern">The route pattern.</param>
/// <param name="Path">The callable relative path.</param>
/// <param name="HasParameters">Whether the pattern has parameters besides the API version.</param>
public sealed record ApiRoute(string Method, string Pattern, string Path, bool HasParameters);
