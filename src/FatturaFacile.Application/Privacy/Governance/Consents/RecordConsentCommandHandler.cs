// <copyright file="RecordConsentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Governance.Consents;

/// <summary>
/// Handles <see cref="RecordConsentCommand"/> (Laravel "ConsentLedgerService::record"): the entry takes the next sequence
/// of the tenant and chains to the hash of the previous entry.
/// </summary>
/// <param name="entries">The ledger repository.</param>
/// <param name="executor">The query executor.</param>
/// <param name="hasher">The identifier hasher.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RecordConsentCommandHandler(
    IRepository<ConsentLedgerEntry> entries,
    IQueryExecutor executor,
    IConsentIdentifierHasher hasher,
    ITenantProvider tenantProvider,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<RecordConsentCommand, ConsentLedgerEntryDto>
{
    /// <inheritdoc/>
    public Task<ConsentLedgerEntryDto> Handle(RecordConsentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConsentLedgerEntryDto> HandleCoreAsync(RecordConsentCommand command, CancellationToken cancellationToken)
    {
        var latest = await executor.ToListAsync(entries.Query().OrderByDescending(e => e.Sequence).Take(1), cancellationToken).ConfigureAwait(false);
        var last = latest.FirstOrDefault();
        var entry = new ConsentLedgerEntry(
            (last?.Sequence ?? 0) + 1,
            command.SubjectType!,
            command.SubjectEntityId,
            hasher.Hash(tenantProvider.TenantId ?? Guid.Empty, command.SubjectIdentifier!),
            command.PurposeCode!,
            command.ConsentGranted!.Value,
            command.PolicyVersion!,
            command.CapturedAt ?? clock.UtcNow,
            command.IpAddress,
            command.UserAgent,
            command.ProofChannel!,
            last?.EntryHash ?? ConsentLedgerEntry.GenesisHash);
        await entries.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ConsentLedgerEntryDto>(entry);
    }
}
