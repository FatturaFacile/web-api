// <copyright file="CloseRebateAgreementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Agreements;

/// <summary>
/// Closes an active rebate agreement ("POST /api/v1/rebates/agreements/{id}/close"): no further accruals are calculated; open accruals
/// can still be settled.
/// </summary>
/// <param name="AgreementId">The agreement.</param>
public sealed record CloseRebateAgreementCommand(Guid AgreementId) : ICommand<RebateAgreementDto>, ITransactionalRequest;
