// <copyright file="CarrierService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A service of a shipping carrier (express, economy, ...) with its cut-off, volumetric divisor and rate card, table
/// "wms_carrier_services" (Laravel "WmsCarrierService").
/// </summary>
public sealed class CarrierService : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest code.</summary>
    public const int CodeMaxLength = 40;

    /// <summary>The longest name.</summary>
    public const int NameMaxLength = 120;

    /// <summary>The longest tracking URL template.</summary>
    public const int TrackingUrlMaxLength = 255;

    /// <summary>The length of a currency code.</summary>
    public const int CurrencyLength = 3;

    /// <summary>
    /// Initializes a new instance of the <see cref="CarrierService"/> class.
    /// </summary>
    /// <param name="shippingCarrierId">The carrier.</param>
    /// <param name="terms">The terms of the service.</param>
    public CarrierService(Guid shippingCarrierId, CarrierServiceTerms terms)
    {
        ShippingCarrierId = shippingCarrierId;
        Code = string.Empty;
        Name = string.Empty;
        Currency = string.Empty;
        RateCard = [];
        Change(terms);
    }

    /// <summary>Initializes a new instance of the <see cref="CarrierService"/> class for the persistence layer.</summary>
    private CarrierService()
    {
        Code = string.Empty;
        Name = string.Empty;
        Currency = string.Empty;
        RateCard = [];
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the carrier.</summary>
    public Guid ShippingCarrierId { get; }

    /// <summary>Gets the code.</summary>
    public string Code { get; private set; }

    /// <summary>Gets the name.</summary>
    public string Name { get; private set; }

    /// <summary>Gets the time of the day after which parcels leave the next day.</summary>
    public TimeOnly? CutoffTime { get; private set; }

    /// <summary>Gets the divisor of the volumetric weight (cubic centimetres per kilogram).</summary>
    public int VolumetricDivisor { get; private set; }

    /// <summary>Gets the heaviest parcel the service takes, in kilograms.</summary>
    public decimal? MaxWeightKg { get; private set; }

    /// <summary>Gets the days a parcel takes to arrive.</summary>
    public int? TransitDays { get; private set; }

    /// <summary>Gets the tracking URL template.</summary>
    public string? TrackingUrlTemplate { get; private set; }

    /// <summary>Gets the currency of the rate card.</summary>
    public string Currency { get; private set; }

    /// <summary>Gets the rate card.</summary>
    public IReadOnlyList<CarrierRateBand> RateCard { get; private set; }

    /// <summary>Gets a value indicating whether the service is usable.</summary>
    public bool IsActive { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Changes the service.</summary>
    /// <param name="terms">The terms.</param>
    public void Change(CarrierServiceTerms terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        Code = CatalogText.Required(terms.Code, CodeMaxLength, nameof(terms));
        Name = CatalogText.Required(terms.Name, NameMaxLength, nameof(terms));
        CutoffTime = terms.CutoffTime;
        VolumetricDivisor = terms.VolumetricDivisor;
        MaxWeightKg = terms.MaxWeightKg is { } weight ? Math.Round(weight, 3, MidpointRounding.AwayFromZero) : null;
        TransitDays = terms.TransitDays;
        TrackingUrlTemplate = CatalogText.Optional(terms.TrackingUrlTemplate, TrackingUrlMaxLength, nameof(terms));
        Currency = CatalogText.Required(terms.Currency, CurrencyLength, nameof(terms)).ToUpperInvariant();
        RateCard = [.. terms.RateCard];
        IsActive = terms.IsActive;
    }
}
