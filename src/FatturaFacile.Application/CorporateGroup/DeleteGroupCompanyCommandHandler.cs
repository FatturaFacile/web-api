// <copyright file="DeleteGroupCompanyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Handles <see cref="DeleteGroupCompanyCommand"/>: reserved to the owner and the administrators.</summary>
/// <param name="access">The access rules.</param>
/// <param name="companies">The companies.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteGroupCompanyCommandHandler(CorporateAccess access, IRepository<Company> companies, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteGroupCompanyCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteGroupCompanyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteGroupCompanyCommand request, CancellationToken cancellationToken)
    {
        var company = await access.RequireAdministeredCompanyAsync(request.Id, cancellationToken).ConfigureAwait(false);
        companies.Remove(company);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
