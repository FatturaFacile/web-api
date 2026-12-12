// <copyright file="ListRebateAccrualsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Accruals;

/// <summary>
/// Lists the accruals of an agreement, the oldest first (Laravel "AgreementController::accruals").
/// </summary>
/// <param name="AgreementId">The agreement.</param>
public sealed record ListRebateAccrualsQuery(Guid AgreementId) : IQuery<IReadOnlyList<RebateAccrualDto>>;
