// <copyright file="ListCrmLeadSourcesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Lists the lead sources by name, or reads one.</summary>
/// <param name="Id">The source, or null for all.</param>
public sealed record ListCrmLeadSourcesQuery(Guid? Id = null) : IQuery<IReadOnlyList<CrmLeadSourceDetailDto>>;
