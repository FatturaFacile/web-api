// <copyright file="SaveItalianVatProRataCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Deduction;

/// <summary>
/// Records the pro-rata. A definitive percentage closes the year and the provisional one is kept for the audit trail.
/// </summary>
/// <param name="rates">The ItalianVatProRataRate repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveItalianVatProRataCommandHandler(IRepository<ItalianVatProRataRate> rates, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveItalianVatProRataCommand, ItalianVatProRataRateDto>
{
    /// <inheritdoc />
    public Task<ItalianVatProRataRateDto> Handle(SaveItalianVatProRataCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianVatProRataRateDto> HandleCoreAsync(SaveItalianVatProRataCommand command, CancellationToken cancellationToken)
    {
        var year = command.Year;
        var deductible = command.DeductibleOperations!.Value;
        var total = command.TotalOperations!.Value;
        var definitive = command.Definitive ?? false;
        var percentage = ItalianVatProRataCalculator.Percentage(deductible, total);

        var found = await rates.ListAsync(r => r.Year == year, cancellationToken).ConfigureAwait(false);
        var existing = found.Count == 0 ? null : found[0];
        if (existing is { IsDefinitive: true })
        {
            throw ItalianVatRefusals.ProRataClosed(year);
        }

        var rate = existing ?? new ItalianVatProRataRate(year);
        var storedDeductible = ItalianVatMoney.Round2(deductible);
        var storedTotal = ItalianVatMoney.Round2(total);
        if (existing is null)
        {
            // A year first recorded as definitive carries the same percentage as its provisional one.
            rate.Record(storedDeductible, storedTotal, percentage, definitive: false);
        }

        rate.Record(storedDeductible, storedTotal, percentage, definitive);
        if (existing is null)
        {
            await rates.AddAsync(rate, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            rates.Update(rate);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ItalianVatProRataRateDto.From(rate);
    }
}
