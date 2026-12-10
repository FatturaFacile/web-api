// <copyright file="PayslipReadReceipts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.Mobile.Devices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Mobile.Payslips;

/// <summary>
/// Finds the documents of the signed-in employee and records the read receipt of the first opening (Laravel
/// "MobilePayslipController::ownDocument" and "markRead"). The caller saves.
/// </summary>
/// <param name="documents">The documents.</param>
/// <param name="resolver">The resolver of the current device.</param>
/// <param name="current">What the request says about the device.</param>
/// <param name="user">The signed-in user.</param>
/// <param name="clock">The clock.</param>
public sealed class PayslipReadReceipts(
    IRepository<PayslipDocument> documents,
    CurrentDeviceResolver resolver,
    ICurrentDevice current,
    ICurrentUserService user,
    IDateTimeProvider clock)
{
    /// <summary>Finds a published document of the signed-in user.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked document.</returns>
    /// <exception cref="UnauthenticatedException">Nobody is signed in.</exception>
    /// <exception cref="EntityNotFoundException">The document does not exist, is not published or belongs to someone else.</exception>
    public async Task<PayslipDocument> RequireOwnAsync(Guid id, CancellationToken cancellationToken)
    {
        var userId = user.UserId ?? throw new UnauthenticatedException();
        var document = await documents.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return document is { PublishedAt: not null } && document.UserId == userId
            ? document
            : throw EntityNotFoundException.For("payslip_document", id);
    }

    /// <summary>Records the first opening of a document; later openings change nothing.</summary>
    /// <param name="document">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the receipt is recorded.</returns>
    public Task MarkReadAsync(PayslipDocument document, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(document);
        return document.ReadAt is null ? RecordAsync(document, cancellationToken) : Task.CompletedTask;
    }

    private async Task RecordAsync(PayslipDocument document, CancellationToken cancellationToken)
    {
        var device = await resolver.FindAsync(cancellationToken).ConfigureAwait(false);
        document.ReadAt = clock.UtcNow;
        document.ReadIp = current.IpAddress;
        document.ReadDeviceId = device?.DeviceId;
        documents.Update(document);
    }
}
