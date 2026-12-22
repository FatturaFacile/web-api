// <copyright file="GetPagoPaNoticeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>
/// Handles <see cref="GetPagoPaNoticeQuery"/>. The notice is rendered from the position on every request, so it always shows the
/// amounts and dates of the moment; the first time, the name of the file is recorded on the position.
/// </summary>
/// <param name="positions">The debt positions.</param>
/// <param name="installments">The installments.</param>
/// <param name="configs">The configurations.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetPagoPaNoticeQueryHandler(
    IRepository<PagoPaDebtPosition> positions,
    IRepository<PagoPaInstallment> installments,
    PagoPaConfigStore configs,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetPagoPaNoticeQuery, PagoPaExportFile>
{
    private const string ContentType = "application/pdf";

    /// <inheritdoc/>
    public Task<PagoPaExportFile> Handle(GetPagoPaNoticeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PagoPaExportFile> HandleCoreAsync(GetPagoPaNoticeQuery request, CancellationToken cancellationToken)
    {
        var position = await positions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (position is not { IsDeleted: false })
        {
            throw PagoPaErrors.DebtPositionNotFound();
        }

        var config = await configs.RequireAsync(position.ConfigId, cancellationToken).ConfigureAwait(false);
        var positionId = position.Id;
        var plan = (await installments.ListAsync(i => i.DebtPositionId == positionId && !i.IsDeleted, cancellationToken).ConfigureAwait(false))
            .OrderBy(i => i.InstallmentNumber)
            .ToList();
        var name = "pagopa-notice-" + position.NoticeNumber + ".pdf";
        if (!string.Equals(position.NoticePdfPath, name, StringComparison.Ordinal))
        {
            position.NoticePdfPath = name;
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        var content = SimplePdfWriter.Write(PagoPaNoticeLayout.Title, PagoPaNoticeLayout.Lines(config, position, plan));
        return new PagoPaExportFile(name, ContentType, content);
    }
}
