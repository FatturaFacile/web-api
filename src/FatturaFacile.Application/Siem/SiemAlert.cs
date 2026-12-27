// <copyright file="SiemAlert.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Siem;

/// <summary>A security alert.</summary>
/// <param name="TenantId">The tenant.</param>
/// <param name="Kind">"brute_force" or "impossible_travel".</param>
/// <param name="Values">The values of the placeholders of the texts.</param>
public sealed record SiemAlert(Guid TenantId, string Kind, IReadOnlyDictionary<string, object?> Values);
