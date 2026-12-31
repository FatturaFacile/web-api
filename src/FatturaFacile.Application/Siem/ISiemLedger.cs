// <copyright file="ISiemLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Siem;

namespace FatturaFacile.Application.Siem;

/// <summary>
/// Writes the SIEM records in their own unit of work, so that recording never saves or loses the pending changes of the
/// caller, and reads the chains and the events the threat detection needs, whatever tenant is active.
/// </summary>
public interface ISiemLedger
{
    /// <summary>Appends a record to the hash chain of its tenant.</summary>
    /// <typeparam name="T">The kind of record.</typeparam>
    /// <param name="record">The record, without chain fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sealed record.</returns>
    public Task<T> AppendAsync<T>(T record, CancellationToken cancellationToken)
        where T : ChainedRecord;

    /// <summary>Reads a slice of a chain in order.</summary>
    /// <typeparam name="T">The kind of record.</typeparam>
    /// <param name="tenantId">The tenant of the chain.</param>
    /// <param name="afterSequence">The position after which to start.</param>
    /// <param name="take">The most records.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The records.</returns>
    public Task<IReadOnlyList<T>> ReadChainAsync<T>(Guid tenantId, long afterSequence, int take, CancellationToken cancellationToken)
        where T : ChainedRecord;

    /// <summary>Counts the failed sign-ins of an address since an instant.</summary>
    /// <param name="ipAddress">The address.</param>
    /// <param name="since">The start of the window.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The count.</returns>
    public Task<int> CountFailuresByAddressAsync(string ipAddress, DateTime since, CancellationToken cancellationToken);

    /// <summary>Counts the failed sign-ins of an account since an instant.</summary>
    /// <param name="userId">The account, when known.</param>
    /// <param name="maskedEmail">The masked e-mail, used for an unknown account.</param>
    /// <param name="since">The start of the window.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The count.</returns>
    public Task<int> CountFailuresByAccountAsync(Guid? userId, string? maskedEmail, DateTime since, CancellationToken cancellationToken);

    /// <summary>Finds the latest located successful sign-in of a user.</summary>
    /// <param name="userId">The account.</param>
    /// <param name="since">The oldest instant considered.</param>
    /// <param name="exceptId">The record being assessed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The record, or <see langword="null"/>.</returns>
    public Task<UserAccessLog?> LastLocatedSignInAsync(Guid userId, DateTime since, Guid exceptId, CancellationToken cancellationToken);

    /// <summary>Stores technical errors.</summary>
    /// <param name="errors">The errors.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AddErrorsAsync(IReadOnlyList<TechnicalErrorLog> errors, CancellationToken cancellationToken);
}
