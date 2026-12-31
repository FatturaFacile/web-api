// <copyright file="RecordFundMovementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Funds;

/// <summary>Handles <see cref="RecordFundMovementCommand"/>. A release never takes the balance below zero.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="funds">The funds.</param>
/// <param name="movements">The movements.</param>
/// <param name="ledger">The fund ledger.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordFundMovementCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationFundProject> funds,
    IRepository<AssociationFundMovement> movements,
    FundLedger ledger,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RecordFundMovementCommand, FundMovementDto>
{
    /// <inheritdoc/>
    public Task<FundMovementDto> Handle(RecordFundMovementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FundMovementDto> HandleCoreAsync(RecordFundMovementCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);

        // The fund is read before the balance: a movement saved in between changes it and this save is refused.
        var fund = await ledger.RequireAsync(request.FundId, cancellationToken).ConfigureAwait(false);
        if (string.Equals(request.Direction, FundTypes.Outflow, StringComparison.Ordinal)
            && await ledger.BalanceAsync(fund.Id, cancellationToken).ConfigureAwait(false) < request.Amount!.Value)
        {
            throw AssociationErrors.RuleViolation("association_finance.fund_insufficient", "The fund does not have enough balance for this release.");
        }

        var movement = new AssociationFundMovement
        {
            FundProjectId = fund.Id,
            Direction = request.Direction!,
            Amount = request.Amount!.Value,
            MovedOn = request.MovedOn!.Value,
            Description = request.Description!,
        };
        await movements.AddAsync(movement, cancellationToken).ConfigureAwait(false);
        funds.Update(fund);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return FundMovementDto.From(movement);
    }
}
