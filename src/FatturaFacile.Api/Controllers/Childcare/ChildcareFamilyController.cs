// <copyright file="ChildcareFamilyController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Childcare;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers.Childcare;

/// <summary>
/// The family portal: what a guardian sees and does about its own children. The personal token travels in the X-Family-Token
/// header, so that it stays out of addresses and access logs.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/childcare-family")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.ChildcareFamilyPolicy)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class ChildcareFamilyController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string TokenHeader = "X-Family-Token";

    /// <summary>Returns the children of the guardian.</summary>
    /// <param name="token">The personal token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("children", Name = "childcare-family.children")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ChildcareFamilyChildDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Children([FromHeader(Name = TokenHeader)] string? token, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListChildcareFamilyChildrenQuery(token), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("childcare.messages.children_loaded", "Children retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Returns the attendance of a child in a month.</summary>
    /// <param name="id">The child.</param>
    /// <param name="token">The personal token.</param>
    /// <param name="month">The month, yyyy-MM.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("children/{id:guid}/attendance", Name = "childcare-family.attendance")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ChildcareFamilyAttendanceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Attendance(Guid id, [FromHeader(Name = TokenHeader)] string? token, [FromQuery] string? month, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetChildcareFamilyAttendanceQuery(token, id, month), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("childcare.messages.register_loaded", "Register retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Returns the daily report of a child.</summary>
    /// <param name="id">The child.</param>
    /// <param name="token">The personal token.</param>
    /// <param name="date">The day, yyyy-MM-dd.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("children/{id:guid}/daily-report", Name = "childcare-family.daily-report")]
    [ProducesResponseType<ApiResponse<ChildcareDailyReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> DailyReport(Guid id, [FromHeader(Name = TokenHeader)] string? token, [FromQuery] string? date, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetChildcareFamilyDailyReportQuery(token, id, date), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("childcare.messages.daily_report_loaded", "Daily report retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Returns the childcare invoices addressed to the guardian.</summary>
    /// <param name="token">The personal token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("invoices", Name = "childcare-family.invoices")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ChildcareFamilyInvoiceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Invoices([FromHeader(Name = TokenHeader)] string? token, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListChildcareFamilyInvoicesQuery(token), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("childcare.messages.invoices_loaded", "Invoices retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Returns the documents of the children of the guardian.</summary>
    /// <param name="token">The personal token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("documents", Name = "childcare-family.documents")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ChildcareFamilyDocumentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Documents([FromHeader(Name = TokenHeader)] string? token, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListChildcareFamilyDocumentsQuery(token), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("childcare.messages.documents_loaded", "Documents retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads a document of a child of the guardian.</summary>
    /// <param name="id">The document.</param>
    /// <param name="token">The personal token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("documents/{id:guid}/download", Name = "childcare-family.documents.download")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Download(Guid id, [FromHeader(Name = TokenHeader)] string? token, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadChildcareFamilyDocumentQuery(token, id), cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Signs a document of a child with the typed name; a signed document cannot be signed again.</summary>
    /// <param name="id">The document.</param>
    /// <param name="token">The personal token.</param>
    /// <param name="command">The signature.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("documents/{id:guid}/sign", Name = "childcare-family.documents.sign")]
    [ProducesResponseType<ApiResponse<ChildcareFamilySignedDocumentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public Task<IActionResult> Sign(Guid id, [FromHeader(Name = TokenHeader)] string? token, [FromBody] SignChildcareFamilyDocumentCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return SignCoreAsync(command with { Token = token, DocumentId = id }, cancellationToken);
    }

    /// <summary>Returns the messages about the children of the guardian; those of the kindergarten become read.</summary>
    /// <param name="token">The personal token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("messages", Name = "childcare-family.messages")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ChildcareFamilyMessageDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Messages([FromHeader(Name = TokenHeader)] string? token, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListChildcareFamilyMessagesQuery(token), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("childcare.messages.messages_loaded", "Messages retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Sends a message to the kindergarten about a child.</summary>
    /// <param name="token">The personal token.</param>
    /// <param name="command">The message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("messages", Name = "childcare-family.messages.store")]
    [ProducesResponseType<ApiResponse<ChildcareFamilyMessageReceiptDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public Task<IActionResult> StoreMessage([FromHeader(Name = TokenHeader)] string? token, [FromBody] SendChildcareFamilyMessageCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return StoreMessageCoreAsync(command with { Token = token }, cancellationToken);
    }

    private async Task<IActionResult> SignCoreAsync(SignChildcareFamilyDocumentCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("childcare.messages.document_signed", "Document signed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> StoreMessageCoreAsync(SendChildcareFamilyMessageCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("childcare.messages.message_sent", "Message sent", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}
