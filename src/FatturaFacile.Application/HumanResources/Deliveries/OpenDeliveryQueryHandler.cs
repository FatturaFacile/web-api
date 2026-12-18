// <copyright file="OpenDeliveryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.HumanResources.Documents;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Deliveries;

/// <summary>Handles <see cref="OpenDeliveryQuery"/>.</summary>
/// <param name="access">The delivery access.</param>
/// <param name="deliveries">The deliveries.</param>
/// <param name="logs">The access log.</param>
/// <param name="store">The file store.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class OpenDeliveryQueryHandler(
    DeliveryAccess access,
    IRepository<DocumentDelivery> deliveries,
    IRepository<DocumentAccessLog> logs,
    IHrDocumentFileStore store,
    ICurrentUserService currentUser,
    TimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<OpenDeliveryQuery, EmployeeDocumentContent>
{
    private const int MaxUserAgent = 500;

    /// <inheritdoc/>
    public Task<EmployeeDocumentContent> Handle(OpenDeliveryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EmployeeDocumentContent> HandleCoreAsync(OpenDeliveryQuery request, CancellationToken cancellationToken)
    {
        var (delivery, own) = await access.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var content = await store.ReadAsync(delivery.FilePath, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.DocumentFileMissing();
        var now = clock.GetUtcNow().UtcDateTime;
        var agent = request.UserAgent is { Length: > MaxUserAgent } long_ ? long_[..MaxUserAgent] : request.UserAgent;

        // Only what the employee does is proof of receipt; an access by human resources is just logged.
        if (own && string.Equals(request.Action, DocumentAccessActions.Viewed, StringComparison.Ordinal) && delivery.ViewedAt is null)
        {
            delivery.ViewedAt = now;
            delivery.ViewedIp = request.IpAddress;
            delivery.ViewedUserAgent = agent;
            deliveries.Update(delivery);
        }
        else if (own && string.Equals(request.Action, DocumentAccessActions.Downloaded, StringComparison.Ordinal) && delivery.DownloadedAt is null)
        {
            delivery.DownloadedAt = now;
            delivery.DownloadedIp = request.IpAddress;
            delivery.DownloadedUserAgent = agent;
            deliveries.Update(delivery);
        }

        var log = new DocumentAccessLog
        {
            DeliveryId = delivery.Id,
            EmployeeId = delivery.EmployeeId,
            ActorUserId = currentUser.UserId,
            Action = request.Action,
            IpAddress = request.IpAddress,
            UserAgent = agent,
            OccurredAt = now,
        };
        await logs.AddAsync(log, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var name = string.Create(CultureInfo.InvariantCulture, $"{delivery.DocumentType}-{delivery.PeriodYear}-{delivery.PeriodMonth ?? 0:00}.pdf");
        return new EmployeeDocumentContent(DocumentFileRules.NameOf(name), "application/pdf", content);
    }
}
