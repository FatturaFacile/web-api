// <copyright file="ItalianVatProRataController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ItalianVat;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ItalianVat.Deduction;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The pro-rata of deduction of a year. Send an "Idempotency-Key" header to make retries safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ItalianVatModule.Route + "/pro-rata/{year:int:range(1,9999)}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ItalianVatProRataController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Reads the recorded rate and the percentage in force.</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The pro-rata.</returns>
    [HttpGet("", Name = "italian-vat.pro-rata.show")]
    [ModuleAccess(ItalianVatModule.Code)]
    [ProducesResponseType<ApiResponse<ItalianVatProRataDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Show(int year, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetItalianVatProRataQuery(year), cancellationToken).ConfigureAwait(false)));

    /// <summary>Records the operations of a year and computes the pro-rata.</summary>
    /// <param name="year">The year.</param>
    /// <param name="body">The operations.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rate.</returns>
    [HttpPut("", Name = "italian-vat.pro-rata.save")]
    [ModuleAccess(ItalianVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ItalianVatProRataRateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Save(int year, [FromBody] JsonElement body, [FromServices] IValidator<SaveItalianVatProRataCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ItalianVatDeclarationPayloads.ReadProRataAsync(year, body, validator, cancellationToken).ConfigureAwait(false);
        var rate = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("italian_vat.messages.pro_rata_saved", "Pro-rata saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rate, message));
    }
}
