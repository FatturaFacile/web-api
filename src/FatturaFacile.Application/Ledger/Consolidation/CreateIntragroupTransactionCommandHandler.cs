// <copyright file="CreateIntragroupTransactionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="CreateIntragroupTransactionCommand"/>: the margin is the stated one, or the sale price less the cost when both
/// are known; the share still in the group is 100 percent unless stated.
/// </summary>
/// <param name="groups">The group store.</param>
/// <param name="transactions">The transaction repository.</param>
public sealed class CreateIntragroupTransactionCommandHandler(ConsolidationGroupStore groups, IRepository<IntragroupTransaction> transactions)
    : IRequestHandler<CreateIntragroupTransactionCommand, IntragroupTransactionDto>
{
    /// <inheritdoc/>
    public Task<IntragroupTransactionDto> Handle(CreateIntragroupTransactionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntragroupTransactionDto> HandleCoreAsync(CreateIntragroupTransactionCommand command, CancellationToken cancellationToken)
    {
        var group = await groups.GetAsync(command.GroupId, cancellationToken).ConfigureAwait(false);
        var transaction = new IntragroupTransaction(
            group.Id,
            command.SellerTenantId!.Value,
            command.BuyerTenantId!.Value,
            command.AssetType!,
            command.TransactionDate!.Value,
            command.AssetAccountId!.Value,
            command.ProfitAccountId!.Value);
        transaction.Describe(command.RelationId, command.Description, command.Currency, command.SalePrice, command.SellerCost, command.MarginAmount);
        transaction.Track(command.RemainingPercentage, command.OpeningRemainingPercentage, command.UsefulLifeYears, command.DepreciationAccountId);
        await transactions.AddAsync(transaction, cancellationToken).ConfigureAwait(false);
        return IntragroupTransactionDto.From(transaction);
    }
}
