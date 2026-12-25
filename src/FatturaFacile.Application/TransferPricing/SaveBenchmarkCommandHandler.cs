// <copyright file="SaveBenchmarkCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TransferPricing;
using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="SaveBenchmarkCommand"/>.</summary>
/// <param name="corridors">The benchmark studies.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveBenchmarkCommandHandler(IRepository<BenchmarkCorridor> corridors, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<SaveBenchmarkCommand, BenchmarkDto>
{
    /// <inheritdoc/>
    public Task<BenchmarkDto> Handle(SaveBenchmarkCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(SaveBenchmarkCommand request, BenchmarkCorridor corridor)
    {
        corridor.ServiceCategory = request.ServiceCategory.Value ?? corridor.ServiceCategory;
        corridor.TpMethod = request.TpMethod.Value ?? corridor.TpMethod;
        corridor.ProfitLevelIndicator = request.ProfitLevelIndicator.Value ?? corridor.ProfitLevelIndicator;
        corridor.FiscalYear = request.FiscalYear.Value ?? corridor.FiscalYear;
        corridor.JurisdictionAxis = request.JurisdictionAxis.Value ?? corridor.JurisdictionAxis;
        corridor.StudyReference = request.StudyReference.Value ?? corridor.StudyReference;
        corridor.SampleSize = request.SampleSize.Value ?? corridor.SampleSize;
        corridor.MinValue = request.MinValue.Value ?? corridor.MinValue;
        corridor.Q1Value = request.Q1Value.Value ?? corridor.Q1Value;
        corridor.MedianValue = request.MedianValue.Value ?? corridor.MedianValue;
        corridor.Q3Value = request.Q3Value.Value ?? corridor.Q3Value;
        corridor.MaxValue = request.MaxValue.Value ?? corridor.MaxValue;
        corridor.Notes = request.Notes.Or(corridor.Notes);
        corridor.IsActive = request.IsActive.Value ?? corridor.IsActive;
    }

    private static void EnsureOrdered(BenchmarkCorridor corridor)
    {
        (string Field, decimal Value)[] points =
        [
            ("min_value", corridor.MinValue),
            ("q1_value", corridor.Q1Value),
            ("median_value", corridor.MedianValue),
            ("q3_value", corridor.Q3Value),
            ("max_value", corridor.MaxValue),
        ];
        var errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        for (var index = 1; index < points.Length; index++)
        {
            if (points[index].Value < points[index - 1].Value)
            {
                var field = points[index].Field;
                errors[field] = [$"The {field.Replace('_', ' ')} field must be greater than or equal to {points[index - 1].Field.Replace('_', ' ')}."];
            }
        }

        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors);
        }
    }

    private async Task<BenchmarkDto> HandleCoreAsync(SaveBenchmarkCommand request, CancellationToken cancellationToken)
    {
        BenchmarkCorridor? existing = null;
        if (request.Id is { } id)
        {
            existing = await corridors.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw TransferPricingErrors.CorridorNotFound();
            if (existing.TenantId is null)
            {
                throw TransferPricingErrors.GlobalReadOnly();
            }
        }

        var corridor = existing ?? new BenchmarkCorridor();
        Apply(request, corridor);
        EnsureOrdered(corridor);
        if (existing is null)
        {
            await corridors.AddAsync(corridor, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            corridors.Update(corridor);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<BenchmarkDto>(corridor);
    }
}
