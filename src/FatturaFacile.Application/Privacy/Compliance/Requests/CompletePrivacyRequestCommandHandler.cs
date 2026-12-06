// <copyright file="CompletePrivacyRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Privacy.Compliance.Subjects;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// Handles <see cref="CompletePrivacyRequestCommand"/> (Laravel "DataSubjectRequestWorkflow::complete"). The action depends on
/// the type: an erasure runs the erasure with the retention check, access and portability need the export, rectification and
/// objection need the written response. A restriction cannot be completed yet (no contact carries a restriction marker) and
/// an objection has no marketing consent to withdraw (consents are not migrated yet).
/// </summary>
/// <param name="requests">The request operator.</param>
/// <param name="repository">The request repository.</param>
/// <param name="events">The request history.</param>
/// <param name="erasure">The erasure service.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="clock">The clock.</param>
/// <param name="currentUser">The current user.</param>
public sealed class CompletePrivacyRequestCommandHandler(
    PrivacyRequestOperator requests,
    IRepository<PrivacyDataSubjectRequest> repository,
    PrivacyRequestEvents events,
    PrivacyErasureService erasure,
    IUnitOfWork unitOfWork,
    PrivacyRequestAssembler assembler,
    IDateTimeProvider clock,
    ICurrentUserService currentUser)
    : IRequestHandler<CompletePrivacyRequestCommand, PrivacyDataSubjectRequestDto>
{
    /// <inheritdoc/>
    public Task<PrivacyDataSubjectRequestDto> Handle(CompletePrivacyRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PrivacyDataSubjectRequestDto> HandleCoreAsync(CompletePrivacyRequestCommand command, CancellationToken cancellationToken)
    {
        var found = await requests.FindAsync(command.Id, cancellationToken).ConfigureAwait(false);
        var actor = currentUser.UserId;
        var now = clock.UtcNow;
        try
        {
            if (!string.Equals(found.Status, PrivacyRequestStatuses.InProgress, StringComparison.Ordinal))
            {
                throw new PrivacyWorkflowException($"Request is {found.Status}, not in_progress.");
            }

            if (string.Equals(found.RequestType, PrivacyRequestTypes.Erasure, StringComparison.Ordinal))
            {
                await CompleteErasureAsync(found, command.ResponseSummary, actor, now, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                await CheckPreconditionAsync(found, command.ResponseSummary, cancellationToken).ConfigureAwait(false);
                found.Complete(command.ResponseSummary, now);
                await events.RecordAsync(found, "completed", PrivacyRequestStatuses.InProgress, found.Status, actor, command.ResponseSummary, cancellationToken).ConfigureAwait(false);
            }
        }
        catch (PrivacyWorkflowException exception)
        {
            throw RequestValidationException.ForField(PrivacyRequestOperator.StatusField, exception.Message);
        }

        repository.Update(found);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.ToDetailAsync(found, cancellationToken).ConfigureAwait(false);
    }

    private async Task CompleteErasureAsync(PrivacyDataSubjectRequest found, string? summary, Guid? actor, DateTime now, CancellationToken cancellationToken)
    {
        var outcome = await erasure.ExecuteAsync(found.SubjectId, now, cancellationToken).ConfigureAwait(false);
        found.RecordErasure(outcome.LegalHolds, outcome.Summary, actor, now);
        found.SetResponse(summary);
        await events.RecordAsync(found, "erasure_executed", fromStatus: null, found.Status, actor, "Erasure executed with statutory retention check.", cancellationToken).ConfigureAwait(false);
        await events.RecordAsync(found, "completed", PrivacyRequestStatuses.InProgress, found.Status, actor, summary, cancellationToken).ConfigureAwait(false);
    }

    private async Task CheckPreconditionAsync(PrivacyDataSubjectRequest found, string? summary, CancellationToken cancellationToken)
    {
        var blank = string.IsNullOrWhiteSpace(summary);
        switch (found.RequestType)
        {
            case PrivacyRequestTypes.Restriction:
                throw new PrivacyWorkflowException($"Processing of a {found.SubjectType} cannot be marked as restricted: the module has no restriction marker. Reject the request or handle it by hand.");
            case PrivacyRequestTypes.Access:
            case PrivacyRequestTypes.Portability:
                if (!await events.WasExportedAsync(found.Id, cancellationToken).ConfigureAwait(false))
                {
                    throw new PrivacyWorkflowException("Produce the export before completing an access or portability request.");
                }

                break;
            case PrivacyRequestTypes.Objection:
                if (blank && (string.Equals(found.SubjectType, PrivacySubjectTypes.Contact, StringComparison.Ordinal) || string.Equals(found.SubjectType, "lead", StringComparison.Ordinal)))
                {
                    throw new PrivacyWorkflowException("There was no marketing consent to withdraw: describe the assessment of the objection in the response.");
                }

                break;
            default:
                if (blank)
                {
                    throw new PrivacyWorkflowException("A written response is required to complete this request.");
                }

                break;
        }
    }
}
