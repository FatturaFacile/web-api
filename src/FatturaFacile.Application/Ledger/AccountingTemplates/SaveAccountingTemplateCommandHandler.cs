// <copyright file="SaveAccountingTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.AccountingTemplates;

/// <summary>
/// Handles <see cref="SaveAccountingTemplateCommand"/> (Laravel "AccountingTemplateController@store" and "@update"): a template
/// of the tenant is created with the defaults of Laravel (general, standard, statutory, active) or changed; a system template is
/// read-only.
/// </summary>
/// <param name="templates">The template repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveAccountingTemplateCommandHandler(IRepository<AccountingTemplate> templates, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveAccountingTemplateCommand, AccountingTemplateDto>
{
    /// <inheritdoc/>
    public Task<AccountingTemplateDto> Handle(SaveAccountingTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Chosen(Optional<string?> value, string current) =>
        value.HasValue && value.Value is { } text ? text : current;

    private static AccountingTemplateValues Merge(SaveAccountingTemplateCommand command, AccountingTemplate? current)
    {
        var names = command.Names.HasValue && command.Names.Value is { } sent
            ? sent.ToDictionary(pair => pair.Key, pair => pair.Value ?? string.Empty, StringComparer.Ordinal)
            : current?.Names.ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal) ?? [with(StringComparer.Ordinal)];
        var descriptions = command.Descriptions.HasValue ? command.Descriptions.Value : current?.Descriptions;
        var parameters = command.Parameters.HasValue && command.Parameters.Value is { } sentParameters
            ? [.. sentParameters.Select(p => new AccountingTemplateParameter(p.Key ?? string.Empty, p.Type ?? string.Empty))]
            : current?.Parameters ?? [];
        var lines = command.Lines.HasValue && command.Lines.Value is { } sentLines
            ? [.. sentLines.Select(l => new AccountingTemplateLine(l.Account ?? string.Empty, l.Side ?? string.Empty, l.Amount ?? string.Empty, l.Description))]
            : current?.Lines ?? [];
        return new AccountingTemplateValues(
            Chosen(command.Code, current?.Code ?? string.Empty),
            Chosen(command.Category, current?.Category ?? AccountingTemplateRules.DefaultCategory),
            Chosen(command.JournalType, current?.JournalType ?? AccountingTemplateRules.DefaultJournalType),
            Chosen(command.LedgerType, current?.LedgerType ?? AccountingTemplateRules.DefaultLedgerType),
            names,
            descriptions,
            parameters,
            lines,
            command.IsActive.HasValue && command.IsActive.Value is { } active ? active : current?.IsActive ?? true);
    }

    private async Task<AccountingTemplateDto> HandleCoreAsync(SaveAccountingTemplateCommand command, CancellationToken cancellationToken)
    {
        AccountingTemplate? existing = null;
        if (command.Id is { } id)
        {
            existing = await templates.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw AccountingTemplateErrors.Missing();
            if (existing.TenantId is null || existing.IsSystem)
            {
                throw AccountingTemplateErrors.ReadOnly();
            }
        }

        var values = Merge(command, existing);
        var template = existing ?? new AccountingTemplate(values.Code);
        template.Apply(values);
        if (existing is null)
        {
            await templates.AddAsync(template, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return AccountingTemplatePresenter.ToDto(template, command.Locale);
    }
}
