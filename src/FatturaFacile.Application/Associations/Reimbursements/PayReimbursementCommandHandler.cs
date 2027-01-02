// <copyright file="PayReimbursementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Reimbursements;

/// <summary>
/// Pays a reimbursement: the expense account of the request, of its campaign or of the settings, in that order, against
/// cash or bank.
/// </summary>
/// <param name="gate">The capability gate.</param>
/// <param name="reimbursements">The reimbursements.</param>
/// <param name="campaigns">The campaigns.</param>
/// <param name="jurisdiction">The settings of the module.</param>
/// <param name="defaults">The default ledger accounts.</param>
/// <param name="poster">The ledger.</param>
/// <param name="currency">The currency of the books.</param>
/// <param name="protector">The protector of personal data.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class PayReimbursementCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationReimbursement> reimbursements,
    IRepository<AssociationCampaign> campaigns,
    AssociationJurisdiction jurisdiction,
    LedgerDefaultAccounts defaults,
    LedgerSourcePoster poster,
    AccountingCurrency currency,
    ISecretProtector protector,
    IUnitOfWork unitOfWork)
    : IRequestHandler<PayReimbursementCommand, ReimbursementDto>
{
    private const string Source = "association_reimbursement";

    /// <inheritdoc/>
    public Task<ReimbursementDto> Handle(PayReimbursementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReimbursementDto> HandleCoreAsync(PayReimbursementCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);
        var row = await reimbursements.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Reimbursement not found.");
        if (!string.Equals(row.Status, ReimbursementRules.Approved, StringComparison.Ordinal))
        {
            throw AssociationErrors.Conflict("association_governance.reimbursement_not_approved", "Only an approved reimbursement can be paid.");
        }

        var campaign = row.CampaignId is { } campaignId
            ? await campaigns.GetByIdAsync(campaignId, cancellationToken).ConfigureAwait(false)
            : null;
        var account = row.ExpenseAccountId
            ?? campaign?.ExpenseAccountId
            ?? (await jurisdiction.SettingsAsync(cancellationToken).ConfigureAwait(false)).ReimbursementAccountId
            ?? throw AssociationErrors.RuleViolation("association_governance.reimbursement_account_missing", "No expense account is set for reimbursements.");

        var description = "Reimbursement: " + row.Description;
        description = description.Length > 255 ? description[..255] : description;
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            var liquidity = string.Equals(request.PaymentMethod, "cash", StringComparison.Ordinal)
                ? await defaults.CashAsync(cancellationToken).ConfigureAwait(false)
                : await defaults.BankAsync(await currency.CodeAsync(cancellationToken).ConfigureAwait(false), iban: null, cancellationToken).ConfigureAwait(false);
            var posted = await poster.PostAsync(
                new SourcePosting(
                    Source,
                    row.Id,
                    request.PaidOn!.Value,
                    description,
                    [
                        new JournalPostingLine { AccountId = account, DebitAmount = row.Amount, CostCenterId = row.CostCenterId, ProjectId = row.ProjectId, Description = description },
                        new JournalPostingLine { AccountId = liquidity, CreditAmount = row.Amount, Description = description },
                    ],
                    EntryNumber: SourcePosting.NewEntryNumber("ASC")),
                cancellationToken).ConfigureAwait(false);
            row.Status = ReimbursementRules.Paid;
            row.PaidOn = request.PaidOn;
            row.PaymentMethod = request.PaymentMethod;
            row.JournalEntryId = posted.Entry.Id;
            reimbursements.Update(row);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }

        return ReimbursementMapping.ToDto(row, protector);
    }
}
