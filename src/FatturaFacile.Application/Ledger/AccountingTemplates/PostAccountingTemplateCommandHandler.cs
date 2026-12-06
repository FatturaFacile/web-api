// <copyright file="PostAccountingTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.AccountingTemplates;

/// <summary>
/// Handles <see cref="PostAccountingTemplateCommand"/> (Laravel "AccountingTemplateController@post"): fills the template, refuses
/// lines that do not balance and hands the journal to <see cref="IAccountingTemplateJournalPoster"/>.
/// </summary>
/// <param name="templates">The template repository.</param>
/// <param name="engine">The template engine.</param>
/// <param name="poster">The journal poster.</param>
public sealed class PostAccountingTemplateCommandHandler(IRepository<AccountingTemplate> templates, AccountingTemplateEngine engine, IAccountingTemplateJournalPoster poster)
    : IRequestHandler<PostAccountingTemplateCommand, JournalDto>
{
    /// <inheritdoc/>
    public Task<JournalDto> Handle(PostAccountingTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JournalDto> HandleCoreAsync(PostAccountingTemplateCommand command, CancellationToken cancellationToken)
    {
        var template = await templates.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AccountingTemplateErrors.Missing();
        var preview = await engine.PreviewAsync(template, command, cancellationToken).ConfigureAwait(false);
        if (!preview.IsBalanced)
        {
            throw AccountingTemplateErrors.Unbalanced();
        }

        var request = new AccountingTemplateJournalRequest(
            template,
            command.PostingDate!.Value,
            command.FiscalPeriodId,
            string.IsNullOrWhiteSpace(command.Description) ? template.LocalizedName(command.Locale) : command.Description,
            command.Status ?? PostAccountingTemplateCommandValidator.PostedStatus,
            command.PostToLedgers ?? [],
            preview.Lines);
        return await poster.PostAsync(request, cancellationToken).ConfigureAwait(false);
    }
}
