// <copyright file="PersonalDataRetention.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// How long the personal data of a registered table has to be kept.
/// </summary>
public enum PersonalDataRetention
{
    /// <summary>
    /// Operational data, erased on request or by a retention policy.
    /// </summary>
    Erasable = 0,

    /// <summary>
    /// An accounting or commercial record kept for the statutory period.
    /// </summary>
    FiscalRecord = 1,

    /// <summary>
    /// An employment record kept for the statutory period.
    /// </summary>
    StatutoryEmployment = 2,

    /// <summary>
    /// Evidence or audit trail, never rewritten.
    /// </summary>
    Evidence = 3,
}
