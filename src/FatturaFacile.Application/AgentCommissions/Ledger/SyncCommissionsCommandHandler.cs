// <copyright file="SyncCommissionsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Ledger;

/// <summary>
/// Handles <see cref="SyncCommissionsCommand"/> (Laravel "SyncCommissionsHandler").
/// </summary>
/// <param name="accruals">The accrual service.</param>
public sealed class SyncCommissionsCommandHandler(CommissionAccrualService accruals)
    : IRequestHandler<SyncCommissionsCommand, SyncCommissionsResultDto>
{
    /// <inheritdoc/>
    public Task<SyncCommissionsResultDto> Handle(SyncCommissionsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SyncCommissionsResultDto> HandleCoreAsync(SyncCommissionsCommand command, CancellationToken cancellationToken)
    {
        var period = command.From.Value is { } from && command.To.Value is { } to
            ? await accruals.SyncPeriodAsync(from, to, cancellationToken).ConfigureAwait(false)
            : 0;
        var open = await accruals.SyncOpenAsync(cancellationToken).ConfigureAwait(false);
        return new SyncCommissionsResultDto(period, open);
    }
}
