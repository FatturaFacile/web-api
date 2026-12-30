// <copyright file="CustomsDeclarationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs;

/// <summary>A customs declaration.</summary>
public sealed class CustomsDeclarationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the type.</summary>
    public string DeclarationType { get; init; } = string.Empty;

    /// <summary>Gets the customs system.</summary>
    public string CustomsRegime { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the stage of the customs file, or <see langword="null"/> when cancelled.</summary>
    public string? WorkflowStage { get; private set; }

    /// <summary>Gets the number of the declaration at the trader.</summary>
    public string TraderDeclarationNumber { get; init; } = string.Empty;

    /// <summary>Gets the reference of the trader.</summary>
    public string? TraderReference { get; init; }

    /// <summary>Gets the movement reference number.</summary>
    public string? Mrn { get; init; }

    /// <summary>Gets the version of the movement reference number.</summary>
    public int? MrnVersion { get; init; }

    /// <summary>Gets the shipment dossier.</summary>
    public Guid? DossierId { get; init; }

    /// <summary>Gets the delivery note.</summary>
    public Guid? DeliveryNoteId { get; init; }

    /// <summary>Gets the consignor contact.</summary>
    public Guid? ConsignorContactId { get; init; }

    /// <summary>Gets the consignee contact.</summary>
    public Guid? ConsigneeContactId { get; init; }

    /// <summary>Gets the importer contact.</summary>
    public Guid? ImporterContactId { get; init; }

    /// <summary>Gets the clearance location code.</summary>
    public int? ClearanceLocation { get; init; }

    /// <summary>Gets the declaration time code.</summary>
    public int? DeclarationTime { get; init; }

    /// <summary>Gets the declaration kind code.</summary>
    public int? DeclarationKind { get; init; }

    /// <summary>Gets the language.</summary>
    public string Language { get; init; } = string.Empty;

    /// <summary>Gets the customs office.</summary>
    public string? CustomsOfficeNumber { get; init; }

    /// <summary>Gets the country of dispatch.</summary>
    public string? DispatchCountry { get; init; }

    /// <summary>Gets the country of destination.</summary>
    public string? DestinationCountry { get; init; }

    /// <summary>Gets the transport mode code.</summary>
    public int? TransportMode { get; init; }

    /// <summary>Gets the transportation type code.</summary>
    public int? TransportationType { get; init; }

    /// <summary>Gets the country of the means of transport.</summary>
    public string? TransportationCountry { get; init; }

    /// <summary>Gets the number of the means of transport.</summary>
    public string? TransportationNumber { get; init; }

    /// <summary>Gets a value indicating whether the goods travel in containers.</summary>
    public bool TransportInContainer { get; init; }

    /// <summary>Gets the container numbers.</summary>
    public IReadOnlyList<string> ContainerNumbers { get; init; } = [];

    /// <summary>Gets the Incoterms code.</summary>
    public string? Incoterms { get; init; }

    /// <summary>Gets the invoice currency type code.</summary>
    public int? InvoiceCurrencyType { get; init; }

    /// <summary>Gets the total gross mass.</summary>
    public decimal TotalGrossMass { get; init; }

    /// <summary>Gets the total net mass.</summary>
    public decimal TotalNetMass { get; init; }

    /// <summary>Gets the total statistical value.</summary>
    public decimal TotalStatisticalValue { get; init; }

    /// <summary>Gets the total VAT value.</summary>
    public decimal TotalVatValue { get; init; }

    /// <summary>Gets the total packages.</summary>
    public int TotalPackages { get; init; }

    /// <summary>Gets the channel the declaration was sent through.</summary>
    public string? Gateway { get; init; }

    /// <summary>Gets when the declaration was sent.</summary>
    public DateTime? SubmittedAt { get; init; }

    /// <summary>Gets when customs accepted it.</summary>
    public DateTime? AcceptedAt { get; init; }

    /// <summary>Gets the day of the declaration.</summary>
    public DateOnly? DeclaredOn { get; init; }

    /// <summary>Gets why customs rejected it.</summary>
    public string? RejectionReason { get; init; }

    /// <summary>Gets the common transit document.</summary>
    public string TransitDocumentType { get; init; } = string.Empty;

    /// <summary>Gets the reference of the transit guarantee.</summary>
    public string? TransitGuaranteeReference { get; init; }

    /// <summary>Gets the office of departure.</summary>
    public string? TransitDepartureOffice { get; init; }

    /// <summary>Gets the office of destination.</summary>
    public string? TransitDestinationOffice { get; init; }

    /// <summary>Gets the day the transit must be discharged by.</summary>
    public DateOnly? TransitDeadlineOn { get; init; }

    /// <summary>Gets when the transit was discharged.</summary>
    public DateTime? TransitDischargedAt { get; init; }

    /// <summary>Gets the border crossing.</summary>
    public string? BorderCrossing { get; init; }

    /// <summary>Gets when the declaration was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the lines; <see langword="null"/> in lists.</summary>
    public IReadOnlyList<CustomsDeclarationItemDto>? Items { get; private set; }

    /// <summary>Gets the linked invoices; only after they were linked.</summary>
    public IReadOnlyList<CustomsLinkedInvoiceDto>? Invoices { get; private set; }

    /// <summary>Copies the declaration with another stage.</summary>
    /// <param name="stage">The stage.</param>
    /// <returns>The copy.</returns>
    public CustomsDeclarationDto WithWorkflowStage(string? stage)
    {
        var copy = (CustomsDeclarationDto)MemberwiseClone();
        copy.WorkflowStage = stage;
        return copy;
    }

    /// <summary>Copies the declaration with its linked invoices.</summary>
    /// <param name="invoices">The invoices.</param>
    /// <returns>The copy.</returns>
    public CustomsDeclarationDto WithInvoices(IReadOnlyList<CustomsLinkedInvoiceDto> invoices)
    {
        var copy = (CustomsDeclarationDto)MemberwiseClone();
        copy.Invoices = invoices;
        return copy;
    }

    /// <summary>Copies the declaration with its lines.</summary>
    /// <param name="items">The lines.</param>
    /// <returns>The copy.</returns>
    public CustomsDeclarationDto WithItems(IReadOnlyList<CustomsDeclarationItemDto> items)
    {
        var copy = (CustomsDeclarationDto)MemberwiseClone();
        copy.Items = items;
        return copy;
    }
}
