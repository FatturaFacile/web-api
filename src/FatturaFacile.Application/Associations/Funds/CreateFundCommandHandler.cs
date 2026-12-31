// <copyright file="CreateFundCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Funds;

/// <summary>Handles <see cref="CreateFundCommand"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="funds">The funds.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateFundCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationFundProject> funds,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateFundCommand, FundDto>
{
    /// <inheritdoc/>
    public Task<FundDto> Handle(CreateFundCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FundDto> HandleCoreAsync(CreateFundCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);
        var fund = new AssociationFundProject
        {
            Code = request.Code!,
            Name = request.Name!,
            FundType = request.FundType!,
            Description = request.Description,
            TargetAmount = request.TargetAmount,
            StartsOn = request.StartsOn,
            EndsOn = request.EndsOn,
            IsActive = request.IsActive ?? true,
        };
        await FundRules.EnsureConsistentAsync(funds, fund, cancellationToken).ConfigureAwait(false);
        await funds.AddAsync(fund, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return FundDto.From(fund);
    }
}
