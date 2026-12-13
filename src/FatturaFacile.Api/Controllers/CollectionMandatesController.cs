// <copyright file="CollectionMandatesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CollectionRemittances;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Treasury;
using FatturaFacile.Application.CollectionRemittances.Mandates;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The direct debit mandates (SEPA SDD, LSV+, BDD), module "collection_remittances".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/collection-remittances/mandates")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CollectionMandatesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = CollectionRemittancesController.Module;

    /// <summary>Lists the mandates. Query filters: q, scheme_type, status, customer_id and sequence_type.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of mandates, or the distinct values of a column.</returns>
    [HttpGet(Name = "collections.mandates.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MandateDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = Request.Query;
        var request = new ListMandatesQuery(GridRequestReader.Read(query), query["q"], query["scheme_type"], query["status"], query["customer_id"], query["sequence_type"]);
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("collection_remittances.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a draft mandate. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The mandate after the request.</returns>
    [HttpPost(Name = "collections.mandates.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MandateDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateMandateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CollectionRemittancesPayload.MandateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("collection_remittances.messages.mandate_saved", "The mandate was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Gets a mandate.</summary>
    /// <param name="id">The mandate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The mandate after the request.</returns>
    [HttpGet("{id:guid}", Name = "collections.mandates.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<MandateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        SendAsync(new GetMandateQuery(id), "loaded", "Data retrieved successfully.", cancellationToken);

    /// <summary>Changes a mandate that is not active. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The mandate.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The mandate after the request.</returns>
    [HttpPut("{id:guid}", Name = "collections.mandates.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MandateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateMandateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CollectionRemittancesPayload.MandateChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await SendAsync(command, "mandate_saved", "The mandate was saved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Uploads the signed mandate (multipart "document" and optional "signed_at").</summary>
    /// <param name="id">The mandate.</param>
    /// <param name="document">The signed mandate.</param>
    /// <param name="signedAt">The signature day (yyyy-MM-dd).</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The mandate after the request.</returns>
    /// <exception cref="ValidationException">The signature day is not a date.</exception>
    [HttpPost("{id:guid}/document", Name = "collections.mandates.document")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    [ProducesResponseType<ApiResponse<MandateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UploadDocument(
        Guid id,
        [FromForm(Name = "document")] IFormFile? document,
        [FromForm(Name = "signed_at")] string? signedAt,
        [FromServices] IValidator<AttachMandateDocumentCommand> validator,
        CancellationToken cancellationToken)
    {
        Optional<DateOnly?> day = default;
        if (!string.IsNullOrEmpty(signedAt))
        {
            day = DateOnly.TryParseExact(signedAt, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed)
                ? new Optional<DateOnly?>(parsed)
                : throw new ValidationException([new FluentValidation.Results.ValidationFailure("signed_at", "The signed at field must match the format Y-m-d.")]);
        }

        var command = new AttachMandateDocumentCommand { Id = id, Document = await TreasuryFilingPayload.UploadAsync(document, cancellationToken).ConfigureAwait(false), SignedAt = day };
        await validator.ValidateAndThrowAsync(command, cancellationToken).ConfigureAwait(false);
        return await SendAsync(command, "mandate_document_saved", "The signed mandate document was stored.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Activates a mandate with a signed document. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The mandate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The mandate after the request.</returns>
    [HttpPost("{id:guid}/activate", Name = "collections.mandates.activate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MandateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Activate(Guid id, CancellationToken cancellationToken) =>
        SendAsync(new ActivateMandateCommand(id), "mandate_activated", "The mandate is active.", cancellationToken);

    /// <summary>Suspends an active mandate. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The mandate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The mandate after the request.</returns>
    [HttpPost("{id:guid}/suspend", Name = "collections.mandates.suspend")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MandateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Suspend(Guid id, CancellationToken cancellationToken) =>
        SendAsync(new SuspendMandateCommand(id), "mandate_suspended", "The mandate was suspended.", cancellationToken);

    /// <summary>Revokes a mandate. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The mandate.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The mandate after the request.</returns>
    [HttpPost("{id:guid}/revoke", Name = "collections.mandates.revoke")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MandateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Revoke(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RevokeMandateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CollectionRemittancesPayload.RevocationAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await SendAsync(command, "mandate_revoked", "The mandate was revoked.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Downloads the printable mandate.</summary>
    /// <param name="id">The mandate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet("{id:guid}/pdf", Name = "collections.mandates.pdf")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Pdf(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetMandatePdfQuery(id), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    private async Task<IActionResult> SendAsync(IRequest<MandateDto> request, string key, string fallback, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("collection_remittances.messages." + key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
