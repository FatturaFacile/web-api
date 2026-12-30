// <copyright file="CustomFieldRecordsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CustomFields;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.CustomFields;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Custom field values of records and their export. Each entity is gated by the module that owns it.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="texts">The texts.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(CustomFieldRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CustomFieldRecordsController(ISender mediator, CustomFieldTexts texts) : ControllerBase
{
    private const string Crm = "crm";
    private const string Inventory = "inventory";
    private const string Invoicing = "invoicing";

    /// <summary>Reads the custom field values of a record.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The values and their display texts.</returns>
    [HttpGet("records/customer/{id:guid}", Name = "getCustomerCustomFields")]
    [ModuleAccess(Crm)]
    [ProducesResponseType<ApiResponse<CustomFieldRecordDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetCustomerCustomFields(Guid id, CancellationToken cancellationToken) =>
        ReadAsync(CustomFieldEntities.Customer, id, cancellationToken);

    /// <summary>Saves custom field values of a record.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The values under "custom_fields".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The values and their display texts.</returns>
    [HttpPut("records/customer/{id:guid}", Name = "saveCustomerCustomFields")]
    [ModuleAccess(Crm, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomFieldRecordDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> SaveCustomerCustomFields(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken) =>
        SaveAsync(CustomFieldEntities.Customer, id, body, cancellationToken);

    /// <summary>Exports the records with their custom fields.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("export/customer", Name = "exportCustomerCustomFields")]
    [ModuleAccess(Crm)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> ExportCustomerCustomFields(CancellationToken cancellationToken) =>
        ExportAsync(CustomFieldEntities.Customer, cancellationToken);

    /// <summary>Reads the custom field values of a record.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The values and their display texts.</returns>
    [HttpGet("records/product/{id:guid}", Name = "getProductCustomFields")]
    [ModuleAccess(Inventory)]
    [ProducesResponseType<ApiResponse<CustomFieldRecordDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetProductCustomFields(Guid id, CancellationToken cancellationToken) =>
        ReadAsync(CustomFieldEntities.Product, id, cancellationToken);

    /// <summary>Saves custom field values of a record.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The values under "custom_fields".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The values and their display texts.</returns>
    [HttpPut("records/product/{id:guid}", Name = "saveProductCustomFields")]
    [ModuleAccess(Inventory, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomFieldRecordDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> SaveProductCustomFields(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken) =>
        SaveAsync(CustomFieldEntities.Product, id, body, cancellationToken);

    /// <summary>Exports the records with their custom fields.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("export/product", Name = "exportProductCustomFields")]
    [ModuleAccess(Inventory)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> ExportProductCustomFields(CancellationToken cancellationToken) =>
        ExportAsync(CustomFieldEntities.Product, cancellationToken);

    /// <summary>Reads the custom field values of a record.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The values and their display texts.</returns>
    [HttpGet("records/quote/{id:guid}", Name = "getQuoteCustomFields")]
    [ModuleAccess(Invoicing)]
    [ProducesResponseType<ApiResponse<CustomFieldRecordDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetQuoteCustomFields(Guid id, CancellationToken cancellationToken) =>
        ReadAsync(CustomFieldEntities.Quote, id, cancellationToken);

    /// <summary>Saves custom field values of a record.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The values under "custom_fields".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The values and their display texts.</returns>
    [HttpPut("records/quote/{id:guid}", Name = "saveQuoteCustomFields")]
    [ModuleAccess(Invoicing, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomFieldRecordDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> SaveQuoteCustomFields(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken) =>
        SaveAsync(CustomFieldEntities.Quote, id, body, cancellationToken);

    /// <summary>Exports the records with their custom fields.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("export/quote", Name = "exportQuoteCustomFields")]
    [ModuleAccess(Invoicing)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> ExportQuoteCustomFields(CancellationToken cancellationToken) =>
        ExportAsync(CustomFieldEntities.Quote, cancellationToken);

    /// <summary>Reads the custom field values of a record.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The values and their display texts.</returns>
    [HttpGet("records/invoice/{id:guid}", Name = "getInvoiceCustomFields")]
    [ModuleAccess(Invoicing)]
    [ProducesResponseType<ApiResponse<CustomFieldRecordDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetInvoiceCustomFields(Guid id, CancellationToken cancellationToken) =>
        ReadAsync(CustomFieldEntities.Invoice, id, cancellationToken);

    /// <summary>Saves custom field values of a record.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The values under "custom_fields".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The values and their display texts.</returns>
    [HttpPut("records/invoice/{id:guid}", Name = "saveInvoiceCustomFields")]
    [ModuleAccess(Invoicing, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomFieldRecordDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> SaveInvoiceCustomFields(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken) =>
        SaveAsync(CustomFieldEntities.Invoice, id, body, cancellationToken);

    /// <summary>Exports the records with their custom fields.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("export/invoice", Name = "exportInvoiceCustomFields")]
    [ModuleAccess(Invoicing)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> ExportInvoiceCustomFields(CancellationToken cancellationToken) =>
        ExportAsync(CustomFieldEntities.Invoice, cancellationToken);

    /// <summary>Reads the custom field values of a record.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The values and their display texts.</returns>
    [HttpGet("records/delivery_note/{id:guid}", Name = "getDeliveryNoteCustomFields")]
    [ModuleAccess(Invoicing)]
    [ProducesResponseType<ApiResponse<CustomFieldRecordDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetDeliveryNoteCustomFields(Guid id, CancellationToken cancellationToken) =>
        ReadAsync(CustomFieldEntities.DeliveryNote, id, cancellationToken);

    /// <summary>Saves custom field values of a record.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The values under "custom_fields".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The values and their display texts.</returns>
    [HttpPut("records/delivery_note/{id:guid}", Name = "saveDeliveryNoteCustomFields")]
    [ModuleAccess(Invoicing, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomFieldRecordDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> SaveDeliveryNoteCustomFields(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken) =>
        SaveAsync(CustomFieldEntities.DeliveryNote, id, body, cancellationToken);

    /// <summary>Exports the records with their custom fields.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("export/delivery_note", Name = "exportDeliveryNoteCustomFields")]
    [ModuleAccess(Invoicing)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> ExportDeliveryNoteCustomFields(CancellationToken cancellationToken) =>
        ExportAsync(CustomFieldEntities.DeliveryNote, cancellationToken);

    private async Task<IActionResult> ReadAsync(string entity, Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCustomFieldRecordQuery(entity, id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await texts.MessageAsync("loaded", cancellationToken).ConfigureAwait(false)));
    }

    private async Task<IActionResult> SaveAsync(string entity, Guid id, JsonElement body, CancellationToken cancellationToken)
    {
        var values = body.ValueKind == JsonValueKind.Object
            && body.TryGetProperty("custom_fields", out var fields)
            && fields.ValueKind == JsonValueKind.Object
                ? fields.Deserialize<Dictionary<string, JsonElement>>()
                : null;
        var result = await mediator.Send(new SaveCustomFieldRecordCommand(entity, id, values), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await texts.MessageAsync("record_saved", cancellationToken).ConfigureAwait(false)));
    }

    private async Task<IActionResult> ExportAsync(string entity, CancellationToken cancellationToken)
    {
        var query = new ExportCustomFieldRecordsQuery(
            entity,
            Values("format").LastOrDefault(),
            Values("columns"),
            Values("ids"),
            CustomFieldQueryReader.Read(Request.Query));
        var file = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Reads a parameter written as "name=a", "name[]=a" or "name[0]=a".</summary>
    /// <param name="name">The parameter.</param>
    /// <returns>The values.</returns>
    private List<string> Values(string name) =>
    [
        .. Request.Query
            .Where(p => string.Equals(p.Key, name, StringComparison.Ordinal) || p.Key.StartsWith(name + "[", StringComparison.Ordinal))
            .SelectMany(p => p.Value.ToArray())
            .OfType<string>(),
    ];
}
