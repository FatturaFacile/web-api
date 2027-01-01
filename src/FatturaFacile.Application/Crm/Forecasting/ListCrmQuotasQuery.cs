// <copyright file="ListCrmQuotasQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Forecasting;

/// <summary>Lists the quotas, newest period first, or reads one.</summary>
/// <param name="Id">The quota, or null.</param>
/// <param name="UserId">Only the quotas of this person.</param>
public sealed record ListCrmQuotasQuery(Guid? Id = null, Guid? UserId = null) : IQuery<IReadOnlyList<CrmQuotaDto>>;
