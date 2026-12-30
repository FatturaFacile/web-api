// <copyright file="DaticertParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Xml;
using System.Xml.Linq;

namespace FatturaFacile.Domain.CertifiedMail;

/// <summary>
/// Reads the daticert.xml of the PEC provider (DM 2 November 2005). DTDs and external entities are never loaded.
/// </summary>
public static class DaticertParser
{
    /// <summary>Parses the file.</summary>
    /// <param name="xml">The XML text.</param>
    /// <returns>The content, or null when it is not a daticert.</returns>
    public static ParsedDaticert? Parse(string? xml)
    {
        if (string.IsNullOrWhiteSpace(xml))
        {
            return null;
        }

        XElement root;
        try
        {
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Ignore, XmlResolver = null };
            using var text = new StringReader(xml.TrimStart('\uFEFF', ' ', '\r', '\n', '\t'));
            using var reader = XmlReader.Create(text, settings);
            root = XElement.Load(reader);
        }
        catch (XmlException)
        {
            return null;
        }

        if (!string.Equals(root.Name.LocalName, "postacert", StringComparison.Ordinal))
        {
            return null;
        }

        var head = Child(root, "intestazione");
        var data = Child(root, "dati");
        var date = Child(data, "data");
        var error = (string?)root.Attribute("errore");
        return new ParsedDaticert(
            (string?)root.Attribute("tipo") ?? string.Empty,
            string.IsNullOrEmpty(error) ? "nessuno" : error,
            Text(data, "identificativo"),
            Text(data, "msgid"),
            Text(data, "gestore-emittente"),
            LegalDate(Text(date, "giorno"), Text(date, "ora"), (string?)date?.Attribute("zona")),
            Text(head, "oggetto"),
            Text(head, "mittente"),
            head?.Elements().Where(e => string.Equals(e.Name.LocalName, "destinatari", StringComparison.Ordinal)).Select(e => e.Value.Trim()).Where(v => v.Length > 0).ToList() ?? [],
            (string?)Child(data, "ricevuta")?.Attribute("tipo"),
            Text(data, "consegna"));
    }

    private static XElement? Child(XElement? parent, string name) => parent?.Elements().FirstOrDefault(e => string.Equals(e.Name.LocalName, name, StringComparison.Ordinal));

    private static string? Text(XElement? parent, string name)
    {
        var value = Child(parent, name)?.Value.Trim();
        return string.IsNullOrEmpty(value) ? null : value;
    }

    private static DateTime? LegalDate(string? day, string? time, string? zone)
    {
        if (day is null
            || !DateTime.TryParseExact($"{day} {time ?? "00:00:00"}", "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var local))
        {
            return null;
        }

        var offset = TimeSpan.Zero;
        var trimmed = zone?.Trim().Replace(":", string.Empty, StringComparison.Ordinal);
        if (trimmed is ['+' or '-', _, _, _, _]
            && TimeSpan.TryParseExact(trimmed[1..], "hhmm", CultureInfo.InvariantCulture, out var shift))
        {
            offset = trimmed[0] == '-' ? -shift : shift;
        }

        return DateTime.SpecifyKind(local - offset, DateTimeKind.Utc);
    }
}
