// <copyright file="DmsApproverTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DocumentManagement;

/// <summary>Who decides a step of an approval template.</summary>
public static class DmsApproverTypes
{
    /// <summary>One named member of the company.</summary>
    public const string User = "user";

    /// <summary>Any member holding a role.</summary>
    public const string Role = "role";

    /// <summary>Gets every approver type.</summary>
    public static IReadOnlyList<string> All { get; } = [User, Role];
}
