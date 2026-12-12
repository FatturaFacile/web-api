// <copyright file="CartonTypePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.CartonTypes;

/// <summary>
/// Presents carton types.
/// </summary>
public static class CartonTypePresenter
{
    /// <summary>Presents a carton type.</summary>
    /// <param name="carton">The carton type.</param>
    /// <returns>The carton type as the API shows it.</returns>
    public static CartonTypeDto Present(CartonType carton)
    {
        ArgumentNullException.ThrowIfNull(carton);
        return new CartonTypeDto(carton.Id, carton.Code, carton.Name, carton.LengthCm, carton.WidthCm, carton.HeightCm, carton.TareWeightKg, carton.MaxWeightKg, carton.UnitCost, carton.IsActive, carton.CreatedAt, carton.UpdatedAt);
    }
}
