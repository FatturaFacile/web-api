// <copyright file="UpdateScorecardFactorCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>Handles <see cref="UpdateScorecardFactorCommand"/>.</summary>
/// <param name="factors">The factors.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateScorecardFactorCommandHandler(IRepository<CreditScorecardFactor> factors, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateScorecardFactorCommand, ScorecardFactorDto>
{
    /// <inheritdoc/>
    public Task<ScorecardFactorDto> Handle(UpdateScorecardFactorCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScorecardFactorDto> HandleCoreAsync(UpdateScorecardFactorCommand request, CancellationToken cancellationToken)
    {
        var factor = await factors.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.FactorNotFound();
        if (request.Code.Value is { } code && await factors.AnyAsync(f => f.Code == code && f.Id != request.Id, cancellationToken).ConfigureAwait(false))
        {
            throw CreditManagementErrors.FactorCodeTaken();
        }

        ScorecardFactorRules.Apply(factor, request);
        factors.Update(factor);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ScorecardFactorDto>(factor);
    }
}
