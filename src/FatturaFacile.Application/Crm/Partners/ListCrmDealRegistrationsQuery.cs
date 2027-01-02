// <copyright file="ListCrmDealRegistrationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Lists the deal registrations, newest first, or reads one.</summary>
/// <param name="Id">The registration to read.</param>
/// <param name="Status">The status filter.</param>
/// <param name="PartnerId">The partner filter.</param>
public sealed record ListCrmDealRegistrationsQuery(Guid? Id = null, string? Status = null, Guid? PartnerId = null)
    : IQuery<IReadOnlyList<CrmDealRegistrationDto>>;
