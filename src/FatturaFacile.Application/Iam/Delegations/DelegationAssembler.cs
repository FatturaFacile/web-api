// <copyright file="DelegationAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Policies;
using FatturaFacile.Domain.Iam;

namespace FatturaFacile.Application.Iam.Delegations;

/// <summary>
/// Builds the <see cref="DelegationDto"/> of delegations with the display data of their parties.
/// </summary>
/// <param name="directory">The account directory.</param>
/// <param name="clock">The clock.</param>
public sealed class DelegationAssembler(IMfaDirectory directory, IDateTimeProvider clock)
{
    /// <summary>
    /// Builds the DTOs.
    /// </summary>
    /// <param name="delegations">The delegations.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTOs, in the order of <paramref name="delegations"/>.</returns>
    public Task<IReadOnlyList<DelegationDto>> AssembleAsync(IReadOnlyCollection<AccessDelegation> delegations, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(delegations);
        return AssembleCoreAsync(delegations, cancellationToken);
    }

    private static DelegationDto.Party? Party(IReadOnlyDictionary<Guid, MfaAccount> accounts, Guid id) =>
        accounts.TryGetValue(id, out var account) ? new DelegationDto.Party(account.Id, account.Name, account.Email) : null;

    private async Task<IReadOnlyList<DelegationDto>> AssembleCoreAsync(IReadOnlyCollection<AccessDelegation> delegations, CancellationToken cancellationToken)
    {
        var ids = delegations.SelectMany(d => new[] { d.DelegatorId, d.DelegateId }).Distinct().ToList();
        var accounts = (await directory.ListAsync(ids, cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id);
        var now = clock.UtcNow;
        return
        [
            .. delegations.Select(d => new DelegationDto
            {
                Id = d.Id,
                Delegator = Party(accounts, d.DelegatorId),
                Delegate = Party(accounts, d.DelegateId),
                Role = d.Role,
                Modules = d.Modules,
                Reason = d.Reason,
                StartsAt = d.StartsAt,
                EndsAt = d.EndsAt,
                RevokedAt = d.RevokedAt,
                Status = d.StatusAt(now),
            }),
        ];
    }
}
