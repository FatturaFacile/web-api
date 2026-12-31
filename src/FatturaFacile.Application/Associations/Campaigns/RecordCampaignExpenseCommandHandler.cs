// <copyright file="RecordCampaignExpenseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Campaigns;

/// <summary>Handles <see cref="RecordCampaignExpenseCommand"/>.</summary>
/// <param name="campaigns">The campaigns.</param>
/// <param name="expenses">The campaign expenses.</param>
/// <param name="categories">The expense categories.</param>
/// <param name="accounts">The ledger accounts.</param>
/// <param name="defaults">The default accounts.</param>
/// <param name="poster">The ledger posting.</param>
/// <param name="currency">The accounting currency.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordCampaignExpenseCommandHandler(IRepository<AssociationCampaign> campaigns, IRepository<AssociationCampaignExpense> expenses, IRepository<AssociationExpenseCategory> categories, IRepository<LedgerAccount> accounts, LedgerDefaultAccounts defaults, LedgerSourcePoster poster, AccountingCurrency currency, IUnitOfWork unitOfWork) : IRequestHandler<RecordCampaignExpenseCommand, CampaignExpenseDto>
{
    /// <inheritdoc/>
    public Task<CampaignExpenseDto> Handle(RecordCampaignExpenseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CampaignExpenseDto> HandleCoreAsync(RecordCampaignExpenseCommand request, CancellationToken cancellationToken)
    {
        var campaign = await campaigns.GetByIdAsync(request.CampaignId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Campaign not found.");
        if (request.CategoryId is { } categoryId && !await categories.AnyAsync(c => c.Id == categoryId, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("category_id", "The selected category_id does not exist.");
        }

        if (request.ExpenseAccountId is { } chosen && !await accounts.AnyAsync(a => a.Id == chosen, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("expense_account_id", "The selected expense_account_id does not exist.");
        }

        var account = request.ExpenseAccountId ?? campaign.ExpenseAccountId
            ?? throw AssociationErrors.RuleViolation("association_finance.expense_account_missing", "No expense account is set for this campaign.");

        var expense = new AssociationCampaignExpense
        {
            CampaignId = campaign.Id,
            IncurredOn = request.IncurredOn!.Value,
            Description = request.Description!,
            Amount = request.Amount!.Value,
            ExpenseAccountId = account,
            PaymentMethod = request.PaymentMethod,
        };

        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            var liquidity = string.Equals(request.PaymentMethod, "cash", StringComparison.Ordinal)
                ? await defaults.CashAsync(cancellationToken).ConfigureAwait(false)
                : await defaults.BankAsync(await currency.CodeAsync(cancellationToken).ConfigureAwait(false), iban: null, cancellationToken).ConfigureAwait(false);
            await expenses.AddAsync(expense, cancellationToken).ConfigureAwait(false);
            var posted = await poster.PostAsync(
                new SourcePosting(
                    "association_campaign_expense",
                    expense.Id,
                    expense.IncurredOn,
                    expense.Description.Length > 255 ? expense.Description[..255] : expense.Description,
                    [
                        new JournalPostingLine { AccountId = account, DebitAmount = expense.Amount, CostCenterId = campaign.CostCenterId, Description = expense.Description },
                        new JournalPostingLine { AccountId = liquidity, CreditAmount = expense.Amount, Description = expense.Description },
                    ],
                    EntryNumber: SourcePosting.NewEntryNumber("ASC")),
                cancellationToken).ConfigureAwait(false);
            expense.JournalEntryId = posted.Entry.Id;
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }

        return new CampaignExpenseDto(
            expense.Id,
            expense.CampaignId,
            expense.IncurredOn,
            expense.Description,
            expense.Amount,
            expense.ExpenseAccountId,
            expense.PaymentMethod,
            expense.JournalEntryId);
    }
}
