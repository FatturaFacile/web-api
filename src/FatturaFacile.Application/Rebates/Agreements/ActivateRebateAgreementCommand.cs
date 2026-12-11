// <copyright file="ActivateRebateAgreementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Agreements;

/// <summary>
/// Activates a draft rebate agreement ("POST /api/v1/rebates/agreements/{id}/activate"): the structure is locked and accruals can be
/// calculated. A tiered agreement needs a tier, a fixed bonus its target and amount, a marketing agreement a contribution.
/// </summary>
/// <param name="AgreementId">The agreement.</param>
public sealed record ActivateRebateAgreementCommand(Guid AgreementId) : ICommand<RebateAgreementDto>, ITransactionalRequest;
