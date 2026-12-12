// <copyright file="GetCashRegisterQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.CashRegisters;

/// <summary>
/// Handles <see cref="GetCashRegisterQuery"/>.
/// </summary>
/// <param name="registers">The cash registers.</param>
public sealed class GetCashRegisterQueryHandler(IRepository<CashRegister> registers) : IRequestHandler<GetCashRegisterQuery, CashRegisterDto>
{
    /// <inheritdoc/>
    public Task<CashRegisterDto> Handle(GetCashRegisterQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CashRegisterDto> HandleCoreAsync(GetCashRegisterQuery query, CancellationToken cancellationToken)
    {
        var register = await registers.GetByIdAsync(query.CashRegisterId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.CashRegisterNotFound();
        return CashRegisterPresenter.Present(register);
    }
}
