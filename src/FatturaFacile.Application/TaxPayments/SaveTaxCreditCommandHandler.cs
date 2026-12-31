// <copyright file="SaveTaxCreditCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="SaveTaxCreditCommand"/>; a change cannot go below the amount already reserved by F24 lines.</summary>
/// <param name="reservations">The credits.</param>
/// <param name="credits">The credits, to add one.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveTaxCreditCommandHandler(TaxCreditReservations reservations, IRepository<TaxCredit> credits, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveTaxCreditCommand, TaxCreditDto>
{
    /// <inheritdoc/>
    public Task<TaxCreditDto> Handle(SaveTaxCreditCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxCreditDto> HandleCoreAsync(SaveTaxCreditCommand request, CancellationToken cancellationToken)
    {
        var credit = request.Id is { } id
            ? await reservations.RequireAsync(id, cancellationToken).ConfigureAwait(false)
            : new TaxCredit();
        if (request.OriginalAmount.Value is { } original && original < credit.UsedAmount)
        {
            throw TaxPaymentErrors.CreditInsufficient(credit.UsedAmount, original);
        }

        credit.TaxCode = request.TaxCode.Or(credit.TaxCode) ?? credit.TaxCode;
        credit.CreditType = request.CreditType.Or(credit.CreditType) ?? credit.CreditType;
        credit.CreditYear = request.CreditYear.Or(credit.CreditYear) ?? credit.CreditYear;
        credit.Description = request.Description.Or(credit.Description);
        credit.OriginalAmount = request.OriginalAmount.Or(credit.OriginalAmount) ?? credit.OriginalAmount;
        credit.AvailableFrom = request.AvailableFrom.Or(credit.AvailableFrom);
        credit.ExpiresOn = request.ExpiresOn.Or(credit.ExpiresOn);
        if (request.Id is null)
        {
            await credits.AddAsync(credit, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<TaxCreditDto>(credit);
    }
}
