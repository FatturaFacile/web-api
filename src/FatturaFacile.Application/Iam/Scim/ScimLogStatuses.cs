// <copyright file="ScimLogStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// The vocabulary of the SCIM provisioning log.
/// </summary>
public static class ScimLogStatuses
{
    /// <summary>
    /// The operation succeeded.
    /// </summary>
    public const string Success = "success";

    /// <summary>
    /// The operation failed.
    /// </summary>
    public const string Failure = "failure";

    /// <summary>
    /// The resource kind of a user.
    /// </summary>
    public const string UserResource = "user";

    /// <summary>
    /// The resource kind of a group.
    /// </summary>
    public const string GroupResource = "group";

    /// <summary>
    /// Gets the accepted resource kinds.
    /// </summary>
    public static IReadOnlyList<string> Resources { get; } = [UserResource, GroupResource];

    /// <summary>
    /// Gets the accepted operations.
    /// </summary>
    public static IReadOnlyList<string> Operations { get; } = ["create", "replace", "patch", "delete"];
}
