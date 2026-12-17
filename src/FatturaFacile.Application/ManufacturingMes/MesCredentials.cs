// <copyright file="MesCredentials.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingMes;

/// <summary>What the MES Core sends to authenticate.</summary>
/// <param name="Signature">The "X-Mes-Signature" header.</param>
/// <param name="TenantId">The "X-Tenant-Id" header.</param>
/// <param name="Body">The raw body, empty for reads.</param>
public sealed record MesCredentials(string? Signature, string? TenantId, string Body);
