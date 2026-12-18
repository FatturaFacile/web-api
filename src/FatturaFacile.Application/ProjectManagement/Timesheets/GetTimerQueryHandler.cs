// <copyright file="GetTimerQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="GetTimerQuery"/>.</summary>
/// <param name="book">The shared rules.</param>
public sealed class GetTimerQueryHandler(TimerBook book) : IRequestHandler<GetTimerQuery, TimerDto?>
{
    /// <inheritdoc/>
    public async Task<TimerDto?> Handle(GetTimerQuery request, CancellationToken cancellationToken)
    {
        var timer = await book.CurrentAsync(cancellationToken).ConfigureAwait(false);
        return timer is null ? null : await book.DescribeAsync(timer, cancellationToken).ConfigureAwait(false);
    }
}
