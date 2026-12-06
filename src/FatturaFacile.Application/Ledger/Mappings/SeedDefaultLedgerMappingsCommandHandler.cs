// <copyright file="SeedDefaultLedgerMappingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Templates;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Mappings;

/// <summary>
/// Handles <see cref="SeedDefaultLedgerMappingsCommand"/> (Laravel "SeedDefaultMappingsHandler"). The answer is the number of
/// mappings created.
/// </summary>
/// <param name="templates">The template repository.</param>
/// <param name="accounts">The account repository.</param>
/// <param name="defaultMappings">The default mapping writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SeedDefaultLedgerMappingsCommandHandler(
    IRepository<ChartAccountTemplate> templates,
    IRepository<LedgerAccount> accounts,
    DefaultMappingWriter defaultMappings,
    IUnitOfWork unitOfWork) : IRequestHandler<SeedDefaultLedgerMappingsCommand, int>
{
    /// <inheritdoc/>
    public Task<int> Handle(SeedDefaultLedgerMappingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<int> HandleCoreAsync(SeedDefaultLedgerMappingsCommand command, CancellationToken cancellationToken)
    {
        var accountsByCode = (await accounts.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false))
            .GroupBy(a => a.AccountCode, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);
        var stored = await templates.ListAsync(t => t.IsActive, cancellationToken).ConfigureAwait(false);
        var created = 0;
        foreach (var template in stored.Where(t => command.SourceStandard is null || string.Equals(t.Key, command.SourceStandard, StringComparison.Ordinal)))
        {
            var definition = ChartTemplateReader.Read(template);
            created += await defaultMappings.AddMissingAsync(accountsByCode, definition.DefaultMappings, definition.Standard, fallBackToSourceCompany: true, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return created;
    }
}
