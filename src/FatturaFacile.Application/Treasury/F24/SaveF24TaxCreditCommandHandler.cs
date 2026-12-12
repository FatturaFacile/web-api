// <copyright file="SaveF24TaxCreditCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Upserts a credit; the amount cannot fall below what was already compensated.</summary>
/// <param name="credits">The credit register.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveF24TaxCreditCommandHandler(IRepository<F24TaxCredit> credits, IMapper mapper, IUnitOfWork unitOfWork) : IRequestHandler<SaveF24TaxCreditCommand, F24TaxCreditDto>
{
    /// <inheritdoc/>
    public Task<F24TaxCreditDto> Handle(SaveF24TaxCreditCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<F24TaxCreditDto> HandleCoreAsync(SaveF24TaxCreditCommand request, CancellationToken cancellationToken)
    {
        var code = request.TaxCode.Value!.Trim().ToUpperInvariant();
        var year = request.ReferenceYear.Value!;
        var available = Math.Round(request.AvailableAmount.Value!.Value, 2, MidpointRounding.ToZero);
        var found = await credits.ListAsync(c => c.TaxCode == code && c.ReferenceYear == year, cancellationToken).ConfigureAwait(false);
        var credit = found.FirstOrDefault();
        if (credit is null)
        {
            credit = new F24TaxCredit { TaxCode = code, ReferenceYear = year, AvailableAmount = available, Origin = request.Origin.Value };
            await credits.AddAsync(credit, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            if (available < credit.UsedAmount)
            {
                throw F24Errors.CreditBelowUsed(F24DelegationRules.Amount(credit.UsedAmount));
            }

            credit.AvailableAmount = available;
            credit.Origin = request.Origin.Value ?? credit.Origin;
            credits.Update(credit);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<F24TaxCreditDto>(credit);
    }
}
