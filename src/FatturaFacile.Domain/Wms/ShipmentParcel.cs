// <copyright file="ShipmentParcel.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A parcel of a sales order packed in a packing session. The packing workbench routes extend it.
/// </summary>
public sealed class ShipmentParcel : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ShipmentParcel"/> class.
    /// </summary>
    /// <param name="packingSessionId">The packing session.</param>
    /// <param name="salesOrderId">The sales order.</param>
    /// <param name="parcelNumber">The number of the parcel within the session.</param>
    public ShipmentParcel(Guid packingSessionId, Guid salesOrderId, int parcelNumber)
    {
        PackingSessionId = packingSessionId;
        SalesOrderId = salesOrderId;
        ParcelNumber = parcelNumber;
        Status = WmsPackingSessionStatuses.Open;
    }

    private ShipmentParcel()
    {
        Status = WmsPackingSessionStatuses.Open;
    }

    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the company.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the packing session.</summary>
    public Guid PackingSessionId { get; }

    /// <summary>Gets the sales order.</summary>
    public Guid SalesOrderId { get; }

    /// <summary>Gets the delivery note.</summary>
    public Guid? DeliveryNoteId { get; private set; }

    /// <summary>Gets the parcel number.</summary>
    public int ParcelNumber { get; }

    /// <summary>Gets the SSCC.</summary>
    public string? SsccCode { get; private set; }

    /// <summary>Gets the state.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the length.</summary>
    public decimal? LengthCm { get; private set; }

    /// <summary>Gets the width.</summary>
    public decimal? WidthCm { get; private set; }

    /// <summary>Gets the height.</summary>
    public decimal? HeightCm { get; private set; }

    /// <summary>Gets the code of the carton type.</summary>
    public string? PackagingTypeCode { get; private set; }

    /// <summary>Gets the computed weight.</summary>
    public decimal TheoreticalWeightKg { get; private set; }

    /// <summary>Gets the weighed weight.</summary>
    public decimal? ActualWeightKg { get; private set; }

    /// <summary>Sets the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Sets the company.</summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Sets the carton and the theoretical weight of an open parcel.</summary>
    /// <param name="packagingTypeCode">The carton type.</param>
    /// <param name="dimensions">The outer dimensions of the carton.</param>
    /// <param name="theoreticalWeightKg">The tare plus the content.</param>
    public void PackedIn(string? packagingTypeCode, (decimal Length, decimal Width, decimal Height) dimensions, decimal theoreticalWeightKg)
    {
        PackagingTypeCode = packagingTypeCode;
        LengthCm = dimensions.Length;
        WidthCm = dimensions.Width;
        HeightCm = dimensions.Height;
        TheoreticalWeightKg = theoreticalWeightKg;
    }

    /// <summary>Closes the parcel.</summary>
    /// <param name="deliveryNoteId">The delivery note.</param>
    /// <param name="ssccCode">The SSCC.</param>
    /// <param name="measure">The size and weight.</param>
    public void Close(Guid? deliveryNoteId, string? ssccCode, ParcelMeasure measure)
    {
        ArgumentNullException.ThrowIfNull(measure);
        DeliveryNoteId = deliveryNoteId;
        SsccCode = ssccCode;
        LengthCm = measure.LengthCm;
        WidthCm = measure.WidthCm;
        HeightCm = measure.HeightCm;
        TheoreticalWeightKg = measure.TheoreticalWeightKg;
        ActualWeightKg = measure.ActualWeightKg;
        Status = WmsPackingSessionStatuses.Closed;
    }
}
