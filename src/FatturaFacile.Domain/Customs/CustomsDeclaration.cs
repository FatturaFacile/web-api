// <copyright file="CustomsDeclaration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Customs;

/// <summary>An import, export or transit declaration ("customs_goods_declarations"); sizes follow the e-dec schema v4.0.</summary>
public sealed class CustomsDeclaration : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the type, see <see cref="CustomsDeclarationTypes"/>.</summary>
    public string DeclarationType { get; set; } = CustomsDeclarationTypes.Import;

    /// <summary>Gets or sets the customs system, see <see cref="CustomsRegimes"/>.</summary>
    public string CustomsRegime { get; set; } = CustomsRegimes.Edec;

    /// <summary>Gets or sets the status, see <see cref="CustomsDeclarationStatuses"/>.</summary>
    public string Status { get; set; } = CustomsDeclarationStatuses.Draft;

    /// <summary>Gets or sets the number of the declaration at the trader.</summary>
    public string TraderDeclarationNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the reference of the trader.</summary>
    public string? TraderReference { get; set; }

    /// <summary>Gets or sets the movement reference number given by customs.</summary>
    public string? Mrn { get; set; }

    /// <summary>Gets or sets the version of the movement reference number.</summary>
    public int? MrnVersion { get; set; }

    /// <summary>Gets or sets the shipment dossier.</summary>
    public Guid? DossierId { get; set; }

    /// <summary>Gets or sets the delivery note.</summary>
    public Guid? DeliveryNoteId { get; set; }

    /// <summary>Gets or sets the consignor contact.</summary>
    public Guid? ConsignorContactId { get; set; }

    /// <summary>Gets or sets the consignee contact.</summary>
    public Guid? ConsigneeContactId { get; set; }

    /// <summary>Gets or sets the importer contact.</summary>
    public Guid? ImporterContactId { get; set; }

    /// <summary>Gets or sets the clearance location code.</summary>
    public int? ClearanceLocation { get; set; }

    /// <summary>Gets or sets the declaration time code.</summary>
    public int? DeclarationTime { get; set; }

    /// <summary>Gets or sets the declaration kind code.</summary>
    public int? DeclarationKind { get; set; }

    /// <summary>Gets or sets the language of the declaration.</summary>
    public string Language { get; set; } = "de";

    /// <summary>Gets or sets the customs office.</summary>
    public string? CustomsOfficeNumber { get; set; }

    /// <summary>Gets or sets the country of dispatch.</summary>
    public string? DispatchCountry { get; set; }

    /// <summary>Gets or sets the country of destination.</summary>
    public string? DestinationCountry { get; set; }

    /// <summary>Gets or sets the transport mode code.</summary>
    public int? TransportMode { get; set; }

    /// <summary>Gets or sets the transportation type code.</summary>
    public int? TransportationType { get; set; }

    /// <summary>Gets or sets the country of the means of transport.</summary>
    public string? TransportationCountry { get; set; }

    /// <summary>Gets or sets the number of the means of transport.</summary>
    public string? TransportationNumber { get; set; }

    /// <summary>Gets or sets a value indicating whether the goods travel in containers.</summary>
    public bool TransportInContainer { get; set; }

    /// <summary>Gets or sets the container numbers as a JSON array of texts.</summary>
    public string? ContainerNumbers { get; set; }

    /// <summary>Gets or sets the Incoterms code.</summary>
    public string? Incoterms { get; set; }

    /// <summary>Gets or sets the invoice currency type code.</summary>
    public int? InvoiceCurrencyType { get; set; }

    /// <summary>Gets or sets the gross mass of the lines, in kilograms.</summary>
    public decimal TotalGrossMass { get; set; }

    /// <summary>Gets or sets the net mass of the lines, in kilograms.</summary>
    public decimal TotalNetMass { get; set; }

    /// <summary>Gets or sets the statistical value of the lines.</summary>
    public decimal TotalStatisticalValue { get; set; }

    /// <summary>Gets or sets the VAT value of the lines.</summary>
    public decimal TotalVatValue { get; set; }

    /// <summary>Gets or sets the packages of the lines.</summary>
    public int TotalPackages { get; set; }

    /// <summary>Gets or sets the channel the declaration was sent through.</summary>
    public string? Gateway { get; set; }

    /// <summary>Gets or sets when the declaration was sent.</summary>
    public DateTime? SubmittedAt { get; set; }

    /// <summary>Gets or sets when customs accepted the declaration.</summary>
    public DateTime? AcceptedAt { get; set; }

    /// <summary>Gets or sets the day of the declaration.</summary>
    public DateOnly? DeclaredOn { get; set; }

    /// <summary>Gets or sets why customs rejected the declaration.</summary>
    public string? RejectionReason { get; set; }

    /// <summary>Gets or sets the common transit document, see <see cref="CustomsTransitDocumentTypes"/>.</summary>
    public string TransitDocumentType { get; set; } = CustomsTransitDocumentTypes.None;

    /// <summary>Gets or sets the reference of the transit guarantee.</summary>
    public string? TransitGuaranteeReference { get; set; }

    /// <summary>Gets or sets the office of departure of the transit.</summary>
    public string? TransitDepartureOffice { get; set; }

    /// <summary>Gets or sets the office of destination of the transit.</summary>
    public string? TransitDestinationOffice { get; set; }

    /// <summary>Gets or sets the day the transit must be discharged by.</summary>
    public DateOnly? TransitDeadlineOn { get; set; }

    /// <summary>Gets or sets when the transit was discharged.</summary>
    public DateTime? TransitDischargedAt { get; set; }

    /// <summary>Gets or sets the border crossing.</summary>
    public string? BorderCrossing { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
