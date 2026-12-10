// <copyright file="AdminTenantPlansController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Platform.Admin;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Platform administration of the plan of a company (Laravel "Admin\TenantPlanController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin/tenants")]
[Produces("application/json")]
[Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
public sealed class AdminTenantPlansController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Changes the plan of a company and the overrides of its limits ("plan_code", "max_users", "max_custom_roles").
    /// Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The company.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan with its effective limits and usage.</returns>
    [HttpPut("{id:guid}/plan", Name = "admin.tenants.plan")]
    [ProducesResponseType<ApiResponse<TenantPlanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateTenantPlanCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateTenantPlanCommand(id)
        {
            PlanCode = reader.ReadString(body, "plan_code"),
            MaxUsers = reader.ReadInt(body, "max_users"),
            MaxCustomRoles = reader.ReadInt(body, "max_custom_roles"),
        };
        var plan = await mediator.Send(await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(plan, await messages.TranslateAsync("admin.messages.plan_saved", "Plan saved", cancellationToken).ConfigureAwait(false)));
    }
}
