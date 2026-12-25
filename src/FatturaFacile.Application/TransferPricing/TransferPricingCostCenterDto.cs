// <copyright file="TransferPricingCostCenterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>An analytical cost center an agreement can recharge.</summary>
/// <param name="Id">The cost center.</param>
/// <param name="Code">Its code.</param>
/// <param name="Name">Its name.</param>
public sealed record TransferPricingCostCenterDto(Guid Id, string Code, string Name);
