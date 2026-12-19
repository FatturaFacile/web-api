// <copyright file="ReparseCandidateCvCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="ReparseCandidateCvCommand"/>: the parser itself is not ported, so the application is marked as waiting for it.</summary>
/// <param name="finder">Finds the application.</param>
/// <param name="applications">The candidate applications.</param>
/// <param name="loader">Shows the application.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReparseCandidateCvCommandHandler(CandidateFinder finder, IRepository<CandidateApplication> applications, CandidateLoader loader, IUnitOfWork unitOfWork)
    : IRequestHandler<ReparseCandidateCvCommand, CandidateApplicationDto>
{
    /// <inheritdoc/>
    public Task<CandidateApplicationDto> Handle(ReparseCandidateCvCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CandidateApplicationDto> HandleCoreAsync(ReparseCandidateCvCommand request, CancellationToken cancellationToken)
    {
        var application = await finder.FindEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (application.CvStorageKey is null)
        {
            throw CandidateErrors.CvNotFound();
        }

        application.CvParseStatus = CvParseStatuses.Pending;
        applications.Update(application);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await loader.DetailAsync(application, cancellationToken).ConfigureAwait(false);
    }
}
