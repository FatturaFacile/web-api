// <copyright file="ArubaFinancialCommunicationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.ArubaEInvoicing;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The financial communications (DTE, DTR, ANN) sent to the Tax Agency through Aruba.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/aruba/financial-communications")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ArubaFinancialCommunicationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = SalesOrdersController.Module;

    /// <summary>Lists the financial communications, newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "aruba.financial-communications.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ArubaFinancialCommunicationDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListArubaFinancialCommunicationsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "aruba.message.financial_listed", "Financial communications retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Sends a financial communication file. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="file">The uploaded file.</param>
    /// <param name="form">The form fields: comunication_type and, optionally, aruba_user_id.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("", Name = "aruba.financial-communications.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<ArubaFinancialCommunicationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> Store(
        [FromForm(Name = "file")] IFormFile? file,
        IFormCollection form,
        [FromServices] IValidator<SubmitArubaFinancialCommunicationCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ArubaPayload.FinancialCommunicationAsync(file, form, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("aruba.message.financial_submitted", "Financial communication sent.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows a financial communication.</summary>
    /// <param name="id">The communication.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "aruba.financial-communications.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ArubaFinancialCommunicationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetArubaFinancialCommunicationQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("aruba.message.financial_loaded", "Financial communication retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Streams the proof of preservation (PDD) of a financial communication.</summary>
    /// <param name="id">The communication.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("{id:guid}/pdd", Name = "aruba.financial-communications.pdd")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Pdd(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetArubaFinancialCommunicationProofQuery(id), cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Reads the state of a financial communication at Aruba; a communication that is settled is returned as it is.</summary>
    /// <param name="id">The communication.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/refresh", Name = "aruba.financial-communications.refresh")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ArubaFinancialCommunicationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Refresh(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RefreshArubaFinancialCommunicationCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("aruba.message.financial_refreshed", "Financial communication refreshed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
