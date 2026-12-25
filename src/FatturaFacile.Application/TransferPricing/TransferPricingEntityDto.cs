// <copyright file="TransferPricingEntityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>An entity of a consolidation group of the tenant.</summary>
/// <param name="TenantId">The entity.</param>
/// <param name="Name">Its name.</param>
/// <param name="GroupId">The group.</param>
/// <param name="GroupName">The name of the group.</param>
public sealed record TransferPricingEntityDto(Guid TenantId, string Name, Guid? GroupId, string? GroupName);
