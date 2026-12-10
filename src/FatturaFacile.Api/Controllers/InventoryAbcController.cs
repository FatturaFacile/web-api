// <copyright file="InventoryAbcController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Abc;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// ABC (Pareto) classification of the stock items of the active tenant (Laravel "AbcClassificationController", "AbcRunController"
/// and "AbcOverrideController", module "inventory"): the classification preview, the persisted runs and the manual overrides.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryAbcController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>
    /// Previews the ABC classification of the active items without saving anything.
    /// </summary>
    /// <param name="body">The period and the class shares.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The classified items.</returns>
    [HttpPost("abc-classification/run", Name = "inventory.abc-classification.run")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AbcRow>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Classify([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ClassifyAbcCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(AbcPayload.Classify(body ?? default, reader), validator, cancellationToken).ConfigureAwait(false);
        var rows = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.abc.classified", "ABC classification computed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows, message));
    }

    /// <summary>
    /// Lists the manual ABC overrides, newest first.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The overrides.</returns>
    [HttpGet("abc-overrides", Name = "inventory.abc-overrides.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AbcOverrideDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Overrides(CancellationToken cancellationToken)
    {
        var (item, requested) = InventoryQuery.Uuid(Request.Query, "stock_item_id");
        var overrides = await mediator.Send(new ListAbcOverridesQuery(item, requested), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.abc.overrides_listed", "ABC overrides retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(overrides, message));
    }

    /// <summary>
    /// Pins the ABC class of one item. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The item, the class and the reason.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The override.</returns>
    [HttpPost("abc-overrides", Name = "inventory.abc-overrides.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AbcOverrideDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreOverride([FromBody] JsonElement body, [FromServices] IValidator<CreateAbcOverrideCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(AbcPayload.Override(body, reader), validator, cancellationToken).ConfigureAwait(false);
        var created = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.abc.override_created", "ABC override saved successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(created, message));
    }

    /// <summary>
    /// Lists the ABC runs, newest first.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The runs, without their items.</returns>
    [HttpGet("abc-runs", Name = "inventory.abc-runs.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AbcRunDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Runs(CancellationToken cancellationToken)
    {
        var (warehouse, requested) = InventoryQuery.Uuid(Request.Query, "warehouse_id");
        var runs = await mediator.Send(new ListAbcRunsQuery(warehouse, requested), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.abc.runs_listed", "ABC runs retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(runs, message));
    }

    /// <summary>
    /// Runs and saves an ABC classification, optionally applying the classes to the items. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="body">The period, the class shares, the warehouse and the apply flag.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run with its items.</returns>
    [HttpPost("abc-runs", Name = "inventory.abc-runs.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AbcRunDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreRun([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<CreateAbcRunCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(AbcPayload.Run(body ?? default, reader), validator, cancellationToken).ConfigureAwait(false);
        var run = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.abc.run_created", "ABC run completed successfully", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("inventory.abc-runs.show", new { id = run.Id, version = "1" }, ApiResponse.Success(run, message));
    }

    /// <summary>
    /// Gets an ABC run with its items.
    /// </summary>
    /// <param name="id">The run to show.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run.</returns>
    [HttpGet("abc-runs/{id:guid}", Name = "inventory.abc-runs.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<AbcRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ShowRun(Guid id, CancellationToken cancellationToken)
    {
        var run = await mediator.Send(new GetAbcRunQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.abc.run_retrieved", "ABC run retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(run, message));
    }
}
