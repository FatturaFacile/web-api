// <copyright file="ApplicationStages.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The stages of a job application in the recruiting pipeline.</summary>
public static class ApplicationStages
{
    /// <summary>The application was received.</summary>
    public const string Applied = "applied";

    /// <summary>The HR screening.</summary>
    public const string HrScreening = "hr_screening";

    /// <summary>The technical interview.</summary>
    public const string TechnicalInterview = "technical_interview";

    /// <summary>The interview with the manager.</summary>
    public const string ManagerInterview = "manager_interview";

    /// <summary>An offer was sent.</summary>
    public const string OfferExtended = "offer_extended";

    /// <summary>The candidate was hired.</summary>
    public const string Hired = "hired";

    /// <summary>The candidate was rejected.</summary>
    public const string Rejected = "rejected";

    /// <summary>Gets every stage, in pipeline order.</summary>
    public static IReadOnlyList<string> All { get; } = [Applied, HrScreening, TechnicalInterview, ManagerInterview, OfferExtended, Hired, Rejected];

    /// <summary>Gets the stages a company can switch off.</summary>
    public static IReadOnlyList<string> Configurable { get; } = [HrScreening, TechnicalInterview, ManagerInterview, OfferExtended];

    /// <summary>Gets the stages in which an interview takes place and a scorecard can be filled in.</summary>
    public static IReadOnlyList<string> Interview { get; } = [HrScreening, TechnicalInterview, ManagerInterview];
}
