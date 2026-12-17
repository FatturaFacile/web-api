// <copyright file="CreateSpcCharacteristicCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>Handles <see cref="CreateSpcCharacteristicCommand"/>.</summary>
/// <param name="book">The characteristic book.</param>
/// <param name="characteristics">The characteristics.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateSpcCharacteristicCommandHandler(SpcCharacteristicBook book, IRepository<QualitySpcCharacteristic> characteristics, IUnitOfWork unitOfWork) : IRequestHandler<CreateSpcCharacteristicCommand, SpcCharacteristicDto>
{
    /// <inheritdoc/>
    public Task<SpcCharacteristicDto> Handle(CreateSpcCharacteristicCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SpcCharacteristicDto> HandleCoreAsync(CreateSpcCharacteristicCommand request, CancellationToken cancellationToken)
    {
        var characteristic = new QualitySpcCharacteristic
        {
            Code = request.Code.Value!,
            Name = request.Name.Value!,
            Unit = request.Unit.Value,
            LowerSpecLimit = request.LowerSpecLimit.Value,
            UpperSpecLimit = request.UpperSpecLimit.Value,
            Target = request.Target.Value,
            SubgroupSize = request.SubgroupSize.Value!.Value,
            InstrumentId = request.InstrumentId.Value,
            Notes = request.Notes.Value,
        };
        await book.RequireConsistentAsync(characteristic, cancellationToken).ConfigureAwait(false);
        await characteristics.AddAsync(characteristic, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(characteristic);
    }
}
