// <copyright file="ListCrmInteractionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Activities;

/// <summary>Lists the interactions of a contact.</summary>
/// <param name="ContactId">The contact id.</param>
/// <param name="Type">The type.</param>
/// <param name="UpdatedSince">The updated since.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The per page.</param>
public sealed record ListCrmInteractionsQuery(Guid ContactId, string? Type, DateTime? UpdatedSince, int Page, int PerPage) : IQuery<CrmInteractionPage>;
