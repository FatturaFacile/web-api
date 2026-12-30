// <copyright file="GovernanceSodDocumentRulesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Governance;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Governance;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Per-document segregation of duties.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The response messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GovernanceRoutes.Root + "/sod/document-rules")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class GovernanceSodDocumentRulesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the segregation rule of every kind of document.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "governance.sod.document-rules.index")]
    [ModuleAccess(GovernanceRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<GovSodDocumentRuleDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListGovSodDocumentRulesQuery(), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.sod_document_rules_listed", "Document rules loaded.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Sets the rule of one kind of document.</summary>
    /// <param name="documentType">payment, purchase_order, journal or payroll_run.</param>
    /// <param name="input">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{documentType}", Name = "governance.sod.document-rules.update")]
    [ModuleAccess(GovernanceRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GovSodDocumentRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(string documentType, [FromBody] GovSodDocumentRuleInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ConfigureGovSodDocumentRuleCommand(documentType, input), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.sod_document_rule_saved", "Document rule saved.", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> AnswerAsync<T>(T data, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }
}
