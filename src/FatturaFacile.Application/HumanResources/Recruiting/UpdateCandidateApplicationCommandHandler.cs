// <copyright file="UpdateCandidateApplicationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="UpdateCandidateApplicationCommand"/>: the notes and the phone number are stored protected.</summary>
/// <param name="finder">Finds the application.</param>
/// <param name="applications">The candidate applications.</param>
/// <param name="loader">Shows the application.</param>
/// <param name="protector">Protects the personal data.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateCandidateApplicationCommandHandler(CandidateFinder finder, IRepository<CandidateApplication> applications, CandidateLoader loader, ISecretProtector protector, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateCandidateApplicationCommand, CandidateApplicationDto>
{
    /// <inheritdoc/>
    public Task<CandidateApplicationDto> Handle(UpdateCandidateApplicationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private string? Protect(string? value) => string.IsNullOrEmpty(value) ? null : protector.Protect(value);

    private async Task<CandidateApplicationDto> HandleCoreAsync(UpdateCandidateApplicationCommand request, CancellationToken cancellationToken)
    {
        var application = await finder.FindEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (request.Notes.HasValue)
        {
            application.Notes = Protect(request.Notes.Value);
        }

        if (request.Phone.HasValue)
        {
            application.Phone = Protect(request.Phone.Value);
        }

        applications.Update(application);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await loader.DetailAsync(application, cancellationToken).ConfigureAwait(false);
    }
}
