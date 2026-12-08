// <copyright file="IItalianVatRegisterStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;

namespace FatturaFacile.Application.ItalianVat;

/// <summary>
/// The register reads that include the soft-deleted rows (Laravel "withTrashed") and the lock that serializes the numbering of
/// a sectional. Every read stays inside the active tenant.
/// </summary>
public interface IItalianVatRegisterStore
{
    /// <summary>Locks the row of a sectional until the active transaction ends, so concurrent writers wait.</summary>
    /// <param name="sectionId">The sectional.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task LockSectionAsync(Guid sectionId, CancellationToken cancellationToken);

    /// <summary>Tells whether the tenant ever had a sectional.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when there is one, deleted or not.</returns>
    public Task<bool> HasAnySectionAsync(CancellationToken cancellationToken);

    /// <summary>Tells whether a sectional code is taken.</summary>
    /// <param name="code">The upper-case code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when taken, even by a deleted sectional.</returns>
    public Task<bool> SectionCodeTakenAsync(string code, CancellationToken cancellationToken);

    /// <summary>Gets the highest protocol number of a sectional in a year: deleted lines keep their number.</summary>
    /// <param name="section">The sectional.</param>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The highest number, or zero.</returns>
    public Task<int> HighestProtocolAsync(ItalianVatSection section, int year, CancellationToken cancellationToken);

    /// <summary>Gets the register lines of a print, deleted ones included.</summary>
    /// <param name="printId">The print.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public Task<IReadOnlyList<ItalianVatRegisterEntry>> EntriesOfPrintAsync(Guid printId, CancellationToken cancellationToken);

    /// <summary>Gets the goods movements of a print, deleted ones included.</summary>
    /// <param name="printId">The print.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The movements.</returns>
    public Task<IReadOnlyList<ItalianVatGoodsMovement>> GoodsOfPrintAsync(Guid printId, CancellationToken cancellationToken);

    /// <summary>Gets the register lines recorded from a source record, deleted ones included.</summary>
    /// <param name="sourceType">The source type.</param>
    /// <param name="sourceId">The source record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public Task<IReadOnlyList<ItalianVatRegisterEntry>> EntriesOfSourceAsync(string sourceType, Guid sourceId, CancellationToken cancellationToken);
}
