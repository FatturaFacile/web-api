// <copyright file="ListMemberCertificatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Certificates;

/// <summary>Handles <see cref="ListMemberCertificatesQuery"/>.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="members">The people.</param>
/// <param name="certificates">The certificates.</param>
/// <param name="protector">The field protection.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class ListMemberCertificatesQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMember> members,
    IRepository<AssociationMedicalCertificate> certificates,
    ISecretProtector protector,
    TimeProvider timeProvider)
    : IRequestHandler<ListMemberCertificatesQuery, IReadOnlyList<CertificateDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CertificateDto>> Handle(ListMemberCertificatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CertificateDto>> HandleCoreAsync(ListMemberCertificatesQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireHealthAsync(cancellationToken).ConfigureAwait(false);
        var member = await members.GetByIdAsync(request.MemberId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Member not found.");
        var rows = await certificates.ListAsync(c => c.MemberId == member.Id, cancellationToken).ConfigureAwait(false);
        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        return [.. rows.OrderByDescending(c => c.ExpiresOn).Select(c => CertificateMapping.ToDto(c, memberName: null, today, protector))];
    }
}
