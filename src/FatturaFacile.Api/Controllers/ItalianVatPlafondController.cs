// <copyright file="ItalianVatPlafondController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ItalianVat;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ItalianVat.Plafond;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The plafond of the habitual exporters and the declarations of intent (Laravel "PlafondController", module "italian_vat").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ItalianVatModule.Route + "/plafond")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ItalianVatPlafondController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Plafond of the company as a habitual exporter; nothing is saved or raised.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The assessment.</returns>
    [HttpGet("exporter", Name = "italian-vat.plafond.exporter")]
    [ModuleAccess(ItalianVatModule.Code)]
    [ProducesResponseType<ApiResponse<ItalianVatExporterPlafondDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Exporter(CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var query = new GetItalianVatExporterPlafondQuery(reader.ReadString("mode"), reader.ReadDate("as_of"));
        reader.ThrowIfInvalid();
        return Ok(ApiResponse.Success(await mediator.Send(query, cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Same computation as the read; an exceeded plafond raises the splafonamento alert, once per period.
    /// </summary>
    /// <param name="body">The optional mode and date.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The assessment.</returns>
    [HttpPost("exporter/evaluate", Name = "italian-vat.plafond.exporter.evaluate")]
    [ModuleAccess(ItalianVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ItalianVatExporterPlafondDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Evaluate(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<EvaluateItalianVatExporterPlafondCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ItalianVatPlafondPayloads.ReadEvaluationAsync(body.GetValueOrDefault(), Request.Query, validator, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(await mediator.Send(command, cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Checks a sale without VAT against the declarations of intent of the customer; nothing is consumed.
    /// </summary>
    /// <param name="body">The customer, date and amount.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The assessment.</returns>
    [HttpPost("check", Name = "italian-vat.plafond.check")]
    [ModuleAccess(ItalianVatModule.Code)]
    [ProducesResponseType<ApiResponse<ItalianVatPlafondCheckDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Check([FromBody] JsonElement body, [FromServices] IValidator<CheckItalianVatPlafondQuery> validator, CancellationToken cancellationToken)
    {
        var query = await ItalianVatPlafondPayloads.ReadCheckAsync(body, validator, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(await mediator.Send(query, cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Erosion of the plafond of the declarations received in a year.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The declarations and their totals.</returns>
    [HttpGet("monitor", Name = "italian-vat.plafond.monitor")]
    [ModuleAccess(ItalianVatModule.Code)]
    [ProducesResponseType<ApiResponse<ItalianVatPlafondMonitorDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Monitor(CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var query = new GetItalianVatPlafondMonitorQuery(reader.ReadInt("year"), reader.ReadDate("as_of"));
        reader.ThrowIfInvalid();
        return Ok(ApiResponse.Success(await mediator.Send(query, cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Revokes a declaration of intent.
    /// </summary>
    /// <param name="id">The declaration.</param>
    /// <param name="body">The optional reason.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The revoked declaration.</returns>
    [HttpPost("declarations/{id:guid}/revoke", Name = "italian-vat.plafond.revoke")]
    [ModuleAccess(ItalianVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ItalianVatRevokedDeclarationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Revoke(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<RevokeItalianVatDeclarationCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ItalianVatPlafondPayloads.ReadRevocationAsync(id, body.GetValueOrDefault(), validator, cancellationToken).ConfigureAwait(false);
        var declaration = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("italian_vat.messages.declaration_revoked", "Declaration revoked", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(declaration, message));
    }
}
