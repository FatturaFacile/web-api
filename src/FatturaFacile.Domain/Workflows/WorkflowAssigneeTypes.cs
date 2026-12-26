// <copyright file="WorkflowAssigneeTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Workflows;

/// <summary>Who an approval node is assigned to.</summary>
public static class WorkflowAssigneeTypes
{
    /// <summary>One user.</summary>
    public const string DirectUser = "direct_user";

    /// <summary>The members with a role.</summary>
    public const string Role = "role";

    /// <summary>The manager of the requester.</summary>
    public const string ReportingManager = "reporting_manager";

    /// <summary>The approval matrix decides.</summary>
    public const string MatrixLookup = "matrix_lookup";

    /// <summary>The approval matrix decides, level by level.</summary>
    public const string MatrixSequential = "matrix_sequential";

    /// <summary>Several users deciding in parallel.</summary>
    public const string UserList = "user_list";

    /// <summary>Several users deciding one after the other.</summary>
    public const string UserListSequential = "user_list_sequential";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [DirectUser, Role, ReportingManager, MatrixLookup, MatrixSequential, UserList, UserListSequential];
}
