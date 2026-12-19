// <copyright file="EraseJobApplicationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="EraseJobApplicationCommand"/>: the personal data are overwritten before the application is deleted.</summary>
/// <param name="applications">The applications.</param>
/// <param name="events">The history of the applications.</param>
/// <param name="notes">The interview notes.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class EraseJobApplicationCommandHandler(
    IRepository<JobApplication> applications,
    IRepository<ApplicationStageEvent> events,
    IRepository<InterviewNote> notes,
    IUnitOfWork unitOfWork) : IRequestHandler<EraseJobApplicationCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(EraseJobApplicationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(EraseJobApplicationCommand request, CancellationToken cancellationToken)
    {
        var application = await applications.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw RecruitingErrors.ApplicationNotFound();
        var id = application.Id;
        foreach (var stageEvent in await events.ListAsync(x => x.JobApplicationId == id, cancellationToken).ConfigureAwait(false))
        {
            events.Remove(stageEvent);
        }

        foreach (var note in await notes.ListAsync(x => x.JobApplicationId == id, cancellationToken).ConfigureAwait(false))
        {
            note.Note = string.Empty;
            notes.Update(note);
            notes.Remove(note);
        }

        application.FirstName = string.Empty;
        application.LastName = string.Empty;
        application.Email = string.Empty;
        application.Phone = null;
        application.CoverNote = null;
        applications.Update(application);
        applications.Remove(application);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
