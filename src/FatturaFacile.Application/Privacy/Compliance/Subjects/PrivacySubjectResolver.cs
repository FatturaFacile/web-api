// <copyright file="PrivacySubjectResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Privacy.Compliance.Subjects;

/// <summary>
/// Checks that the subject of a request belongs to the tenant (Laravel "SubjectResolver"). Only contacts are migrated: any
/// other kind of subject does not exist in the company yet.
/// </summary>
/// <param name="contacts">The contact repository.</param>
public sealed class PrivacySubjectResolver(IRepository<Contact> contacts)
{
    /// <summary>
    /// Fails with 404 when the subject is not in the tenant.
    /// </summary>
    /// <param name="subjectType">The kind of subject.</param>
    /// <param name="subjectId">The subject.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the subject exists.</returns>
    /// <exception cref="EntityNotFoundException">The subject does not exist in the company.</exception>
    public Task EnsureExistsAsync(string subjectType, Guid subjectId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(subjectType);
        return EnsureExistsCoreAsync(subjectType, subjectId, cancellationToken);
    }

    private async Task EnsureExistsCoreAsync(string subjectType, Guid subjectId, CancellationToken cancellationToken)
    {
        if (string.Equals(subjectType, PrivacySubjectTypes.Contact, StringComparison.Ordinal)
            && await contacts.AnyAsync(c => c.Id == subjectId, cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        throw EntityNotFoundException.For(subjectType, subjectId);
    }
}
