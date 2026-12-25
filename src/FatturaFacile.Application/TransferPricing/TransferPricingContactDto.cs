// <copyright file="TransferPricingContactDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>A customer contact that can stand for a recipient.</summary>
/// <param name="Id">The contact.</param>
/// <param name="Name">Its name.</param>
public sealed record TransferPricingContactDto(Guid Id, string Name);
