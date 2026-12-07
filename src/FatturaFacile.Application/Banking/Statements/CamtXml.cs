// <copyright file="CamtXml.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Small helpers to read an ISO 20022 camt document without depending on its namespace version: the elements are found by their
/// local name. The document is loaded without DTD processing or external resolution.
/// </summary>
internal static class CamtXml
{
    /// <summary>
    /// The problem code of a document that is not a usable camt statement.
    /// </summary>
    public const string InvalidFileCode = "invalid_camt_file";

    /// <summary>
    /// Creates the exception of an unusable document.
    /// </summary>
    /// <returns>The exception (a 422 problem).</returns>
    public static BusinessRuleViolationException Invalid() =>
        new(InvalidFileCode, "The file is not a valid camt.053 or camt.054 statement.");

    /// <summary>
    /// Loads an XML text.
    /// </summary>
    /// <param name="xml">The text.</param>
    /// <returns>The document.</returns>
    /// <exception cref="BusinessRuleViolationException">The text is not well-formed XML.</exception>
    public static XDocument Load(string xml)
    {
        using var text = new StringReader(xml);
        var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
        using var reader = XmlReader.Create(text, settings);
        try
        {
            return XDocument.Load(reader);
        }
        catch (XmlException)
        {
            throw Invalid();
        }
    }

    /// <summary>
    /// Follows a path of local names from an element.
    /// </summary>
    /// <param name="parent">The element to start from.</param>
    /// <param name="path">The local names of the children to follow.</param>
    /// <returns>Every element at the end of the path.</returns>
    public static List<XElement> Children(XElement parent, params string[] path)
    {
        IEnumerable<XElement> current = [parent];
        foreach (var name in path)
        {
            current = current.SelectMany(e => e.Elements().Where(c => string.Equals(c.Name.LocalName, name, StringComparison.Ordinal)));
        }

        return [.. current];
    }

    /// <summary>
    /// Finds the first element at the end of a path.
    /// </summary>
    /// <param name="parent">The element to start from, or <see langword="null"/>.</param>
    /// <param name="path">The local names of the children to follow.</param>
    /// <returns>The element, or <see langword="null"/>.</returns>
    public static XElement? First(XElement? parent, params string[] path) =>
        parent is null ? null : Children(parent, path).FirstOrDefault();

    /// <summary>
    /// Reads the trimmed text at the end of a path.
    /// </summary>
    /// <param name="parent">The element to start from, or <see langword="null"/>.</param>
    /// <param name="path">The local names of the children to follow.</param>
    /// <returns>The text, or <see langword="null"/> when it is missing or empty.</returns>
    public static string? Text(XElement? parent, params string[] path)
    {
        var value = First(parent, path)?.Value.Trim();
        return string.IsNullOrEmpty(value) ? null : value;
    }

    /// <summary>
    /// Reads a decimal number.
    /// </summary>
    /// <param name="element">The element, or <see langword="null"/>.</param>
    /// <returns>The number, or zero when it is missing or malformed.</returns>
    public static decimal Number(XElement? element) =>
        decimal.TryParse(element?.Value, NumberStyles.Number, CultureInfo.InvariantCulture, out var value) ? value : 0m;

    /// <summary>
    /// Rounds an amount to two decimals.
    /// </summary>
    /// <param name="value">The amount.</param>
    /// <returns>The rounded amount.</returns>
    public static decimal Cents(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Cuts a text to a length.
    /// </summary>
    /// <param name="value">The text, or <see langword="null"/>.</param>
    /// <param name="length">The maximum length.</param>
    /// <returns>The text, cut when it is longer.</returns>
    public static string? Truncate(string? value, int length) =>
        value is null || value.Length <= length ? value : value[..length];

    /// <summary>
    /// Reads the date at the start of an ISO 8601 text.
    /// </summary>
    /// <param name="value">The text ("2026-03-10" or "2026-03-10T08:00:00").</param>
    /// <returns>The date, or <see langword="null"/> when the text does not start with one.</returns>
    public static DateOnly? ParseDate(string? value) =>
        DateOnly.TryParseExact(Truncate(value, 10), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null;

    /// <summary>
    /// Hashes parts of a movement with SHA-256.
    /// </summary>
    /// <param name="parts">The parts; a missing part counts as an empty text.</param>
    /// <returns>The lower-case hexadecimal hash (64 characters).</returns>
    public static string Hash(params string?[] parts) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join('|', parts.Select(part => part ?? string.Empty)))));
}
