// <copyright file="ItalianVatNumbering.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ItalianVat.Registers;

/// <summary>
/// Gives the next position of a sectional: locks the sectional, refuses a period closed by a definitive print and takes the next
/// progressive protocol of the year (deleted lines keep their number). Call it inside a transaction.
/// </summary>
/// <param name="prints">The print repository.</param>
/// <param name="store">The register store.</param>
public sealed class ItalianVatNumbering(IRepository<ItalianVatRegisterPrint> prints, IItalianVatRegisterStore store)
{
    /// <summary>
    /// Reserves the next position.
    /// </summary>
    /// <param name="section">The sectional.</param>
    /// <param name="date">The date of registration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The position.</returns>
    public Task<ItalianVatProtocol> ReserveAsync(ItalianVatSection section, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(section);
        return ReserveCoreAsync(section, date, cancellationToken);
    }

    private async Task<ItalianVatProtocol> ReserveCoreAsync(ItalianVatSection section, DateOnly date, CancellationToken cancellationToken)
    {
        await store.LockSectionAsync(section.Id, cancellationToken).ConfigureAwait(false);
        var sectionId = section.Id;
        var year = date.Year;
        var printed = await prints.ListAsync(p => p.SectionId == sectionId && p.Year == year, cancellationToken).ConfigureAwait(false);
        if (printed.Count > 0 && printed.Max(p => p.PeriodTo) is var until && date <= until)
        {
            throw ItalianVatRefusals.Closed(until);
        }

        var highest = await store.HighestProtocolAsync(section, year, cancellationToken).ConfigureAwait(false);
        return new ItalianVatProtocol(sectionId, highest + 1, date);
    }
}
