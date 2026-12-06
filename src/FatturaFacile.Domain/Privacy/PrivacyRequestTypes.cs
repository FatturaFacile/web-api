// <copyright file="PrivacyRequestTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// The types of a data subject request.
/// </summary>
public static class PrivacyRequestTypes
{
    /// <summary>
    /// Right of access.
    /// </summary>
    public const string Access = "access";

    /// <summary>
    /// Right to data portability.
    /// </summary>
    public const string Portability = "portability";

    /// <summary>
    /// Right to rectification.
    /// </summary>
    public const string Rectification = "rectification";

    /// <summary>
    /// Right to erasure.
    /// </summary>
    public const string Erasure = "erasure";

    /// <summary>
    /// Right to restriction of processing.
    /// </summary>
    public const string Restriction = "restriction";

    /// <summary>
    /// Right to object.
    /// </summary>
    public const string Objection = "objection";

    /// <summary>
    /// Gets every type.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Access, Portability, Rectification, Erasure, Restriction, Objection];

    /// <summary>
    /// Determines whether a request of the type produces an export of the data.
    /// </summary>
    /// <param name="type">The request type.</param>
    /// <returns><see langword="true"/> for access and portability requests.</returns>
    public static bool ProducesExport(string type) =>
        string.Equals(type, Access, StringComparison.Ordinal) || string.Equals(type, Portability, StringComparison.Ordinal);
}
