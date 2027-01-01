// <copyright file="ConsignmentThirdPartyStockDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// The insurance only block of the valuation.
/// </summary>
/// <param name="ThirdPartyStockAtOurPremisesValue">The value of third party goods at our premises.</param>
public sealed record ConsignmentThirdPartyStockDto(decimal ThirdPartyStockAtOurPremisesValue);
