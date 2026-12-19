// <copyright file="JobApplicationStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The statuses of a job application.</summary>
public static class JobApplicationStatuses
{
    /// <summary>The application is in the pipeline.</summary>
    public const string Active = "active";

    /// <summary>The candidate was hired.</summary>
    public const string Hired = "hired";

    /// <summary>The application was rejected.</summary>
    public const string Rejected = "rejected";

    /// <summary>The candidate withdrew.</summary>
    public const string Withdrawn = "withdrawn";
}
