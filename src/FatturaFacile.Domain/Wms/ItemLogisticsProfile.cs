// <copyright file="ItemLogisticsProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The packed dimensions of a stock item and whether it can be stacked, table "wms_item_logistics_profiles" (Laravel "WmsItemLogisticsProfile").
/// </summary>
public sealed class ItemLogisticsProfile : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ItemLogisticsProfile"/> class.
    /// </summary>
    /// <param name="stockItemId">The stock item the profile describes.</param>
    /// <param name="dimensions">The length, width and height in centimetres, all set or all empty.</param>
    /// <param name="isStackable">Whether the item can be stacked.</param>
    public ItemLogisticsProfile(Guid stockItemId, (decimal? Length, decimal? Width, decimal? Height) dimensions, bool isStackable)
    {
        StockItemId = stockItemId;
        Change(dimensions, isStackable);
    }

    private ItemLogisticsProfile()
    {
    }

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <inheritdoc />
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the stock item the profile describes.</summary>
    public Guid StockItemId { get; }

    /// <summary>Gets the length in centimetres.</summary>
    public decimal? LengthCm { get; private set; }

    /// <summary>Gets the width in centimetres.</summary>
    public decimal? WidthCm { get; private set; }

    /// <summary>Gets the height in centimetres.</summary>
    public decimal? HeightCm { get; private set; }

    /// <summary>Gets a value indicating whether the item can be stacked.</summary>
    public bool IsStackable { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc />
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Replaces the dimensions and the stackability.
    /// </summary>
    /// <param name="dimensions">The length, width and height in centimetres, all set or all empty.</param>
    /// <param name="isStackable">Whether the item can be stacked.</param>
    /// <exception cref="ArgumentException">Only some of the dimensions are set.</exception>
    public void Change((decimal? Length, decimal? Width, decimal? Height) dimensions, bool isStackable)
    {
        var given = new[] { dimensions.Length, dimensions.Width, dimensions.Height }.Count(d => d is not null);
        if (given is not (0 or 3))
        {
            throw new ArgumentException("The length, width and height must be set together.", nameof(dimensions));
        }

        LengthCm = Round(dimensions.Length);
        WidthCm = Round(dimensions.Width);
        HeightCm = Round(dimensions.Height);
        IsStackable = isStackable;
    }

    private static decimal? Round(decimal? value) => value is { } number ? Math.Round(number, 2, MidpointRounding.AwayFromZero) : null;
}
