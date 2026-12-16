// <copyright file="DeleteRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Rules;

/// <summary>Handles <see cref="DeleteRuleCommand"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteRuleCommandHandler(IRepository<AnalyticalDerivationRule> rules, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteRuleCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AnalyticalErrors.RuleNotFound();
        rules.Remove(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
