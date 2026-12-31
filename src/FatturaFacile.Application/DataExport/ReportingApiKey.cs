// <copyright file="ReportingApiKey.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataExport;

/// <summary>A verified API key of the reporting feed.</summary>
/// <param name="TenantId">The tenant of the key.</param>
/// <param name="Scopes">The scopes of the key.</param>
public sealed record ReportingApiKey(Guid TenantId, IReadOnlyList<string> Scopes);
