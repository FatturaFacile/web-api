// <copyright file="UpdateEffectCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>Handles <see cref="UpdateEffectCommand"/> (Laravel "EffectRegistry::update").</summary>
/// <param name="effects">The effects.</param>
/// <param name="stamps">The stamp rules.</param>
/// <param name="reader">The effect reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateEffectCommandHandler(IRepository<PortfolioEffect> effects, StampRuleResolver stamps, EffectReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateEffectCommand, EffectDto>
{
    /// <inheritdoc/>
    public Task<EffectDto> Handle(UpdateEffectCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EffectDto> HandleCoreAsync(UpdateEffectCommand request, CancellationToken cancellationToken)
    {
        var effect = await effects.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BillsPortfolioErrors.EffectNotFound();
        if (!effect.IsEditable)
        {
            throw BillsPortfolioErrors.EffectNotEditable(effect.Status);
        }

        effect.Describe(EffectDetailRules.Merge(request, effect.Details()));
        if (request.StampDutyDeclared.HasValue)
        {
            var stamp = await stamps.AssessAsync(effect.EffectType, effect.Amount, request.StampDutyDeclared.Value, effect.IssueDate, country: null, cancellationToken).ConfigureAwait(false);
            effect.SetStamp(stamp);
        }

        effects.Update(effect);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DetailAsync(effect.Id, cancellationToken).ConfigureAwait(false);
    }
}
