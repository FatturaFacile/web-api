// <copyright file="CreateConditionRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Conditions;

/// <summary>Handles <see cref="CreateConditionRuleCommand"/>.</summary>
/// <param name="book">The rule book.</param>
/// <param name="assets">The assets.</param>
/// <param name="rules">The rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateConditionRuleCommandHandler(ConditionRuleBook book, IRepository<ManagedAsset> assets, IRepository<QmcConditionRule> rules, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateConditionRuleCommand, ConditionRuleDto>
{
    /// <inheritdoc/>
    public Task<ConditionRuleDto> Handle(CreateConditionRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConditionRuleDto> HandleCoreAsync(CreateConditionRuleCommand request, CancellationToken cancellationToken)
    {
        var assetId = request.AssetId.Value!.Value;
        if (!await assets.AnyAsync(x => x.Id == assetId, cancellationToken).ConfigureAwait(false))
        {
            throw QmcErrors.RuleAssetUnknown();
        }

        var rule = new QmcConditionRule { AssetId = assetId };
        request.ApplyTo(rule);
        await book.EnsureCoherentAsync(rule, cancellationToken).ConfigureAwait(false);
        await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(rule, cancellationToken).ConfigureAwait(false);
    }
}
