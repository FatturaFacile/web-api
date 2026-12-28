// <copyright file="CustomsImportBillsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Customs;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Customs.ImportBills;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The import customs bills (Laravel "ImportBillController", module "customs").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/customs/import-bills")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CustomsImportBillsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = CustomsSettingsController.Module;

    /// <summary>Lists the import bills, newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "customs.import-bills.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CustomsImportBillDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCustomsImportBillsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "customs.message.import_bills_listed", "Import customs bills retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Records an import bill. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "customs.import-bills.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsImportBillDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateCustomsImportBillCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CustomsImportBillPayload.BillAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.import_bill_recorded", "Import customs bill recorded.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows an import bill.</summary>
    /// <param name="id">The bill.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "customs.import-bills.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CustomsImportBillDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCustomsImportBillQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.import_bill_loaded", "Import customs bill retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Compares a bill with the invoice of the customs broker.</summary>
    /// <param name="id">The bill.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/reconciliation", Name = "customs.import-bills.reconciliation")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CustomsImportBillReconciliationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Reconciliation(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCustomsImportBillReconciliationQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.import_bill_reconciled", "Reconciliation retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Posts duty and import VAT of a bill; only finance may. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The bill.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/post", Name = "customs.import-bills.post")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsImportBillDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Post(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new PostCustomsImportBillCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.import_bill_posted", "Import customs bill posted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
