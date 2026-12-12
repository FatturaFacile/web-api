// <copyright file="CreateStampRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.StampRules;

/// <summary>Handles <see cref="CreateStampRuleCommand"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateStampRuleCommandHandler(IRepository<PortfolioStampRule> rules, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateStampRuleCommand, StampRuleDto>
{
    /// <inheritdoc/>
    public Task<StampRuleDto> Handle(CreateStampRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StampRuleDto> HandleCoreAsync(CreateStampRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = new PortfolioStampRule(string.Empty, string.Empty);
        StampRuleRules.Apply(rule, request);
        await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<StampRuleDto>(rule);
    }
}
