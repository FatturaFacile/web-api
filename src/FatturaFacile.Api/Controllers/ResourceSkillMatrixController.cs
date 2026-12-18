// <copyright file="ResourceSkillMatrixController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.ResourceCapacity;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.ResourceCapacity;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Skills, skill profiles and plannable resources, module "resource_planning".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/resource-planning")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ResourceSkillMatrixController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "resource_planning";

    private const int RowsPerPage = 200;

    /// <summary>Lists the skill taxonomy.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("skills", Name = "resource-planning.skills.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Skills(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRpSkillsQuery(GridRequestReader.Read(Request.Query, RowsPerPage), Text("category")), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "rp.message.skills", "Skills retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a skill.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("skills", Name = "resource-planning.skills.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreSkill([FromBody] JsonElement body, [FromServices] IValidator<CreateRpSkillCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RpPayload.CreateSkillAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rp.message.skill_created", "Skill created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes a skill.</summary>
    /// <param name="id">The skill.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("skills/{id:guid}", Name = "resource-planning.skills.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateSkill(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateRpSkillCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RpPayload.UpdateSkillAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rp.message.skill_updated", "Skill updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a skill with its profiles.</summary>
    /// <param name="id">The skill.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("skills/{id:guid}", Name = "resource-planning.skills.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroySkill(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteRpSkillCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists the skill matrix.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("employee-skill-profiles", Name = "resource-planning.profiles.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Profiles(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRpProfilesQuery(GridRequestReader.Read(Request.Query, RowsPerPage), Text("employee_id") ?? Text("employee_id[]"), Text("skill_id")), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "rp.message.profiles", "Skill profiles retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Records a skill profile.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("employee-skill-profiles", Name = "resource-planning.profiles.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreProfile([FromBody] JsonElement body, [FromServices] IValidator<CreateRpProfileCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RpPayload.CreateProfileAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rp.message.profile_saved", "Skill profile saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes a skill profile.</summary>
    /// <param name="id">The profile.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("employee-skill-profiles/{id:guid}", Name = "resource-planning.profiles.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateProfile(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateRpProfileCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RpPayload.UpdateProfileAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rp.message.profile_updated", "Skill profile updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a skill profile.</summary>
    /// <param name="id">The profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("employee-skill-profiles/{id:guid}", Name = "resource-planning.profiles.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyProfile(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteRpProfileCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists the employees that can be planned.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("resources", Name = "resource-planning.resources.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Resources(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRpResourcesQuery(Text("department_id")), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rp.message.resources", "Resources retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private string? Text(string key) => Request.Query[key].ToString() is { Length: > 0 } value ? value : null;

    private async Task<IActionResult> ListedAsync<T>(GridResult<T> result, string key, string fallback, CancellationToken cancellationToken)
    {
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var page = result.Page!;
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(page.Items, message, page.ToMeta()));
    }
}
