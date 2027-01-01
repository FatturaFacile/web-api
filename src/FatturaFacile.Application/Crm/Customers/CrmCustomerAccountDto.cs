// <copyright file="CrmCustomerAccountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Customers;

/// <summary>The account of a customer overview.</summary>
/// <param name="Id">The id.</param>
/// <param name="ContactId">The contact.</param>
/// <param name="Name">The name.</param>
/// <param name="Tier">The tier.</param>
/// <param name="Status">The state.</param>
public sealed record CrmCustomerAccountDto(Guid Id, Guid? ContactId, string Name, string? Tier, string? Status);
