// <copyright file="LedgerScheduledJournalsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The run of the scheduled journals (Laravel "RecurringJournalController@runScheduled", module "ledger"): the recurring runs and the
/// automatic reversals that are due. It needs the write level of the module. Send an "Idempotency-Key" header to make retries safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/scheduled-journals")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerScheduledJournalsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Posts every recurring run due on or before "as_of" and every automatic reversal due by then; the items that cannot be posted
    /// are listed as failed and the others go on.
    /// </summary>
    /// <param name="body">The optional body with the "as_of" date (default today in the tenant time zone).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result of the run.</returns>
    [HttpPost("run", Name = "general-ledger.scheduled-journals.run")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ScheduledJournalsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Run([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, CancellationToken cancellationToken)
    {
        var command = new RunScheduledJournalsCommand { AsOf = LedgerAsOfPayload.Read(JsonBody.OrEmpty(body)) };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.scheduled_journals_processed", "Scheduled journals processed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
