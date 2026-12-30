// <copyright file="AssociationCampaignsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Associations.Campaigns;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The separate account of the fundraising campaigns.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations/campaigns")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationCampaignsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>Records and posts a cost of a campaign.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="payload">The cost.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the cost.</returns>
    [HttpPost("{id:guid}/expenses", Name = "associations.campaigns.expenses.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CampaignExpenseDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> RecordExpense(Guid id, [FromBody] RecordCampaignExpensePayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        var command = new RecordCampaignExpenseCommand(
            id,
            payload.IncurredOn,
            payload.Description,
            payload.Amount,
            payload.ExpenseAccountId,
            payload.PaymentMethod,
            payload.CategoryId);
        return RecordExpenseCoreAsync(command, cancellationToken);
    }

    /// <summary>Shows the separate account of a campaign.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    [HttpGet("{id:guid}/report", Name = "associations.campaigns.report")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CampaignReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Report(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCampaignReportQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.campaign_report_loaded", "Campaign account retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> RecordExpenseCoreAsync(RecordCampaignExpenseCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.campaign_expense_recorded", "Campaign cost recorded", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}
