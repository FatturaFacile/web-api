// <copyright file="FakeItalianVatStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ItalianVat;
using FatturaFacile.Domain.ItalianVat;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The register store over the in-memory repositories (rows marked deleted stay visible, as with "withTrashed").
/// </summary>
/// <param name="sections">The sectionals.</param>
/// <param name="entries">The register lines.</param>
/// <param name="goods">The goods movements.</param>
public sealed class FakeItalianVatStore(
    InMemoryRepository<ItalianVatSection> sections,
    InMemoryRepository<ItalianVatRegisterEntry> entries,
    InMemoryRepository<ItalianVatGoodsMovement> goods) : IItalianVatRegisterStore
{
    /// <summary>Gets the locked sectionals.</summary>
    public IList<Guid> Locked { get; } = [];

    /// <inheritdoc/>
    public Task LockSectionAsync(Guid sectionId, CancellationToken cancellationToken)
    {
        Locked.Add(sectionId);
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public Task<bool> HasAnySectionAsync(CancellationToken cancellationToken) => Task.FromResult(sections.Items.Count > 0);

    /// <inheritdoc/>
    public Task<bool> SectionCodeTakenAsync(string code, CancellationToken cancellationToken) =>
        Task.FromResult(sections.Items.Any(s => string.Equals(s.Code, code, StringComparison.Ordinal)));

    /// <inheritdoc/>
    public Task<int> HighestProtocolAsync(ItalianVatSection section, int year, CancellationToken cancellationToken)
    {
        var numbers = section.IsGoodsRegister
            ? goods.Items.Where(m => m.SectionId == section.Id && m.Year == year).Select(m => m.ProtocolNumber)
            : entries.Items.Where(e => e.SectionId == section.Id && e.Year == year).Select(e => e.ProtocolNumber);
        return Task.FromResult(numbers.DefaultIfEmpty(0).Max());
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<ItalianVatRegisterEntry>> EntriesOfPrintAsync(Guid printId, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<ItalianVatRegisterEntry>>([.. entries.Items.Where(e => e.PrintId == printId)]);

    /// <inheritdoc/>
    public Task<IReadOnlyList<ItalianVatGoodsMovement>> GoodsOfPrintAsync(Guid printId, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<ItalianVatGoodsMovement>>([.. goods.Items.Where(m => m.PrintId == printId)]);

    /// <inheritdoc/>
    public Task<IReadOnlyList<ItalianVatRegisterEntry>> EntriesOfSourceAsync(string sourceType, Guid sourceId, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<ItalianVatRegisterEntry>>([.. entries.Items.Where(e => string.Equals(e.SourceType, sourceType, StringComparison.Ordinal) && e.SourceId == sourceId)]);
}
