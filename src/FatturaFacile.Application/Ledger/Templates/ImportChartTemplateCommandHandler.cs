// <copyright file="ImportChartTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Mappings;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Templates;

/// <summary>
/// Handles <see cref="ImportChartTemplateCommand"/> (Laravel "ProvisionChartTemplateHandler"): creates the accounts of the
/// template that the tenant does not have yet, parents before children, and optionally the default mappings.
/// </summary>
/// <param name="templates">The template repository.</param>
/// <param name="accounts">The account repository.</param>
/// <param name="defaultMappings">The default mapping writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ImportChartTemplateCommandHandler(
    IRepository<ChartAccountTemplate> templates,
    IRepository<LedgerAccount> accounts,
    DefaultMappingWriter defaultMappings,
    IUnitOfWork unitOfWork) : IRequestHandler<ImportChartTemplateCommand, ChartTemplateImportDto>
{
    /// <inheritdoc/>
    public Task<ChartTemplateImportDto> Handle(ImportChartTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static LedgerAccount NewAccount(ChartTemplateNode node, ChartTemplateDefinition definition, string language, LedgerAccount? parent)
    {
        var account = new LedgerAccount(
            node.Code,
            ChartTemplateReader.Localize(node.Names, language, node.Code)!,
            node.Type,
            node.NormalBalance);
        account.Describe(ChartTemplateReader.Localize(node.Descriptions, language, fallback: null));
        account.SetStandard(definition.Standard);
        account.SetCurrency(definition.Currency);
        account.PlaceUnder(parent);
        account.SetOpenItems(node.OpenItemsEnabled);
        account.SetAllowedCurrencies(node.AllowedCurrencies);
        account.SetPostable(node.IsPostable);
        account.SetSystem(isSystem: true);
        account.SetActive(active: true);
        account.SetTemplateCode(definition.Key);
        account.SetStatutoryCode(node.StatutoryCode);
        account.SetReportingClass(node.ReportingClass);
        account.SetReconciliation(node.ReconciliationType is not null, node.ReconciliationType);
        return account;
    }

    private async Task<ChartTemplateImportDto> HandleCoreAsync(ImportChartTemplateCommand command, CancellationToken cancellationToken)
    {
        if (!ChartTemplateKeys.IsKnown(command.Key))
        {
            throw LedgerErrors.TemplateMissing();
        }

        var key = command.Key;
        var template = (await templates.ListAsync(t => t.Key == key && t.IsActive, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw LedgerErrors.TemplateNotFound(key);
        var definition = ChartTemplateReader.Read(template);
        var language = ChartTemplateReader.ResolveLanguage(command.Language ?? command.RequestLanguage);

        var existing = (await accounts.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false))
            .GroupBy(a => a.AccountCode, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);
        var created = 0;
        var skipped = 0;
        foreach (var node in definition.Nodes)
        {
            if (existing.ContainsKey(node.Code))
            {
                skipped++;
                continue;
            }

            var parent = node.ParentCode is { } parentCode ? existing.GetValueOrDefault(parentCode) : null;
            var account = NewAccount(node, definition, language, parent);
            await accounts.AddAsync(account, cancellationToken).ConfigureAwait(false);
            existing[node.Code] = account;
            created++;
        }

        var mappingsCreated = 0;
        if (command.IncludeDefaultMappings ?? true)
        {
            mappingsCreated = await defaultMappings.AddMissingAsync(existing, definition.DefaultMappings, definition.Standard, fallBackToSourceCompany: false, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ChartTemplateImportDto(key, created, skipped, mappingsCreated);
    }
}
