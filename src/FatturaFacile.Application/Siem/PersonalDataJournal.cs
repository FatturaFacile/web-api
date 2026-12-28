// <copyright file="PersonalDataJournal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Siem;

namespace FatturaFacile.Application.Siem;

/// <summary>Journals who read, changed, deleted or exported personal data (nLPD / OFDo art. 4).</summary>
/// <param name="ledger">The ledger.</param>
/// <param name="client">The client of the request.</param>
/// <param name="clock">The clock.</param>
public sealed class PersonalDataJournal(ISiemLedger ledger, ISiemClientContext client, IDateTimeProvider clock)
{
    /// <summary>Appends an entry.</summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="actorUserId">Who acted.</param>
    /// <param name="subject">The kind of the subject and, when known, its identifier.</param>
    /// <param name="action">One of <see cref="DataAccessActions"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry.</returns>
    public Task<PersonalDataAccessLog> RecordAsync(Guid tenantId, Guid actorUserId, (string Type, string? Id) subject, string action, CancellationToken cancellationToken) =>
        ledger.AppendAsync(
            new PersonalDataAccessLog
            {
                TenantId = tenantId,
                ActorUserId = actorUserId,
                SubjectEntityType = subject.Type,
                SubjectEntityId = SiemClient.Truncate(subject.Id, 64),
                Action = action,
                TraceId = client.TraceId,
                IpAddress = client.IpAddress,
                OccurredAt = clock.UtcNow,
            },
            cancellationToken);
}
