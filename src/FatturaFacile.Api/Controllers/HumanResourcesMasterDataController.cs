// <copyright file="HumanResourcesMasterDataController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.HumanResources;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.HumanResources.MasterData;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Emergency contacts and residence permits (Laravel module 18_HumanResources).</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/hr")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class HumanResourcesMasterDataController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "hr";

    /// <summary>Lists the emergency contacts, by priority.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("employees/{id:guid}/emergency-contacts", Name = "hr.employees.emergency-contacts.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EmergencyContactDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Contacts(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListEmergencyContactsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.emergency_contacts", "Emergency contacts", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Adds an emergency contact.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("employees/{id:guid}/emergency-contacts", Name = "hr.employees.emergency-contacts.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EmergencyContactDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreContact(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateEmergencyContactCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrMasterDataPayload.CreateContactAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.emergency_contact_saved", "Emergency contact saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes an emergency contact.</summary>
    /// <param name="id">The record.</param>
    /// <param name="contactId">The contact.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("employees/{id:guid}/emergency-contacts/{contactId:guid}", Name = "hr.employees.emergency-contacts.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EmergencyContactDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateContact(Guid id, Guid contactId, [FromBody] JsonElement body, [FromServices] IValidator<UpdateEmergencyContactCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrMasterDataPayload.UpdateContactAsync(id, contactId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.emergency_contact_saved", "Emergency contact saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Removes an emergency contact.</summary>
    /// <param name="id">The record.</param>
    /// <param name="contactId">The contact.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("employees/{id:guid}/emergency-contacts/{contactId:guid}", Name = "hr.employees.emergency-contacts.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyContact(Guid id, Guid contactId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteEmergencyContactCommand(id, contactId), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists the residence and work permits.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("employees/{id:guid}/residence-permits", Name = "hr.employees.residence-permits.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ResidencePermitDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Permits(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListResidencePermitsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.residence_permits", "Residence permits", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records a residence permit.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("employees/{id:guid}/residence-permits", Name = "hr.employees.residence-permits.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ResidencePermitDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StorePermit(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateResidencePermitCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrMasterDataPayload.CreatePermitAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.residence_permit_saved", "Residence permit saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes a residence permit or flags its renewal.</summary>
    /// <param name="id">The record.</param>
    /// <param name="permitId">The permit.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("employees/{id:guid}/residence-permits/{permitId:guid}", Name = "hr.employees.residence-permits.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ResidencePermitDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdatePermit(Guid id, Guid permitId, [FromBody] JsonElement body, [FromServices] IValidator<UpdateResidencePermitCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrMasterDataPayload.UpdatePermitAsync(id, permitId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.residence_permit_saved", "Residence permit saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Removes a permit record.</summary>
    /// <param name="id">The record.</param>
    /// <param name="permitId">The permit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("employees/{id:guid}/residence-permits/{permitId:guid}", Name = "hr.employees.residence-permits.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyPermit(Guid id, Guid permitId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteResidencePermitCommand(id, permitId), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
