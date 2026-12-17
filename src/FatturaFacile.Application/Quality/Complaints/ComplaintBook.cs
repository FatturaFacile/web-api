// <copyright file="ComplaintBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Loads, describes and records complaints.</summary>
/// <param name="complaints">The complaints.</param>
/// <param name="journal">The journal.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ComplaintBook(IRepository<QualityComplaint> complaints, NonconformityJournal journal, IMapper mapper)
{
    /// <summary>Loads a complaint.</summary>
    /// <param name="id">The complaint.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored record.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The complaint does not exist.</exception>
    public async Task<QualityComplaint> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await complaints.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw QualityErrors.ComplaintNotFound();

    /// <summary>Loads a complaint that must be in one of the given states.</summary>
    /// <param name="id">The complaint.</param>
    /// <param name="expected">The allowed states.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored record.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The complaint is in another state.</exception>
    public Task<QualityComplaint> RequireStatusAsync(Guid id, IReadOnlyList<string> expected, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(expected);
        return RequireStatusCoreAsync(id, expected, cancellationToken);
    }

    /// <summary>Describes a complaint.</summary>
    /// <param name="complaint">The complaint.</param>
    /// <returns>The description.</returns>
    public ComplaintDto Describe(QualityComplaint complaint) => mapper.Map<ComplaintDto>(complaint);

    /// <summary>Marks the complaint changed and writes the action on the audit ledger.</summary>
    /// <param name="complaint">The complaint.</param>
    /// <param name="action">The ledger action.</param>
    /// <param name="details">The details.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RecordAsync(QualityComplaint complaint, string action, IReadOnlyDictionary<string, object?>? details, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(complaint);
        complaints.Update(complaint);
        return AuditAsync(complaint, action, details, cancellationToken);
    }

    /// <summary>Writes the action on the audit ledger.</summary>
    /// <param name="complaint">The complaint.</param>
    /// <param name="action">The ledger action.</param>
    /// <param name="details">The details.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AuditAsync(QualityComplaint complaint, string action, IReadOnlyDictionary<string, object?>? details, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(complaint);
        var written = details ?? new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = complaint.Status };
        return journal.AuditAsync(action, nameof(QualityComplaint), complaint.Id, written, cancellationToken);
    }

    private async Task<QualityComplaint> RequireStatusCoreAsync(Guid id, IReadOnlyList<string> expected, CancellationToken cancellationToken)
    {
        var complaint = await RequireAsync(id, cancellationToken).ConfigureAwait(false);
        return expected.Contains(complaint.Status, StringComparer.Ordinal)
            ? complaint
            : throw QualityErrors.ComplaintStatusExpected(complaint.Status, string.Join(", ", expected));
    }
}
