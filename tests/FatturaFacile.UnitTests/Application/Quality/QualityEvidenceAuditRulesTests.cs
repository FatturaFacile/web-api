// <copyright file="QualityEvidenceAuditRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Quality.Audits;
using FatturaFacile.Application.Quality.Evidence;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Quality;

/// <summary>The upload rules of the evidence and the field rules of the audits.</summary>
public sealed class QualityEvidenceAuditRulesTests
{
    [Theory]
    [InlineData("a.JPG", "image/jpeg")]
    [InlineData("a.png", "image/png")]
    [InlineData("a.pdf", "application/pdf")]
    [InlineData("a.csv", "text/csv")]
    [InlineData("a.html", null)]
    [InlineData("noextension", null)]
    public void ContentType_FollowsTheExtension(string name, string? expected) =>
        Assert.Equal(expected, EvidenceFormats.MimeTypeOf(name));

    [Theory]
    [InlineData("image/jpeg", "\u0001", false)]
    [InlineData("image/webp", "RIFF0000WEBP", true)]
    [InlineData("image/webp", "RIFF", false)]
    [InlineData("application/pdf", "%PDF-1.4", true)]
    [InlineData("image/png", "text", false)]
    [InlineData("text/plain", "anything", true)]
    public void Signatures_AreChecked_ForInlineTypes(string mimeType, string content, bool expected) =>
        Assert.Equal(expected, EvidenceFormats.Matches(mimeType, Encoding.ASCII.GetBytes(content)));

    [Theory]
    [InlineData("C:\\temp\\photo.png", "photo.png")]
    [InlineData("../../etc/passwd", "passwd")]
    [InlineData("a\r\nb.txt", "ab.txt")]
    public void Names_LoseDirectoriesAndControlCharacters(string sent, string kept) =>
        Assert.Equal(kept, EvidenceFormats.SafeName(sent));

    [Fact]
    public void LongNames_KeepTheirEnd() =>
        Assert.Equal(250, EvidenceFormats.SafeName(new string('a', 300) + ".txt").Length);

    [Theory]
    [InlineData(0, "a.txt")]
    [InlineData(EvidenceFormats.MaxBytes + 1, "a.txt")]
    [InlineData(1, "a.exe")]
    public void Upload_RefusesEmptyLargeAndUnknownFiles(int length, string name)
    {
        var failures = new List<ValidationFailure>();

        EvidenceRules.Check(failures, new EvidenceFile(name, new byte[length]), caption: null);

        Assert.Equal("file", Assert.Single(failures).PropertyName);
    }

    [Fact]
    public void Upload_RequiresAFile()
    {
        var failures = new List<ValidationFailure>();

        EvidenceRules.Check(failures, file: null, new string('a', EvidenceRules.MaxCaption + 1));

        Assert.Equal(["caption", "file"], failures.Select(f => f.PropertyName));
    }

    [Fact]
    public void Checklist_IsBounded_AndRequiresTheRequirement()
    {
        var failures = new List<ValidationFailure>();
        var tooLong = new List<ValidationFailure>();

        AuditRules.CheckChecklist(failures, [new AuditChecklistLine(new string('a', 61), Requirement: null)]);
        AuditRules.CheckChecklist(tooLong, [.. Enumerable.Repeat(new AuditChecklistLine(Clause: null, "x"), AuditRules.MaxChecklist + 1)]);
        AuditRules.CheckChecklist(tooLong, checklist: null);

        Assert.Equal(["checklist.0.clause", "checklist.0.requirement"], failures.Select(f => f.PropertyName));
        Assert.Equal("checklist", Assert.Single(tooLong).PropertyName);
    }

    [Fact]
    public void NewAudits_NeedATitleAndADate_ChangesDoNot()
    {
        var creating = new List<ValidationFailure>();
        var changing = new List<ValidationFailure>();

        AuditRules.Check(creating, new CreateAuditCommand { AuditType = new Optional<string?>("x") }, creating: true);
        AuditRules.Check(changing, new UpdateAuditCommand(), creating: false);

        Assert.Equal(["title", "audit_type", "planned_date"], creating.Select(f => f.PropertyName));
        Assert.Empty(changing);
    }
}
