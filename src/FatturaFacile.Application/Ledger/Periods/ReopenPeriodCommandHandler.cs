// <copyright file="ReopenPeriodCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Ledger.Closing;
using MediatR;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Handles <see cref="ReopenPeriodCommand"/>.
/// </summary>
/// <param name="closing">The period closing service.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ReopenPeriodCommandHandler(PeriodClosingService closing, IMapper mapper) : IRequestHandler<ReopenPeriodCommand, AccountingPeriodDto>
{
    /// <inheritdoc/>
    public Task<AccountingPeriodDto> Handle(ReopenPeriodCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AccountingPeriodDto> HandleCoreAsync(ReopenPeriodCommand command, CancellationToken cancellationToken) =>
        mapper.Map<AccountingPeriodDto>(await closing.ReopenPeriodAsync(command.Id, command.Reason, cancellationToken).ConfigureAwait(false));
}
