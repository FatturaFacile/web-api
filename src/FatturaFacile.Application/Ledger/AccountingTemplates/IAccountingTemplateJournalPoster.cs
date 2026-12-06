// <copyright file="IAccountingTemplateJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;

namespace FatturaFacile.Application.Ledger.AccountingTemplates;

/// <summary>
/// Posts the journal a template yields (Laravel "ManualJournalService::create"). Implemented by "AccountingTemplateJournalPoster" on the posting service.
/// </summary>
public interface IAccountingTemplateJournalPoster
{
    /// <summary>
    /// Creates the journal, with the fiscal period of the posting date when none is given.
    /// </summary>
    /// <param name="request">The journal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal that was created.</returns>
    public Task<JournalDto> PostAsync(AccountingTemplateJournalRequest request, CancellationToken cancellationToken);
}
