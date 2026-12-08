// <copyright file="EbillParticipantsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.SwissEbill;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Application.SwissEbill.Participants;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The participant directory of SIX Paynet / PostFinance (Laravel "ParticipantController", module "swiss_ebill"). The
/// customer actions live in <see cref="EbillCustomersController"/>.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/swiss-ebill/participants")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class EbillParticipantsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "swiss_ebill";

    /// <summary>
    /// Looks an identifier up in the participant directory (UID, email, IBAN or participant id).
    /// </summary>
    /// <param name="body">The identifier.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the participant or null; 502 when the gateway fails.</returns>
    [HttpPost("lookup", Name = "swiss-ebill.participants.lookup")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ParticipantRecord>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> Lookup([FromBody] JsonElement body, [FromServices] IValidator<LookupEbillParticipantQuery> validator, CancellationToken cancellationToken)
    {
        var query = await EbillLookupPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        var participant = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var found = participant is not null;
        var message = await messages.TranslateAsync(
            found ? "swiss_ebill.messages.participant_found" : "swiss_ebill.messages.participant_not_found",
            found ? "The participant is enrolled in the eBill directory." : "No participant matches this identifier in the eBill directory.",
            cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(participant, message));
    }
}
