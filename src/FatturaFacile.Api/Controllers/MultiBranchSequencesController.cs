// <copyright file="MultiBranchSequencesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.MultiBranch;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.MultiBranch;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Sectional numbering sequences of the branches (module "multi_branch").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/multi-branch")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class MultiBranchSequencesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "multi_branch";
    private const string CsrfCategory = "Security";
    private const string CsrfRule = "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)";
    private const string CsrfJustification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.";

    /// <summary>Lists the sequences; "branch_id", "document_type" and "fiscal_year" filter them.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("sequences", Name = "multi-branch.sequences.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SectionalSequenceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        var list = new ListSequencesQuery(GridRequestReader.Read(Request.Query), reader.ReadGuid("branch_id"), reader.ReadText("document_type"), reader.ReadInt("fiscal_year"));
        var result = await mediator.Send(list, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await MessageAsync("listed", "List loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a sequence. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("sequences", Name = "multi-branch.sequences.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SectionalSequenceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfJustification)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveSequenceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MultiBranchPayload.SequenceAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("sequence_saved", "Sequence saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows the numbers a pattern would produce, without saving anything.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("sequences/preview", Name = "multi-branch.sequences.preview")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SequencePreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfJustification)]
    public async Task<IActionResult> Preview([FromBody] JsonElement body, [FromServices] IValidator<PreviewSequenceQuery> validator, CancellationToken cancellationToken)
    {
        var query = await MultiBranchPayload.PreviewAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Takes the next number of a sequence. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("sequences/allocate", Name = "multi-branch.sequences.allocate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AllocatedNumberDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfJustification)]
    public async Task<IActionResult> Allocate([FromBody] JsonElement body, [FromServices] IValidator<AllocateNumberCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MultiBranchPayload.AllocationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("number_allocated", "Number allocated.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>A sequence.</summary>
    /// <param name="id">The sequence.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("sequences/{id:guid}", Name = "multi-branch.sequences.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SectionalSequenceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetSequenceQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes a sequence; a field that is not sent keeps its value.</summary>
    /// <param name="id">The sequence.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("sequences/{id:guid}", Name = "multi-branch.sequences.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SectionalSequenceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfJustification)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveSequenceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MultiBranchPayload.SequenceAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("sequence_saved", "Sequence saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a sequence that has issued no number.</summary>
    /// <param name="id">The sequence.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("sequences/{id:guid}", Name = "multi-branch.sequences.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfJustification)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteSequenceCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("sequence_deleted", "Sequence deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("BRANCH.MSG." + key, fallback, cancellationToken);
}
