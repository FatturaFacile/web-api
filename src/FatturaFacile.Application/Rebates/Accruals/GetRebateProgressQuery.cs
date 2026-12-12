// <copyright file="GetRebateProgressQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Accruals;

/// <summary>
/// Gets the live position of an agreement: the qualifying volume, the tier it stands in, the rebate accrued and the distance to the
/// next tier or to the bonus target (Laravel "SupplierProgramController::progress"). Read only.
/// </summary>
/// <param name="AgreementId">The agreement.</param>
/// <param name="AsOf">The date as "yyyy-MM-dd", or <see langword="null"/> for today.</param>
public sealed record GetRebateProgressQuery(Guid AgreementId, string? AsOf) : IQuery<RebateProgressDto>;
