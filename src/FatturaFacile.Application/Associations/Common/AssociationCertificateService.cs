// <copyright file="AssociationCertificateService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Common;

/// <summary>
/// Evaluates medical certificate coverage for members.
/// </summary>
/// <param name="certificates">The medical certificate repository.</param>
public sealed class AssociationCertificateService(IRepository<AssociationMedicalCertificate> certificates)
{
    /// <summary>
    /// Checks whether a member has a valid, non-revoked medical certificate for the required kind and optional discipline.
    /// </summary>
    /// <param name="memberId">The member identifier.</param>
    /// <param name="disciplineId">Optional discipline identifier.</param>
    /// <param name="requiredKind">Required certificate kind ("non_competitive" or "competitive").</param>
    /// <param name="onDate">The reference date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="null"/> when covered, else "certificate_missing" or "certificate_expired".</returns>
    public async Task<string?> GetProblemAsync(
        Guid memberId,
        Guid? disciplineId,
        string requiredKind,
        DateOnly onDate,
        CancellationToken cancellationToken = default)
    {
        string[] acceptedKinds = string.Equals(requiredKind, AssociationMedicalCertificate.CompetitiveKind, StringComparison.Ordinal)
            ? [AssociationMedicalCertificate.CompetitiveKind]
            : [AssociationMedicalCertificate.NonCompetitiveKind, AssociationMedicalCertificate.CompetitiveKind];

        var candidates = await certificates.ListAsync(
            c => c.MemberId == memberId && c.RevokedAt == null && acceptedKinds.Contains(c.Kind),
            cancellationToken).ConfigureAwait(false);

        var latest = candidates
            .Where(c => c.DisciplineId is null || (disciplineId is not null && c.DisciplineId == disciplineId))
            .OrderByDescending(c => c.ExpiresOn)
            .FirstOrDefault();

        if (latest is null)
        {
            return "certificate_missing";
        }

        var isExpired = latest.ExpiresOn < onDate;
        return isExpired ? "certificate_expired" : null;
    }
}
