// <copyright file="CreateScorecardFactorCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>Handles <see cref="CreateScorecardFactorCommand"/>.</summary>
/// <param name="factors">The factors.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateScorecardFactorCommandHandler(IRepository<CreditScorecardFactor> factors, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateScorecardFactorCommand, ScorecardFactorDto>
{
    /// <inheritdoc/>
    public Task<ScorecardFactorDto> Handle(CreateScorecardFactorCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScorecardFactorDto> HandleCoreAsync(CreateScorecardFactorCommand request, CancellationToken cancellationToken)
    {
        var code = request.Code.Value;
        if (await factors.AnyAsync(f => f.Code == code, cancellationToken).ConfigureAwait(false))
        {
            throw CreditManagementErrors.FactorCodeTaken();
        }

        var factor = new CreditScorecardFactor();
        ScorecardFactorRules.Apply(factor, request);
        await factors.AddAsync(factor, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ScorecardFactorDto>(factor);
    }
}
