// <copyright file="ExportNoticeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>Handles <see cref="ExportNoticeQuery"/>.</summary>
/// <param name="reader">The notice reader.</param>
/// <param name="renderer">The PDF renderer.</param>
/// <param name="lines">The notice lines.</param>
/// <param name="receipts">The receipts.</param>
/// <param name="contacts">The customers.</param>
public sealed class ExportNoticeQueryHandler(
    NoticeReader reader,
    NoticePdfRenderer renderer,
    IRepository<DunningNoticeLine> lines,
    IRepository<DunningPecReceipt> receipts,
    IRepository<Contact> contacts)
    : IRequestHandler<ExportNoticeQuery, NoticeFileDto>
{
    /// <inheritdoc/>
    public Task<NoticeFileDto> Handle(ExportNoticeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NoticeFileDto> HandleCoreAsync(ExportNoticeQuery request, CancellationToken cancellationToken)
    {
        var notice = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var own = (await lines.ListAsync(l => l.NoticeId == notice.Id, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.DueDate).ToList();
        var ownReceipts = (await receipts.ListAsync(r => r.NoticeId == notice.Id, cancellationToken).ConfigureAwait(false)).OrderBy(r => r.ReceivedAt).ToList();
        var customer = await contacts.GetByIdAsync(notice.CustomerId, cancellationToken).ConfigureAwait(false);
        var pdf = await renderer.RenderAsync(notice, cancellationToken).ConfigureAwait(false);
        return new NoticeFileDto(NoticePackageBuilder.Build(notice, own, ownReceipts, customer, pdf), notice.Number + ".zip", "application/zip");
    }
}
