// <copyright file="CreateInstrumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Instruments;

/// <summary>Handles <see cref="CreateInstrumentCommand"/>.</summary>
/// <param name="book">The instrument book.</param>
/// <param name="instruments">The instruments.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateInstrumentCommandHandler(InstrumentBook book, IRepository<QualityInstrument> instruments, IUnitOfWork unitOfWork) : IRequestHandler<CreateInstrumentCommand, InstrumentDto>
{
    /// <inheritdoc/>
    public Task<InstrumentDto> Handle(CreateInstrumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InstrumentDto> HandleCoreAsync(CreateInstrumentCommand request, CancellationToken cancellationToken)
    {
        await book.RequireFreeCodeAsync(request.Code.Value!, ignoreId: null, cancellationToken).ConfigureAwait(false);
        var instrument = new QualityInstrument
        {
            Code = request.Code.Value!,
            Name = request.Name.Value!,
            SerialNumber = request.SerialNumber.Value,
            Manufacturer = request.Manufacturer.Value,
            Location = request.Location.Value,
            Unit = request.Unit.Value,
            RangeMin = request.RangeMin.Value,
            RangeMax = request.RangeMax.Value,
            Tolerance = request.Tolerance.Value,
            CalibrationIntervalDays = request.CalibrationIntervalDays.Value!.Value,
            Notes = request.Notes.Value,
        };
        await instruments.AddAsync(instrument, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(instrument, cancellationToken).ConfigureAwait(false);
    }
}
