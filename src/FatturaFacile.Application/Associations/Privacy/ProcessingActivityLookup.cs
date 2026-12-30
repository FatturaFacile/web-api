// <copyright file="ProcessingActivityLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Finds processing activities.</summary>
public static class ProcessingActivityLookup
{
    /// <summary>Gets a version of an activity.</summary>
    /// <param name="activities">The activities.</param>
    /// <param name="id">The version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored activity.</returns>
    public static Task<AssociationProcessingActivity> RequireAsync(IRepository<AssociationProcessingActivity> activities, Guid id, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(activities);
        return RequireCoreAsync(activities, id, cancellationToken);
    }

    /// <summary>Refuses to change a version that is no longer a draft.</summary>
    /// <param name="version">The version.</param>
    /// <exception cref="ConflictException">The version is not a draft.</exception>
    public static void RequireDraft(AssociationProcessingActivity version)
    {
        ArgumentNullException.ThrowIfNull(version);
        if (!string.Equals(version.Status, AssociationProcessingActivity.DraftStatus, StringComparison.Ordinal))
        {
            throw AssociationErrors.Conflict("association_privacy.activity_frozen", "The processing activity is final: create a new draft to change it.");
        }
    }

    private static async Task<AssociationProcessingActivity> RequireCoreAsync(IRepository<AssociationProcessingActivity> activities, Guid id, CancellationToken cancellationToken) =>
        await activities.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Processing activity not found.");
}
