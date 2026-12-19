// <copyright file="AddInterviewNoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="AddInterviewNoteCommand"/>.</summary>
/// <param name="applications">The applications.</param>
/// <param name="notes">The interview notes.</param>
/// <param name="protector">The protector the text is stored with.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddInterviewNoteCommandHandler(IRepository<JobApplication> applications, IRepository<InterviewNote> notes, ISecretProtector protector, ICurrentUserService currentUser, IUnitOfWork unitOfWork)
    : IRequestHandler<AddInterviewNoteCommand, InterviewNoteDto>
{
    /// <inheritdoc/>
    public Task<InterviewNoteDto> Handle(AddInterviewNoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InterviewNoteDto> HandleCoreAsync(AddInterviewNoteCommand request, CancellationToken cancellationToken)
    {
        var application = await applications.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw RecruitingErrors.ApplicationNotFound();
        var note = new InterviewNote
        {
            JobApplicationId = application.Id,
            InterviewerId = currentUser.UserId,
            InterviewedAt = request.InterviewedAt.Or(fallback: null),
            Rating = request.Rating.Or(fallback: null),
            Note = protector.Protect(request.Note.Value!),
        };
        await notes.AddAsync(note, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return RecruitingViews.NoteOf(note, protector);
    }
}
