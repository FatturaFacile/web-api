// <copyright file="OptOutSubjectTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiGovernance;

/// <summary>
/// Who objects to the AI processing: a user of the company or a person of the registry (Laravel "OptOutSubjectType").
/// </summary>
public static class OptOutSubjectTypes
{
    /// <summary>A user of the company.</summary>
    public const string User = "user";

    /// <summary>A customer.</summary>
    public const string Customer = "customer";

    /// <summary>A supplier.</summary>
    public const string Supplier = "supplier";

    /// <summary>An employee, identified by the user id.</summary>
    public const string Employee = "employee";

    /// <summary>The longest value.</summary>
    public const int MaxLength = 16;

    /// <summary>Gets every subject type.</summary>
    public static IReadOnlyList<string> All { get; } = [User, Customer, Supplier, Employee];
}
