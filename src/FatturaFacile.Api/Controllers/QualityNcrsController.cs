// <copyright file="QualityNcrsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Quality;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Quality.Ncrs;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The non-conformity reports of quality inspection, with their disposition.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The response messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/quality/ncrs")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class QualityNcrsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "quality";

    /// <summary>Lists the NCRs (status, severity, source_type, disposition, product_id, supplier_id, lot_id, q).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of NCRs.</returns>
    [HttpGet(Name = "quality.ncrs.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<NcrDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        string? Text(string key) => Request.Query[key].ToString() is { Length: > 0 } value ? value : null;
        Guid? Id(string key) => Guid.TryParse(Request.Query[key], out var id) ? id : null;
        var query = new ListNcrsQuery
        {
            Grid = GridRequestReader.Read(Request.Query),
            Status = Text("status"),
            Severity = Text("severity"),
            SourceType = Text("source_type"),
            Disposition = Text("disposition"),
            ProductId = Id("product_id"),
            SupplierId = Id("supplier_id"),
            LotId = Id("lot_id"),
            Search = Text("q"),
        };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("quality.message.ncrs", "Non-conformity reports", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Opens an NCR; the affected lot goes into quarantine.</summary>
    /// <param name="body">The NCR.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer with the NCR.</returns>
    [HttpPost(Name = "quality.ncrs.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<NcrDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<OpenNcrCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityNcrPayload.OpeningAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.ncr_saved", "Non-conformity report saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows an NCR with quarantine state, documents and cost of poor quality.</summary>
    /// <param name="id">The NCR.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer with the NCR.</returns>
    [HttpGet("{id:guid}", Name = "quality.ncrs.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<NcrDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetNcrQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.ncr", "Non-conformity report", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes the details and the costs of an open NCR.</summary>
    /// <param name="id">The NCR.</param>
    /// <param name="body">The changes.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer with the NCR.</returns>
    [HttpPut("{id:guid}", Name = "quality.ncrs.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<NcrDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateNcrCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityNcrPayload.ChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(command, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Uses the goods as they are, reworks, scraps or returns them.</summary>
    /// <param name="id">The NCR.</param>
    /// <param name="body">The disposition.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer with the NCR.</returns>
    [HttpPost("{id:guid}/disposition", Name = "quality.ncrs.disposition")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<NcrDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Disposition(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<DisposeNcrCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityNcrPayload.DispositionAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(command, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Closes a dispositioned NCR; a critical one needs a concluded 8D analysis.</summary>
    /// <param name="id">The NCR.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer with the NCR.</returns>
    [HttpPost("{id:guid}/close", Name = "quality.ncrs.close")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<NcrDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Close(Guid id, CancellationToken cancellationToken) =>
        SavedAsync(new CloseNcrCommand(id), cancellationToken);

    private async Task<IActionResult> SavedAsync(IRequest<NcrDto> command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.ncr_saved", "Non-conformity report saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
