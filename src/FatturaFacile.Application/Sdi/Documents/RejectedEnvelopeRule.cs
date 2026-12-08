// <copyright file="RejectedEnvelopeRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sdi;

namespace FatturaFacile.Application.Sdi.Documents;

/// <summary>
/// "Correct and resubmit" is possible only for a rejected envelope, within the resubmission window.
/// </summary>
public static class RejectedEnvelopeRule
{
    /// <summary>
    /// Loads an envelope of the current tenant that may be resubmitted.
    /// </summary>
    /// <param name="documents">The envelopes.</param>
    /// <param name="id">The envelope.</param>
    /// <param name="now">The current instant.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The tracked envelope.</returns>
    /// <exception cref="EntityNotFoundException">The envelope does not exist.</exception>
    /// <exception cref="BusinessRuleViolationException">It is not rejected or the window is closed.</exception>
    public static Task<FpaDocument> LoadAsync(IRepository<FpaDocument> documents, Guid id, DateTime now, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(documents);
        return LoadCoreAsync(documents, id, now, cancellationToken);
    }

    private static async Task<FpaDocument> LoadCoreAsync(IRepository<FpaDocument> documents, Guid id, DateTime now, CancellationToken cancellationToken)
    {
        var document = await documents.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(FpaDocument), id);
        if (!string.Equals(document.Status, FpaStatuses.Rejected, StringComparison.Ordinal))
        {
            throw SdiErrors.Resubmission("Only a rejected document can be resubmitted.");
        }

        var open = document.ResubmissionDeadlineAt is { } deadline && now <= deadline;
        return open ? document : throw SdiErrors.Resubmission("The resubmission deadline has passed.");
    }
}
