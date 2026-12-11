// <copyright file="DeleteRebateAgreementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Rebates.Agreements;

/// <summary>
/// Deletes a draft rebate agreement ("DELETE /api/v1/rebates/agreements/{id}"): a soft delete of the agreement, its tiers and its
/// contributions.
/// </summary>
/// <param name="AgreementId">The agreement.</param>
public sealed record DeleteRebateAgreementCommand(Guid AgreementId) : ICommand<Unit>, ITransactionalRequest;
