// <copyright file="OptOutService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AiGovernance.OptOuts;

/// <summary>
/// The right to object (nLPD, GDPR) to the AI processing (Laravel "OptOutService"): immediate and effective for the next request.
/// It covers the users of the company and the persons of the registry (customers, suppliers, employees); employees are identified
/// by their user id. The caller saves the unit of work.
/// </summary>
/// <param name="optOuts">The objections.</param>
/// <param name="contacts">The contacts, the customers of the company.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="memberships">The members of the companies.</param>
/// <param name="tenant">The current company.</param>
/// <param name="clock">The clock.</param>
/// <param name="user">The signed-in user.</param>
public sealed class OptOutService(
    IRepository<AiOptOut> optOuts,
    IRepository<Contact> contacts,
    IRepository<Supplier> suppliers,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenant,
    IDateTimeProvider clock,
    ICurrentUserService user)
{
    /// <summary>The code of the problem of a subject that does not belong to the company.</summary>
    public const string SubjectNotFoundCode = "subject_not_found";

    /// <summary>Gets the objection in force of a subject.</summary>
    /// <param name="subjectType">The kind of the subject.</param>
    /// <param name="subjectId">The subject.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The objection, or null when the subject did not object.</returns>
    public async Task<AiOptOut?> FindActiveAsync(string subjectType, Guid subjectId, CancellationToken cancellationToken)
    {
        var found = await optOuts.ListAsync(o => o.SubjectType == subjectType && o.SubjectId == subjectId && o.RevokedAt == null, cancellationToken).ConfigureAwait(false);
        return found.OrderBy(o => o.OptedOutAt).ThenBy(o => o.Id).FirstOrDefault();
    }

    /// <summary>Registers the objection of a subject. It is idempotent: the objection in force is returned as it is.</summary>
    /// <param name="subjectType">The kind of the subject.</param>
    /// <param name="subjectId">The subject.</param>
    /// <param name="reason">Why the subject objects.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The objection in force, not yet saved when it is new.</returns>
    public async Task<AiOptOut> RegisterAsync(string subjectType, Guid subjectId, string? reason, CancellationToken cancellationToken)
    {
        await RequireSubjectAsync(subjectType, subjectId, cancellationToken).ConfigureAwait(false);
        var existing = await FindActiveAsync(subjectType, subjectId, cancellationToken).ConfigureAwait(false);
        if (existing is not null)
        {
            return existing;
        }

        var optOut = new AiOptOut
        {
            SubjectType = subjectType,
            SubjectId = subjectId,
            Reason = reason,
            OptedOutBy = user.UserId,
            OptedOutAt = clock.UtcNow,
        };
        await optOuts.AddAsync(optOut, cancellationToken).ConfigureAwait(false);
        return optOut;
    }

    /// <summary>Gets an objection of the company.</summary>
    /// <param name="id">The objection.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The objection of the company.</returns>
    /// <exception cref="EntityNotFoundException">The objection does not exist in the company.</exception>
    public async Task<AiOptOut> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await optOuts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For("ai_opt_out", id);

    /// <summary>Withdraws an objection: the row stays as the evidence of the objection and of its withdrawal.</summary>
    /// <param name="optOut">The objection.</param>
    public void Revoke(AiOptOut optOut)
    {
        ArgumentNullException.ThrowIfNull(optOut);
        _ = optOut.Revoke(clock.UtcNow, user.UserId);
        optOuts.Update(optOut);
    }

    private async Task RequireSubjectAsync(string subjectType, Guid subjectId, CancellationToken cancellationToken)
    {
        var companyId = tenant.TenantId;
        var exists = subjectType switch
        {
            OptOutSubjectTypes.Customer => await contacts.AnyAsync(c => c.Id == subjectId, cancellationToken).ConfigureAwait(false),
            OptOutSubjectTypes.Supplier => await suppliers.AnyAsync(s => s.Id == subjectId, cancellationToken).ConfigureAwait(false),
            _ => await memberships.AnyAsync(m => m.UserId == subjectId && m.TenantId == companyId, cancellationToken).ConfigureAwait(false),
        };
        if (!exists)
        {
            throw new BusinessRuleViolationException(SubjectNotFoundCode, "The subject was not found in the company.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["subject"] = subjectType });
        }
    }
}
