// <copyright file="ListCrmPartnersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Lists the partners by name, or reads one.</summary>
/// <param name="Id">The partner to read.</param>
/// <param name="Status">The status filter.</param>
public sealed record ListCrmPartnersQuery(Guid? Id = null, string? Status = null) : IQuery<IReadOnlyList<CrmPartnerDto>>;
