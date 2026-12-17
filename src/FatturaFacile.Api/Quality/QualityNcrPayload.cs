// <copyright file="QualityNcrPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Quality.Certificates;
using FatturaFacile.Application.Quality.Ncrs;
using FluentValidation;

namespace FatturaFacile.Api.Quality;

/// <summary>Reads the bodies of the NCR and certificate requests.</summary>
public static class QualityNcrPayload
{
    /// <summary>Reads the opening of an NCR.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<OpenNcrCommand> OpeningAsync(JsonElement body, IValidator<OpenNcrCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new OpenNcrCommand
        {
            Title = reader.ReadString(body, "title"),
            Description = reader.ReadString(body, "description"),
            SourceType = reader.ReadString(body, "source_type"),
            Severity = reader.ReadString(body, "severity"),
            InspectionId = reader.ReadGuid(body, "inspection_id"),
            ProductId = reader.ReadGuid(body, "product_id"),
            LotId = reader.ReadGuid(body, "lot_id"),
            LotCode = reader.ReadString(body, "lot_code"),
            SerialNumber = reader.ReadString(body, "serial_number"),
            SupplierId = reader.ReadGuid(body, "supplier_id"),
            CustomerId = reader.ReadGuid(body, "customer_id"),
            Quantity = reader.ReadDecimal(body, "quantity"),
            Unit = reader.ReadString(body, "unit"),
            OriginLocationId = reader.ReadGuid(body, "origin_location_id"),
            UnitCost = reader.ReadDecimal(body, "unit_cost"),
            Currency = reader.ReadString(body, "currency"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a change of an NCR.</summary>
    /// <param name="id">The NCR.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateNcrCommand> ChangeAsync(Guid id, JsonElement body, IValidator<UpdateNcrCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateNcrCommand
        {
            Id = id,
            Title = reader.ReadString(body, "title"),
            Description = reader.ReadString(body, "description"),
            Severity = reader.ReadString(body, "severity"),
            Quantity = reader.ReadDecimal(body, "quantity"),
            Unit = reader.ReadString(body, "unit"),
            UnitCost = reader.ReadDecimal(body, "unit_cost"),
            Currency = reader.ReadString(body, "currency"),
            SupplierId = reader.ReadGuid(body, "supplier_id"),
            CustomerId = reader.ReadGuid(body, "customer_id"),
            ScrapCost = reader.ReadDecimal(body, "scrap_cost"),
            ReworkLaborCost = reader.ReadDecimal(body, "rework_labor_cost"),
            ReworkMaterialCost = reader.ReadDecimal(body, "rework_material_cost"),
            AdminCost = reader.ReadDecimal(body, "admin_cost"),
            ReturnCost = reader.ReadDecimal(body, "return_cost"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a disposition.</summary>
    /// <param name="id">The NCR.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<DisposeNcrCommand> DispositionAsync(Guid id, JsonElement body, IValidator<DisposeNcrCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new DisposeNcrCommand
        {
            Id = id,
            Disposition = reader.ReadString(body, "disposition"),
            DispositionNotes = reader.ReadString(body, "disposition_notes"),
            ScrapCost = reader.ReadDecimal(body, "scrap_cost"),
            ReworkLaborCost = reader.ReadDecimal(body, "rework_labor_cost"),
            ReworkMaterialCost = reader.ReadDecimal(body, "rework_material_cost"),
            AdminCost = reader.ReadDecimal(body, "admin_cost"),
            ReturnCost = reader.ReadDecimal(body, "return_cost"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the request of a certificate.</summary>
    /// <param name="inspectionId">The inspection.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<GenerateCertificateCommand> CertificateAsync(Guid inspectionId, JsonElement body, IValidator<GenerateCertificateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new GenerateCertificateCommand
        {
            InspectionId = inspectionId,
            CertificateType = reader.ReadString(body, "certificate_type"),
            Locale = reader.ReadString(body, "locale"),
            DeliveryNoteId = reader.ReadGuid(body, "delivery_note_id"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
