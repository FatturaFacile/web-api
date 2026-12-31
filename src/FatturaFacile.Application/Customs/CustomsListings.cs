// <copyright file="CustomsListings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Customs;

namespace FatturaFacile.Application.Customs;

/// <summary>The grid columns of the lists of customs.</summary>
public static class CustomsListings
{
    /// <summary>Gets the columns of the code tables.</summary>
    public static GridColumnMap<CustomsMasterRecord> MasterData { get; } = new GridColumnMap<CustomsMasterRecord>()
        .Add("id", x => x.Id)
        .Add("code", x => x.Code)
        .Add("tariff_code", x => x.TariffCode)
        .Add("name_de", x => x.NameDe)
        .Add("name_fr", x => x.NameFr)
        .Add("name_it", x => x.NameIt)
        .Add("name_en", x => x.NameEn)
        .Add("valid_from", x => x.ValidFrom)
        .Add("valid_to", x => x.ValidTo)
        .Add("is_active", x => x.IsActive)
        .Add("source", x => x.Source);

    /// <summary>Gets the columns of the declarations.</summary>
    public static GridColumnMap<CustomsDeclaration> Declarations { get; } = new GridColumnMap<CustomsDeclaration>()
        .Add("id", x => x.Id)
        .Add("declaration_type", x => x.DeclarationType)
        .Add("customs_regime", x => x.CustomsRegime)
        .Add("status", x => x.Status)
        .Add("trader_declaration_number", x => x.TraderDeclarationNumber)
        .Add("trader_reference", x => x.TraderReference)
        .Add("mrn", x => x.Mrn)
        .Add("dispatch_country", x => x.DispatchCountry)
        .Add("destination_country", x => x.DestinationCountry)
        .Add("declared_on", x => x.DeclaredOn)
        .Add("submitted_at", x => x.SubmittedAt)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the dossiers.</summary>
    public static GridColumnMap<CustomsDossier> Dossiers { get; } = new GridColumnMap<CustomsDossier>()
        .Add("id", x => x.Id)
        .Add("dossier_number", x => x.DossierNumber)
        .Add("status", x => x.Status)
        .Add("customer_contact_id", x => x.CustomerContactId)
        .Add("service_type", x => x.ServiceType)
        .Add("direction", x => x.Direction)
        .Add("origin_country", x => x.OriginCountry)
        .Add("destination_country", x => x.DestinationCountry)
        .Add("currency", x => x.Currency)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the assessment decisions.</summary>
    public static GridColumnMap<CustomsAssessmentDecision> Assessments { get; } = new GridColumnMap<CustomsAssessmentDecision>()
        .Add("id", x => x.Id)
        .Add("mrn", x => x.Mrn)
        .Add("version", x => x.Version)
        .Add("document_type", x => x.DocumentType)
        .Add("direction", x => x.Direction)
        .Add("document_date", x => x.DocumentDate)
        .Add("trader_declaration_number", x => x.TraderDeclarationNumber)
        .Add("signature_status", x => x.SignatureStatus)
        .Add("gateway", x => x.Gateway)
        .Add("retrieved_at", x => x.RetrievedAt);

    /// <summary>Gets the columns of the retrieval runs.</summary>
    public static GridColumnMap<CustomsRetrievalRun> RetrievalRuns { get; } = new GridColumnMap<CustomsRetrievalRun>()
        .Add("id", x => x.Id)
        .Add("gateway", x => x.Gateway)
        .Add("status", x => x.Status)
        .Add("date_from", x => x.DateFrom)
        .Add("date_to", x => x.DateTo)
        .Add("started_at", x => x.StartedAt);

    /// <summary>Gets the columns of the shipment requests.</summary>
    public static GridColumnMap<CustomsShipmentRequest> ShipmentRequests { get; } = new GridColumnMap<CustomsShipmentRequest>()
        .Add("id", x => x.Id)
        .Add("status", x => x.Status)
        .Add("contact_id", x => x.ContactId)
        .Add("service_type", x => x.ServiceType)
        .Add("direction", x => x.Direction)
        .Add("origin_country", x => x.OriginCountry)
        .Add("destination_country", x => x.DestinationCountry)
        .Add("pickup_on", x => x.PickupOn)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the tariff grids.</summary>
    public static GridColumnMap<CustomsTariffGrid> TariffGrids { get; } = new GridColumnMap<CustomsTariffGrid>()
        .Add("id", x => x.Id)
        .Add("name", x => x.Name)
        .Add("service_type", x => x.ServiceType)
        .Add("currency", x => x.Currency)
        .Add("valid_from", x => x.ValidFrom)
        .Add("valid_to", x => x.ValidTo)
        .Add("is_active", x => x.IsActive)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the service discounts.</summary>
    public static GridColumnMap<CustomsServiceDiscount> ServiceDiscounts { get; } = new GridColumnMap<CustomsServiceDiscount>()
        .Add("id", x => x.Id)
        .Add("contact_id", x => x.ContactId)
        .Add("service_type", x => x.ServiceType)
        .Add("discount_percent", x => x.DiscountPercent)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the import bills.</summary>
    public static GridColumnMap<CustomsImportBill> ImportBills { get; } = new GridColumnMap<CustomsImportBill>()
        .Add("id", x => x.Id)
        .Add("bill_number", x => x.BillNumber)
        .Add("bill_date", x => x.BillDate)
        .Add("status", x => x.Status)
        .Add("currency", x => x.Currency)
        .Add("broker_invoice_reference", x => x.BrokerInvoiceReference)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the tariff line history.</summary>
    public static GridColumnMap<CustomsTariffGroup> TariffHistory { get; } = new GridColumnMap<CustomsTariffGroup>()
        .Add("commodity_code", x => x.CommodityCode)
        .Add("statistical_code", x => x.StatisticalCode)
        .Add("origin_country", x => x.OriginCountry)
        .Add("description", x => x.Description)
        .Add("packaging_type", x => x.PackagingType)
        .Add("times_used", x => x.TimesUsed)
        .Add("last_used_at", x => x.LastUsedAt);

    /// <summary>Gets the columns of the consolidations.</summary>
    public static GridColumnMap<CustomsConsolidation> Consolidations { get; } = new GridColumnMap<CustomsConsolidation>()
        .Add("id", x => x.Id)
        .Add("reference", x => x.Reference)
        .Add("status", x => x.Status)
        .Add("carrier_name", x => x.CarrierName)
        .Add("departure_on", x => x.DepartureOn)
        .Add("freight_cost", x => x.FreightCost)
        .Add("currency", x => x.Currency)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the origin certificates.</summary>
    public static GridColumnMap<CustomsOriginCertificate> OriginCertificates { get; } = new GridColumnMap<CustomsOriginCertificate>()
        .Add("id", x => x.Id)
        .Add("certificate_number", x => x.CertificateNumber)
        .Add("certificate_type", x => x.CertificateType)
        .Add("status", x => x.Status)
        .Add("consignee_name", x => x.ConsigneeName)
        .Add("destination_country", x => x.DestinationCountry)
        .Add("issued_on", x => x.IssuedOn)
        .Add("valid_until", x => x.ValidUntil)
        .Add("created_at", x => x.CreatedAt);
}
