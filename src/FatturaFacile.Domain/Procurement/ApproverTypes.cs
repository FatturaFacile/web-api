// <copyright file="ApproverTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The kinds of approver a tier of an approval matrix names (Laravel "in:role,user").
/// </summary>
public static class ApproverTypes
{
    /// <summary>
    /// A tenant role: every member holding it can approve.
    /// </summary>
    public const string Role = "role";

    /// <summary>
    /// One user, named by identifier; the user has to be a member of the tenant.
    /// </summary>
    public const string User = "user";

    /// <summary>
    /// Determines whether an approver type is known (case-sensitive).
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> for "role" and "user".</returns>
    public static bool IsValid(string? type) =>
        string.Equals(type, Role, StringComparison.Ordinal) || string.Equals(type, User, StringComparison.Ordinal);
}
