// <copyright file="SettleOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>Validates <see cref="SettleOrderCommand"/>.</summary>
public sealed class SettleOrderCommandValidator : SettlementValidator<SettleOrderCommand>;
