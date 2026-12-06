// <copyright file="ExecutePrivacyErasureCommandHandler.cs" company="Fattura Facile">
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
/// Handles <see cref="ExecutePrivacyErasureCommand"/> (Laravel "PrivacyComplianceController::executeErasure"): a closed request
/// and a request that is not an erasure answer 422, the erasure ends the request as completed or as partially completed under a
/// legal hold, and the call is logged in the sensitive access log.
/// </summary>
/// <param name="requests">The request operator.</param>
/// <param name="repository">The request repository.</param>
/// <param name="erasure">The erasure service.</param>
/// <param name="events">The request history.</param>
/// <param name="logger">The sensitive access logger.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="clock">The clock.</param>
/// <param name="currentUser">The current user.</param>
public sealed class ExecutePrivacyErasureCommandHandler(
    PrivacyRequestOperator requests,
    IRepository<PrivacyDataSubjectRequest> repository,
    PrivacyErasureService erasure,
    PrivacyRequestEvents events,
    SensitiveAccessLogger logger,
    IUnitOfWork unitOfWork,
    PrivacyRequestAssembler assembler,
    IDateTimeProvider clock,
    ICurrentUserService currentUser)
    : IRequestHandler<ExecutePrivacyErasureCommand, PrivacyDataSubjectRequestDto>
{
    /// <inheritdoc/>
    public Task<PrivacyDataSubjectRequestDto> Handle(ExecutePrivacyErasureCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PrivacyDataSubjectRequestDto> HandleCoreAsync(ExecutePrivacyErasureCommand command, CancellationToken cancellationToken)
    {
        var found = await requests.FindAsync(command.Id, cancellationToken).ConfigureAwait(false);
        var actor = currentUser.UserId;
        var now = clock.UtcNow;
        try
        {
            found.EnsureErasureAllowed();
            var outcome = await erasure.ExecuteAsync(found.SubjectId, now, cancellationToken).ConfigureAwait(false);
            found.RecordErasure(outcome.LegalHolds, outcome.Summary, actor, now);
        }
        catch (PrivacyWorkflowException exception)
        {
            throw RequestValidationException.ForField(PrivacyRequestOperator.StatusField, exception.Message);
        }

        repository.Update(found);
        await events.RecordAsync(found, "erasure_executed", fromStatus: null, found.Status, actor, "Erasure executed with statutory retention check.", cancellationToken).ConfigureAwait(false);
        await logger.RecordAsync("subject", found.Id.ToString(), SensitiveAccessLogger.ExportCategory, SensitiveAccessLogger.ExportAction, command.IpAddress, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.ToDetailAsync(found, cancellationToken).ConfigureAwait(false);
    }
}
