// <copyright file="PublicCareersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.HumanResources;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.HumanResources.Recruiting;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>The public careers page of a company: no sign-in, the careers slug selects the company and no candidate data are returned.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/public/careers")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.CareersPolicy)]
public sealed class PublicCareersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int JobsPerPage = 15;

    /// <summary>Shows the careers page: company name, introduction, privacy notice and the languages available. A slug that matches no enabled page answers 404.</summary>
    /// <param name="careersSlug">The careers slug of the company.</param>
    /// <param name="locale">The language of the texts: it-CH, de-CH, fr-CH, it-IT or en; another value is ignored.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    [HttpGet("{careersSlug}", Name = "public.careers.show")]
    [ProducesResponseType<ApiResponse<CareersPageDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Show(string? careersSlug, [FromQuery] string? locale, CancellationToken cancellationToken)
    {
        var page = await mediator.Send(new GetCareersPageQuery(careersSlug, locale), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.careers_page", "Careers page", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(page, message));
    }

    /// <summary>Lists the published jobs of the company, latest published first. Query: "locale", "department_id", "employment_type", "location_site", "search", "per_page", "page".</summary>
    /// <param name="careersSlug">The careers slug of the company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The jobs.</returns>
    [HttpGet("{careersSlug}/jobs", Name = "public.careers.jobs")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PublicJobDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Jobs(string careersSlug, CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var result = await mediator.Send(
            new ListPublicJobsQuery(careersSlug, query.ReadText("locale"), query.ReadGuid("department_id"), query.ReadText("employment_type"), query.ReadText("location_site"), query.ReadText("search"), GridRequestReader.Read(Request.Query, JobsPerPage)),
            cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("hr.message.careers_jobs", "Published jobs", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Shows one published job in the language asked for. A job that is not published answers 404.</summary>
    /// <param name="careersSlug">The careers slug of the company.</param>
    /// <param name="id">The job opening.</param>
    /// <param name="locale">The language of the texts: it-CH, de-CH, fr-CH, it-IT or en; another value is ignored.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The job.</returns>
    [HttpGet("{careersSlug}/jobs/{id:guid}", Name = "public.careers.job")]
    [ProducesResponseType<ApiResponse<PublicJobDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Job(string careersSlug, Guid id, [FromQuery] string? locale, CancellationToken cancellationToken)
    {
        var job = await mediator.Send(new GetPublicJobQuery(careersSlug, id, locale), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.careers_job", "Published job", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(job, message));
    }

    /// <summary>
    /// Applies to a published job (multipart form): first_name, last_name, email, phone, cover_letter, locale, consent_accepted, consent_text_version
    /// (the current one of the careers page), the CV (pdf, doc or docx, at most 5 MB) as "cv", and the honeypot "website", which stays empty.
    /// </summary>
    /// <param name="careersSlug">The careers slug of the company.</param>
    /// <param name="id">The job opening.</param>
    /// <param name="cv">The CV.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reference of the application and the confirmation.</returns>
    [HttpPost("{careersSlug}/jobs/{id:guid}/apply", Name = "public.careers.apply")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<ApplicationReceivedDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "The route is anonymous and carries no session; the careers rate limit and the honeypot field protect it.")]
    public async Task<IActionResult> Apply(string careersSlug, Guid id, [FromForm(Name = "cv")] IFormFile? cv, [FromServices] IValidator<ApplyToJobCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrCareersPayload.ApplyAsync(careersSlug, id, cv, Request.Form, validator, cancellationToken).ConfigureAwait(false);
        var received = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.careers_application_received", "Application received", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(received, message));
    }

    /// <summary>The JSON feed of the published jobs for job boards and aggregators. Query: "locale" (every published language when left out).</summary>
    /// <param name="careersSlug">The careers slug of the company.</param>
    /// <param name="locale">The language of the texts.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The feed.</returns>
    [HttpGet("{careersSlug}/feed.json", Name = "public.careers.feed-json")]
    [ProducesResponseType<JobFeedDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> FeedJson(string careersSlug, [FromQuery] string? locale, CancellationToken cancellationToken) =>
        Ok(await mediator.Send(new GetJobFeedQuery(careersSlug, locale), cancellationToken).ConfigureAwait(false));

    /// <summary>The RSS 2.0 feed of the published jobs. Query: "locale" (every published language when left out).</summary>
    /// <param name="careersSlug">The careers slug of the company.</param>
    /// <param name="locale">The language of the texts.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The feed.</returns>
    [HttpGet("{careersSlug}/feed.rss", Name = "public.careers.feed-rss")]
    [Produces("application/rss+xml")]
    [ProducesResponseType<string>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> FeedRss(string careersSlug, [FromQuery] string? locale, CancellationToken cancellationToken) =>
        Content(await mediator.Send(new GetJobFeedRssQuery(careersSlug, locale), cancellationToken).ConfigureAwait(false), "application/rss+xml; charset=UTF-8");
}
