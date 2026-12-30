// <copyright file="UpdateFundCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Funds;

/// <summary>Handles <see cref="UpdateFundCommand"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="funds">The funds.</param>
/// <param name="ledger">The fund ledger.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateFundCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationFundProject> funds,
    FundLedger ledger,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateFundCommand, FundDto>
{
    /// <inheritdoc/>
    public Task<FundDto> Handle(UpdateFundCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FundDto> HandleCoreAsync(UpdateFundCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);
        var fund = await ledger.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        fund.Code = request.Code.Or(fund.Code)!;
        fund.Name = request.Name.Or(fund.Name)!;
        fund.FundType = request.FundType.Or(fund.FundType)!;
        fund.Description = request.Description.Or(fund.Description);
        fund.TargetAmount = request.TargetAmount.Or(fund.TargetAmount);
        fund.StartsOn = request.StartsOn.Or(fund.StartsOn);
        fund.EndsOn = request.EndsOn.Or(fund.EndsOn);
        fund.IsActive = request.IsActive ?? fund.IsActive;
        await FundRules.EnsureConsistentAsync(funds, fund, cancellationToken).ConfigureAwait(false);
        funds.Update(fund);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return FundDto.From(fund);
    }
}
