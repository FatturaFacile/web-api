// <copyright file="MobileVersion.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Mobile.Bootstrap;

/// <summary>
/// Compares the dotted versions of the app (PHP "version_compare" for the plain numeric versions the stores use).
/// </summary>
public static class MobileVersion
{
    /// <summary>Determines whether a version is older than another one; missing parts count as zero and non-numeric parts as zero.</summary>
    /// <param name="version">The version of the app.</param>
    /// <param name="minimum">The oldest version accepted.</param>
    /// <returns><see langword="true"/> when <paramref name="version"/> is older than <paramref name="minimum"/>.</returns>
    public static bool IsOlder(string version, string minimum)
    {
        ArgumentNullException.ThrowIfNull(version);
        ArgumentNullException.ThrowIfNull(minimum);
        var left = Parts(version);
        var right = Parts(minimum);
        for (var i = 0; i < Math.Max(left.Length, right.Length); i++)
        {
            var a = i < left.Length ? left[i] : 0;
            var b = i < right.Length ? right[i] : 0;
            if (a != b)
            {
                return a < b;
            }
        }

        return false;
    }

    private static int[] Parts(string version) =>
        [.. version.Split('.', '-', '+').Select(part => int.TryParse(part, NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number : 0)];
}
