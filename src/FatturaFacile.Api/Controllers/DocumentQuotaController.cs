// <copyright file="DocumentQuotaController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Settings.DocumentQuota;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Document quota usage of the active tenant (Laravel "DocumentQuotaController@usage").
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings/document-quota")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
public sealed class DocumentQuotaController(ISender mediator) : ControllerBase
{
    /// <summary>
    /// Gets the quota, the points used in the current year and the points left.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quota usage.</returns>
    [HttpGet(Name = "settings.document-quota")]
    [ProducesResponseType<ApiResponse<DocumentQuotaDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Usage(CancellationToken cancellationToken)
    {
        var quota = await mediator.Send(new GetDocumentQuotaQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(quota, "Document quota retrieved"));
    }
}
