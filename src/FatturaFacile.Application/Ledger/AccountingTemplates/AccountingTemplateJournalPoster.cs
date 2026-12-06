// <copyright file="AccountingTemplateJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.AccountingTemplates;

/// <summary>
/// Posts the journal of a template through the manual journal service (Laravel "AccountingTemplateController@post"): the fiscal period is
/// the one of the posting date unless given, the journal is linked to the template as its source, and the parallel books follow the
/// requested ledgers.
/// </summary>
/// <param name="manual">The manual journal service.</param>
/// <param name="periods">The fiscal period resolver.</param>
public sealed class AccountingTemplateJournalPoster(ManualJournalService manual, FiscalPeriodResolver periods) : IAccountingTemplateJournalPoster
{
    /// <inheritdoc/>
    public Task<JournalDto> PostAsync(AccountingTemplateJournalRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return PostCoreAsync(request, cancellationToken);
    }

    private static JournalPostingLine ToLine(AccountingTemplatePreviewLineDto line) =>
        new()
        {
            AccountId = line.AccountId,
            DebitAmount = decimal.Parse(line.DebitAmount, NumberStyles.Number, CultureInfo.InvariantCulture),
            CreditAmount = decimal.Parse(line.CreditAmount, NumberStyles.Number, CultureInfo.InvariantCulture),
            Description = line.Description,
            CostCenterId = line.CostCenterId,
        };

    private async Task<JournalDto> PostCoreAsync(AccountingTemplateJournalRequest request, CancellationToken cancellationToken)
    {
        var periodId = request.FiscalPeriodId ?? (await periods.ForDateAsync(request.PostingDate, cancellationToken).ConfigureAwait(false)).Id;
        var journal = new JournalPostingRequest
        {
            FiscalPeriodId = periodId,
            PostingDate = request.PostingDate,
            Description = request.Description,
            Status = request.Status,
            SourceDocumentType = JournalTypes.AccountingTemplateSource,
            SourceDocumentId = request.Template.Id,
            Lines = [.. request.Lines.Select(ToLine)],
        };
        var posted = await manual.CreateAsync(new ManualJournalRequest(journal, request.PostToLedgers), cancellationToken).ConfigureAwait(false);
        return JournalDto.From(posted);
    }
}
