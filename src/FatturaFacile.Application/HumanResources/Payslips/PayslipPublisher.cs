// <copyright file="PayslipPublisher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Documents;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Payslips;

/// <summary>Stores and publishes the documents of the employees; the caller saves.</summary>
/// <param name="deliveries">The deliveries.</param>
/// <param name="logs">The access log.</param>
/// <param name="store">The file store.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="clock">The clock.</param>
public sealed class PayslipPublisher(
    IRepository<DocumentDelivery> deliveries,
    IRepository<DocumentAccessLog> logs,
    IHrDocumentFileStore store,
    ICurrentUserService currentUser,
    ITenantProvider tenants,
    TimeProvider clock)
{
    /// <summary>Stores the pages of an employee and publishes them.</summary>
    /// <param name="batch">The batch.</param>
    /// <param name="employeeId">The employee.</param>
    /// <param name="matchedType">How the employee was found.</param>
    /// <param name="content">The PDF of the employee.</param>
    /// <param name="stored">Collects the paths written, so that the caller can remove them on failure.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The delivery.</returns>
    public Task<DocumentDelivery> PublishAsync(PayslipSplitBatch batch, Guid employeeId, string matchedType, byte[] content, ICollection<string> stored, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(batch);
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(stored);
        return PublishCoreAsync(batch, employeeId, matchedType, content, stored, cancellationToken);
    }

    /// <summary>Removes files whose records could not be saved.</summary>
    /// <param name="paths">The paths.</param>
    /// <returns>A task.</returns>
    public Task DiscardAsync(IEnumerable<string> paths)
    {
        ArgumentNullException.ThrowIfNull(paths);
        return DiscardCoreAsync(paths);
    }

    private async Task<DocumentDelivery> PublishCoreAsync(PayslipSplitBatch batch, Guid employeeId, string matchedType, byte[] content, ICollection<string> stored, CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var delivery = new DocumentDelivery
        {
            EmployeeId = employeeId,
            BatchId = batch.Id,
            DocumentType = batch.DocumentType,
            PeriodYear = batch.PeriodYear,
            PeriodMonth = batch.PeriodMonth,
            FilePath = $"{tenants.TenantId:N}/{employeeId:N}/{Guid.CreateVersion7():N}.pdf",
            FileHashSha256 = Convert.ToHexStringLower(SHA256.HashData(content)),
            FileSizeBytes = content.Length,
            MatchedIdentifierType = matchedType,
            PublishedAt = now,
        };
        await store.SaveAsync(delivery.FilePath, content, cancellationToken).ConfigureAwait(false);
        stored.Add(delivery.FilePath);
        await deliveries.AddAsync(delivery, cancellationToken).ConfigureAwait(false);
        var log = new DocumentAccessLog
        {
            DeliveryId = delivery.Id,
            EmployeeId = employeeId,
            ActorUserId = currentUser.UserId,
            Action = DocumentAccessActions.Published,
            OccurredAt = now,
        };
        await logs.AddAsync(log, cancellationToken).ConfigureAwait(false);
        return delivery;
    }

    private async Task DiscardCoreAsync(IEnumerable<string> paths)
    {
        foreach (var path in paths)
        {
            await store.DeleteAsync(path).ConfigureAwait(false);
        }
    }
}
