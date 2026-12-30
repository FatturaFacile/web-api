// <copyright file="MultiBranchReportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.MultiBranch;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.MultiBranch;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Branch reports (module "multi_branch").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/multi-branch")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class MultiBranchReportsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "multi_branch";

    /// <summary>The profit and loss by branch; "from" and "to" are required, "branch_ids" limits the branches.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("reports/branch-profit-and-loss", Name = "multi-branch.reports.profit-and-loss")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<BranchProfitAndLossDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ProfitAndLoss(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var report = new GetBranchProfitAndLossQuery(query.ReadDate("from"), query.ReadDate("to"), BranchIdsReader.Read(Request.Query));
        var result = await mediator.Send(report, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("BRANCH.MSG.loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
