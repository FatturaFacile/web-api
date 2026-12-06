// <copyright file="PrivacyRequestOperator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Privacy.Compliance.Subjects;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// Applies a workflow step to a data subject request of the tenant and records it in the history of the request: a step the
/// state does not allow is a 422 on "status".
/// </summary>
/// <param name="requests">The request repository.</param>
/// <param name="events">The request history.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="clock">The clock.</param>
/// <param name="currentUser">The current user.</param>
public sealed class PrivacyRequestOperator(
    IRepository<PrivacyDataSubjectRequest> requests,
    PrivacyRequestEvents events,
    IUnitOfWork unitOfWork,
    PrivacyRequestAssembler assembler,
    IDateTimeProvider clock,
    ICurrentUserService currentUser)
{
    /// <summary>
    /// The error key of a step that the state does not allow.
    /// </summary>
    public const string StatusField = "status";

    /// <summary>
    /// Loads a request of the tenant.
    /// </summary>
    /// <param name="id">The request identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request.</returns>
    /// <exception cref="EntityNotFoundException">The request does not exist.</exception>
    public async Task<PrivacyDataSubjectRequest> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await requests.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PrivacyDataSubjectRequest), id);

    /// <summary>
    /// Loads a request, applies a step, records the event and saves.
    /// </summary>
    /// <param name="id">The request identifier.</param>
    /// <param name="eventName">The event to record.</param>
    /// <param name="note">The note of the event.</param>
    /// <param name="step">The step, called with the request, the current time and the current user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated request with its history.</returns>
    /// <exception cref="EntityNotFoundException">The request does not exist.</exception>
    /// <exception cref="RequestValidationException">The state of the request does not allow the step.</exception>
    public Task<PrivacyDataSubjectRequestDto> ApplyAsync(Guid id, string eventName, string? note, Action<PrivacyDataSubjectRequest, DateTime, Guid?> step, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(step);
        return ApplyCoreAsync(id, eventName, note, step, cancellationToken);
    }

    private async Task<PrivacyDataSubjectRequestDto> ApplyCoreAsync(Guid id, string eventName, string? note, Action<PrivacyDataSubjectRequest, DateTime, Guid?> step, CancellationToken cancellationToken)
    {
        var request = await FindAsync(id, cancellationToken).ConfigureAwait(false);
        var from = request.Status;
        try
        {
            step(request, clock.UtcNow, currentUser.UserId);
        }
        catch (PrivacyWorkflowException exception)
        {
            throw RequestValidationException.ForField(StatusField, exception.Message);
        }

        requests.Update(request);
        await events.RecordAsync(request, eventName, from, request.Status, currentUser.UserId, note, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.ToDetailAsync(request, cancellationToken).ConfigureAwait(false);
    }
}
