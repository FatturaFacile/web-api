// <copyright file="CartonTypeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.CartonTypes;

/// <summary>
/// A carton type (Laravel "CartonTypeResource").
/// </summary>
/// <param name="Id">The carton type.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="LengthCm">The length in centimetres.</param>
/// <param name="WidthCm">The width in centimetres.</param>
/// <param name="HeightCm">The height in centimetres.</param>
/// <param name="TareWeightKg">The weight of the empty carton in kilograms.</param>
/// <param name="MaxWeightKg">The maximum gross weight in kilograms.</param>
/// <param name="UnitCost">The cost of one carton.</param>
/// <param name="IsActive">Whether the carton can be used.</param>
/// <param name="CreatedAt">When the carton type was created.</param>
/// <param name="UpdatedAt">When the carton type was last changed.</param>
public sealed record CartonTypeDto(Guid Id, string Code, string Name, decimal LengthCm, decimal WidthCm, decimal HeightCm, decimal TareWeightKg, decimal? MaxWeightKg, decimal? UnitCost, bool IsActive, DateTime? CreatedAt, DateTime? UpdatedAt);
