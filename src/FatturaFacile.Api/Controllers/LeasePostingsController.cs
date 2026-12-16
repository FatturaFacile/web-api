// <copyright file="LeasePostingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.LeaseAccounting.Posting;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The period journals of the leases, module "leases".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/leases")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LeasePostingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "leases";

    /// <summary>Posts the periods of a lease that ended by through_date; repeating the call posts nothing.</summary>
    /// <param name="id">The lease.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("contracts/{id:guid}/post-periods", Name = "leases.contracts.post-periods")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LeasePostingDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PostPeriods(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<PostLeasePeriodsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var through = reader.ReadDateOnly(body, "through_date");
        var command = await reader.EnsureTypesAsync(new PostLeasePeriodsCommand(id, through), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("leasesApi.message.periods_posted", "Lease periods posted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Posts the periods of every active lease; a refused lease is reported and does not stop the others.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("postings/run", Name = "leases.postings.run")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LeaseRunResultDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Run([FromBody] JsonElement body, [FromServices] IValidator<RunLeasePostingsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var through = reader.ReadDateOnly(body, "through_date");
        var command = await reader.EnsureTypesAsync(new RunLeasePostingsCommand(through), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("leasesApi.message.run", "Lease posting run completed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
