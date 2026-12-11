// <copyright file="ContractSignatureWorkflow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ContractAuthoring.Signatures;

/// <summary>
/// The steps the signature actions share (Laravel "SignatureService"): finding a request with its signers, writing the audit
/// trail, expiring a request whose day has passed and finding the signer a token belongs to.
/// </summary>
/// <param name="requests">The signature requests.</param>
/// <param name="signers">The signers.</param>
/// <param name="events">The audit trail.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ContractSignatureWorkflow(
    IRepository<ContractSignatureRequest> requests,
    IRepository<ContractSigner> signers,
    IRepository<ContractSignatureEvent> events,
    ICurrentUserService currentUser,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork)
{
    /// <summary>Finds the signer a personal token belongs to.</summary>
    /// <param name="people">The signers of the request.</param>
    /// <param name="token">The token.</param>
    /// <returns>The signer.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">No signer has this token.</exception>
    public static ContractSigner SignerOf(IReadOnlyList<ContractSigner> people, string token)
    {
        ArgumentNullException.ThrowIfNull(people);
        ArgumentNullException.ThrowIfNull(token);
        return people.FirstOrDefault(s => ContractSigningTokens.Matches(token, s.TokenHash)) ?? throw ContractAuthoringErrors.SignatureTokenInvalid();
    }

    /// <summary>Gets a request of the active company.</summary>
    /// <param name="id">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked request.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The request does not exist.</exception>
    public async Task<ContractSignatureRequest> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await requests.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ContractAuthoringErrors.SignatureRequestNotFound();

    /// <summary>Lists the signers of a request in order.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked signers.</returns>
    public Task<IReadOnlyList<ContractSigner>> SignersAsync(ContractSignatureRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SignersCoreAsync(request.Id, cancellationToken);
    }

    /// <summary>Stages an entry of the audit trail.</summary>
    /// <param name="request">The request.</param>
    /// <param name="signer">The signer the entry is about, or null.</param>
    /// <param name="eventName">The event name.</param>
    /// <param name="metadata">The details, or null.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that ends when the entry is staged.</returns>
    public Task RecordAsync(ContractSignatureRequest request, ContractSigner? signer, string eventName, IReadOnlyDictionary<string, string?>? metadata, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var details = metadata is { Count: > 0 } ? JsonSerializer.Serialize(metadata) : null;
        return events.AddAsync(new ContractSignatureEvent(request.Id, signer?.Id, eventName, currentUser.UserId, details), cancellationToken);
    }

    /// <summary>
    /// Stores a sent request as expired when its day has passed, and refuses the action. The change is saved here so that it
    /// survives the refusal.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that ends when the request is still in time.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The request has expired.</exception>
    public Task ExpireIfDueAsync(ContractSignatureRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ExpireIfDueCoreAsync(request, cancellationToken);
    }

    /// <summary>Gets the current moment on the calendar of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The moment.</returns>
    public Task<DateTime> NowAsync(CancellationToken cancellationToken) => calendar.NowAsync(cancellationToken);

    private async Task<IReadOnlyList<ContractSigner>> SignersCoreAsync(Guid requestId, CancellationToken cancellationToken) =>
        [.. (await signers.ListAsync(s => s.RequestId == requestId, cancellationToken).ConfigureAwait(false)).OrderBy(s => s.Position)];

    private async Task ExpireIfDueCoreAsync(ContractSignatureRequest request, CancellationToken cancellationToken)
    {
        if (!string.Equals(request.Status, ContractSignatureStatuses.Sent, StringComparison.Ordinal) || request.ExpiresOn is not { } day)
        {
            return;
        }

        if (await calendar.TodayAsync(cancellationToken).ConfigureAwait(false) <= day)
        {
            return;
        }

        request.Expire();
        requests.Update(request);
        await RecordAsync(request, signer: null, ContractSignatureEvent.ExpiredEvent, metadata: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        throw ContractAuthoringErrors.SignatureExpired();
    }
}
