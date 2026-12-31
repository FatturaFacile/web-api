// <copyright file="InlDocumentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml.Linq;
using FatturaFacile.Application.WithholdingRecipients;
using FatturaFacile.Domain.WithholdingRecipients;

namespace FatturaFacile.UnitTests.WithholdingRecipients;

/// <summary>Tests of the INL communication content, the text wrapping and the month and file validators.</summary>
public sealed class InlDocumentTests
{
    /// <summary>The XML holds the payload with PascalCase names and drops characters XML cannot hold.</summary>
    [Fact]
    public void Xml_HoldsThePayload()
    {
        var notification = new OccasionalInlNotification { ActivityDescription = "A\u0001 & B", WorkStartDate = new DateOnly(2026, 6, 1), EstimatedCompensation = 5m };

        var payload = InlDocument.Payload(company: null, new RecipientProfile { DisplayName = "Anna" }, notification);
        var xml = XDocument.Parse(InlDocument.Xml(payload)).Root!;

        Assert.Equal("ComunicazioneLavoroAutonomoOccasionale", xml.Name.LocalName);
        Assert.Equal("Anna", xml.Element("Prestatore")!.Element("Nominativo")!.Value);
        Assert.Equal("A & B", xml.Element("Prestazione")!.Element("Descrizione")!.Value);
        Assert.Equal("5.00", xml.Element("Prestazione")!.Element("CompensoPresunto")!.Value);
    }

    /// <summary>Long text is broken into lines, words longer than a line included.</summary>
    [Fact]
    public void Wrap_BreaksLongText()
    {
        var lines = InlPdfRenderer.Wrap(string.Join(' ', Enumerable.Repeat("word", 40)) + " " + new string('x', 200)).ToList();

        Assert.All(lines, line => Assert.True(line.Length <= 85));
        Assert.True(lines.Count > 3);
    }

    /// <summary>The validators of the flows, the annual records and the download refuse wrong input.</summary>
    [Fact]
    public void Validators_RefuseWrongInput()
    {
        Assert.False(new GetRecipientF24FlowQueryValidator().Validate(new GetRecipientF24FlowQuery(null)).IsValid);
        Assert.False(new ExportRecipientF24FlowQueryValidator().Validate(new ExportRecipientF24FlowQuery("06-2026")).IsValid);
        Assert.True(new ExportUniEmensFlowQueryValidator().Validate(new ExportUniEmensFlowQuery("2026-06")).IsValid);
        Assert.False(new ListCuRecordsQueryValidator().Validate(new ListCuRecordsQuery(1999)).IsValid);
        Assert.False(new ExportCuRecordsQueryValidator().Validate(new ExportCuRecordsQuery(null)).IsValid);
        Assert.False(new GenerateCuRecordsCommandValidator().Validate(new GenerateCuRecordsCommand(null, null)).IsValid);
        Assert.False(new DownloadInlNotificationQueryValidator().Validate(new DownloadInlNotificationQuery(Guid.Empty, "doc")).IsValid);
        Assert.False(new MarkInlNotificationSentCommandValidator().Validate(new MarkInlNotificationSentCommand(Guid.Empty, new string('p', 121), null)).IsValid);
        Assert.False(new GenerateInlNotificationCommandValidator().Validate(new GenerateInlNotificationCommand()).IsValid);
    }
}
