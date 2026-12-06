// <copyright file="ListPrivacyRequestsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// Handles <see cref="ListPrivacyRequestsQuery"/>.
/// </summary>
/// <param name="requests">The request repository.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="clock">The clock.</param>
public sealed class ListPrivacyRequestsQueryHandler(IRepository<PrivacyDataSubjectRequest> requests, PrivacyRequestAssembler assembler, IDateTimeProvider clock)
    : IRequestHandler<ListPrivacyRequestsQuery, IReadOnlyList<PrivacyDataSubjectRequestDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PrivacyDataSubjectRequestDto>> Handle(ListPrivacyRequestsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<PrivacyDataSubjectRequestDto>> HandleCoreAsync(ListPrivacyRequestsQuery request, CancellationToken cancellationToken)
    {
        var status = string.IsNullOrEmpty(request.Status) ? null : request.Status;
        var rows = await requests.ListAsync(r => status == null || r.Status == status, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        var selected = rows.Where(r => !request.Overdue || r.IsOverdue(now)).OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id);
        return [.. selected.Select(assembler.ToDto)];
    }
}
