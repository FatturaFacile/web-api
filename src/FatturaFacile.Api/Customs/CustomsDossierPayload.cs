// <copyright file="CustomsDossierPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Customs.Dossiers;
using FluentValidation;

namespace FatturaFacile.Api.Customs;

/// <summary>Reads the bodies of the requests of the dossiers and shipment requests.</summary>
public static class CustomsDossierPayload
{
    /// <summary>Reads the body of <see cref="SaveCustomsDossierCommand"/>.</summary>
    /// <param name="id">The dossier to change; <see langword="null"/> to open one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveCustomsDossierCommand> DossierAsync(Guid? id, JsonElement body, IValidator<SaveCustomsDossierCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveCustomsDossierCommand
        {
            Id = id,
            CustomerContactId = reader.ReadGuid(body, "customer_contact_id"),
            ServiceType = reader.ReadString(body, "service_type"),
            Direction = reader.ReadString(body, "direction"),
            Currency = reader.ReadString(body, "currency"),
            Status = reader.ReadString(body, "status"),
            OriginCountry = reader.ReadString(body, "origin_country"),
            DestinationCountry = reader.ReadString(body, "destination_country"),
            Incoterms = reader.ReadString(body, "incoterms"),
            GrossWeightKg = reader.ReadDecimal(body, "gross_weight_kg"),
            VolumeM3 = reader.ReadDecimal(body, "volume_m3"),
            Packages = reader.ReadInt(body, "packages"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="AddCustomsDossierChargeCommand"/>.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AddCustomsDossierChargeCommand> ChargeAsync(Guid id, JsonElement body, IValidator<AddCustomsDossierChargeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AddCustomsDossierChargeCommand
        {
            Id = id,
            Kind = reader.ReadString(body, "kind"),
            Category = reader.ReadString(body, "category"),
            IsDirect = reader.ReadBoolean(body, "is_direct"),
            Description = reader.ReadString(body, "description"),
            Amount = reader.ReadDecimal(body, "amount"),
            TaxRate = reader.ReadDecimal(body, "tax_rate"),
            SupplierContactId = reader.ReadGuid(body, "supplier_contact_id"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="AddCustomsDossierDeliveryCommand"/>.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AddCustomsDossierDeliveryCommand> DeliveryAsync(Guid id, JsonElement body, IValidator<AddCustomsDossierDeliveryCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AddCustomsDossierDeliveryCommand
        {
            Id = id,
            DeliveryNoteId = reader.ReadGuid(body, "delivery_note_id"),
            Packages = reader.ReadInt(body, "packages"),
            GrossWeightKg = reader.ReadDecimal(body, "gross_weight_kg"),
            DeliveredOn = reader.ReadDateOnly(body, "delivered_on"),
            Recipient = reader.ReadString(body, "recipient"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="InvoiceCustomsDossierCommand"/>.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<InvoiceCustomsDossierCommand> InvoiceAsync(Guid id, JsonElement body, IValidator<InvoiceCustomsDossierCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new InvoiceCustomsDossierCommand { Id = id, Date = reader.ReadDateOnly(body, "date") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="AcceptCustomsShipmentRequestCommand"/>.</summary>
    /// <param name="id">The request.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AcceptCustomsShipmentRequestCommand> AcceptAsync(Guid id, JsonElement body, IValidator<AcceptCustomsShipmentRequestCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AcceptCustomsShipmentRequestCommand { Id = id, Currency = reader.ReadString(body, "currency") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
