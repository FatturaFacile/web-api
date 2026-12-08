// <copyright file="EfItalianVatRegisterStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ItalianVat;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.ItalianVat;

/// <summary>
/// The register reads that include soft-deleted rows (only the soft-delete filter is lifted, the tenant filter stays) and the
/// row lock of a sectional.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class EfItalianVatRegisterStore(ApplicationDbContext context) : IItalianVatRegisterStore
{
    /// <inheritdoc/>
    public async Task LockSectionAsync(Guid sectionId, CancellationToken cancellationToken)
    {
        // A no-op update takes the row lock (PostgreSQL) or the write lock (SQLite) until the transaction ends.
        _ = await context.Set<ItalianVatSection>()
            .Where(s => s.Id == sectionId)
            .ExecuteUpdateAsync(set => set.SetProperty(s => s.UpdatedAt, s => s.UpdatedAt), cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<bool> HasAnySectionAsync(CancellationToken cancellationToken) =>
        WithDeleted<ItalianVatSection>().AnyAsync(cancellationToken);

    /// <inheritdoc/>
    public Task<bool> SectionCodeTakenAsync(string code, CancellationToken cancellationToken) =>
        WithDeleted<ItalianVatSection>().AnyAsync(s => s.Code == code, cancellationToken);

    /// <inheritdoc/>
    public Task<int> HighestProtocolAsync(ItalianVatSection section, int year, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(section);
        return HighestProtocolCoreAsync(section, year, cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<ItalianVatRegisterEntry>> EntriesOfPrintAsync(Guid printId, CancellationToken cancellationToken) =>
        await WithDeleted<ItalianVatRegisterEntry>().AsNoTracking().Where(e => e.PrintId == printId).ToListAsync(cancellationToken).ConfigureAwait(false);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<ItalianVatGoodsMovement>> GoodsOfPrintAsync(Guid printId, CancellationToken cancellationToken) =>
        await WithDeleted<ItalianVatGoodsMovement>().AsNoTracking().Where(m => m.PrintId == printId).ToListAsync(cancellationToken).ConfigureAwait(false);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<ItalianVatRegisterEntry>> EntriesOfSourceAsync(string sourceType, Guid sourceId, CancellationToken cancellationToken) =>
        await WithDeleted<ItalianVatRegisterEntry>()
            .AsNoTracking()
            .Where(e => e.SourceType == sourceType && e.SourceId == sourceId)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

    private IQueryable<TEntity> WithDeleted<TEntity>()
        where TEntity : class => context.Set<TEntity>().IgnoreQueryFilters([QueryFilterNames.SoftDelete]);

    private async Task<int> HighestProtocolCoreAsync(ItalianVatSection section, int year, CancellationToken cancellationToken)
    {
        var sectionId = section.Id;
        var highest = section.IsGoodsRegister
            ? await WithDeleted<ItalianVatGoodsMovement>()
                .Where(m => m.SectionId == sectionId && m.Year == year)
                .MaxAsync(m => (int?)m.ProtocolNumber, cancellationToken)
                .ConfigureAwait(false)
            : await WithDeleted<ItalianVatRegisterEntry>()
                .Where(e => e.SectionId == sectionId && e.Year == year)
                .MaxAsync(e => (int?)e.ProtocolNumber, cancellationToken)
                .ConfigureAwait(false);
        return highest ?? 0;
    }
}
