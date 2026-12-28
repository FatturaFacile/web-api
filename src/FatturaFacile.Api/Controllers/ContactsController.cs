// <copyright file="ContactsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Crm;
using FatturaFacile.Api.CustomFields;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Crm.Contacts;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Contacts (customers, suppliers and leads) of the active tenant (Laravel "CrmController", module "crm").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/crm")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ContactsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module guarding the contacts.
    /// </summary>
    public const string Module = "crm";

    private const string Resource = "contact";

    /// <summary>
    /// Lists the clients: contacts of type customer, client or both (grid protocol, "per_page" up to 200).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [RoleRule("crm.contacts.view")]
    [HttpGet("clients", Name = "crm.clients")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ContactDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Clients(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListContactsQuery(GridRequestReader.Read(Request.Query), ContactListScope.Clients, CustomFields: CustomFieldQueryReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return await RespondAsync(result, "crm.messages.clients_retrieved", "Clients retrieved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the suppliers: contacts of type supplier or both (grid protocol, "per_page" up to 200).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [RoleRule("crm.contacts.view")]
    [HttpGet("suppliers", Name = "crm.suppliers")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ContactDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Suppliers(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListContactsQuery(GridRequestReader.Read(Request.Query), ContactListScope.Suppliers, CustomFields: CustomFieldQueryReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return await RespondAsync(result, "crm.messages.suppliers_retrieved", "Suppliers retrieved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the contacts ("type" filter, exact "country", "search" in names, e-mail and fiscal identifiers, grid protocol).
    /// </summary>
    /// <param name="type">The type filter; "customer" and "client" select every client-side type.</param>
    /// <param name="country">The country filter.</param>
    /// <param name="search">The text to search.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [RoleRule("crm.contacts.view")]
    [HttpGet("contacts", Name = "crm.contacts.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ContactDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(
        [FromQuery] string? type,
        [FromQuery] string? country,
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var query = new ListContactsQuery(GridRequestReader.Read(Request.Query), ContactListScope.All, type, country, search, CustomFieldQueryReader.Read(Request.Query));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(result, "crm.messages.contacts_retrieved", "Contacts retrieved successfully", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Gets a contact with its addresses and persons.
    /// </summary>
    /// <param name="id">The contact identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contact.</returns>
    [RoleRule("crm.contacts.view")]
    [HttpGet("contacts/{id:guid}", Name = "crm.contacts.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ContactDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var contact = await mediator.Send(new GetContactQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(contact, message));
    }

    /// <summary>
    /// Creates a contact. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The contact fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created contact.</returns>
    [RoleRule("crm.contacts.create")]
    [HttpPost("contacts", Name = "crm.contacts.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContactDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveContactCommand> validator, CancellationToken cancellationToken)
    {
        var payload = ContactPayload.Parse(body);
        var contact = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id: null), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Resource, cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("crm.contacts.show", new { id = contact.Id, version = "1" }, ApiResponse.Success(contact, message));
    }

    /// <summary>
    /// Updates the supplied fields of a contact.
    /// </summary>
    /// <param name="id">The contact identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated contact.</returns>
    [RoleRule("crm.contacts.update")]
    [HttpPut("contacts/{id:guid}", Name = "crm.contacts.update")]
    [HttpPatch("contacts/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContactDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveContactCommand> validator, CancellationToken cancellationToken)
    {
        var payload = ContactPayload.Parse(body);
        var contact = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(contact, message));
    }

    /// <summary>
    /// Deletes a contact with its addresses and persons.
    /// </summary>
    /// <param name="id">The contact identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [RoleRule("crm.contacts.delete")]
    [HttpDelete("contacts/{id:guid}", Name = "crm.contacts.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteContactCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("deleted", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    private async Task<IActionResult> RespondAsync(GridResult<ContactDto> result, string key, string fallback, CancellationToken cancellationToken)
    {
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
