// <copyright file="GenerateWipValuationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.IndustrialCosting.Wip;

/// <summary>Handles <see cref="GenerateWipValuationCommand"/>.</summary>
/// <param name="valuations">The valuation lines.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GenerateWipValuationCommandHandler(IRepository<WipInventoryValuation> valuations, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<GenerateWipValuationCommand, WipGenerationDto>
{
    /// <inheritdoc/>
    public Task<WipGenerationDto> Handle(GenerateWipValuationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WipGenerationDto> HandleCoreAsync(GenerateWipValuationCommand request, CancellationToken cancellationToken)
    {
        var year = request.PeriodYear.Value!.Value;
        var month = request.PeriodMonth.Value!.Value;
        var standard = request.AccountingStandard.Value!;
        var previous = await valuations
            .ListAsync(v => v.FiscalYear == year && v.PeriodMonth == month && v.AccountingStandard == standard, cancellationToken)
            .ConfigureAwait(false);

        // Exported lines are soft deleted too: they stay as history, but never count twice.
        foreach (var line in previous)
        {
            valuations.Remove(line);
        }

        var rows = new List<WipInventoryValuation>(request.Lines.Count);
        foreach (var input in request.Lines)
        {
            var row = WipValuationMath.Value(standard, input);
            row.FiscalYear = year;
            row.PeriodMonth = month;
            await valuations.AddAsync(row, cancellationToken).ConfigureAwait(false);
            rows.Add(row);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new WipGenerationDto([.. rows.Select(mapper.Map<WipValuationDto>)], rows.Sum(r => r.TotalValuation));
    }
}
