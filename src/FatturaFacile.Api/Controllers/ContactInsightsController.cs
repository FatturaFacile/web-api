// <copyright file="ContactInsightsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Crm.Insights;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Hierarchy, overview, account statement and statistics of a contact (Laravel "ContactRegistryController" and
/// "ContactInsightsController", module "crm").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/crm/contacts/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ContactInsightsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = ContactsController.Module;

    /// <summary>
    /// Gets the ancestors and the descendant tree of a contact.
    /// </summary>
    /// <param name="id">The contact identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The hierarchy.</returns>
    [HttpGet("hierarchy", Name = "crm.contacts.hierarchy")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ContactHierarchyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Hierarchy(Guid id, CancellationToken cancellationToken)
    {
        var hierarchy = await mediator.Send(new GetContactHierarchyQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("crm.messages.hierarchy_retrieved", "Contact hierarchy retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(hierarchy, message));
    }

    /// <summary>
    /// Gets the customer overview of a contact ("group=1" sums the figures of its whole group).
    /// </summary>
    /// <param name="id">The contact identifier.</param>
    /// <param name="group">Whether the figures cover the contact and all its descendants.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The overview.</returns>
    [HttpGet("overview", Name = "crm.contacts.overview")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ContactOverviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Overview(Guid id, [FromQuery] string? group, CancellationToken cancellationToken)
    {
        var overview = await mediator.Send(new GetContactOverviewQuery(id, QueryFlags.Parse(group) ?? false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("crm.messages.overview_retrieved", "Customer overview retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(overview, message));
    }

    /// <summary>
    /// Gets the account statement of a contact ("as_of" date, default today).
    /// </summary>
    /// <param name="id">The contact identifier.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement.</returns>
    [HttpGet("statement", Name = "crm.contacts.statement")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ContactStatementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Statement(Guid id, [FromServices] IValidator<GetContactStatementQuery> validator, CancellationToken cancellationToken)
    {
        var fields = Request.Query.ToJsonObject();
        var reader = new JsonFieldReader();
        var query = new GetContactStatementQuery(id, reader.ReadDate(fields, "as_of").Value, reader.ReadString(fields, "to").Value);
        var statement = await mediator.Send(await reader.EnsureTypesAsync(query, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contacts.messages.statement", "Statement generated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(statement, message));
    }

    /// <summary>
    /// E-mails the account statement of a contact ("as_of" date, "to" recipient defaulting to the contact e-mail).
    /// Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The contact identifier.</param>
    /// <param name="body">The statement fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receipt of the e-mail.</returns>
    [HttpPost("statement/email", Name = "crm.contacts.statement.email")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContactStatementEmailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> EmailStatement(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<EmailContactStatementCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new EmailContactStatementCommand(id, reader.ReadDate(body, "as_of").Value, reader.ReadString(body, "to").Value);
        var receipt = await mediator.Send(await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("crm.messages.statement_emailed", "Statement sent successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(receipt, message));
    }

    /// <summary>
    /// Gets the receivables statistics of a contact.
    /// </summary>
    /// <param name="id">The contact identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statistics.</returns>
    [HttpGet("statistics", Name = "crm.contacts.statistics")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ContactStatisticsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Statistics(Guid id, CancellationToken cancellationToken)
    {
        var statistics = await mediator.Send(new GetContactStatisticsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contacts.messages.statistics", "Statistics retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(statistics, message));
    }
}
