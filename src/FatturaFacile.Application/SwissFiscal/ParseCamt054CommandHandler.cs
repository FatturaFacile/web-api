// <copyright file="ParseCamt054CommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml;
using System.Xml.Linq;
using FatturaFacile.Domain.Banking;
using MediatR;

namespace FatturaFacile.Application.SwissFiscal;

/// <summary>
/// Handles <see cref="ParseCamt054Command"/>. Namespaces are ignored, so every camt.054 version of the Swiss banks is read.
/// Document type definitions are refused.
/// </summary>
public sealed class ParseCamt054CommandHandler : IRequestHandler<ParseCamt054Command, IReadOnlyList<Camt054EntryDto>>
{
    /// <summary>The message of a file that is not a camt.054 document.</summary>
    public const string NotCamtMessage = "The file is not a camt.054 document.";

    /// <inheritdoc />
    public Task<IReadOnlyList<Camt054EntryDto>> Handle(ParseCamt054Command request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var root = Load(request.Xml ?? string.Empty);
        List<Camt054EntryDto> entries = [];
        foreach (var entry in root.DescendantsAndSelf().Where(e => Is(e, "Ntry")))
        {
            if (Child(entry, "Amt") is { } amount)
            {
                entries.Add(Read(entry, amount));
            }
        }

        return Task.FromResult<IReadOnlyList<Camt054EntryDto>>(entries);
    }

    private static XElement Load(string xml)
    {
        using var text = new StringReader(xml);
        using var reader = XmlReader.Create(text, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
        try
        {
            var root = XDocument.Load(reader).Root;
            return root is not null && Is(root, "Document") ? root : throw SwissFiscalErrors.Violation(NotCamtMessage);
        }
        catch (XmlException)
        {
            throw SwissFiscalErrors.Violation(NotCamtMessage);
        }
    }

    private static Camt054EntryDto Read(XElement entry, XElement amount)
    {
        var reference = Text(entry.Descendants().Where(e => Is(e, "CdtrRefInf")).Select(e => Child(e, "Ref")).FirstOrDefault(e => e is not null));
        var debtor = entry.Descendants()
            .Where(e => Is(e, "RltdPties"))
            .SelectMany(e => e.Elements().Where(child => Is(child, "Dbtr")))
            .SelectMany(e => e.Descendants())
            .FirstOrDefault(e => Is(e, "Nm"));
        return new Camt054EntryDto(
            reference,
            reference is not null && (QrBillChecks.IsValidQrReference(reference) || QrBillChecks.IsValidCreditorReference(reference)),
            amount.Value.Trim(),
            amount.Attribute("Ccy")?.Value ?? string.Empty,
            string.Equals(Text(Child(entry, "CdtDbtInd")), "CRDT", StringComparison.Ordinal),
            Text(Child(Child(entry, "BookgDt"), "Dt")),
            Text(Child(Child(entry, "ValDt"), "Dt")),
            Text(debtor));
    }

    private static bool Is(XElement element, string name) => string.Equals(element.Name.LocalName, name, StringComparison.Ordinal);

    private static XElement? Child(XElement? parent, string name) => parent?.Elements().FirstOrDefault(e => Is(e, name));

    private static string? Text(XElement? element)
    {
        var value = element?.Value.Trim();
        return string.IsNullOrEmpty(value) ? null : value;
    }
}
