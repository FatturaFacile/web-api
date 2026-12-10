// <copyright file="TenantNames.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.Playground;

/// <summary>
/// The names a company knows.
/// </summary>
/// <param name="Persons">The person names, in both orders.</param>
/// <param name="Organizations">The company names.</param>
public sealed record TenantNames(IReadOnlyList<string> Persons, IReadOnlyList<string> Organizations);
