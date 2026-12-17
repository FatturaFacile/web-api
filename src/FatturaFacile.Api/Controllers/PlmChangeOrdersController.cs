// <copyright file="PlmChangeOrdersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Plm;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Plm.ChangeOrders;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>The engineering change orders, module "plm".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/plm/change-orders")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PlmChangeOrdersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "plm";

    /// <summary>Lists the change orders, the latest first.</summary>
    /// <param name="status">The status.</param>
    /// <param name="priority">The priority.</param>
    /// <param name="changeType">The changeType.</param>
    /// <param name="search">The search.</param>
    /// <param name="awaitingMe">The awaitingMe.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "plm.change_orders.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ChangeOrderDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery(Name = "status")] string? status, [FromQuery(Name = "priority")] string? priority, [FromQuery(Name = "change_type")] string? changeType, [FromQuery(Name = "search")] string? search, [FromQuery(Name = "awaiting_me")] string? awaitingMe, CancellationToken cancellationToken)
    {
        var query = new ListChangeOrdersQuery(GridRequestReader.Read(Request.Query), status, priority, changeType, search, awaitingMe);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("plmApi.message.change_orders", "Change orders", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a draft change order.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "plm.change_orders.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ChangeOrderDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateChangeOrderCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PlmChangeOrderPayload.CreateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("plmApi.message.change_order_saved", "Change order saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Reads a change order.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "plm.change_orders.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ChangeOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetChangeOrderQuery(id), cancellationToken).ConfigureAwait(false);
        return await ReplyAsync(result, "plmApi.message.change_order", "Change order", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes a draft change order.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}", Name = "plm.change_orders.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ChangeOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateChangeOrderCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PlmChangeOrderPayload.UpdateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await ReplyAsync(result, "plmApi.message.change_order_saved", "Change order saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes a draft change order.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}", Name = "plm.change_orders.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteChangeOrderCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Sends a draft for approval.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/submit", Name = "plm.change_orders.submit")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ChangeOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Submit(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SubmitChangeOrderCommand(id), cancellationToken).ConfigureAwait(false);
        return await ReplyAsync(result, "plmApi.message.change_order_submitted", "Change order submitted", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Approves or rejects as the next approver.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/decide", Name = "plm.change_orders.decide")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ChangeOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Decide(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<DecideChangeOrderCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PlmChangeOrderPayload.DecideAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await ReplyAsync(result, "plmApi.message.change_order_decided", "Decision recorded", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Cancels a change order.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/cancel", Name = "plm.change_orders.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ChangeOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CancelChangeOrderCommand(id), cancellationToken).ConfigureAwait(false);
        return await ReplyAsync(result, "plmApi.message.change_order_cancelled", "Change order cancelled", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Implements an approved change order.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/implement", Name = "plm.change_orders.implement")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ChangeOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Implement(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ImplementChangeOrderCommand(id), cancellationToken).ConfigureAwait(false);
        return await ReplyAsync(result, "plmApi.message.change_order_implemented", "Change order implemented", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Moves an order along the ECR, ECO and ECN workflow.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/advance-stage", Name = "plm.change_orders.advance_stage")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ChangeOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AdvanceStage(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AdvanceChangeOrderStageCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PlmChangeOrderPayload.AdvanceAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await ReplyAsync(result, "plmApi.message.change_order_stage", "Workflow stage updated", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Records the sign-off of a department.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/department-signoff", Name = "plm.change_orders.department_signoff")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ChangeOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DepartmentSignoff(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SignOffDepartmentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PlmChangeOrderPayload.SignOffAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await ReplyAsync(result, "plmApi.message.change_order_signoff", "Sign-off recorded", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Releases the revisions and applies the stock disposition.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/execute-cutover", Name = "plm.change_orders.execute_cutover")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ChangeOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ExecuteCutover(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ExecuteCutoverCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PlmChangeOrderPayload.CutoverAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await ReplyAsync(result, "plmApi.message.change_order_cutover", "Cutover executed", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> ReplyAsync(ChangeOrderDto result, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
