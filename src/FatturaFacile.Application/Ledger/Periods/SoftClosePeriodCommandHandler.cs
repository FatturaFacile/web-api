// <copyright file="SoftClosePeriodCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Ledger.Closing;
using MediatR;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Handles <see cref="SoftClosePeriodCommand"/>.
/// </summary>
/// <param name="closing">The period closing service.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SoftClosePeriodCommandHandler(PeriodClosingService closing, IMapper mapper) : IRequestHandler<SoftClosePeriodCommand, AccountingPeriodDto>
{
    /// <inheritdoc/>
    public Task<AccountingPeriodDto> Handle(SoftClosePeriodCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AccountingPeriodDto> HandleCoreAsync(SoftClosePeriodCommand command, CancellationToken cancellationToken) =>
        mapper.Map<AccountingPeriodDto>(await closing.SoftClosePeriodAsync(command.Id, cancellationToken).ConfigureAwait(false));
}
