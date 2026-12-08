// <copyright file="SwissVatReturnsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.SwissVat;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SwissVat;
using FatturaFacile.Application.SwissVat.Returns;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The Swiss VAT returns (Laravel "SwissVatReturnController", module "swiss_vat"): the reads need the read level of the module,
/// the calculation, the XML export and validation and the finalization the write level. Send an "Idempotency-Key" header to make
/// retries of the writes safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(SwissVatModule.Route + "/returns")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SwissVatReturnsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the returns, optionally of one "year".
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The returns.</returns>
    [HttpGet("", Name = "swiss-vat.returns.index")]
    [ModuleAccess(SwissVatModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SwissVatDeclarationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var query = new ListSwissVatReturnsQuery(reader.ReadInt("year"));
        reader.ThrowIfInvalid();
        var rows = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows));
    }

    /// <summary>
    /// Calculates (or recalculates) the return of a period.
    /// </summary>
    /// <param name="body">The period, the optional method and basis and the optional lines.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return.</returns>
    [HttpPost("calculate", Name = "swiss-vat.returns.calculate")]
    [ModuleAccess(SwissVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SwissVatDeclarationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Calculate([FromBody] JsonElement body, [FromServices] IValidator<CalculateSwissVatPeriodCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CalculateSwissVatPeriodPayload.Parse(body).ToCommandAsync(validator, cancellationToken).ConfigureAwait(false);
        var swissReturn = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_vat.messages.return_calculated", "Swiss VAT return calculated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(swissReturn, message));
    }

    /// <summary>
    /// Shows a return.
    /// </summary>
    /// <param name="id">The return identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return.</returns>
    [HttpGet("{id:guid}", Name = "swiss-vat.returns.show")]
    [ModuleAccess(SwissVatModule.Code)]
    [ProducesResponseType<ApiResponse<SwissVatDeclarationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetSwissVatReturnQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>
    /// Exports the eCH-0217 XML of a calculated return and stores it.
    /// </summary>
    /// <param name="id">The return identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The export (the file is downloaded with its own endpoint).</returns>
    [HttpPost("{id:guid}/export-xml", Name = "swiss-vat.returns.export-xml")]
    [ModuleAccess(SwissVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SwissVatXmlExportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ExportXml(Guid id, CancellationToken cancellationToken)
    {
        var export = await mediator.Send(new ExportSwissVatXmlCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_vat.messages.xml_exported", "Swiss VAT XML exported successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(export, message));
    }

    /// <summary>
    /// Lists the XML exports of a return.
    /// </summary>
    /// <param name="id">The return identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The exports.</returns>
    [HttpGet("{id:guid}/exports", Name = "swiss-vat.returns.exports")]
    [ModuleAccess(SwissVatModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SwissVatXmlExportDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Exports(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListSwissVatExportsQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>
    /// Finalizes a return, which freezes it.
    /// </summary>
    /// <param name="id">The return identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return.</returns>
    [HttpPost("{id:guid}/finalize", Name = "swiss-vat.returns.finalize")]
    [ModuleAccess(SwissVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SwissVatDeclarationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Finalize(Guid id, CancellationToken cancellationToken)
    {
        var swissReturn = await mediator.Send(new FinalizeSwissVatReturnCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_vat.messages.return_finalized", "Swiss VAT return finalized successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(swissReturn, message));
    }

    /// <summary>
    /// Shows the filing flow of a return.
    /// </summary>
    /// <param name="id">The return identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The flow.</returns>
    [HttpGet("{id:guid}/flow", Name = "swiss-vat.returns.flow")]
    [ModuleAccess(SwissVatModule.Code)]
    [ProducesResponseType<ApiResponse<SwissVatFlowDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Flow(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetSwissVatFlowQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>
    /// Reconciles a return with the VAT accounts of the general ledger.
    /// </summary>
    /// <param name="id">The return identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reconciliation.</returns>
    [HttpGet("{id:guid}/reconciliation", Name = "swiss-vat.returns.reconciliation")]
    [ModuleAccess(SwissVatModule.Code)]
    [ProducesResponseType<ApiResponse<SwissVatReconciliationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Reconciliation(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetSwissVatReconciliationQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>
    /// Validates the eCH-0217 XML of a return against the schema and the quadratura checks.
    /// </summary>
    /// <param name="id">The return identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome of the validation.</returns>
    [HttpPost("{id:guid}/validate", Name = "swiss-vat.returns.validate")]
    [ModuleAccess(SwissVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SuisseTaxValidationResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Validate(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ValidateSwissVatXmlCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result));
    }
}
