// <copyright file="SetCastellettoCeilingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Handles <see cref="SetCastellettoCeilingCommand"/>: the ceiling cannot go below what is drawn.</summary>
/// <param name="castelletto">The castelletto.</param>
/// <param name="banks">The bank accounts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SetCastellettoCeilingCommandHandler(CastellettoReader castelletto, IRepository<BankAccount> banks, IUnitOfWork unitOfWork)
    : IRequestHandler<SetCastellettoCeilingCommand, CastellettoDto>
{
    /// <inheritdoc/>
    public Task<CastellettoDto> Handle(SetCastellettoCeilingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CastellettoDto> HandleCoreAsync(SetCastellettoCeilingCommand request, CancellationToken cancellationToken)
    {
        var bank = await castelletto.BankAsync(request.BankAccountId, cancellationToken).ConfigureAwait(false);
        var ceiling = StampDutyCalculator.Round(request.Ceiling.Value!.Value);
        var used = await castelletto.UsedAsync(bank.Id, cancellationToken).ConfigureAwait(false);
        if (ceiling < used)
        {
            throw BillsPortfolioErrors.CeilingBelowUtilization(used);
        }

        bank.SetCastellettoCeiling(ceiling);
        banks.Update(bank);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await castelletto.SnapshotAsync(bank, 0m, cancellationToken).ConfigureAwait(false);
    }
}
