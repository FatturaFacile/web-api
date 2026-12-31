// <copyright file="PrintLogosController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Middleware;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The logos of the company for its letterhead profiles, module "print_designer". This is an addition to the Laravel contract, which had no upload: a
/// logo is uploaded here and its "path" is stored in the logo_asset_path or secondary_logo_path of a letterhead profile.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/print-templates/letterhead-profiles/logos")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PrintLogosController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = PrintTemplatesController.Module;

    /// <summary>Lists the logos of the company, the newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The logos.</returns>
    [HttpGet(Name = "print-templates.logos.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PrintLogoDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPrintLogosQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("printDesigner.message.listed", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Uploads a logo (multipart "file": png, jpg, jpeg, gif or svg, up to 2048 kilobytes).</summary>
    /// <param name="file">The file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the stored logo.</returns>
    [HttpPost(Name = "print-templates.logos.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<PrintLogoDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> Store([FromForm(Name = "file")] IFormFile? file, CancellationToken cancellationToken)
    {
        var command = await ReadAsync(file, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("printDesigner.message.logoUploaded", "Logo uploaded.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Downloads a logo; an SVG is served in a sandbox so that its scripts never run.</summary>
    /// <param name="name">The file name returned by the upload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("{name}", Name = "print-templates.logos.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(string name, CancellationToken cancellationToken)
    {
        var logo = await mediator.Send(new GetPrintLogoQuery(name), cancellationToken).ConfigureAwait(false);
        HttpContext.Items[SecurityHeadersMiddleware.ContentSecurityPolicyItem] = "default-src 'none'; sandbox";
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(logo.Content.ToArray(), logo.ContentType);
    }

    /// <summary>Deletes a logo that no letterhead profile uses (409 logo_in_use otherwise).</summary>
    /// <param name="name">The file name returned by the upload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{name}", Name = "print-templates.logos.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Destroy(string name, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeletePrintLogoCommand(name), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("printDesigner.message.logoDeleted", "Logo deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    private static async Task<UploadPrintLogoCommand> ReadAsync(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null)
        {
            return new UploadPrintLogoCommand(FileName: null, ReadOnlyMemory<byte>.Empty);
        }

        // One byte more than the limit is enough for the validator to refuse an oversized file.
        var buffer = new byte[(int)Math.Min(file.Length, PrintLogoRules.MaxBytes + 1L)];
        var stream = file.OpenReadStream();
        await using (stream.ConfigureAwait(false))
        {
            await stream.ReadExactlyAsync(buffer, cancellationToken).ConfigureAwait(false);
        }

        return new UploadPrintLogoCommand(file.FileName, buffer);
    }
}
