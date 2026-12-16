// <copyright file="LeaseContractsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.LeaseAccounting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.LeaseAccounting.Contracts;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>The lease contracts of the lessee: terms, measurement, remeasurement and schedule, module "leases".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/leases/contracts")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LeaseContractsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "leases";

    /// <summary>Lists the leases, newest first, filtered by status, asset_class, currency, exemption and search.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "leases.contracts.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LeaseContractDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = Request.Query;
        var filter = new LeaseListFilter(query["status"], query["asset_class"], query["currency"], query["exemption"], query["search"]);
        var result = await mediator.Send(new ListLeasesQuery(GridRequestReader.Read(query), filter), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("leasesApi.message.contracts", "Leases", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Drafts a lease. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "leases.contracts.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LeaseContractDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateLeaseCommand> validator, CancellationToken cancellationToken)
    {
        var command = await LeasePayload.CreateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("leasesApi.message.contract_saved", "Lease saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Gets a lease with its schedule versions.</summary>
    /// <param name="id">The lease.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "leases.contracts.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<LeaseContractDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetLeaseQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("leasesApi.message.contract", "Lease", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes the terms of a draft lease.</summary>
    /// <param name="id">The lease.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}", Name = "leases.contracts.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LeaseContractDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateLeaseCommand> validator, CancellationToken cancellationToken)
    {
        var command = await LeasePayload.UpdateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("leasesApi.message.contract_saved", "Lease saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a draft lease (soft delete).</summary>
    /// <param name="id">The lease.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}", Name = "leases.contracts.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteLeaseCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>The measurement a draft would get on activation, without saving anything.</summary>
    /// <param name="id">The lease.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/preview", Name = "leases.contracts.preview")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<LeasePreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new PreviewLeaseQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("leasesApi.message.preview", "Lease measurement", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Activates a draft: measures it and posts the recognition journal unless "post_recognition" is false.</summary>
    /// <param name="id">The lease.</param>
    /// <param name="body">The optional body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    /// <exception cref="RequestValidationException">The flag is not a boolean.</exception>
    [HttpPost("{id:guid}/activate", Name = "leases.contracts.activate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LeaseContractDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Activate(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var post = reader.ReadBoolean(body ?? default, "post_recognition");
        if (reader.TypeErrors.Count > 0)
        {
            throw new RequestValidationException(reader.TypeErrors.ToDictionary(e => e.Key, e => e.Value, StringComparer.Ordinal));
        }

        var result = await mediator.Send(new ActivateLeaseCommand(id, post), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("leasesApi.message.activated", "Lease activated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Measures an active lease again from a period start on.</summary>
    /// <param name="id">The lease.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/remeasure", Name = "leases.contracts.remeasure")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LeaseVersionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Remeasure(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RemeasureLeaseCommand> validator, CancellationToken cancellationToken)
    {
        var command = await LeasePayload.RemeasureAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("leasesApi.message.remeasured", "Lease remeasured", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Cancels a draft lease with a reason.</summary>
    /// <param name="id">The lease.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/cancel", Name = "leases.contracts.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LeaseContractDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CancelLeaseCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(new CancelLeaseCommand(id, reader.ReadString(body, "reason")), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("leasesApi.message.cancelled", "Lease cancelled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The schedule in force, or with "version_number" the rows that version produced.</summary>
    /// <param name="id">The lease.</param>
    /// <param name="versionNumber">The version whose rows are wanted.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/schedule", Name = "leases.contracts.schedule")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LeaseLineDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Schedule(Guid id, [FromQuery(Name = "version_number")] string? versionNumber, CancellationToken cancellationToken)
    {
        int? number = string.IsNullOrWhiteSpace(versionNumber) ? null : ParseVersion(versionNumber);
        var result = await mediator.Send(new GetLeaseScheduleQuery(id, number), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("leasesApi.message.schedule", "Lease schedule", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The measurements of a lease, oldest first.</summary>
    /// <param name="id">The lease.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/versions", Name = "leases.contracts.versions")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LeaseVersionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Versions(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListLeaseVersionsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("leasesApi.message.versions", "Lease schedule versions", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private static int ParseVersion(string text) =>
        int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) ? number : 0;
}
