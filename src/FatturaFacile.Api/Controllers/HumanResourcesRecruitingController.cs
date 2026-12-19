// <copyright file="HumanResourcesRecruitingController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.HumanResources;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.HumanResources.Recruiting;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The recruiting settings of the human resources module: the e-mail a candidate receives when the application reaches a stage.
/// Reading needs access to the human resources module; changing needs write access.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/hr/recruiting")]
[Produces("application/json")]
[RequireTenantContext]
[Authorize]
public sealed class HumanResourcesRecruitingController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "hr";

    /// <summary>Lists the e-mail templates of every stage and locale: the ones the company wrote and the defaults for the rest. Query: "stage" and "locale"; an unknown value lists all.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("email-templates", Name = "hr.recruiting.email-templates.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RecruitingEmailTemplateDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> EmailTemplates(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var result = await mediator.Send(new ListRecruitingEmailTemplatesQuery(query.ReadText("stage"), query.ReadText("locale")), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.recruiting_email_templates", "Recruiting e-mail templates", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Writes the e-mail of a stage in a locale. An unknown stage or locale answers 404. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="stage">The stage: applied, hr_screening, technical_interview, manager_interview, offer_extended, hired or rejected.</param>
    /// <param name="locale">The locale: it-CH, de-CH, fr-CH, it-IT or en.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("email-templates/{stage}/{locale}", Name = "hr.recruiting.email-templates.upsert")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RecruitingEmailTemplateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpsertEmailTemplate(string stage, string locale, [FromBody] JsonElement body, [FromServices] IValidator<UpsertRecruitingEmailTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrRecruitingPayload.TemplateAsync(stage, locale, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.recruiting_email_template_saved", "Recruiting e-mail template saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
