// <copyright file="LookupRegistryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.MasterData;

/// <summary>Searches the official registries.</summary>
/// <param name="Q">The term.</param>
/// <param name="Scope">"auto", "ch", "it" or "eu".</param>
/// <param name="Country">The country.</param>
/// <param name="Canton">The canton.</param>
/// <param name="Limit">The most results.</param>
public sealed record LookupRegistryQuery(string? Q, string? Scope, string? Country, string? Canton, int? Limit) : IRequest<RegistryLookupDto>;
