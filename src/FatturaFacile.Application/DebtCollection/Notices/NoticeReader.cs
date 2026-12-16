// <copyright file="NoticeReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>Loads notices for the API: the name of the customer, the lines and the receipts.</summary>
/// <param name="notices">The notices.</param>
/// <param name="lines">The notice lines.</param>
/// <param name="receipts">The receipts.</param>
/// <param name="contacts">The customers.</param>
/// <param name="mapper">The mapper.</param>
public sealed class NoticeReader(
    IRepository<DunningNotice> notices,
    IRepository<DunningNoticeLine> lines,
    IRepository<DunningPecReceipt> receipts,
    IRepository<Contact> contacts,
    IMapper mapper)
{
    /// <summary>Loads a notice.</summary>
    /// <param name="id">The notice to load.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notice entity.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The notice does not exist.</exception>
    public async Task<DunningNotice> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await notices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw DebtNoticeErrors.NoticeNotFound();

    /// <summary>Presents notices with their customer, lines and receipts, in the order given.</summary>
    /// <param name="rows">The notices to present.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notices for the API.</returns>
    public Task<IReadOnlyList<NoticeDto>> PresentAsync(IReadOnlyList<DunningNotice> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentCoreAsync(rows, cancellationToken);
    }

    /// <summary>Presents one notice.</summary>
    /// <param name="notice">The notice to present.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notice for the API.</returns>
    public Task<NoticeDto> PresentAsync(DunningNotice notice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notice);
        return PresentOneAsync(notice, cancellationToken);
    }

    private async Task<NoticeDto> PresentOneAsync(DunningNotice notice, CancellationToken cancellationToken)
    {
        var presented = await PresentCoreAsync([notice], cancellationToken).ConfigureAwait(false);
        return presented[0];
    }

    private async Task<IReadOnlyList<NoticeDto>> PresentCoreAsync(IReadOnlyList<DunningNotice> rows, CancellationToken cancellationToken)
    {
        if (rows.Count == 0)
        {
            return [];
        }

        var noticeIds = rows.Select(n => n.Id).ToList();
        var customerIds = rows.Select(n => n.CustomerId).Distinct().ToList();
        var names = (await contacts.ListAsync(c => customerIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, CustomerNames.Of);
        var ownLines = (await lines.ListAsync(l => noticeIds.Contains(l.NoticeId), cancellationToken).ConfigureAwait(false))
            .OrderBy(l => l.DueDate)
            .ThenBy(l => l.DocumentNumber, StringComparer.Ordinal)
            .ToLookup(l => l.NoticeId);
        var ownReceipts = (await receipts.ListAsync(r => noticeIds.Contains(r.NoticeId), cancellationToken).ConfigureAwait(false))
            .OrderBy(r => r.ReceivedAt)
            .ToLookup(r => r.NoticeId);

        NoticeDto Present(DunningNotice notice) => mapper.Map<NoticeDto>(notice) with
        {
            CustomerName = names.GetValueOrDefault(notice.CustomerId),
            Lines = [.. ownLines[notice.Id].Select(mapper.Map<NoticeLineDto>)],
            Receipts = [.. ownReceipts[notice.Id].Select(mapper.Map<PecReceiptDto>)],
        };

        return [.. rows.Select(Present)];
    }
}
