// <copyright file="ContactPersonsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Crm;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Crm.Contacts;
using FatturaFacile.Application.Crm.Persons;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Persons of a contact (Laravel "ContactRegistryController", module "crm").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/crm/contacts/{id:guid}/persons")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ContactPersonsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = ContactsController.Module;
    private const string Resource = "contact_person";

    /// <summary>
    /// Lists the persons of a contact, primary first ("role" filter).
    /// </summary>
    /// <param name="id">The contact identifier.</param>
    /// <param name="role">The role filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The persons.</returns>
    [HttpGet(Name = "crm.contacts.persons.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ContactPersonDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Index(Guid id, [FromQuery] string? role, CancellationToken cancellationToken)
    {
        var persons = await mediator.Send(new ListContactPersonsQuery(id, role), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("list_retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(persons, message));
    }

    /// <summary>
    /// Creates a person of a contact. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The contact identifier.</param>
    /// <param name="body">The person fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created person.</returns>
    [HttpPost(Name = "crm.contacts.persons.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContactPersonDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveContactPersonCommand> validator, CancellationToken cancellationToken)
    {
        var payload = ContactPersonPayload.Parse(body);
        var person = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id, personId: null), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Resource, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(person, message));
    }

    /// <summary>
    /// Updates the supplied fields of a person.
    /// </summary>
    /// <param name="id">The contact identifier.</param>
    /// <param name="personId">The person identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated person.</returns>
    [HttpPut("{personId:guid}", Name = "crm.contacts.persons.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContactPersonDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, Guid personId, [FromBody] JsonElement body, [FromServices] IValidator<SaveContactPersonCommand> validator, CancellationToken cancellationToken)
    {
        var payload = ContactPersonPayload.Parse(body);
        var person = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id, personId), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(person, message));
    }

    /// <summary>
    /// Deletes a person of a contact.
    /// </summary>
    /// <param name="id">The contact identifier.</param>
    /// <param name="personId">The person identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{personId:guid}", Name = "crm.contacts.persons.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, Guid personId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteContactPersonCommand(id, personId), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("deleted", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
