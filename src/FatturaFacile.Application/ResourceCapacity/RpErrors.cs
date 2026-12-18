// <copyright file="RpErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The errors of the resource planning.</summary>
public static class RpErrors
{
    /// <summary>The skill does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException SkillNotFound() => new("rp_skill_not_found", "The skill does not exist.", parameters: null);

    /// <summary>The skill profile does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ProfileNotFound() => new("rp_skill_profile_not_found", "The skill profile does not exist.", parameters: null);

    /// <summary>The local holiday does not exist, or is a generic one a tenant cannot remove.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException LocalHolidayNotFound() => new("rp_local_holiday_not_found", "The holiday does not exist.", parameters: null);
}
