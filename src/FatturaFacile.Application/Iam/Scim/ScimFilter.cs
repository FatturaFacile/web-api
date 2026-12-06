// <copyright file="ScimFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Parses the only filter shape supported by the provisioning endpoints: attribute eq "value".
/// </summary>
public static partial class ScimFilter
{
    /// <summary>
    /// The error code of an unsupported filter.
    /// </summary>
    public const string InvalidCode = "scim_invalid_filter";

    [GeneratedRegex("^(?<attr>[A-Za-z][A-Za-z0-9_.]*)\\s+eq\\s+\"(?<value>[^\"]*)\"$", RegexOptions.IgnoreCase, matchTimeoutMilliseconds: 250)]
    private static partial Regex EqualsExpression { get; }

    /// <summary>
    /// Parses a filter and returns the compared value when its attribute is one of the allowed ones.
    /// </summary>
    /// <param name="filter">The filter, or empty for none.</param>
    /// <param name="allowedAttributes">The attributes that can be compared (case-insensitive).</param>
    /// <returns>The value, or <see langword="null"/> when there is no filter.</returns>
    /// <exception cref="BadRequestException">The filter is not supported.</exception>
    public static string? ParseEquals(string? filter, params string[] allowedAttributes)
    {
        ArgumentNullException.ThrowIfNull(allowedAttributes);
        if (string.IsNullOrWhiteSpace(filter))
        {
            return null;
        }

        var match = EqualsExpression.Match(filter.Trim());
        return match.Success && allowedAttributes.Contains(match.Groups["attr"].Value, StringComparer.OrdinalIgnoreCase)
            ? match.Groups["value"].Value
            : throw new BadRequestException(InvalidCode, "The filter is not supported. Use: attribute eq \"value\".");
    }
}
