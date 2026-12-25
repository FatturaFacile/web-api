// <copyright file="DeleteCompanySiteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Handles <see cref="DeleteCompanySiteCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="sites">The sites.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCompanySiteCommandHandler(CorporateAccess access, IRepository<CompanySite> sites, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCompanySiteCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCompanySiteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCompanySiteCommand request, CancellationToken cancellationToken)
    {
        var actor = await access.ResolveAsync(cancellationToken).ConfigureAwait(false);
        actor.Require(CompanyPermissions.CompaniesManage, request.CompanyId);
        var rows = await sites.ListAsync(s => s.Id == request.SiteId && s.CompanyId == request.CompanyId, cancellationToken).ConfigureAwait(false);
        sites.Remove(rows.Count > 0 ? rows[0] : throw CorporateGroupErrors.SiteNotFound());
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
