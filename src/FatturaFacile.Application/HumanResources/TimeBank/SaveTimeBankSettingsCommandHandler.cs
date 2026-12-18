// <copyright file="SaveTimeBankSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>Handles <see cref="SaveTimeBankSettingsCommand"/>: only the managers of the working time set the limits.</summary>
/// <param name="actors">The actors.</param>
/// <param name="book">The time bank.</param>
public sealed class SaveTimeBankSettingsCommandHandler(TimeActors actors, TimeBankBook book) : IRequestHandler<SaveTimeBankSettingsCommand, TimeBankBalanceDto>
{
    /// <inheritdoc/>
    public Task<TimeBankBalanceDto> Handle(SaveTimeBankSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimeBankBalanceDto> HandleCoreAsync(SaveTimeBankSettingsCommand request, CancellationToken cancellationToken)
    {
        await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        await actors.EnsureMemberAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        await book.SaveSettingsAsync(request.EmployeeId, request.CapMinutes.Value, request.ExpiryMonths.Value, cancellationToken).ConfigureAwait(false);
        return await book.BalanceAsync(request.EmployeeId, asOf: null, cancellationToken).ConfigureAwait(false);
    }
}
