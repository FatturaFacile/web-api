// <copyright file="UpdateStampRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.StampRules;

/// <summary>Handles <see cref="UpdateStampRuleCommand"/>; the global rules are read-only.</summary>
/// <param name="rules">The rules.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateStampRuleCommandHandler(IRepository<PortfolioStampRule> rules, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateStampRuleCommand, StampRuleDto>
{
    /// <inheritdoc/>
    public Task<StampRuleDto> Handle(UpdateStampRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StampRuleDto> HandleCoreAsync(UpdateStampRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BillsPortfolioErrors.StampRuleNotFound();
        if (rule.TenantId is null)
        {
            throw BillsPortfolioErrors.GlobalRuleReadOnly();
        }

        StampRuleRules.Apply(rule, request);
        rules.Update(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<StampRuleDto>(rule);
    }
}
