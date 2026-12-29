// <copyright file="CertifiedMailTemplatesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CertifiedMail;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.CertifiedMail;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The reply templates of the certified mail: the system ones and those of the company.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/certified-mail/reply-templates")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CertifiedMailTemplatesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "certified_mail";

    /// <summary>Lists the reply templates.</summary>
    /// <param name="jurisdiction">IT or CH.</param>
    /// <param name="locale">it, de, fr or en.</param>
    /// <param name="category">The act category.</param>
    /// <param name="includeInactive">Any value also lists the templates switched off.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet(Name = "certified-mail.templates.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ReplyTemplateDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(
        [FromQuery] string? jurisdiction,
        [FromQuery] string? locale,
        [FromQuery] string? category,
        [FromQuery(Name = "include_inactive")] string? includeInactive,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator
            .Send(new ListReplyTemplatesQuery(jurisdiction, locale, category, includeInactive is not null), cancellationToken)
            .ConfigureAwait(false)));

    /// <summary>Adds a reply template of the company.</summary>
    /// <param name="body">The template.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost(Name = "certified-mail.templates.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ReplyTemplateDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<SaveReplyTemplateCommand> validator,
        CancellationToken cancellationToken)
    {
        var result = await SaveAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, await SavedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Changes a reply template of the company.</summary>
    /// <param name="id">The template.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("{id:guid}", Name = "certified-mail.templates.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ReplyTemplateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<SaveReplyTemplateCommand> validator,
        CancellationToken cancellationToken)
    {
        var result = await SaveAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await SavedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Removes a reply template of the company.</summary>
    /// <param name="id">The template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpDelete("{id:guid}", Name = "certified-mail.templates.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteReplyTemplateCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("certifiedMail.server.templateDeleted", "The reply template was removed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    /// <summary>Fills a template in with the data of a message.</summary>
    /// <param name="id">The template.</param>
    /// <param name="body">message_id.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The subject and the body.</returns>
    [HttpPost("{id:guid}/render", Name = "certified-mail.templates.render")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RenderedTemplateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Render(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<RenderReplyTemplateQuery> validator,
        CancellationToken cancellationToken)
    {
        var query = await CertifiedMailPayload.RenderAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(await mediator.Send(query, cancellationToken).ConfigureAwait(false)));
    }

    private async Task<ReplyTemplateDto> SaveAsync(Guid? id, JsonElement? body, IValidator<SaveReplyTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CertifiedMailPayload.TemplateAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        return await mediator.Send(command, cancellationToken).ConfigureAwait(false);
    }

    private Task<string> SavedAsync(CancellationToken cancellationToken) =>
        messages.TranslateAsync("certifiedMail.server.templateSaved", "The reply template was saved.", cancellationToken);
}
