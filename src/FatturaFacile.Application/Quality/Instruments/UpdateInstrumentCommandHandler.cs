// <copyright file="UpdateInstrumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Instruments;

/// <summary>Handles <see cref="UpdateInstrumentCommand"/>.</summary>
/// <param name="book">The instrument book.</param>
/// <param name="instruments">The instruments.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateInstrumentCommandHandler(InstrumentBook book, IRepository<QualityInstrument> instruments, IUnitOfWork unitOfWork) : IRequestHandler<UpdateInstrumentCommand, InstrumentDto>
{
    /// <inheritdoc/>
    public Task<InstrumentDto> Handle(UpdateInstrumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InstrumentDto> HandleCoreAsync(UpdateInstrumentCommand request, CancellationToken cancellationToken)
    {
        var instrument = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (request.Code.HasValue)
        {
            await book.RequireFreeCodeAsync(request.Code.Value!, instrument.Id, cancellationToken).ConfigureAwait(false);
            instrument.Code = request.Code.Value!;
        }

        instrument.Name = request.Name.HasValue ? request.Name.Value! : instrument.Name;
        instrument.SerialNumber = request.SerialNumber.HasValue ? request.SerialNumber.Value : instrument.SerialNumber;
        instrument.Manufacturer = request.Manufacturer.HasValue ? request.Manufacturer.Value : instrument.Manufacturer;
        instrument.Location = request.Location.HasValue ? request.Location.Value : instrument.Location;
        instrument.Unit = request.Unit.HasValue ? request.Unit.Value : instrument.Unit;
        instrument.RangeMin = request.RangeMin.HasValue ? request.RangeMin.Value : instrument.RangeMin;
        instrument.RangeMax = request.RangeMax.HasValue ? request.RangeMax.Value : instrument.RangeMax;
        instrument.Tolerance = request.Tolerance.HasValue ? request.Tolerance.Value : instrument.Tolerance;
        instrument.CalibrationIntervalDays = request.CalibrationIntervalDays.HasValue ? request.CalibrationIntervalDays.Value!.Value : instrument.CalibrationIntervalDays;
        instrument.Notes = request.Notes.HasValue ? request.Notes.Value : instrument.Notes;
        instruments.Update(instrument);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(instrument, cancellationToken).ConfigureAwait(false);
    }
}
