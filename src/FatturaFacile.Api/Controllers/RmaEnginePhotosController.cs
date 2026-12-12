// <copyright file="RmaEnginePhotosController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.RmaEngine;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.RmaEngine.Photos;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The evidence photos of the returns: upload (customer or warehouse) and download.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(RmaEngineModule.Route)]
[RequireTenantContext]
public sealed class RmaEnginePhotosController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Uploads evidence photos; the returned metadata goes on the return lines or the inspection.
    /// </summary>
    /// <param name="photos">The image files (at most 10).</param>
    /// <param name="kind">Who took the photos ("customer" by default, or "warehouse").</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The metadata of the stored photos.</returns>
    [HttpPost("photos", Name = "rma_engine.photos.store")]
    [ModuleAccess(RmaEngineModule.Code, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [Produces("application/json")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RmaStoredPhotoDto>>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> Store([FromForm(Name = "photos")] IFormFileCollection? photos, [FromForm(Name = "kind")] string? kind, CancellationToken cancellationToken)
    {
        var uploads = new List<RmaPhotoUpload>();
        foreach (var file in photos ?? new FormFileCollection())
        {
            var length = (int)Math.Min(file.Length, (RmaPhotoUpload.MaxKilobytes * 1024L) + 1L);
            var buffer = new byte[length];
            var stream = file.OpenReadStream();
            await using (stream.ConfigureAwait(false))
            {
                await stream.ReadExactlyAsync(buffer, cancellationToken).ConfigureAwait(false);
            }

            uploads.Add(new RmaPhotoUpload(file.FileName, file.ContentType, buffer));
        }

        var command = new StoreRmaPhotosCommand { Photos = uploads, Kind = kind is null ? default : new Optional<string?>(kind) };
        var stored = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rma_engine.messages.photos_stored", "The photos were stored.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(stored, message));
    }

    /// <summary>
    /// Downloads a stored photo by its path.
    /// </summary>
    /// <param name="path">The storage path the upload returned.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The image.</returns>
    [HttpGet("photos", Name = "rma_engine.photos.show")]
    [ModuleAccess(RmaEngineModule.Code)]
    [Produces("image/jpeg", "image/png", "image/gif", "image/webp", "application/json")]
    [ProducesResponseType<byte[]>(StatusCodes.Status200OK, "image/jpeg")]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Show([FromQuery] string? path, CancellationToken cancellationToken)
    {
        var photo = await mediator.Send(new GetRmaPhotoQuery(path), cancellationToken).ConfigureAwait(false);
        return File(photo.Content.ToArray(), photo.ContentType);
    }
}
