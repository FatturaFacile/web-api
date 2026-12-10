// <copyright file="CarrierConnectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// The result of a successful connection test.
/// </summary>
/// <param name="Ok">Always true: a failed test is an error.</param>
/// <param name="Driver">The driver of the carrier.</param>
public sealed record CarrierConnectionDto(bool Ok, string Driver);
