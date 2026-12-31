// <copyright file="LockPeriodCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Ledger.Closing;
using MediatR;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Handles <see cref="LockPeriodCommand"/>.
/// </summary>
/// <param name="closing">The period closing service.</param>
/// <param name="mapper">The mapper.</param>
public sealed class LockPeriodCommandHandler(PeriodClosingService closing, IMapper mapper) : IRequestHandler<LockPeriodCommand, AccountingPeriodDto>
{
    /// <inheritdoc/>
    public Task<AccountingPeriodDto> Handle(LockPeriodCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AccountingPeriodDto> HandleCoreAsync(LockPeriodCommand command, CancellationToken cancellationToken) =>
        mapper.Map<AccountingPeriodDto>(await closing.LockPeriodAsync(command.Id, command.Subledger, cancellationToken).ConfigureAwait(false));
}
