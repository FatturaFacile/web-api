// <copyright file="CustomsLedgerPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Customs.Dossiers;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>
/// Posts duty and import VAT of a decision: a duty decision debits the duty expense, a VAT decision the input VAT by
/// rate, both credit the customs payable; refunds reverse them. No account is assumed. A corrected version posts only
/// the difference from the version already posted.
/// </summary>
/// <param name="decisions">The decisions.</param>
/// <param name="postings">The postings.</param>
/// <param name="settings">The customs settings.</param>
/// <param name="accounts">The chart of accounts.</param>
/// <param name="archive">The archive.</param>
/// <param name="journals">The way into the journal.</param>
/// <param name="periods">The fiscal periods.</param>
/// <param name="vatAccounts">The VAT accounts.</param>
/// <param name="currency">The accounting currency.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one accounting posting.")]
public sealed class CustomsLedgerPoster(
    IRepository<CustomsAssessmentDecision> decisions,
    IRepository<CustomsLedgerPosting> postings,
    IRepository<CustomsSettings> settings,
    IRepository<LedgerAccount> accounts,
    CustomsAssessmentArchive archive,
    JournalPostingService journals,
    FiscalPeriodResolver periods,
    VatAccountResolver vatAccounts,
    AccountingCurrency currency,
    IUnitOfWork unitOfWork)
{
    /// <summary>The source document type of the journal entries.</summary>
    public const string Source = "customs_assessment";

    private const string Francs = "CHF";

    /// <summary>Posts a decision; a posted one is returned as it is.</summary>
    /// <param name="decision">The decision.</param>
    /// <param name="actor">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The posting.</returns>
    /// <exception cref="DomainException">The decision cannot be posted.</exception>
    public Task<CustomsLedgerPosting> PostAsync(CustomsAssessmentDecision decision, Guid? actor, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(decision);
        return PostCoreAsync(decision, actor, cancellationToken);
    }

    private static List<JournalPostingLine> Pair(Guid accountId, decimal signed, CustomsVatGroup? vat = null)
    {
        var amount = CustomsDossierCalculator.Round(Math.Abs(signed));
        return
        [
            new JournalPostingLine
            {
                AccountId = accountId,
                DebitAmount = signed > 0m ? amount : 0m,
                CreditAmount = signed > 0m ? 0m : amount,
                Currency = Francs,
                VatBaseAmount = vat is null ? 0m : CustomsDossierCalculator.Round(Math.Abs(vat.Base)),
                VatTaxAmount = vat is null ? 0m : CustomsDossierCalculator.Round(Math.Abs(vat.Amount)),
                VatRatePercent = vat is null || vat.Rate < 0m ? null : vat.Rate,
            },
        ];
    }

    private async Task<CustomsLedgerPosting> PostCoreAsync(CustomsAssessmentDecision decision, Guid? actor, CancellationToken cancellationToken)
    {
        var id = decision.Id;
        var found = await postings.ListAsync(p => p.AssessmentDecisionId == id, cancellationToken).ConfigureAwait(false);
        if (found.Count > 0 && string.Equals(found[0].Status, CustomsLedgerPostingStatuses.Posted, StringComparison.Ordinal))
        {
            return found[0];
        }

        await RequirePostableAsync(decision, cancellationToken).ConfigureAwait(false);
        var isNew = found.Count == 0;
        var posting = isNew
            ? new CustomsLedgerPosting { AssessmentDecisionId = id }
            : await postings.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false) ?? found[0];
        posting.Status = CustomsLedgerPostingStatuses.Pending;
        posting.PostingDate = decision.DocumentDate;
        posting.DutyAmount = CustomsDossierCalculator.Round(decision.DutyAmount);
        posting.VatAmount = CustomsDossierCalculator.Round(decision.VatAmount);
        posting.FailureReason = null;

        if (decision.AmountNotCharged)
        {
            posting.Status = CustomsLedgerPostingStatuses.NotPostable;
            posting.FailureReason = "The decision states that the amount is not charged.";
            await SaveAsync(posting, isNew, cancellationToken).ConfigureAwait(false);
            return posting;
        }

        try
        {
            var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
            await using (transaction.ConfigureAwait(false))
            {
                posting.JournalEntryId = await WriteEntryAsync(decision, actor, cancellationToken).ConfigureAwait(false);
                posting.Status = CustomsLedgerPostingStatuses.Posted;
                await SaveAsync(posting, isNew, cancellationToken).ConfigureAwait(false);
                await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            }
        }
        catch (DomainException refusal)
        {
            // The reason stays on the posting, so that it can be fixed and tried again.
            posting.Status = CustomsLedgerPostingStatuses.Pending;
            posting.JournalEntryId = null;
            posting.FailureReason = refusal.Message;
            await SaveAsync(posting, isNew, cancellationToken).ConfigureAwait(false);
            throw;
        }

        return posting;
    }

    private async Task SaveAsync(CustomsLedgerPosting posting, bool isNew, CancellationToken cancellationToken)
    {
        if (isNew)
        {
            await postings.AddAsync(posting, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task RequirePostableAsync(CustomsAssessmentDecision decision, CancellationToken cancellationToken)
    {
        if (string.Equals(decision.DocumentType, CustomsAssessmentDocumentTypes.Export, StringComparison.Ordinal))
        {
            throw CustomsErrors.ExportNotPostable();
        }

        if (string.Equals(decision.SignatureStatus, CustomsSignatureStatuses.Invalid, StringComparison.Ordinal))
        {
            throw CustomsErrors.SignatureInvalid();
        }

        if (!(await archive.VerifyAsync(decision, cancellationToken).ConfigureAwait(false)).IsIntact)
        {
            throw CustomsErrors.ArchiveAltered();
        }
    }

    private async Task<Guid?> WriteEntryAsync(CustomsAssessmentDecision decision, Guid? actor, CancellationToken cancellationToken)
    {
        if (!string.Equals(await currency.CodeAsync(cancellationToken).ConfigureAwait(false), Francs, StringComparison.Ordinal))
        {
            throw CustomsErrors.LedgerNotInFrancs();
        }

        var setup = (await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var payable = await OwnAccountAsync(setup?.CustomsPayableAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw CustomsErrors.PayableAccountMissing();
        var previous = await PreviousPostedAsync(decision, cancellationToken).ConfigureAwait(false);
        var sign = CustomsAssessmentDocumentTypes.IsRefund(decision.DocumentType) ? -1m : 1m;

        List<JournalPostingLine> lines;
        if (CustomsAssessmentDocumentTypes.IsVat(decision.DocumentType))
        {
            var input = await InputVatAccountAsync(setup?.ImportVatAccountId, cancellationToken).ConfigureAwait(false);
            lines = await VatLinesAsync(decision, previous, sign, input, payable, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            var expense = await OwnAccountAsync(setup?.DutyExpenseAccountId, cancellationToken).ConfigureAwait(false)
                ?? throw CustomsErrors.DutyAccountMissing();
            var amount = (CustomsDossierCalculator.Round(decision.DutyAmount) - CustomsDossierCalculator.Round(previous?.DutyAmount ?? 0m)) * sign;
            lines = amount == 0m ? [] : [.. Pair(expense, amount), .. Pair(payable, -amount)];
        }

        if (lines.Count == 0)
        {
            return null;
        }

        var period = await periods.ForDateAsync(decision.DocumentDate, cancellationToken).ConfigureAwait(false);
        var written = await journals.CreateAndPostAsync(
            new JournalPostingRequest
            {
                FiscalPeriodId = period.Id,
                PostingDate = decision.DocumentDate,
                DocumentDate = decision.DocumentDate,
                Description = string.Create(CultureInfo.InvariantCulture, $"Customs assessment {decision.Mrn} v{decision.Version}"),
                SourceDocumentType = Source,
                SourceDocumentId = decision.Id,
                DocumentNumber = decision.Mrn,
                Lines = lines,
            },
            actor,
            cancellationToken).ConfigureAwait(false);
        return written.Entry.Id;
    }

    private async Task<Guid?> OwnAccountAsync(Guid? accountId, CancellationToken cancellationToken) =>
        accountId is { } id && await accounts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is not null ? id : null;

    /// <summary>The account must be one the VAT return reads, otherwise the tax would be deducted by nobody.</summary>
    /// <param name="configured">The account of the customs settings.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">It is no input VAT account.</exception>
    private async Task<Guid> InputVatAccountAsync(Guid? configured, CancellationToken cancellationToken)
    {
        var values = await vatAccounts.SettingsAsync(cancellationToken).ConfigureAwait(false);
        var inputs = (await vatAccounts.EffectiveAsync(values, "CH", cancellationToken).ConfigureAwait(false)).InputVatAccountIds;
        var chosen = configured?.ToString() ?? (inputs.Count > 0 ? inputs[0] : null);
        return chosen is not null && inputs.Contains(chosen, StringComparer.OrdinalIgnoreCase) && Guid.TryParse(chosen, out var id)
            ? id
            : throw CustomsErrors.ImportVatAccountInvalid();
    }

    private async Task<CustomsAssessmentDecision?> PreviousPostedAsync(CustomsAssessmentDecision decision, CancellationToken cancellationToken)
    {
        var (id, mrn, type) = (decision.Id, decision.Mrn, decision.DocumentType);
        var others = await decisions.ListAsync(d => d.Mrn == mrn && d.DocumentType == type && d.Id != id, cancellationToken).ConfigureAwait(false);
        var ids = others.Select(d => d.Id).ToList();
        var posted = await postings
            .ListAsync(p => ids.Contains(p.AssessmentDecisionId) && p.Status == CustomsLedgerPostingStatuses.Posted, cancellationToken)
            .ConfigureAwait(false);
        var latest = others.Where(d => posted.Any(p => p.AssessmentDecisionId == d.Id)).OrderByDescending(d => d.Version).FirstOrDefault();
        return latest is not null && latest.Version > decision.Version ? throw CustomsErrors.NewerVersionPosted() : latest;
    }

    private async Task<List<JournalPostingLine>> VatLinesAsync(
        CustomsAssessmentDecision decision,
        CustomsAssessmentDecision? previous,
        decimal sign,
        Guid input,
        Guid payable,
        CancellationToken cancellationToken)
    {
        var groups = await VatGroupsAsync(decision, sign, cancellationToken).ConfigureAwait(false);
        if (previous is not null)
        {
            var earlier = await VatGroupsAsync(previous, sign, cancellationToken).ConfigureAwait(false);
            groups =
            [
                .. groups.Concat(earlier.Select(g => new CustomsVatGroup(g.Rate, -g.Base, -g.Amount)))
                    .GroupBy(g => g.Rate)
                    .Select(g => new CustomsVatGroup(g.Key, g.Sum(x => x.Base), g.Sum(x => x.Amount))),
            ];
        }

        var changed = groups.Where(g => g.Amount != 0m).ToList();
        List<JournalPostingLine> lines = [.. changed.SelectMany(g => Pair(input, g.Amount, g))];
        return lines.Count == 0 ? [] : [.. lines, .. Pair(payable, -changed.Sum(g => CustomsDossierCalculator.Round(g.Amount)))];
    }

    /// <summary>The goods items must add up to the total the decision charges; a refund has none, so it states no rate (-1).</summary>
    /// <param name="decision">The decision.</param>
    /// <param name="sign">-1 for a refund.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The groups.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The goods items do not add up.</exception>
    private async Task<List<CustomsVatGroup>> VatGroupsAsync(CustomsAssessmentDecision decision, decimal sign, CancellationToken cancellationToken)
    {
        var content = await archive.ReadAsync(decision.XmlPath, cancellationToken).ConfigureAwait(false);
        var groups = CustomsAssessmentParser.Parse(content).VatByRate
            .Select(g => new CustomsVatGroup(g.Rate, CustomsDossierCalculator.Round(g.Base) * sign, CustomsDossierCalculator.Round(g.Amount) * sign))
            .ToList();
        var total = CustomsDossierCalculator.Round(decision.VatAmount) * sign;
        if (groups.Count == 0)
        {
            return [new CustomsVatGroup(-1m, 0m, total)];
        }

        if (groups.Sum(g => g.Amount) != total)
        {
            groups = groups.Count == 1 ? [groups[0] with { Amount = total }] : throw CustomsErrors.VatDoesNotAddUp();
        }

        return groups;
    }
}
