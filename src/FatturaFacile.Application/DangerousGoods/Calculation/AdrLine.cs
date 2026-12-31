// <copyright file="AdrLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DangerousGoods;

namespace FatturaFacile.Application.DangerousGoods.Calculation;

/// <summary>A classified line of a load, with what the 1,000 point rule needs to measure it.</summary>
public sealed record AdrLine
{
    /// <summary>Gets the key of the line.</summary>
    public required string Key { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid? ProductId { get; init; }

    /// <summary>Gets the label.</summary>
    public string Label { get; init; } = string.Empty;

    /// <summary>Gets the UN number.</summary>
    public string UnNumber { get; init; } = string.Empty;

    /// <summary>Gets the hazard class.</summary>
    public string HazardClass { get; init; } = string.Empty;

    /// <summary>Gets the hazard labels.</summary>
    public IReadOnlyList<string> Labels { get; init; } = [];

    /// <summary>Gets the packing group.</summary>
    public string? PackingGroup { get; init; }

    /// <summary>Gets the classification code.</summary>
    public string? ClassificationCode { get; init; }

    /// <summary>Gets the transport category.</summary>
    public int TransportCategory { get; init; }

    /// <summary>Gets the normalized tunnel code.</summary>
    public string? TunnelCode { get; init; }

    /// <summary>Gets the quantity basis of the category.</summary>
    public string Basis { get; init; } = AdrValues.Kilograms;

    /// <summary>Gets the quantity in sales units.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the content of one unit.</summary>
    public decimal ContentPerUnit { get; init; } = 1m;

    /// <summary>Gets the unit of the content; the basis when not stated.</summary>
    public string? ContentUnit { get; init; }

    /// <summary>Gets the density in kg per litre.</summary>
    public decimal? DensityKgL { get; init; }

    /// <summary>Gets a value indicating whether the line is a limited quantity.</summary>
    public bool IsLimitedQuantity { get; init; }

    /// <summary>Gets a value indicating whether the line is an excepted quantity.</summary>
    public bool IsExceptedQuantity { get; init; }

    /// <summary>Gets a value indicating whether the goods are environmentally hazardous.</summary>
    public bool EnvironmentallyHazardous { get; init; }

    /// <summary>Gets the net explosive mass of one unit in kg.</summary>
    public decimal? NetExplosiveMassKg { get; init; }

    /// <summary>Gets the proper shipping names by language.</summary>
    public IReadOnlyDictionary<string, string> ProperShippingNames { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the technical names by language.</summary>
    public IReadOnlyDictionary<string, string> TechnicalNames { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets a value indicating whether the line is kept out of the 1,000 point sum (ADR 3.4 and 3.5).</summary>
    public bool IsExemptedQuantity => IsLimitedQuantity || IsExceptedQuantity;

    /// <summary>Gets a value indicating whether a density is missing to convert the content into the basis.</summary>
    public bool NeedsDensity => !UsesExplosiveMass && !string.Equals(ContentUnit ?? Basis, Basis, StringComparison.Ordinal) && DensityKgL is not > 0m;

    private bool UsesExplosiveMass => HazardClass is ['1', ..] && NetExplosiveMassKg is > 0m;

    /// <summary>Gets the net quantity in the basis of the 1,000 point rule.</summary>
    /// <returns>Kilograms or litres.</returns>
    public decimal NetQuantity() => Measure(Basis);

    /// <summary>Gets the net mass of the line.</summary>
    /// <returns>Kilograms.</returns>
    public decimal NetMassKg() => Measure(AdrValues.Kilograms);

    private decimal Measure(string target)
    {
        if (UsesExplosiveMass)
        {
            return decimal.Round(Quantity * NetExplosiveMassKg!.Value, 6, MidpointRounding.AwayFromZero);
        }

        var value = Quantity * ContentPerUnit;
        var from = ContentUnit ?? Basis;
        if (!string.Equals(from, target, StringComparison.Ordinal))
        {
            var density = DensityKgL is > 0m ? DensityKgL.Value : 1m;
            value = string.Equals(from, AdrValues.Litres, StringComparison.Ordinal) ? value * density : value / density;
        }

        return decimal.Round(value, 6, MidpointRounding.AwayFromZero);
    }
}
