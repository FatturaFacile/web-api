// <copyright file="GetRebateAgreementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Agreements;

/// <summary>
/// Gets a rebate agreement of the company with its tiers and contributions ("GET /api/v1/rebates/agreements/{id}").
/// </summary>
/// <param name="AgreementId">The agreement.</param>
public sealed record GetRebateAgreementQuery(Guid AgreementId) : IQuery<RebateAgreementDto>;
