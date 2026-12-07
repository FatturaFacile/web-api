// <copyright file="SaveUsTaxRateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Handles <see cref="SaveUsTaxRateCommand"/>: needs accounting access (Laravel policy "manageSettings"); a rate of another
/// tenant or of a jurisdiction that does not exist is not found, and a rate cannot end before it starts.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="jurisdictions">The jurisdiction repository.</param>
/// <param name="rates">The rate repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveUsTaxRateCommandHandler(LedgerAccountingAccess access, IRepository<UsTaxJurisdiction> jurisdictions, IRepository<UsTaxRate> rates, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveUsTaxRateCommand, UsTaxRateDto>
{
    /// <inheritdoc/>
    public Task<UsTaxRateDto> Handle(SaveUsTaxRateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<UsTaxRateDto> HandleCoreAsync(SaveUsTaxRateCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        UsTaxRate rate;
        if (command.RateId is { } rateId)
        {
            rate = await rates.GetByIdAsync(rateId, cancellationToken).ConfigureAwait(false) ?? throw UsTaxErrors.RateMissing();
            var from = command.EffectiveFrom.Or(rate.EffectiveFrom) ?? rate.EffectiveFrom;
            var to = command.EffectiveTo.Or(rate.EffectiveTo);
            if (to is { } end && end < from)
            {
                throw UsTaxErrors.EndBeforeStart("effective_to", "effective_from");
            }

            rate.Revise(command.RatePercent.Or(rate.RatePercent) ?? rate.RatePercent, from, to, command.AppliesToShipping.Or(rate.AppliesToShipping) ?? rate.AppliesToShipping);
            rates.Update(rate);
        }
        else
        {
            var jurisdictionId = command.JurisdictionId.GetValueOrDefault();
            if (!await jurisdictions.AnyAsync(j => j.Id == jurisdictionId, cancellationToken).ConfigureAwait(false))
            {
                throw UsTaxErrors.JurisdictionMissing();
            }

            rate = new UsTaxRate(jurisdictionId, command.RatePercent.Value.GetValueOrDefault(), command.EffectiveFrom.Value.GetValueOrDefault(), command.EffectiveTo.Value, command.AppliesToShipping.Value ?? false);
            await rates.AddAsync(rate, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return UsTaxRateDto.From(rate);
    }
}
