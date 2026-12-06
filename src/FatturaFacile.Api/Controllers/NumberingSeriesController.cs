// <copyright file="NumberingSeriesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Invoicing;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.NumberingSeries;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Management of the gapless numbering series of the sales and purchase documents (Laravel "NumberingSeriesController", module
/// "invoicing_settings").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/invoicing/numbering-series")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class NumberingSeriesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module key of the invoicing settings.
    /// </summary>
    public const string Module = "invoicing_settings";

    /// <summary>
    /// Lists the series ("document_type" and "fiscal_year" filters, grid protocol), newest fiscal year first.
    /// </summary>
    /// <param name="documentType">The exact document type filter.</param>
    /// <param name="fiscalYear">The exact fiscal year filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "invoicing.numbering-series.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<NumberingSeriesDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery(Name = "document_type")] string? documentType, [FromQuery(Name = "fiscal_year")] string? fiscalYear, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListNumberingSeriesQuery(GridRequestReader.Read(Request.Query), documentType, fiscalYear), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("numbering_series.messages.listed", "Numbering series retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Lists the document types a series can be configured for, with their default prefix.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document types.</returns>
    [HttpGet("document-types", Name = "invoicing.numbering-series.document-types")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<NumberingSeriesDocumentTypeDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> DocumentTypes(CancellationToken cancellationToken)
    {
        var types = await mediator.Send(new ListNumberingDocumentTypesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("numbering_series.messages.types_listed", "Document types retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(types, message));
    }

    /// <summary>
    /// Creates the series of a document type for a fiscal year. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The series fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created series.</returns>
    [HttpPost("", Name = "invoicing.numbering-series.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<NumberingSeriesDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateNumberingSeriesCommand> validator, CancellationToken cancellationToken)
    {
        var payload = CreateNumberingSeriesPayload.Parse(body);
        var series = await mediator.Send(await payload.EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("numbering_series.messages.created", "Numbering series created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(series, message));
    }

    /// <summary>
    /// Changes the prefix, the padding or the next number of a series that did not hand out a number yet.
    /// </summary>
    /// <param name="id">The series identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated series.</returns>
    [HttpPut("{id:guid}", Name = "invoicing.numbering-series.update")]
    [HttpPatch("{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<NumberingSeriesDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateNumberingSeriesCommand> validator, CancellationToken cancellationToken)
    {
        var payload = UpdateNumberingSeriesPayload.Parse(body);
        var series = await mediator.Send(await payload.EnsureTypesAsync(id, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("numbering_series.messages.updated", "Numbering series updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(series, message));
    }
}
