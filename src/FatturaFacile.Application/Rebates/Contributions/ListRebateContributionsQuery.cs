// <copyright file="ListRebateContributionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Contributions;

/// <summary>
/// Lists the contributions of an agreement by due date ("GET /api/v1/rebates/agreements/{id}/contributions").
/// </summary>
/// <param name="AgreementId">The agreement.</param>
public sealed record ListRebateContributionsQuery(Guid AgreementId) : IQuery<IReadOnlyList<RebateContributionDto>>;
