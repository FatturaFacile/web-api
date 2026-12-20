// <copyright file="RequestArubaDownloadCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>
/// Handles <see cref="RequestArubaDownloadCommand"/>: every invoice must exist in the company with the direction of the request and
/// must be known to Aruba. The archive is prepared by Aruba and stored when a read of the request finds it ready.
/// </summary>
/// <param name="transmissions">The transmissions.</param>
/// <param name="downloads">The download requests.</param>
/// <param name="gateway">The Aruba gateway.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RequestArubaDownloadCommandHandler(
    IRepository<ArubaTransmission> transmissions,
    IRepository<ArubaDownload> downloads,
    IArubaGateway gateway,
    IDateTimeProvider clock,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RequestArubaDownloadCommand, ArubaDownloadDto>
{
    /// <inheritdoc/>
    public Task<ArubaDownloadDto> Handle(RequestArubaDownloadCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ArubaDownloadDto> HandleCoreAsync(RequestArubaDownloadCommand request, CancellationToken cancellationToken)
    {
        var direction = request.Direction!;
        var ids = request.Ids!.Select(i => i!.Value).Distinct().ToList();
        var found = await transmissions.ListAsync(t => ids.Contains(t.Id) && t.Direction == direction, cancellationToken).ConfigureAwait(false);
        if (found.Count != ids.Count || found.Any(t => string.IsNullOrEmpty(t.ArubaId)))
        {
            throw ArubaErrors.InvalidDownloadInvoices();
        }

        var types = request.Types!.Distinct(StringComparer.Ordinal).ToList();
        var arubaIds = found.OrderBy(t => t.Id).Select(t => t.ArubaId!).ToList();
        var jobId = await gateway.RequestDownloadAsync(new ArubaDownloadRequest(direction, arubaIds, types), cancellationToken).ConfigureAwait(false);
        var download = new ArubaDownload
        {
            Direction = direction,
            InvoiceIds = [.. ids],
            Types = [.. types],
            JobId = jobId,
            Status = ArubaDownloadStatuses.Requested,
            RequestedAt = clock.UtcNow,
        };
        await downloads.AddAsync(download, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ArubaDownloadDto>(download);
    }
}
