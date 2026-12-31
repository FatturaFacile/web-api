// <copyright file="SequenceNumberingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MultiBranch;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.Application.MultiBranch;

/// <summary>Tests of the patterns, the date rules and the jurisdiction rules of the sequences.</summary>
public sealed class SequenceNumberingTests
{
    /// <summary>The placeholders are replaced and the number is padded or appended.</summary>
    /// <param name="pattern">The pattern.</param>
    /// <param name="expected">The number.</param>
    [Theory]
    [InlineData("{{BranchCode}}/{{Year}}/{{Seq}}", "HQ/2027/007")]
    [InlineData("{{ActivityCode}}-", "A-007")]
    public void Render_ReplacesThePlaceholders(string pattern, string expected) =>
        Assert.Equal(expected, SequencePattern.Render(pattern, 2027, "HQ", "A", 7, 3));

    /// <summary>A pattern that cannot be rendered reports why, and gives nothing when tried.</summary>
    /// <param name="pattern">The pattern.</param>
    /// <param name="code">The code.</param>
    [Theory]
    [InlineData("{{Month}}", "pattern_token_unknown")]
    [InlineData("{{ActivityCode}}", "pattern_activity_missing")]
    public void Render_RefusesABrokenPattern(string pattern, string code)
    {
        var error = Assert.Throws<FieldRuleViolationException>(() => SequencePattern.Render(pattern, 2027, "HQ", activityCode: null, 1, 4));

        Assert.Equal(code, error.Code);
        Assert.Null(SequencePattern.TryRender(pattern, 2027, "HQ", activityCode: null, 1, 4));
        Assert.Null(SequencePattern.TryRender("X", 2027, "HQ", activityCode: null, 0, 4));
        Assert.Null(SequencePattern.TryRender("X", 2027, branchCode: null, activityCode: null, 1, 4));
    }

    /// <summary>The date must be in the fiscal year and, with the lock, not before the newest document.</summary>
    [Fact]
    public void Continuity_GuardsTheDate()
    {
        var last = new DateOnly(2027, 5, 1);

        ChronologicalContinuity.Ensure(strict: false, last, new DateOnly(2027, 4, 1), "1", 2027);
        ChronologicalContinuity.Ensure(strict: true, last, last, "1", 2027);
        Assert.Throws<ConflictException>(() => ChronologicalContinuity.Ensure(strict: true, last, new DateOnly(2027, 4, 1), "1", 2027));
        Assert.Throws<FieldRuleViolationException>(() => ChronologicalContinuity.Ensure(strict: true, lastIssued: null, new DateOnly(2026, 4, 1), "-", 2027));
    }

    /// <summary>The Italian rules on activities and SDI series report their codes.</summary>
    /// <param name="documentType">The document type.</param>
    /// <param name="series">The series.</param>
    /// <param name="withActivity">Whether the sequence names the activity of the branch.</param>
    /// <param name="activeActivity">Whether that activity is active.</param>
    /// <param name="expected">The code.</param>
    [Theory]
    [InlineData("SalesInvoice", "FT", true, true, null)]
    [InlineData("SalesInvoice", "FT", false, true, "art36_activity_required")]
    [InlineData("SalesInvoice", "FT", true, false, "art36_activity_inactive")]
    [InlineData("SalesInvoice", null, true, true, "sdi_series_required")]
    [InlineData("SalesInvoice", "F T", true, true, "sdi_series_invalid")]
    [InlineData("SalesInvoice", "taken", true, true, "sdi_series_duplicate")]
    [InlineData("PosReceipt", null, true, true, null)]
    public void Italian_ReportsTheBrokenRule(string documentType, string? series, bool withActivity, bool activeActivity, string? expected)
    {
        var activity = new SeparateVatActivityArt36 { IsActive = activeActivity };
        var branch = new Branch("B", "Branch", BranchType.RegisteredBranch) { SeparateVatActivityArt36Id = activity.Id };
        var sequence = new SectionalDocumentSequence
        {
            DocumentType = documentType,
            SdiSeriesCode = series,
            SeparateVatActivityArt36Id = withActivity ? activity.Id : null,
        };

        var issue = SequenceRules.Validate(swiss: false, sequence, branch, withActivity ? activity : null, ["TAKEN"]);

        Assert.Equal(expected, issue?.Code);
    }

    /// <summary>Swiss companies have neither activities nor internal transfers.</summary>
    [Fact]
    public void Swiss_RefusesArt36()
    {
        var branch = new Branch("B", "Branch", BranchType.RegisteredBranch);
        var plain = new SectionalDocumentSequence();
        var transfer = new SectionalDocumentSequence { DocumentType = SequenceDocumentTypes.InternalTransferInvoice };

        Assert.Null(SequenceRules.Validate(swiss: true, plain, branch, activity: null, []));
        Assert.Equal("internal_transfer_not_applicable_ch", SequenceRules.Validate(swiss: true, transfer, branch, activity: null, [])?.Code);
        Assert.Equal("art36_not_applicable_ch", SequenceRules.Validate(swiss: true, plain, branch, new SeparateVatActivityArt36(), [])?.Code);
        Assert.Equal("TD04", SequenceRules.DocumentTypeCode(SequenceDocumentTypes.CreditNote));
        Assert.Null(SequenceRules.DocumentTypeCode(SequenceDocumentTypes.PosReceipt));
    }
}
