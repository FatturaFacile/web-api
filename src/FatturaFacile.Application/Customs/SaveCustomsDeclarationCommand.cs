// <copyright file="SaveCustomsDeclarationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs;

/// <summary>Creates a draft declaration or changes one not yet sent; a field that is not sent keeps its value.</summary>
public sealed record SaveCustomsDeclarationCommand : ICommand<CustomsDeclarationDto>, ITransactionalRequest
{
    /// <summary>Gets the declaration to change; <see langword="null"/> to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the type; required on creation, prohibited afterwards.</summary>
    public Optional<string?> DeclarationType { get; init; }

    /// <summary>Gets the number at the trader; taken from the numbering series when not sent.</summary>
    public Optional<string?> TraderDeclarationNumber { get; init; }

    /// <summary>Gets the reference of the trader.</summary>
    public Optional<string?> TraderReference { get; init; }

    /// <summary>Gets the shipment dossier.</summary>
    public Optional<Guid?> DossierId { get; init; }

    /// <summary>Gets the delivery note.</summary>
    public Optional<Guid?> DeliveryNoteId { get; init; }

    /// <summary>Gets the consignor contact.</summary>
    public Optional<Guid?> ConsignorContactId { get; init; }

    /// <summary>Gets the consignee contact.</summary>
    public Optional<Guid?> ConsigneeContactId { get; init; }

    /// <summary>Gets the importer contact.</summary>
    public Optional<Guid?> ImporterContactId { get; init; }

    /// <summary>Gets the clearance location code.</summary>
    public Optional<int?> ClearanceLocation { get; init; }

    /// <summary>Gets the declaration time code.</summary>
    public Optional<int?> DeclarationTime { get; init; }

    /// <summary>Gets the declaration kind code.</summary>
    public Optional<int?> DeclarationKind { get; init; }

    /// <summary>Gets the language.</summary>
    public Optional<string?> Language { get; init; }

    /// <summary>Gets the customs office.</summary>
    public Optional<string?> CustomsOfficeNumber { get; init; }

    /// <summary>Gets the country of dispatch.</summary>
    public Optional<string?> DispatchCountry { get; init; }

    /// <summary>Gets the country of destination.</summary>
    public Optional<string?> DestinationCountry { get; init; }

    /// <summary>Gets the transport mode code.</summary>
    public Optional<int?> TransportMode { get; init; }

    /// <summary>Gets the transportation type code.</summary>
    public Optional<int?> TransportationType { get; init; }

    /// <summary>Gets the country of the means of transport.</summary>
    public Optional<string?> TransportationCountry { get; init; }

    /// <summary>Gets the number of the means of transport.</summary>
    public Optional<string?> TransportationNumber { get; init; }

    /// <summary>Gets whether the goods travel in containers.</summary>
    public Optional<bool?> TransportInContainer { get; init; }

    /// <summary>Gets the container numbers.</summary>
    public Optional<IReadOnlyList<string>?> ContainerNumbers { get; init; }

    /// <summary>Gets the Incoterms code.</summary>
    public Optional<string?> Incoterms { get; init; }

    /// <summary>Gets the invoice currency type code.</summary>
    public Optional<int?> InvoiceCurrencyType { get; init; }

    /// <summary>Gets the day of the declaration.</summary>
    public Optional<DateOnly?> DeclaredOn { get; init; }

    /// <summary>Gets the customs system.</summary>
    public Optional<string?> CustomsRegime { get; init; }

    /// <summary>Gets the common transit document.</summary>
    public Optional<string?> TransitDocumentType { get; init; }

    /// <summary>Gets the reference of the transit guarantee.</summary>
    public Optional<string?> TransitGuaranteeReference { get; init; }

    /// <summary>Gets the office of departure.</summary>
    public Optional<string?> TransitDepartureOffice { get; init; }

    /// <summary>Gets the office of destination.</summary>
    public Optional<string?> TransitDestinationOffice { get; init; }

    /// <summary>Gets the day the transit must be discharged by.</summary>
    public Optional<DateOnly?> TransitDeadlineOn { get; init; }

    /// <summary>Gets the border crossing.</summary>
    public Optional<string?> BorderCrossing { get; init; }

    /// <summary>Gets the lines; when sent they replace the existing ones.</summary>
    public Optional<IReadOnlyList<CustomsDeclarationItemInput>?> Items { get; init; }
}
