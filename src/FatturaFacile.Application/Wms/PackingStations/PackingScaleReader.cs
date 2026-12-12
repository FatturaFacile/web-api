// <copyright file="PackingScaleReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PackingStations;

/// <summary>
/// Reads the weight of the scale of a packing station (Laravel "PackingScaleService").
/// </summary>
/// <param name="stations">The stations.</param>
/// <param name="client">The network scale client.</param>
/// <param name="clock">The clock.</param>
public sealed partial class PackingScaleReader(IRepository<PackingStation> stations, IPackingScaleClient client, IDateTimeProvider clock)
{
    private const int RegexTimeoutMilliseconds = 100;

    private static readonly TimeSpan ReadingTtl = TimeSpan.FromSeconds(30);

    private static readonly TimeSpan TcpTimeout = TimeSpan.FromSeconds(2);

    [GeneratedRegex(@"(?<number>\d+(?:[.,]\d+)?)\s*(?<unit>kg|g)?", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, RegexTimeoutMilliseconds)]
    private static partial Regex WeightPattern { get; }

    /// <summary>
    /// Reads the weight out of a line of a scale ("ST,GS,  1.250kg", "850 g", "2,5").
    /// </summary>
    /// <param name="line">The line.</param>
    /// <returns>The weight in kilograms, rounded to grams, or null when the line has no number.</returns>
    public static decimal? ParseWeight(string? line)
    {
        if (line is null)
        {
            return null;
        }

        var match = WeightPattern.Match(line);
        if (!match.Success
            || !decimal.TryParse(match.Groups["number"].Value.Replace(',', '.'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var value))
        {
            return null;
        }

        if (string.Equals(match.Groups["unit"].Value, "g", StringComparison.OrdinalIgnoreCase))
        {
            value /= 1000m;
        }

        return Math.Round(value, decimals: 3, mode: MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Reads the current weight of a station; a network scale is read live and the weight is staged on the station (the caller saves it).
    /// </summary>
    /// <param name="station">The station.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reading.</returns>
    public Task<ScaleReadingDto> ReadAsync(PackingStation station, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(station);
        return ReadCoreAsync(station, cancellationToken);
    }

    private static ScaleReadingDto Unavailable(string mode) => new(Mode: mode, Available: false, WeightKg: null, ReadAt: null);

    private async Task<ScaleReadingDto> ReadCoreAsync(PackingStation station, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        switch (station.ScaleMode)
        {
            case WmsScaleModes.SerialBridge:
                var fresh = station.LastScaleAt is { } at && station.LastScaleWeightKg is not null && (now - at).Duration() <= ReadingTtl;
                return new ScaleReadingDto(station.ScaleMode, fresh, fresh ? station.LastScaleWeightKg : null, station.LastScaleAt);
            case WmsScaleModes.NetworkTcp:
                if (!PackingStationRules.IsEndpoint(station.ScaleEndpoint))
                {
                    return Unavailable(station.ScaleMode);
                }

                var weight = ParseWeight(await client.ReadLineAsync(station.ScaleEndpoint!, TcpTimeout, cancellationToken).ConfigureAwait(false));
                if (weight is null)
                {
                    return Unavailable(station.ScaleMode);
                }

                station.RecordScale(weight.Value, now);
                stations.Update(station);
                return new ScaleReadingDto(station.ScaleMode, Available: true, station.LastScaleWeightKg, now);
            default:
                return Unavailable(station.ScaleMode);
        }
    }
}
