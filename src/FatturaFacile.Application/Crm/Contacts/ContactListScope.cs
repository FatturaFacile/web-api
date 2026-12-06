// <copyright file="ContactListScope.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Contacts;

/// <summary>
/// The population of a contact listing.
/// </summary>
public enum ContactListScope
{
    /// <summary>
    /// Every contact ("GET /api/v1/crm/contacts").
    /// </summary>
    All = 0,

    /// <summary>
    /// The clients: customers, clients and both ("GET /api/v1/crm/clients").
    /// </summary>
    Clients = 1,

    /// <summary>
    /// The suppliers: suppliers and both ("GET /api/v1/crm/suppliers").
    /// </summary>
    Suppliers = 2,
}
