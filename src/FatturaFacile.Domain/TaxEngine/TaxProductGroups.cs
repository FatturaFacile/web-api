// <copyright file="TaxProductGroups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.TaxEngine;

/// <summary>Tax groups of the supplied product or service.</summary>
public static class TaxProductGroups
{
    /// <summary>The "StandardGoods" value.</summary>
    public const string StandardGoods = "StandardGoods";

    /// <summary>The "FoodBooks_Reduced" value.</summary>
    public const string FoodBooksReduced = "FoodBooks_Reduced";

    /// <summary>The "HotelAccommodation" value.</summary>
    public const string HotelAccommodation = "HotelAccommodation";

    /// <summary>The "DigitalServices_TBE" value.</summary>
    public const string DigitalServicesTbe = "DigitalServices_TBE";

    /// <summary>The "ConstructionSubcontract" value.</summary>
    public const string ConstructionSubcontract = "ConstructionSubcontract";

    /// <summary>The "ExemptServices" value.</summary>
    public const string ExemptServices = "ExemptServices";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [StandardGoods, FoodBooksReduced, HotelAccommodation, DigitalServicesTbe, ConstructionSubcontract, ExemptServices];
}
