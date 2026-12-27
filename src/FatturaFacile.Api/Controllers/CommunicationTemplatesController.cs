// <copyright file="CommunicationTemplatesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Communication;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Communication;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The message templates of the company, their placeholders and previews.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(CommunicationRoutes.Root + "/templates")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CommunicationTemplatesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the placeholders a template can use.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The placeholders.</returns>
    [HttpGet("placeholders", Name = "communication.templates.placeholders")]
    [ModuleAccess(CommunicationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PlaceholderDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Placeholders(CancellationToken cancellationToken)
    {
        var entries = await mediator.Send(new ListPlaceholdersQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("communication.messages.placeholders_listed", "Placeholders listed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(entries, message));
    }

    /// <summary>Renders a saved or typed template with sample or document values.</summary>
    /// <param name="input">The preview.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rendered subject and body.</returns>
    [HttpPost("live-preview", Name = "communication.templates.live-preview")]
    [ModuleAccess(CommunicationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TemplatePreviewDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> LivePreview([FromBody] TemplatePreviewInput input, CancellationToken cancellationToken)
    {
        var preview = await mediator.Send(new PreviewTemplateQuery(input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("communication.messages.template_rendered", "Template rendered.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(preview, message));
    }

    /// <summary>Renders a preview as a letter.</summary>
    /// <param name="input">The preview.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpPost("letter-pdf", Name = "communication.templates.letter-pdf")]
    [ModuleAccess(CommunicationRoutes.Module, ModuleAccessLevel.Write)]
    [Produces("application/pdf", "application/problem+json")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> LetterPdf([FromBody] TemplatePreviewInput input, CancellationToken cancellationToken)
    {
        var letter = await mediator.Send(new RenderLetterPdfQuery(input), cancellationToken).ConfigureAwait(false);
        return File(letter.Content, "application/pdf", letter.FileName);
    }

    /// <summary>Lists the templates.</summary>
    /// <param name="code">Only of this code.</param>
    /// <param name="channel">Only of this channel.</param>
    /// <param name="locale">Only in this language.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of templates, or the values of a column.</returns>
    [HttpGet(Name = "communication.templates.index")]
    [ModuleAccess(CommunicationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CommunicationTemplateDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(
        [FromQuery(Name = "code")] string? code,
        [FromQuery(Name = "channel")] string? channel,
        [FromQuery(Name = "locale")] string? locale,
        CancellationToken cancellationToken)
    {
        var grid = GridRequestReader.Read(Request.Query);
        var result = await mediator.Send(new ListTemplatesQuery(grid, code, channel, locale), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("communication.messages.templates_listed", "Templates loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a template.</summary>
    /// <param name="input">The template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the template.</returns>
    [HttpPost(Name = "communication.templates.store")]
    [ModuleAccess(CommunicationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CommunicationTemplateDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Create([FromBody] TemplateInput input, CancellationToken cancellationToken)
    {
        var template = await mediator.Send(new CreateTemplateCommand(input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("communication.messages.template_created", "Template created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(template, message));
    }

    /// <summary>Shows a template.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The template.</returns>
    [HttpGet("{id:guid}", Name = "communication.templates.show")]
    [ModuleAccess(CommunicationRoutes.Module)]
    [ProducesResponseType<ApiResponse<CommunicationTemplateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var template = await mediator.Send(new GetTemplateQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("communication.messages.template_loaded", "Template loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(template, message));
    }

    /// <summary>Replaces the content of a template.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated template.</returns>
    [HttpPut("{id:guid}", Name = "communication.templates.update")]
    [ModuleAccess(CommunicationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CommunicationTemplateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(Guid id, [FromBody] TemplateInput input, CancellationToken cancellationToken)
    {
        var template = await mediator.Send(new UpdateTemplateCommand(id, input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("communication.messages.template_updated", "Template updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(template, message));
    }

    /// <summary>Removes a template.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty success.</returns>
    [HttpDelete("{id:guid}", Name = "communication.templates.destroy")]
    [ModuleAccess(CommunicationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteTemplateCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("communication.messages.template_deleted", "Template deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>Fills in a saved template with variables, without sending anything.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The variables.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rendered subject and body.</returns>
    [HttpPost("{id:guid}/preview", Name = "communication.templates.preview")]
    [ModuleAccess(CommunicationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RenderedTemplateDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Preview(Guid id, [FromBody] TemplateVariablesBody? body, CancellationToken cancellationToken)
    {
        var rendered = await mediator.Send(new RenderTemplateQuery(id, body?.Variables), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("communication.messages.template_rendered", "Template rendered.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rendered, message));
    }
}
