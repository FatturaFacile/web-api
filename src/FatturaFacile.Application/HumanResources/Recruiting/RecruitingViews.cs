// <copyright file="RecruitingViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The shape in which the job postings, the pipeline and the applications are shown.</summary>
public static class RecruitingViews
{
    /// <summary>Shows a job posting.</summary>
    /// <param name="posting">The posting.</param>
    /// <returns>The posting as the API shows it.</returns>
    public static JobPostingDto PostingOf(JobPosting posting)
    {
        ArgumentNullException.ThrowIfNull(posting);
        return new JobPostingDto
        {
            Id = posting.Id,
            Title = posting.Title,
            Description = posting.Description,
            DepartmentId = posting.DepartmentId,
            PositionId = posting.PositionId,
            Location = posting.Location,
            EmploymentType = posting.EmploymentType,
            Status = posting.Status,
            OpensOn = posting.OpensOn,
            ClosesOn = posting.ClosesOn,
            CreatedAt = posting.CreatedAt,
        };
    }

    /// <summary>Shows a stage of the pipeline.</summary>
    /// <param name="stage">The stage.</param>
    /// <returns>The stage as the API shows it.</returns>
    public static PipelineStageDto StageOf(PipelineStage stage)
    {
        ArgumentNullException.ThrowIfNull(stage);
        return new PipelineStageDto { Id = stage.Id, Name = stage.Name, SortOrder = stage.SortOrder, Outcome = stage.Outcome };
    }

    /// <summary>Shows an application without its history.</summary>
    /// <param name="application">The application.</param>
    /// <param name="stage">The stage it is in.</param>
    /// <param name="protector">The protector the personal data were stored with.</param>
    /// <returns>The application as the API shows it.</returns>
    public static JobApplicationDto ApplicationOf(JobApplication application, PipelineStage? stage, ISecretProtector protector) =>
        ApplicationOf(application, stage, protector, events: null, notes: null);

    /// <summary>Shows an application with its stage history and its interview notes.</summary>
    /// <param name="application">The application.</param>
    /// <param name="stage">The stage it is in.</param>
    /// <param name="protector">The protector the personal data were stored with.</param>
    /// <param name="events">The stage history.</param>
    /// <param name="notes">The interview notes.</param>
    /// <returns>The application as the API shows it.</returns>
    public static JobApplicationDto ApplicationOf(JobApplication application, PipelineStage? stage, ISecretProtector protector, IReadOnlyList<ApplicationStageEventDto>? events, IReadOnlyList<InterviewNoteDto>? notes)
    {
        ArgumentNullException.ThrowIfNull(application);
        ArgumentNullException.ThrowIfNull(protector);
        return new JobApplicationDto
        {
            Id = application.Id,
            JobPostingId = application.JobPostingId,
            PipelineStageId = application.PipelineStageId,
            FirstName = protector.Unprotect(application.FirstName),
            LastName = protector.Unprotect(application.LastName),
            Email = protector.Unprotect(application.Email),
            Phone = application.Phone is null ? null : protector.Unprotect(application.Phone),
            CoverNote = application.CoverNote is null ? null : protector.Unprotect(application.CoverNote),
            Source = application.Source,
            Status = application.Status,
            ConsentUntil = application.ConsentUntil,
            RetentionUntil = application.RetentionUntil,
            DecidedAt = application.DecidedAt,
            EmployeeId = application.EmployeeId,
            CreatedAt = application.CreatedAt,
            Stage = stage is null ? null : StageOf(stage),
            StageEvents = events,
            InterviewNotes = notes,
        };
    }

    /// <summary>Shows an entry of an application in a stage.</summary>
    /// <param name="stageEvent">The entry.</param>
    /// <returns>The entry as the API shows it.</returns>
    public static ApplicationStageEventDto EventOf(ApplicationStageEvent stageEvent)
    {
        ArgumentNullException.ThrowIfNull(stageEvent);
        return new ApplicationStageEventDto { Id = stageEvent.Id, PipelineStageId = stageEvent.PipelineStageId, ActorId = stageEvent.ActorId, OccurredAt = stageEvent.OccurredAt };
    }

    /// <summary>Shows the note of an interviewer.</summary>
    /// <param name="note">The note.</param>
    /// <param name="protector">The protector the text was stored with.</param>
    /// <returns>The note as the API shows it.</returns>
    public static InterviewNoteDto NoteOf(InterviewNote note, ISecretProtector protector)
    {
        ArgumentNullException.ThrowIfNull(note);
        ArgumentNullException.ThrowIfNull(protector);
        return new InterviewNoteDto
        {
            Id = note.Id,
            JobApplicationId = note.JobApplicationId,
            InterviewerId = note.InterviewerId,
            InterviewedAt = note.InterviewedAt,
            Rating = note.Rating,
            Note = protector.Unprotect(note.Note),
            CreatedAt = note.CreatedAt,
        };
    }
}
