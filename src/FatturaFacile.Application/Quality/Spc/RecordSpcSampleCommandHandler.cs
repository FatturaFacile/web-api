// <copyright file="RecordSpcSampleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>Handles <see cref="RecordSpcSampleCommand"/>.</summary>
/// <param name="characteristics">The characteristic book.</param>
/// <param name="book">The sample book.</param>
/// <param name="samples">The samples.</param>
/// <param name="records">The clock and the current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordSpcSampleCommandHandler(SpcCharacteristicBook characteristics, SpcSampleBook book, IRepository<QualitySpcSample> samples, NonconformityBook records, IUnitOfWork unitOfWork) : IRequestHandler<RecordSpcSampleCommand, SpcSampleDto>
{
    /// <inheritdoc/>
    public Task<SpcSampleDto> Handle(RecordSpcSampleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SpcSampleDto> HandleCoreAsync(RecordSpcSampleCommand request, CancellationToken cancellationToken)
    {
        var characteristic = await characteristics.RequireAsync(request.CharacteristicId, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(characteristic.Status, QualityVocabulary.ActiveStatus, StringComparison.Ordinal))
        {
            throw QualityErrors.CharacteristicArchived();
        }

        var values = request.Measurements.Value!;
        if (values.Count != characteristic.SubgroupSize)
        {
            throw QualityErrors.SubgroupSize(characteristic.SubgroupSize);
        }

        var sample = new QualitySpcSample
        {
            CharacteristicId = characteristic.Id,
            SampledAt = request.SampledAt.Value ?? records.UtcNow,
            Lot = request.Lot.Value,
            Measurements = JsonSerializer.Serialize(values),
            Mean = Math.Round(values.Average(), 5, MidpointRounding.AwayFromZero),
            Range = Math.Round(values.Max() - values.Min(), 5, MidpointRounding.AwayFromZero),
            InstrumentId = request.InstrumentId.Value ?? characteristic.InstrumentId,
            RecordedBy = records.UserId,
        };
        await samples.AddAsync(sample, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var chart = await book.ChartAsync(characteristic, 100, cancellationToken).ConfigureAwait(false);
        SpcViolationDto[] violations = [.. chart.Violations.Where(v => v.SampleId == sample.Id)];
        if (violations.Length > 0)
        {
            var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["rules"] = violations.Select(v => v.Rule).ToArray() };
            await records.Journal.AuditAsync("QMS_SPC_OUT_OF_CONTROL", nameof(QualitySpcSample), sample.Id, details, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return book.Describe(sample) with { Violations = violations };
    }
}
