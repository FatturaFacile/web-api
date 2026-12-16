// <copyright file="PackingLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>
/// The checks of the workbench bodies that read the database: the station, the wave, the packaging types and the lots.
/// </summary>
/// <param name="stations">The packing stations.</param>
/// <param name="waves">The waves.</param>
/// <param name="catalog">The packaging catalogue.</param>
/// <param name="lots">The lots.</param>
public sealed class PackingLookups(IRepository<PackingStation> stations, IRepository<PickingWave> waves, PackagingCatalog catalog, IRepository<StockLot> lots)
{
    /// <summary>Checks that a station exists.</summary>
    /// <param name="failures">Where the failures are added.</param>
    /// <param name="stationId">The station.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the check is done.</returns>
    public Task CheckStationAsync(ICollection<ValidationFailure> failures, Optional<Guid?> stationId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return CheckStationCoreAsync(failures, stationId, cancellationToken);
    }

    /// <summary>Checks that a wave exists.</summary>
    /// <param name="failures">Where the failures are added.</param>
    /// <param name="waveId">The wave.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the check is done.</returns>
    public Task CheckWaveAsync(ICollection<ValidationFailure> failures, Optional<Guid?> waveId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return CheckWaveCoreAsync(failures, waveId, cancellationToken);
    }

    /// <summary>Checks that a packaging type is known.</summary>
    /// <param name="failures">Where the failures are added.</param>
    /// <param name="code">The code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the check is done.</returns>
    public Task CheckPackagingAsync(ICollection<ValidationFailure> failures, Optional<string?> code, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return CheckPackagingCoreAsync(failures, code, cancellationToken);
    }

    /// <summary>Checks the carton codes a proposal is restricted to.</summary>
    /// <param name="failures">Where the failures are added.</param>
    /// <param name="codes">The codes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the check is done.</returns>
    public Task CheckCartonCodesAsync(ICollection<ValidationFailure> failures, Optional<IReadOnlyList<string>?> codes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return CheckCartonCodesCoreAsync(failures, codes, cancellationToken);
    }

    /// <summary>Checks that the lots of the content of a parcel exist.</summary>
    /// <param name="failures">Where the failures are added.</param>
    /// <param name="items">The content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the check is done.</returns>
    public Task CheckLotsAsync(ICollection<ValidationFailure> failures, Optional<IReadOnlyList<ParcelItemInput>?> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return CheckLotsCoreAsync(failures, items, cancellationToken);
    }

    private async Task CheckStationCoreAsync(ICollection<ValidationFailure> failures, Optional<Guid?> stationId, CancellationToken cancellationToken)
    {
        if (stationId.Value is { } id && !await stations.AnyAsync(s => s.Id == id, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "station_id", "The selected station id is invalid.");
        }
    }

    private async Task CheckWaveCoreAsync(ICollection<ValidationFailure> failures, Optional<Guid?> waveId, CancellationToken cancellationToken)
    {
        if (waveId.Value is { } id && !await waves.AnyAsync(w => w.Id == id, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "wave_id", "The selected wave id is invalid.");
        }
    }

    private async Task CheckPackagingCoreAsync(ICollection<ValidationFailure> failures, Optional<string?> code, CancellationToken cancellationToken)
    {
        if (code.Value is { } text && !(await catalog.AllAsync(cartonizableOnly: false, cancellationToken).ConfigureAwait(false)).Any(t => string.Equals(t.Code, text, StringComparison.Ordinal)))
        {
            ContractRules.Add(failures, "packaging_type_code", "The selected packaging type code is invalid.");
        }
    }

    private async Task CheckCartonCodesCoreAsync(ICollection<ValidationFailure> failures, Optional<IReadOnlyList<string>?> codes, CancellationToken cancellationToken)
    {
        if (codes.Value is not { } list)
        {
            return;
        }

        var known = (await catalog.AllAsync(cartonizableOnly: false, cancellationToken).ConfigureAwait(false)).Select(t => t.Code).ToHashSet(StringComparer.Ordinal);
        var seen = new HashSet<string>(StringComparer.Ordinal);
        for (var index = 0; index < list.Count; index++)
        {
            var field = string.Create(CultureInfo.InvariantCulture, $"carton_codes.{index}");
            if (!seen.Add(list[index]))
            {
                ContractRules.Add(failures, field, $"The {field} field has a duplicate value.");
            }
            else if (!known.Contains(list[index]))
            {
                ContractRules.Add(failures, field, $"The selected {field} is invalid.");
            }
        }
    }

    private async Task CheckLotsCoreAsync(ICollection<ValidationFailure> failures, Optional<IReadOnlyList<ParcelItemInput>?> items, CancellationToken cancellationToken)
    {
        if (items.Value is not { } list)
        {
            return;
        }

        for (var index = 0; index < list.Count; index++)
        {
            if (list[index].LotId.Value is { } lot && !await lots.AnyAsync(l => l.Id == lot, cancellationToken).ConfigureAwait(false))
            {
                var field = string.Create(CultureInfo.InvariantCulture, $"items.{index}.lot_id");
                ContractRules.Add(failures, field, $"The selected {field} is invalid.");
            }
        }
    }
}
