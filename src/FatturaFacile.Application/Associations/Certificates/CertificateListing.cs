// <copyright file="CertificateListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Certificates;

/// <summary>The current certificates of the company and their grid.</summary>
/// <param name="certificates">The certificates.</param>
/// <param name="members">The members.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="protector">The field protection.</param>
/// <param name="grid">The grid engine.</param>
public sealed class CertificateListing(
    IRepository<AssociationMedicalCertificate> certificates,
    IRepository<AssociationMember> members,
    IRepository<Contact> contacts,
    ISecretProtector protector,
    IGridQuery grid)
{
    private static readonly GridColumnMap<AssociationMedicalCertificate> Columns = new GridColumnMap<AssociationMedicalCertificate>()
        .Add("expires_on", x => x.ExpiresOn)
        .Add("issued_on", x => x.IssuedOn)
        .Add("kind", x => x.Kind)
        .Add("member_id", x => x.MemberId)
        .Add("discipline_id", x => x.DisciplineId);

    /// <summary>The certificates in force that no later one of the same kind and discipline replaces.</summary>
    /// <returns>The query.</returns>
    public IQueryable<AssociationMedicalCertificate> Current()
    {
        var all = certificates.Query();
        var live = all.Where(c => c.RevokedAt == null);
        return live.Where(c => !live
            .Where(n => n.MemberId == c.MemberId && n.Kind == c.Kind)
            .Any(n => n.DisciplineId == c.DisciplineId && n.ExpiresOn > c.ExpiresOn));
    }

    /// <summary>Pages a selection, with the name of each person.</summary>
    /// <param name="source">The selection.</param>
    /// <param name="request">The grid request.</param>
    /// <param name="today">The current day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    public async Task<GridResult<CertificateDto>> PageAsync(IQueryable<AssociationMedicalCertificate> source, GridRequest request, DateOnly today, CancellationToken cancellationToken)
    {
        var result = await grid.ExecuteAsync(
            source.OrderBy(c => c.ExpiresOn).ThenBy(c => c.Id),
            Columns,
            request,
            page => page,
            cancellationToken).ConfigureAwait(false);
        var memberIds = result.Page?.Items.Select(c => c.MemberId).Distinct().ToList() ?? [];
        var people = memberIds.Count == 0 ? [] : await members.ListAsync(m => memberIds.Contains(m.Id), cancellationToken).ConfigureAwait(false);
        var contactIds = people.Select(m => m.ContactId).ToList();
        var names = contactIds.Count == 0
            ? []
            : (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => c.DisplayName);
        var byMember = people.ToDictionary(m => m.Id, m => names.GetValueOrDefault(m.ContactId));
        return result.Map(c => new CertificateDto(
            c.Id,
            c.MemberId,
            byMember.GetValueOrDefault(c.MemberId),
            c.DisciplineId,
            c.Kind,
            c.IssuedOn,
            c.ExpiresOn,
            c.ExpiresOn < today,
            c.Path is not null,
            protector.Reveal(c.PhysicianProtected),
            protector.Reveal(c.NotesProtected)));
    }
}
