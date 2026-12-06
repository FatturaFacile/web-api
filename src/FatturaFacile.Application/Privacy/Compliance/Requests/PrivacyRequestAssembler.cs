// <copyright file="PrivacyRequestAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// Builds the DTO of a data subject request, with the deadline values that depend on the current time and its history.
/// </summary>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
/// <param name="events">The event repository.</param>
public sealed class PrivacyRequestAssembler(IMapper mapper, IDateTimeProvider clock, IRepository<PrivacyDsrEvent> events)
{
    /// <summary>
    /// Builds the DTO of a request without its history.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <returns>The DTO.</returns>
    public PrivacyDataSubjectRequestDto ToDto(PrivacyDataSubjectRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        var now = clock.UtcNow;
        return mapper.Map<PrivacyDataSubjectRequestDto>(request) with
        {
            EffectiveDeadlineAt = request.EffectiveDeadline,
            IsOverdue = request.IsOverdue(now),
            DaysRemaining = request.DaysRemaining(now),
        };
    }

    /// <summary>
    /// Builds the DTO of a request with its history, oldest event first.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTO.</returns>
    public Task<PrivacyDataSubjectRequestDto> ToDetailAsync(PrivacyDataSubjectRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ToDetailCoreAsync(request, cancellationToken);
    }

    private async Task<PrivacyDataSubjectRequestDto> ToDetailCoreAsync(PrivacyDataSubjectRequest request, CancellationToken cancellationToken)
    {
        var steps = await events.ListAsync(e => e.RequestId == request.Id, cancellationToken).ConfigureAwait(false);
        return ToDto(request) with
        {
            Events = [.. steps.OrderBy(e => e.CreatedAt).ThenBy(e => e.Id).Select(mapper.Map<PrivacyDsrEventDto>)],
        };
    }
}
