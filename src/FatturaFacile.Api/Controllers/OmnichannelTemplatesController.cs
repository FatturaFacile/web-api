// <copyright file="OmnichannelTemplatesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.OmnichannelMessaging;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.OmnichannelMessaging;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The message templates of the tenant.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(OmnichannelRoutes.Root + "/templates")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class OmnichannelTemplatesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int DefaultPerPage = 100;

    /// <summary>Lists the templates.</summary>
    /// <param name="accountId">Only of this account.</param>
    /// <param name="localeCode">Only in this language.</param>
    /// <param name="category">Only of this category.</param>
    /// <param name="approvalStatus">Only in this state.</param>
    /// <param name="isActive">Only active or inactive ones.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of templates, or the values of a column.</returns>
    [HttpGet(Name = "omnichannel.templates.index")]
    [ModuleAccess(OmnichannelRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<OmniTemplateDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(
        [FromQuery(Name = "account_id")] Guid? accountId,
        [FromQuery(Name = "locale_code")] string? localeCode,
        [FromQuery(Name = "category")] string? category,
        [FromQuery(Name = "approval_status")] string? approvalStatus,
        [FromQuery(Name = "is_active")] bool? isActive,
        CancellationToken cancellationToken)
    {
        var grid = GridRequestReader.Read(Request.Query, DefaultPerPage);
        var result = await mediator.Send(new ListOmniTemplatesQuery(grid, accountId, localeCode, category, approvalStatus, isActive), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("omnichannel.messages.templates_listed", "Templates loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a template.</summary>
    /// <param name="input">The template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the template.</returns>
    [HttpPost(Name = "omnichannel.templates.store")]
    [ModuleAccess(OmnichannelRoutes.AdminModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OmniTemplateDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Create([FromBody] OmniTemplateInput input, CancellationToken cancellationToken)
    {
        var template = await mediator.Send(new CreateOmniTemplateCommand(input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("omnichannel.messages.template_created", "Message template created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(template, message));
    }

    /// <summary>Renders a body with sample values.</summary>
    /// <param name="query">The preview.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rendered text and buttons.</returns>
    [HttpPost("preview", Name = "omnichannel.templates.preview")]
    [ModuleAccess(OmnichannelRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OmniTemplatePreviewDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Preview([FromBody] PreviewOmniTemplateQuery query, CancellationToken cancellationToken)
    {
        var preview = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("omnichannel.messages.template_previewed", "Preview ready.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(preview, message));
    }

    /// <summary>Shows a template.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The template.</returns>
    [HttpGet("{id:guid}", Name = "omnichannel.templates.show")]
    [ModuleAccess(OmnichannelRoutes.Module)]
    [ProducesResponseType<ApiResponse<OmniTemplateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var template = await mediator.Send(new GetOmniTemplateQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("omnichannel.messages.template_loaded", "Template loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(template, message));
    }

    /// <summary>Changes a template; a changed approved text returns to draft.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The members to change.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The template.</returns>
    [HttpPut("{id:guid}", Name = "omnichannel.templates.update")]
    [ModuleAccess(OmnichannelRoutes.AdminModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OmniTemplateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(Guid id, [FromBody] OmniTemplateInput input, CancellationToken cancellationToken)
    {
        var template = await mediator.Send(new UpdateOmniTemplateCommand(id, input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("omnichannel.messages.template_updated", "Message template updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(template, message));
    }

    /// <summary>Removes a template.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty success.</returns>
    [HttpDelete("{id:guid}", Name = "omnichannel.templates.destroy")]
    [ModuleAccess(OmnichannelRoutes.AdminModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteOmniTemplateCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("omnichannel.messages.template_deleted", "Message template deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
