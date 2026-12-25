// <copyright file="WithholdingRecipientCertificatesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.WithholdingRecipients;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.WithholdingRecipients;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The reduced-withholding declarations of the agents (Laravel "CertificateController", module "withholding_recipients").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/withholding-recipients")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WithholdingRecipientCertificatesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "withholding_recipients";

    /// <summary>Lists the reduced-withholding declarations of an agent.</summary>
    /// <param name="id">The recipient.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("recipients/{id:guid}/certificates", Name = "withholding-recipients.certificates.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RecipientCertificateDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Index(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRecipientCertificatesQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("listed", "List loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records the annual 20% declaration of an agent. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The recipient.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("recipients/{id:guid}/certificates", Name = "withholding-recipients.certificates.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RecipientCertificateDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveRecipientCertificateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WithholdingRecipientPayload.CertificateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("saved", "Data saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Deletes a declaration.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("certificates/{id:guid}", Name = "withholding-recipients.certificates.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteRecipientCertificateCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("deleted", "Item deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("withholdingRecipients.message." + key, fallback, cancellationToken);
}
