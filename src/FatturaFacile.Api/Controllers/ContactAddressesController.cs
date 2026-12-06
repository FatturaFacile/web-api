// <copyright file="ContactAddressesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Crm;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Crm.Addresses;
using FatturaFacile.Application.Crm.Contacts;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Addresses of a contact (Laravel "ContactRegistryController", module "crm").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/crm/contacts/{id:guid}/addresses")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ContactAddressesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = ContactsController.Module;
    private const string Resource = "contact_address";

    /// <summary>
    /// Lists the addresses of a contact, default first ("type" filter).
    /// </summary>
    /// <param name="id">The contact identifier.</param>
    /// <param name="type">The address type filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The addresses.</returns>
    [HttpGet(Name = "crm.contacts.addresses.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ContactAddressDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Index(Guid id, [FromQuery] string? type, CancellationToken cancellationToken)
    {
        var addresses = await mediator.Send(new ListContactAddressesQuery(id, type), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("list_retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(addresses, message));
    }

    /// <summary>
    /// Creates an address of a contact. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The contact identifier.</param>
    /// <param name="body">The address fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created address.</returns>
    [HttpPost(Name = "crm.contacts.addresses.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContactAddressDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveContactAddressCommand> validator, CancellationToken cancellationToken)
    {
        var payload = ContactAddressPayload.Parse(body);
        var address = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id, addressId: null), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Resource, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(address, message));
    }

    /// <summary>
    /// Updates the supplied fields of an address.
    /// </summary>
    /// <param name="id">The contact identifier.</param>
    /// <param name="addressId">The address identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated address.</returns>
    [HttpPut("{addressId:guid}", Name = "crm.contacts.addresses.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContactAddressDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, Guid addressId, [FromBody] JsonElement body, [FromServices] IValidator<SaveContactAddressCommand> validator, CancellationToken cancellationToken)
    {
        var payload = ContactAddressPayload.Parse(body);
        var address = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id, addressId), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(address, message));
    }

    /// <summary>
    /// Deletes an address of a contact.
    /// </summary>
    /// <param name="id">The contact identifier.</param>
    /// <param name="addressId">The address identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{addressId:guid}", Name = "crm.contacts.addresses.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, Guid addressId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteContactAddressCommand(id, addressId), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("deleted", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Makes an address the default one of its type.
    /// </summary>
    /// <param name="id">The contact identifier.</param>
    /// <param name="addressId">The address identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The address.</returns>
    [HttpPost("{addressId:guid}/default", Name = "crm.contacts.addresses.default")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContactAddressDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetDefault(Guid id, Guid addressId, CancellationToken cancellationToken)
    {
        var address = await mediator.Send(new SetDefaultContactAddressCommand(id, addressId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("crm.messages.address_default", "Default address updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(address, message));
    }
}
