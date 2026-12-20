// <copyright file="GetArubaDownloadQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Handles <see cref="GetArubaDownloadQuery"/>.</summary>
/// <param name="downloads">The download requests.</param>
/// <param name="poller">The poller of the jobs.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetArubaDownloadQueryHandler(IRepository<ArubaDownload> downloads, ArubaDownloadPoller poller, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<GetArubaDownloadQuery, ArubaDownloadDto>
{
    /// <inheritdoc/>
    public Task<ArubaDownloadDto> Handle(GetArubaDownloadQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ArubaDownloadDto> HandleCoreAsync(GetArubaDownloadQuery request, CancellationToken cancellationToken)
    {
        var download = await downloads.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ArubaErrors.DownloadNotFound();
        var waiting = string.Equals(download.Status, ArubaDownloadStatuses.Requested, StringComparison.Ordinal);
        await poller.PollAsync(download, cancellationToken).ConfigureAwait(false);
        if (waiting)
        {
            downloads.Update(download);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return mapper.Map<ArubaDownloadDto>(download);
    }
}
