// <copyright file="AdminTenantDocumentQuotaController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Platform.Admin;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Settings.DocumentQuota;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Platform administration of the document quota of a company (Laravel "DocumentQuotaController@update").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin/tenants")]
[Produces("application/json")]
[Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
public sealed class AdminTenantDocumentQuotaController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Sets the yearly quota of a company in points ("document_quota_points"; null removes it). Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The company.</param>
    /// <param name="body">The new quota.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The usage of the current year.</returns>
    [HttpPut("{id:guid}/document-quota", Name = "admin.tenants.document-quota")]
    [ProducesResponseType<ApiResponse<DocumentQuotaDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SetTenantDocumentQuotaCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SetTenantDocumentQuotaCommand(id)
        {
            Points = reader.ReadDecimal(body, "document_quota_points"),
        };
        var quota = await mediator.Send(await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(quota, await messages.TranslateAsync("admin.messages.document_quota_saved", "Document quota saved", cancellationToken).ConfigureAwait(false)));
    }
}
