// <copyright file="DeleteRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Rules;

/// <summary>
/// Handles <see cref="DeleteRuleCommand"/>.
/// </summary>
/// <param name="reader">The reader.</param>
/// <param name="rules">The rules.</param>
/// <param name="tiers">The tier writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteRuleCommandHandler(RuleReader reader, IRepository<CommissionRule> rules, RuleTierWriter tiers, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteRuleCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var rule = await reader.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        await tiers.RemoveAsync(id, cancellationToken).ConfigureAwait(false);
        rules.Remove(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
