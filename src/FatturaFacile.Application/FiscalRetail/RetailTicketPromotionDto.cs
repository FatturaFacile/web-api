// <copyright file="RetailTicketPromotionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>A promotion applied to a ticket.</summary>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="DiscountNet">The net discount.</param>
public sealed record RetailTicketPromotionDto(string Code, string Name, decimal DiscountNet);
