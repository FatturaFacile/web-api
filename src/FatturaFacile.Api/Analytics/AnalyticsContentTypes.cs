// <copyright file="AnalyticsContentTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Analytics;

/// <summary>The content types of the exports.</summary>
public static class AnalyticsContentTypes
{
    /// <summary>The content type of a file.</summary>
    /// <param name="fileName">The file name.</param>
    /// <returns>The content type.</returns>
    public static string Of(string fileName) => Path.GetExtension(fileName) switch
    {
        ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        ".pdf" => "application/pdf",
        ".json" => "application/json",
        _ => "text/csv; charset=UTF-8",
    };
}
