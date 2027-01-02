// <copyright file="PublicSurveysController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.CustomerSatisfaction;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.CustomerSatisfaction;
using FatturaFacile.Application.Reports.Links;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The anonymous survey pages: the token of the invitation is the only credential.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/public/surveys")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.SurveyPublicPolicy)]
public sealed class PublicSurveysController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int MaximumUploadBytes = 12 * 1024 * 1024;

    private const string CsrfJustification = "The route is anonymous and carries no session; the secret token and the survey rate limit protect it.";

    /// <summary>The survey behind a link.</summary>
    /// <param name="token">The token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("{token}", Name = "public.surveys.show")]
    [ProducesResponseType<ApiResponse<PublicSurveyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    public async Task<IActionResult> Show(string token, CancellationToken cancellationToken)
    {
        var survey = await mediator.Send(new GetPublicSurveyQuery(token), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Record retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(survey, message));
    }

    /// <summary>The one-click link of an e-mail: records the score and opens the landing page.</summary>
    /// <param name="token">The token.</param>
    /// <param name="score">The score.</param>
    /// <param name="options">The survey settings.</param>
    /// <param name="links">The address of the application.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A redirect, or the answer when JSON is asked for.</returns>
    [HttpGet("{token}/rate/{score:int}", Name = "public.surveys.rate")]
    [ProducesResponseType(StatusCodes.Status302Found)]
    [ProducesResponseType<ApiResponse<SurveyResponseDto>>(StatusCodes.Status200OK)]
    public Task<IActionResult> Rate(
        string token,
        int score,
        [FromServices] IOptions<CustomerSatisfactionOptions> options,
        [FromServices] IOptions<ReportLinkOptions> links,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(links);
        var address = options.Value.LandingUrl ?? (links.Value.FrontendUrl.TrimEnd('/') + "/survey");
        return RateAsync(token, score, address.TrimEnd('/') + "/" + Uri.EscapeDataString(token), cancellationToken);
    }

    /// <summary>The score chosen on the landing page.</summary>
    /// <param name="token">The token.</param>
    /// <param name="body">The score.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    [HttpPost("{token}/respond", Name = "public.surveys.respond")]
    [ProducesResponseType<ApiResponse<SurveyResponseDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse<SurveyResponseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = CsrfJustification)]
    public Task<IActionResult> Respond(string token, [FromBody] PublicSurveyScoreRequest body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        var submittedVia = string.Equals(body.SubmittedVia, "whatsapp_reply", StringComparison.Ordinal) ? "whatsapp_reply" : "landing_page";
        return ScoreAsync(token, body.Score, submittedVia, cancellationToken);
    }

    /// <summary>The score of a WhatsApp reply.</summary>
    /// <param name="token">The token.</param>
    /// <param name="body">The score.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    [HttpPost("{token}/whatsapp-reply", Name = "public.surveys.whatsapp-reply")]
    [ProducesResponseType<ApiResponse<SurveyResponseDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse<SurveyResponseDto>>(StatusCodes.Status200OK)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = CsrfJustification)]
    public Task<IActionResult> WhatsappReply(string token, [FromBody] PublicSurveyScoreRequest body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return ScoreAsync(token, body.Score, "whatsapp_reply", cancellationToken);
    }

    /// <summary>The comment or voice note after the score.</summary>
    /// <param name="token">The token.</param>
    /// <param name="voice">The voice note.</param>
    /// <param name="commentText">The comment.</param>
    /// <param name="voiceDurationSeconds">The length of the voice note.</param>
    /// <param name="voiceTranscript">The transcript of the browser.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer.</returns>
    [HttpPost("{token}/feedback", Name = "public.surveys.feedback")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaximumUploadBytes)]
    [ProducesResponseType<ApiResponse<SurveyResponseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = CsrfJustification)]
    [SuppressMessage("Security", "S5693:Limit the content length of HTTP requests", Justification = "Voice notes of up to 10 MiB are accepted; the request stays limited just above that.")]
    public async Task<IActionResult> Feedback(
        string token,
        IFormFile? voice,
        [FromForm(Name = "comment_text")] string? commentText,
        [FromForm(Name = "voice_duration_seconds")] int? voiceDurationSeconds,
        [FromForm(Name = "voice_transcript")] string? voiceTranscript,
        CancellationToken cancellationToken)
    {
        var command = new RecordSurveyFeedbackCommand
        {
            Token = token,
            CommentText = commentText,
            Voice = voice is null ? null : (ReadOnlyMemory<byte>?)await ReadAsync(voice, cancellationToken).ConfigureAwait(false),
            VoiceContentType = voice?.ContentType,
            VoiceDurationSeconds = voiceDurationSeconds,
            VoiceTranscript = voiceTranscript,
        };
        var response = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("feedback_recorded", "Thank you for your comment.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(response, message));
    }

    /// <summary>Stops the surveys from the link of a message.</summary>
    /// <param name="token">The token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The confirmation.</returns>
    [HttpGet("{token}/opt-out", Name = "public.surveys.opt-out")]
    [ProducesResponseType<ApiResponse<bool>>(StatusCodes.Status200OK)]
    public Task<IActionResult> OptOut(string token, CancellationToken cancellationToken) => StopAsync(token, cancellationToken);

    /// <summary>Stops the surveys from the landing page.</summary>
    /// <param name="token">The token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The confirmation.</returns>
    [HttpPost("{token}/opt-out", Name = "public.surveys.opt-out.post")]
    [ProducesResponseType<ApiResponse<bool>>(StatusCodes.Status200OK)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = CsrfJustification)]
    public Task<IActionResult> ConfirmOptOut(string token, CancellationToken cancellationToken) => StopAsync(token, cancellationToken);

    private static async Task<byte[]> ReadAsync(IFormFile file, CancellationToken cancellationToken)
    {
        await using var buffer = new MemoryStream();
        await file.CopyToAsync(buffer, cancellationToken).ConfigureAwait(false);
        return buffer.ToArray();
    }

    [SuppressMessage("Security", "SCS0027:Potential Open Redirect vulnerability", Justification = "The address is the configured application URL; the token is only an escaped path segment of it.")]
    private async Task<IActionResult> RateAsync(string token, int score, string landing, CancellationToken cancellationToken)
    {
        var expectsJson = Request.Headers.Accept.Any(value => value?.Contains("application/json", StringComparison.OrdinalIgnoreCase) == true);
        try
        {
            var result = await RecordAsync(token, score, "one_click_link", cancellationToken).ConfigureAwait(false);
            if (!expectsJson)
            {
                return Redirect(landing);
            }

            var message = await MessageAsync("score_recorded", "Thank you, your score was recorded.", cancellationToken).ConfigureAwait(false);
            return Ok(ApiResponse.Success(result.Response, message));
        }
        catch (DomainException exception) when (!expectsJson)
        {
            return Redirect(landing + "?error=" + Uri.EscapeDataString(exception.Code));
        }
    }

    private Task<SurveyScoreResult> RecordAsync(string token, int? score, string submittedVia, CancellationToken cancellationToken) =>
        mediator.Send(
            new RecordSurveyScoreCommand(token, score, submittedVia, HttpContext.Connection.RemoteIpAddress?.ToString(), Request.Headers.UserAgent.ToString()),
            cancellationToken);

    private async Task<IActionResult> ScoreAsync(string token, int? score, string submittedVia, CancellationToken cancellationToken)
    {
        var result = await RecordAsync(token, score, submittedVia, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("score_recorded", "Thank you, your score was recorded.", cancellationToken).ConfigureAwait(false);
        return result.Created
            ? StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result.Response, message))
            : Ok(ApiResponse.Success(result.Response, message));
    }

    private async Task<IActionResult> StopAsync(string token, CancellationToken cancellationToken)
    {
        var stopped = await mediator.Send(new OptOutSurveyCommand(token), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("opted_out", "You will not receive further surveys.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(stopped, message));
    }

    private Task<string> MessageAsync(string key, string english, CancellationToken cancellationToken) =>
        messages.TranslateAsync("customer_satisfaction.messages." + key, english, cancellationToken);
}
