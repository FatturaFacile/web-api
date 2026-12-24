// <copyright file="VatNumberCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.MultiCountryTaxEngine;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>Checks a number, reusing the outcome of the last 24 hours. The check is a format check only.</summary>
/// <param name="logs">The checks.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class VatNumberCheck(IRepository<ViesUidValidationLog> logs, IUnitOfWork unitOfWork, IDateTimeProvider clock)
{
    /// <summary>The source reported when a stored outcome is reused.</summary>
    public const string CacheSource = "CACHE";

    /// <summary>The source of a format check.</summary>
    public const string FormatSource = "FORMAT_FALLBACK";

    /// <summary>Checks a number.</summary>
    /// <param name="countryCode">The country.</param>
    /// <param name="vatNumber">The number.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public Task<VatValidationDto> CheckAsync(string countryCode, string vatNumber, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(countryCode);
        ArgumentNullException.ThrowIfNull(vatNumber);
        return CheckCoreAsync(countryCode.Trim().ToUpperInvariant(), VatNumberFormat.Normalize(vatNumber), cancellationToken);
    }

    private static VatValidationDto Present(ViesUidValidationLog log, string source) => new()
    {
        IsValid = log.IsValid,
        RegistryType = log.RegistryType,
        CountryCode = log.CountryCode,
        VatNumber = log.VatNumber,
        Source = source,
        ValidatedAt = log.ValidatedAt,
    };

    private async Task<VatValidationDto> CheckCoreAsync(string country, string number, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var stored = await logs.ListAsync(l => l.CountryCode == country && l.VatNumber == number && l.ExpiresAt > now, cancellationToken).ConfigureAwait(false);
        if (stored.Count > 0)
        {
            return Present(stored.MaxBy(l => l.ValidatedAt)!, CacheSource);
        }

        var log = new ViesUidValidationLog
        {
            CountryCode = country,
            VatNumber = number,
            RegistryType = string.Equals(country, "CH", StringComparison.Ordinal) ? "UID_CH" : "VIES",
            IsValid = VatNumberFormat.Matches(country, number),
            Source = FormatSource,
            ValidatedAt = now,
            ExpiresAt = now.AddHours(24),
        };
        await logs.AddAsync(log, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Present(log, log.Source);
    }
}
