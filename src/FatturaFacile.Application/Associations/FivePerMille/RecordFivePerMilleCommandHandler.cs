// <copyright file="RecordFivePerMilleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.FivePerMille;

/// <summary>Handles <see cref="RecordFivePerMilleCommand"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="allocations">The allocations.</param>
/// <param name="settings">The settings.</param>
/// <param name="defaults">The defaults.</param>
/// <param name="poster">The poster.</param>
/// <param name="currency">The currency.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class RecordFivePerMilleCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationFivePerMilleAllocation> allocations,
    IRepository<AssociationSetting> settings,
    LedgerDefaultAccounts defaults,
    LedgerSourcePoster poster,
    AccountingCurrency currency,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RecordFivePerMilleCommand, FivePerMilleAllocationDto>
{
    /// <inheritdoc/>
    public Task<FivePerMilleAllocationDto> Handle(RecordFivePerMilleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task PostAsync(AssociationFivePerMilleAllocation allocation, Guid account, CancellationToken cancellationToken)
    {
        var description = $"5x1000 {allocation.ReferenceYear}";
        var liquidity = string.Equals(allocation.PaymentMethod, "cash", StringComparison.Ordinal)
            ? await defaults.CashAsync(cancellationToken).ConfigureAwait(false)
            : await defaults.BankAsync(await currency.CodeAsync(cancellationToken).ConfigureAwait(false), iban: null, cancellationToken).ConfigureAwait(false);
        var posted = await poster.PostAsync(
            new SourcePosting(
                "association_five_per_mille",
                allocation.Id,
                allocation.ReceivedOn,
                description,
                [
                    new JournalPostingLine { AccountId = liquidity, DebitAmount = allocation.Amount, Description = description },
                    new JournalPostingLine { AccountId = account, CreditAmount = allocation.Amount, Description = description },
                ],
                EntryNumber: SourcePosting.NewEntryNumber("ASC")),
            cancellationToken).ConfigureAwait(false);
        allocation.JournalEntryId = posted.Entry.Id;
    }

    private async Task<FivePerMilleAllocationDto> HandleCoreAsync(RecordFivePerMilleCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);
        var rows = await settings.ListAsync(_ => true, cancellationToken).ConfigureAwait(false);
        var allocation = new AssociationFivePerMilleAllocation
        {
            ReferenceYear = request.ReferenceYear!,
            ReceivedOn = request.ReceivedOn!.Value,
            Amount = request.Amount!.Value,
            PaymentMethod = request.PaymentMethod,
            Notes = request.Notes,
        };

        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            await allocations.AddAsync(allocation, cancellationToken).ConfigureAwait(false);
            if (rows.Count > 0 && rows[0].FivePerMilleRevenueAccountId is { } account)
            {
                await PostAsync(allocation, account, cancellationToken).ConfigureAwait(false);
            }

            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }

        return FivePerMilleMapping.ToDto(allocation);
    }
}
