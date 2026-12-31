// <copyright file="ProductDangerousGoodsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DangerousGoods;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DangerousGoods;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The dangerous profile and safety data sheet revisions of products.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProductDangerousGoodsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "dangerous_goods";

    /// <summary>Reads the dangerous profile of a product.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("products/{id:guid}/dangerous-profile", Name = "adr.profile.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Profile(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetProductDangerousProfileQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ADR.MSG.loaded", "Record retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Saves the dangerous profile of a product.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPut("products/{id:guid}/dangerous-profile", Name = "adr.profile.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> SaveProfile(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveProductDangerousProfileCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DangerousGoodsPayload.ProfileAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ADR.MSG.profile_saved", "Profile saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the revisions of the sheet.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("products/{id:guid}/sds-revisions", Name = "adr.sds.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Revisions(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListSdsRevisionsQuery(id, DangerousGoodsPayload.Language(Request.Query)), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ADR.MSG.listed", "Records retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Uploads a draft revision (multipart, a PDF of at most 20 MB). Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The product.</param>
    /// <param name="upload">The PDF.</param>
    /// <param name="idempotencyKey">The optional key that makes a retry safe.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The revision.</returns>
    [HttpPost("products/{id:guid}/sds-revisions", Name = "adr.sds.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> UploadRevision(
        Guid id,
        [FromForm(Name = "file")] IFormFile? upload,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        [FromServices] IValidator<UploadSdsRevisionCommand> validator,
        CancellationToken cancellationToken)
    {
        var file = await SafetySheetPayload.ReadFileAsync(upload, cancellationToken).ConfigureAwait(false);
        var form = await Request.ReadFormAsync(cancellationToken).ConfigureAwait(false);
        var command = await DangerousGoodsPayload.RevisionAsync(id, file, form, idempotencyKey, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ADR.MSG.revision_saved", "Revision uploaded.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}
