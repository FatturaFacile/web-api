// <copyright file="UpdateConditionRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Conditions;

/// <summary>Handles <see cref="UpdateConditionRuleCommand"/>.</summary>
/// <param name="book">The rule book.</param>
/// <param name="rules">The rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateConditionRuleCommandHandler(ConditionRuleBook book, IRepository<QmcConditionRule> rules, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateConditionRuleCommand, ConditionRuleDto>
{
    /// <inheritdoc/>
    public Task<ConditionRuleDto> Handle(UpdateConditionRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConditionRuleDto> HandleCoreAsync(UpdateConditionRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        request.ApplyTo(rule);
        await book.EnsureCoherentAsync(rule, cancellationToken).ConfigureAwait(false);
        rules.Update(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(rule, cancellationToken).ConfigureAwait(false);
    }
}
