// <copyright file="MinutesRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Associations.Meetings;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.MeetingMinutes;

/// <summary>Rules shared by the minutes operations.</summary>
public static class MinutesRules
{
    /// <summary>Minutes still being written.</summary>
    public const string Draft = "draft";

    /// <summary>Approved minutes, immutable.</summary>
    public const string Approved = "approved";

    /// <summary>Reads minutes of the company.</summary>
    /// <param name="minutes">The repository.</param>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The record.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The minutes do not exist.</exception>
    public static Task<AssociationMinutes> RequireAsync(IRepository<AssociationMinutes> minutes, Guid id, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(minutes);
        return RequireCoreAsync(minutes, id, cancellationToken);
    }

    /// <summary>Refuses changes to approved minutes.</summary>
    /// <param name="minutes">The minutes.</param>
    /// <exception cref="Domain.Exceptions.ConflictException">The minutes are approved.</exception>
    public static void EnsureDraft(AssociationMinutes minutes)
    {
        ArgumentNullException.ThrowIfNull(minutes);
        if (!string.Equals(minutes.Status, Draft, StringComparison.Ordinal))
        {
            throw AssociationErrors.Conflict("association_governance.minutes_locked", "An approved record cannot be changed.");
        }
    }

    /// <summary>Shapes minutes with their readable text.</summary>
    /// <param name="minutes">The minutes.</param>
    /// <param name="protector">The field protection.</param>
    /// <returns>The shaped record.</returns>
    public static MinutesDto ToDto(AssociationMinutes minutes, ISecretProtector protector)
    {
        ArgumentNullException.ThrowIfNull(minutes);
        ArgumentNullException.ThrowIfNull(protector);
        return new MinutesDto(minutes.Id, minutes.MeetingId, minutes.Status, minutes.Title, protector.Unprotect(minutes.BodyProtected), minutes.Number, minutes.ApprovedAt);
    }

    /// <summary>The number of approved minutes.</summary>
    /// <param name="fiscalYear">The year.</param>
    /// <param name="sequence">The sequence inside the year.</param>
    /// <returns>The number.</returns>
    public static string Number(int fiscalYear, long sequence) =>
        string.Create(CultureInfo.InvariantCulture, $"VRB{fiscalYear}-{sequence:0000}");

    private static async Task<AssociationMinutes> RequireCoreAsync(IRepository<AssociationMinutes> minutes, Guid id, CancellationToken cancellationToken)
    {
        return await minutes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Minutes not found.");
    }
}
