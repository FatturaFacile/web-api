// <copyright file="SpcCharacteristicBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>Loads, checks and describes SPC characteristics.</summary>
/// <param name="characteristics">The characteristics.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SpcCharacteristicBook(IRepository<QualitySpcCharacteristic> characteristics, IMapper mapper)
{
    /// <summary>Loads a characteristic.</summary>
    /// <param name="id">The characteristic.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored record.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The characteristic does not exist.</exception>
    public async Task<QualitySpcCharacteristic> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await characteristics.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw QualityErrors.CharacteristicNotFound();

    /// <summary>Refuses a code used by another characteristic, or a lower limit that is not below the upper one.</summary>
    /// <param name="characteristic">The record about to be saved.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">A rule is broken.</exception>
    public Task RequireConsistentAsync(QualitySpcCharacteristic characteristic, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(characteristic);
        return characteristic.LowerSpecLimit >= characteristic.UpperSpecLimit
            ? throw QualityErrors.SpecLimitsOrder()
            : RequireFreeCodeAsync(characteristic.Code, characteristic.Id, cancellationToken);
    }

    /// <summary>Describes a characteristic.</summary>
    /// <param name="characteristic">The characteristic.</param>
    /// <returns>The description.</returns>
    public SpcCharacteristicDto Describe(QualitySpcCharacteristic characteristic) => mapper.Map<SpcCharacteristicDto>(characteristic);

    private async Task RequireFreeCodeAsync(string code, Guid id, CancellationToken cancellationToken)
    {
        if (await characteristics.AnyAsync(x => x.Code == code && x.Id != id, cancellationToken).ConfigureAwait(false))
        {
            throw QualityErrors.CharacteristicCodeExists();
        }
    }
}
