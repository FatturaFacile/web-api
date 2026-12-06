// <copyright file="PrivacyBreachAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Privacy;

namespace FatturaFacile.Application.Privacy.Compliance.Breaches;

/// <summary>
/// Builds the DTO of a breach, with the values that depend on the current time.
/// </summary>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
public sealed class PrivacyBreachAssembler(IMapper mapper, IDateTimeProvider clock)
{
    /// <summary>
    /// Builds the DTO of a breach.
    /// </summary>
    /// <param name="breach">The breach.</param>
    /// <returns>The DTO.</returns>
    public PrivacyDataBreachDto ToDto(PrivacyDataBreach breach)
    {
        ArgumentNullException.ThrowIfNull(breach);
        var now = clock.UtcNow;
        return mapper.Map<PrivacyDataBreachDto>(breach) with
        {
            HoursRemaining = breach.HoursRemaining(now),
            IsNotificationOverdue = breach.IsNotificationOverdue(now),
        };
    }
}
