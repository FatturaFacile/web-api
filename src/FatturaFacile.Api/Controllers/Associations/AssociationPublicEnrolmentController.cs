// <copyright file="AssociationPublicEnrolmentController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Associations.Enrolment;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The public side of online enrolment: the token of the link selects the company.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/association-public/enrolment/{token}")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.AssociationPublicPolicy)]
public sealed class AssociationPublicEnrolmentController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int MaximumBodyBytes = 50 * 1024 * 1024;

    /// <summary>Shows a public enrolment form.</summary>
    /// <param name="token">The public token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The form.</returns>
    [HttpGet("", Name = "associations.public.show")]
    [ProducesResponseType<ApiResponse<PublicEnrolmentFormDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Show(string token, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPublicEnrolmentFormQuery(token), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.form_loaded", "Form retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Submits an enrolment form (multipart).</summary>
    /// <param name="token">The public token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the tracking code.</returns>
    [HttpPost("", Name = "associations.public.submit")]
    [EnableRateLimiting(RateLimitingSettings.AssociationEnrolmentPolicy)]
    [SuppressMessage("Security Hotspot", "S5693:Allowing requests with excessive content length is security-sensitive", Justification = "An application carries several documents; each file is checked against the configured limit.")]
    [RequestSizeLimit(MaximumBodyBytes)]
    [ProducesResponseType<ApiResponse<SubmitEnrolmentResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = "Anonymous public form without cookies.")]
    public async Task<IActionResult> Submit(string token, CancellationToken cancellationToken)
    {
        var form = Request.HasFormContentType
            ? await Request.ReadFormAsync(cancellationToken).ConfigureAwait(false)
            : FormCollection.Empty;
        var command = await EnrolmentMultipartReader.ReadAsync(token, form, HttpContext.Connection.RemoteIpAddress?.ToString(), cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.application_received", "Application received", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Reads the state of an application with its tracking code.</summary>
    /// <param name="token">The public token.</param>
    /// <param name="trackingCode">The tracking code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The state.</returns>
    [HttpGet("applications/{trackingCode}", Name = "associations.public.track")]
    [ProducesResponseType<ApiResponse<EnrolmentTrackingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Track(string token, string trackingCode, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new TrackEnrolmentApplicationQuery(token, trackingCode), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.application_loaded", "Application retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads a template of a form.</summary>
    /// <param name="token">The public token.</param>
    /// <param name="documentId">The document identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("documents/{documentId:guid}", Name = "associations.public.documents")]
    [Produces("application/octet-stream")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Document(string token, Guid documentId, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadEnrolmentDocumentQuery(token, documentId), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
