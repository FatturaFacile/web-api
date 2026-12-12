// <copyright file="ListRebateAccrualRunsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Runs;

/// <summary>
/// Lists the accrual runs of an agreement with their invoices, the latest period first (Laravel "SupplierProgramController::runs").
/// </summary>
/// <param name="AgreementId">The agreement.</param>
public sealed record ListRebateAccrualRunsQuery(Guid AgreementId) : IQuery<IReadOnlyList<RebateAccrualRunDto>>;
