// <copyright file="DossierEntity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>An entity of the group structure.</summary>
/// <param name="Role">"provider" or "recipient".</param>
/// <param name="TenantId">The entity.</param>
/// <param name="Name">The legal name.</param>
/// <param name="Country">The country.</param>
/// <param name="Currency">The accounting currency.</param>
/// <param name="VatNumber">The VAT number.</param>
public sealed record DossierEntity(string Role, Guid TenantId, string Name, string? Country, string? Currency, string? VatNumber);
