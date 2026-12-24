// <copyright file="TaxEngineOssReturnsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.TaxEngine;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.TaxEngine;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The quarterly OSS / IOSS returns (module "tax_engine").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/tax-engine/oss-returns")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TaxEngineOssReturnsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = TaxEngineDeterminationController.Module;

    /// <summary>Lists the returns, newest quarter first.</summary>
    /// <param name="regimeType">Only this scheme.</param>
    /// <param name="year">Only this year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The returns.</returns>
    [HttpGet("", Name = "tax-engine.oss-returns.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<OssReturnDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index([FromQuery(Name = "regime_type")] string? regimeType, [FromQuery] int? year, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListOssReturnsQuery(GridRequestReader.Read(Request.Query), regimeType, year), cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "tax_engine.message.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Compiles the return of a quarter from the ledger. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The compiled return.</returns>
    [HttpPost("compile", Name = "tax-engine.oss-returns.compile")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OssReturnDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Compile([FromBody] JsonElement body, [FromServices] IValidator<CompileOssReturnCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TaxEnginePayload.CompileAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("tax_engine.message.return_compiled", "The return was compiled.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows a return with its lines by Member State of consumption.</summary>
    /// <param name="id">The return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored return.</returns>
    [HttpGet("{id:guid}", Name = "tax-engine.oss-returns.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<OssReturnDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetOssReturnQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("tax_engine.message.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Exports a compiled return as schema-validated XML. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpPost("{id:guid}/export-xml", Name = "tax-engine.oss-returns.export-xml")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OssXmlExportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ExportXml(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ExportOssReturnXmlCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("tax_engine.message.xml_exported", "The XML file was exported.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads the exported XML of a return; its SHA-256 digest is in the "X-Checksum-Sha256" header.</summary>
    /// <param name="id">The return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The XML file.</returns>
    [HttpGet("{id:guid}/xml", Name = "tax-engine.oss-returns.xml")]
    [ModuleAccess(Module)]
    [Produces("application/xml", "application/problem+json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DownloadXml(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetOssReturnXmlQuery(id), cancellationToken).ConfigureAwait(false);
        Response.Headers["X-Checksum-Sha256"] = result.Sha256Checksum;
        return File(Encoding.UTF8.GetBytes(result.Content), "application/xml; charset=utf-8", result.FileName);
    }

    /// <summary>Records that the exported return was filed on the portal. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The filed return.</returns>
    [HttpPost("{id:guid}/submit", Name = "tax-engine.oss-returns.submit")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OssReturnDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Submit(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SubmitOssReturnCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("tax_engine.message.return_submitted", "The return was marked as submitted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
