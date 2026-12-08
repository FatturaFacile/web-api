// <copyright file="ItalianVatPrintReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ItalianVat.Prints;

/// <summary>
/// Reads the lines covered by a definitive print.
/// </summary>
/// <param name="prints">The print repository.</param>
/// <param name="store">The register store.</param>
public sealed class ItalianVatPrintReader(IRepository<ItalianVatRegisterPrint> prints, IItalianVatRegisterStore store)
{
    /// <summary>
    /// Finds a print of the tenant.
    /// </summary>
    /// <param name="id">The print identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The print.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">It does not exist.</exception>
    public async Task<ItalianVatRegisterPrint> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await prints.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ItalianVatRefusals.PrintMissing();

    /// <summary>
    /// Reads the printed rows in protocol order.
    /// </summary>
    /// <param name="section">The sectional of the print.</param>
    /// <param name="printId">The print.</param>
    /// <param name="includeDeleted">Whether deleted rows are read too (verification).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines with a flag telling whether the row was deleted.</returns>
    public Task<IReadOnlyList<(ItalianVatPrintLine Line, bool Deleted)>> ReadAsync(ItalianVatSection section, Guid printId, bool includeDeleted, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(section);
        return ReadCoreAsync(section, printId, includeDeleted, cancellationToken);
    }

    private async Task<IReadOnlyList<(ItalianVatPrintLine Line, bool Deleted)>> ReadCoreAsync(ItalianVatSection section, Guid printId, bool includeDeleted, CancellationToken cancellationToken)
    {
        IEnumerable<(ItalianVatPrintLine Line, bool Deleted)> rows = section.IsGoodsRegister
            ? (await store.GoodsOfPrintAsync(printId, cancellationToken).ConfigureAwait(false)).Select(m => (ItalianVatPrintLine.Of(m), m.IsDeleted))
            : (await store.EntriesOfPrintAsync(printId, cancellationToken).ConfigureAwait(false)).Select(e => (ItalianVatPrintLine.Of(e), e.IsDeleted));
        return [.. rows.Where(r => includeDeleted || !r.Deleted).OrderBy(r => r.Line.Protocol)];
    }
}
