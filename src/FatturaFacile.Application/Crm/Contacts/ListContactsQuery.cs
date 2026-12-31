// <copyright file="ListContactsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CustomFields;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Contacts;

/// <summary>
/// Lists the contacts with the grid protocol ("GET /api/v1/crm/contacts", "/crm/clients" and "/crm/suppliers").
/// </summary>
/// <param name="Grid">The grid parameters.</param>
/// <param name="Scope">The population: all contacts, clients or suppliers.</param>
/// <param name="Type">Type filter, when not blank: "customer" and "client" select every client-side type.</param>
/// <param name="Country">Exact country filter, when not blank.</param>
/// <param name="Search">Text searched in names, e-mail and fiscal identifiers, when not blank.</param>
/// <param name="CustomFields">The custom field filters and sort.</param>
public sealed record ListContactsQuery(
    GridRequest Grid,
    ContactListScope Scope = ContactListScope.All,
    string? Type = null,
    string? Country = null,
    string? Search = null,
    CustomFieldListQuery? CustomFields = null)
    : IQuery<GridResult<ContactDto>>;
