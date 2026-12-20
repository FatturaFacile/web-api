// <copyright file="PayrollWageTypesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.PayrollManagement;
using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The wage types of the payroll: the catalog of the codes of the payslip lines with the insurances and taxes they are subject to.
/// The standard catalog is created by the payroll setup; its entries cannot be deleted or recoded.
/// Reading needs "payroll.read" and changing needs "payroll.write". Send an "Idempotency-Key" header to make the retries of a write safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/payroll/wage-types")]
[Produces("application/json")]
public sealed class PayrollWageTypesController(ISender mediator, ResourceMessages messages) : PayrollResponseController(messages)
{
    private const string Module = "payroll";

    /// <summary>Lists the wage types (the grid parameters sort, filter and page the list).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "payroll.wage-types.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PayrollWageTypeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        await ListedAsync(await mediator.Send(new ListWageTypesQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Creates a wage type.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "payroll.wage-types.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PayrollWageTypeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveWageTypeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PayrollWageTypePayload.WageTypeAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes a wage type.</summary>
    /// <param name="id">The wage type.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}", Name = "payroll.wage-types.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PayrollWageTypeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveWageTypeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PayrollWageTypePayload.WageTypeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes a wage type that is not part of the standard catalog.</summary>
    /// <param name="id">The wage type.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}", Name = "payroll.wage-types.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteWageTypeCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
