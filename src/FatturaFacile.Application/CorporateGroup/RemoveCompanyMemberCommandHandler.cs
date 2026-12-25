// <copyright file="RemoveCompanyMemberCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Handles <see cref="RemoveCompanyMemberCommand"/>: reserved to the owner and the administrators.</summary>
/// <param name="access">The access rules.</param>
/// <param name="members">The company memberships.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RemoveCompanyMemberCommandHandler(CorporateAccess access, IRepository<CompanyMember> members, IUnitOfWork unitOfWork)
    : IRequestHandler<RemoveCompanyMemberCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(RemoveCompanyMemberCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(RemoveCompanyMemberCommand request, CancellationToken cancellationToken)
    {
        var company = await access.RequireAdministeredCompanyAsync(request.CompanyId, cancellationToken).ConfigureAwait(false);
        var rows = await members.ListAsync(m => m.CompanyId == company.Id && m.UserId == request.UserId, cancellationToken).ConfigureAwait(false);
        members.Remove(rows.Count > 0 ? rows[0] : throw CorporateGroupErrors.MemberNotFound());
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
