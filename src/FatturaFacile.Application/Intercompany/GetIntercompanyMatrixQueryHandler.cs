// <copyright file="GetIntercompanyMatrixQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="GetIntercompanyMatrixQuery"/>.
/// </summary>
/// <param name="scope">The group access.</param>
/// <param name="matrix">The matrix.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class GetIntercompanyMatrixQueryHandler(
    IntercompanyGroupScope scope,
    IntercompanyMatrixBuilder matrix,
    ITenantCalendar calendar)
    : IRequestHandler<GetIntercompanyMatrixQuery, IntercompanyMatrixDto>
{
    /// <inheritdoc />
    public Task<IntercompanyMatrixDto> Handle(GetIntercompanyMatrixQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyMatrixDto> HandleCoreAsync(GetIntercompanyMatrixQuery request, CancellationToken cancellationToken)
    {
        var group = await scope.GetAsync(request.GroupId, cancellationToken).ConfigureAwait(false);
        var asOf = request.AsOfDate ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return await matrix.BuildAsync(group, asOf, cancellationToken).ConfigureAwait(false);
    }
}
