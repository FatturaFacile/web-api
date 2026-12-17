// <copyright file="UpdateSpcCharacteristicCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>Handles <see cref="UpdateSpcCharacteristicCommand"/>.</summary>
/// <param name="book">The characteristic book.</param>
/// <param name="characteristics">The characteristics.</param>
/// <param name="samples">The samples.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateSpcCharacteristicCommandHandler(SpcCharacteristicBook book, IRepository<QualitySpcCharacteristic> characteristics, IRepository<QualitySpcSample> samples, IUnitOfWork unitOfWork) : IRequestHandler<UpdateSpcCharacteristicCommand, SpcCharacteristicDto>
{
    /// <inheritdoc/>
    public Task<SpcCharacteristicDto> Handle(UpdateSpcCharacteristicCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SpcCharacteristicDto> HandleCoreAsync(UpdateSpcCharacteristicCommand request, CancellationToken cancellationToken)
    {
        var characteristic = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (request.SubgroupSize.HasValue && request.SubgroupSize.Value != characteristic.SubgroupSize
            && await samples.AnyAsync(x => x.CharacteristicId == characteristic.Id, cancellationToken).ConfigureAwait(false))
        {
            throw QualityErrors.SubgroupLocked();
        }

        characteristic.Code = request.Code.HasValue ? request.Code.Value! : characteristic.Code;
        characteristic.Name = request.Name.HasValue ? request.Name.Value! : characteristic.Name;
        characteristic.Unit = request.Unit.HasValue ? request.Unit.Value : characteristic.Unit;
        characteristic.LowerSpecLimit = request.LowerSpecLimit.HasValue ? request.LowerSpecLimit.Value : characteristic.LowerSpecLimit;
        characteristic.UpperSpecLimit = request.UpperSpecLimit.HasValue ? request.UpperSpecLimit.Value : characteristic.UpperSpecLimit;
        characteristic.Target = request.Target.HasValue ? request.Target.Value : characteristic.Target;
        characteristic.SubgroupSize = request.SubgroupSize.HasValue ? request.SubgroupSize.Value!.Value : characteristic.SubgroupSize;
        characteristic.InstrumentId = request.InstrumentId.HasValue ? request.InstrumentId.Value : characteristic.InstrumentId;
        characteristic.Notes = request.Notes.HasValue ? request.Notes.Value : characteristic.Notes;
        characteristic.Status = request.Status.HasValue ? request.Status.Value! : characteristic.Status;
        await book.RequireConsistentAsync(characteristic, cancellationToken).ConfigureAwait(false);
        characteristics.Update(characteristic);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(characteristic);
    }
}
