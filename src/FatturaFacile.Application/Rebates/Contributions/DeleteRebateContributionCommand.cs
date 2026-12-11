// <copyright file="DeleteRebateContributionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Rebates.Contributions;

/// <summary>
/// Removes a planned contribution ("DELETE /api/v1/rebates/contributions/{id}"): a soft delete.
/// </summary>
/// <param name="ContributionId">The contribution.</param>
public sealed record DeleteRebateContributionCommand(Guid ContributionId) : ICommand<Unit>, ITransactionalRequest;
