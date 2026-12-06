// <copyright file="LedgerLetteringsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.Letterings;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The lettering (lettrage) of journal lines (Laravel "JournalLetteringController", module "ledger"): debits and credits of one account
/// and partner that cancel out share a code. The accounting roles of the tenant are checked by the handlers. Send an
/// "Idempotency-Key" header to make retries of the writes safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/letterings")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerLetteringsController(ISender mediator) : ControllerBase
{
    /// <summary>
    /// Lists the letterings, one per code ("account_id" filter).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The letterings.</returns>
    [HttpGet(Name = "general-ledger.letterings.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LetteringDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var letterings = await mediator.Send(new ListLetteringsQuery(LetteringPayload.ReadAccountId(Request.Query)), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(letterings));
    }

    /// <summary>
    /// Letters lines that cancel out.
    /// </summary>
    /// <param name="body">The lines ("journal_line_ids") and the optional date ("lettered_on").</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The code that was assigned.</returns>
    [HttpPost(Name = "general-ledger.letterings.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LetteringResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<LetterJournalLinesCommand> validator, CancellationToken cancellationToken)
    {
        var command = await LetteringPayload.ReadAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result));
    }

    /// <summary>
    /// Removes a lettering.
    /// </summary>
    /// <param name="code">The code (letters A to Z, two or more).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{code:regex(^[[A-Z]]{{2,}}$)}", Name = "general-ledger.letterings.destroy")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(string code, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new UnletterCommand(code), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
