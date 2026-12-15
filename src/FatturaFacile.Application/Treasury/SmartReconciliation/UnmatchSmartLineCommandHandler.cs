// <copyright file="UnmatchSmartLineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using MediatR;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>Reverses the payments and postings of a line, which is open again.</summary>
/// <param name="applier">The applier.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class UnmatchSmartLineCommandHandler(SmartProposalApplier applier, ITenantCalendar calendar)
    : IRequestHandler<UnmatchSmartLineCommand, SmartLineDto>
{
    /// <inheritdoc/>
    public Task<SmartLineDto> Handle(UnmatchSmartLineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.LineId, cancellationToken);
    }

    private async Task<SmartLineDto> HandleCoreAsync(Guid lineId, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var line = await applier.UnmatchAsync(lineId, today, cancellationToken).ConfigureAwait(false);
        return SmartPresenter.Present(line, []);
    }
}
