// <copyright file="TrainingRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>The rules of the training and of the certifications it grants.</summary>
public static class TrainingRules
{
    /// <summary>The months a certificate stays valid when the course does not say.</summary>
    public const int DefaultValidityMonths = 24;

    /// <summary>The days between the assignment of a course and its default date.</summary>
    public const int DefaultScheduleDays = 14;

    /// <summary>The score of a training that is completed without one.</summary>
    public const decimal DefaultScore = 100m;

    /// <summary>The days within which a certification is flagged as expiring when the scan names no horizon.</summary>
    public const int DefaultExpiryHorizonDays = 30;

    /// <summary>The authority that issues the certificates of the training.</summary>
    public const string IssuingAuthority = "Internal Academy";
}
