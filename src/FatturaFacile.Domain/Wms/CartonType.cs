// <copyright file="CartonType.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A type of shipping carton the packing stations and the cartonization pick from, table "wms_carton_types" (Laravel
/// "WmsCartonType").
/// </summary>
public sealed class CartonType : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest code.</summary>
    public const int CodeMaxLength = 30;

    /// <summary>The longest name.</summary>
    public const int NameMaxLength = 120;

    /// <summary>
    /// Initializes a new instance of the <see cref="CartonType"/> class.
    /// </summary>
    /// <param name="code">The code, unique in the company.</param>
    /// <param name="name">The name.</param>
    /// <param name="dimensions">The inner dimensions in centimetres: length, width and height.</param>
    /// <param name="weights">The tare and the maximum gross weight in kilograms.</param>
    /// <param name="unitCost">The cost of one carton.</param>
    /// <param name="isActive">Whether the carton can be used.</param>
    public CartonType(string code, string name, (decimal Length, decimal Width, decimal Height) dimensions, (decimal Tare, decimal? Max) weights, decimal? unitCost, bool isActive)
    {
        Code = string.Empty;
        Name = string.Empty;
        Change(code, name, dimensions, weights, unitCost, isActive);
    }

    /// <summary>Initializes a new instance of the <see cref="CartonType"/> class for the persistence layer.</summary>
    private CartonType()
    {
        Code = string.Empty;
        Name = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the code.</summary>
    public string Code { get; private set; }

    /// <summary>Gets the name.</summary>
    public string Name { get; private set; }

    /// <summary>Gets the length in centimetres.</summary>
    public decimal LengthCm { get; private set; }

    /// <summary>Gets the width in centimetres.</summary>
    public decimal WidthCm { get; private set; }

    /// <summary>Gets the height in centimetres.</summary>
    public decimal HeightCm { get; private set; }

    /// <summary>Gets the weight of the empty carton in kilograms.</summary>
    public decimal TareWeightKg { get; private set; }

    /// <summary>Gets the maximum gross weight in kilograms.</summary>
    public decimal? MaxWeightKg { get; private set; }

    /// <summary>Gets the cost of one carton.</summary>
    public decimal? UnitCost { get; private set; }

    /// <summary>Gets a value indicating whether the carton can be used.</summary>
    public bool IsActive { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Changes the carton type.</summary>
    /// <param name="code">The code.</param>
    /// <param name="name">The name.</param>
    /// <param name="dimensions">The inner dimensions in centimetres.</param>
    /// <param name="weights">The tare and the maximum gross weight in kilograms.</param>
    /// <param name="unitCost">The cost of one carton.</param>
    /// <param name="isActive">Whether the carton can be used.</param>
    public void Change(string code, string name, (decimal Length, decimal Width, decimal Height) dimensions, (decimal Tare, decimal? Max) weights, decimal? unitCost, bool isActive)
    {
        Code = CatalogText.Required(code, CodeMaxLength, nameof(code));
        Name = CatalogText.Required(name, NameMaxLength, nameof(name));
        LengthCm = Math.Round(dimensions.Length, 2, MidpointRounding.AwayFromZero);
        WidthCm = Math.Round(dimensions.Width, 2, MidpointRounding.AwayFromZero);
        HeightCm = Math.Round(dimensions.Height, 2, MidpointRounding.AwayFromZero);
        TareWeightKg = Math.Round(weights.Tare, 3, MidpointRounding.AwayFromZero);
        MaxWeightKg = weights.Max is { } max ? Math.Round(max, 3, MidpointRounding.AwayFromZero) : null;
        UnitCost = unitCost is { } cost ? Math.Round(cost, 4, MidpointRounding.AwayFromZero) : null;
        IsActive = isActive;
    }
}
