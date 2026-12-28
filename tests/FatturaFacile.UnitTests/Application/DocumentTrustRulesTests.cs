// <copyright file="DocumentTrustRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The errors, the JSON columns and the small rules of the preservation archive.</summary>
public sealed class DocumentTrustRulesTests
{
    /// <summary>Each reason that blocks a disposal has its own code.</summary>
    [Fact]
    public void NotEligible_HasOneCodePerReason()
    {
        Assert.Equal("preservation_disposal_legal_hold", TrustErrors.NotEligible(DisposalBlocks.LegalHold).Code);
        Assert.Equal("preservation_disposal_proposal_open", TrustErrors.NotEligible(DisposalBlocks.ProposalOpen).Code);
        Assert.Equal("preservation_disposal_retention_running", TrustErrors.NotEligible(DisposalBlocks.RetentionRunning).Code);
        Assert.Equal("preservation_disposal_not_closed", TrustErrors.NotEligible(DisposalBlocks.NotClosed).Code);
        Assert.Equal("preservation_disposal_not_closed", TrustErrors.NotEligible("anything else").Code);
    }

    /// <summary>The other errors carry their code and their kind.</summary>
    [Fact]
    public void Errors_CarryTheirCodes()
    {
        Assert.Equal("preservation_forbidden", TrustErrors.Forbidden().Code);
        Assert.Equal("preservation_disposal_same_user", TrustErrors.SameUser().Code);
        Assert.IsType<EntityNotFoundException>(TrustErrors.PackageNotFound());
        Assert.Equal("preservation_package_not_found", TrustErrors.PackageNotFound().Code);
        Assert.Equal("preservation_proposal_not_found", TrustErrors.ProposalNotFound().Code);
        Assert.IsType<ConflictException>(TrustErrors.ProposalNotPending());
        Assert.Equal("preservation_proposal_not_pending", TrustErrors.ProposalNotPending().Code);
        Assert.Equal("preservation_proposal_not_approved", TrustErrors.ProposalNotApproved().Code);
    }

    /// <summary>The list of files survives a round trip and a damaged column reads as empty.</summary>
    [Fact]
    public void Files_RoundTrip()
    {
        var files = new List<DisposalFileDto> { new(1, "a.xml", new string('a', 64), 10), new(2, "b.xml", new string('b', 64), 20) };

        var json = PreservationJson.Write(files);

        Assert.Contains("\"file_name\":\"a.xml\"", json, StringComparison.Ordinal);
        Assert.Equal(files, PreservationJson.ReadFiles(json));
        Assert.Empty(PreservationJson.ReadFiles(null));
        Assert.Empty(PreservationJson.ReadFiles("  "));
        Assert.Empty(PreservationJson.ReadFiles("{not json"));
        Assert.Empty(PreservationJson.ReadFiles("null"));
    }

    /// <summary>A JSON object column is read, and a damaged or missing one reads as an empty object.</summary>
    [Fact]
    public void Objects_AreReadSafely()
    {
        Assert.Equal("A1", PreservationJson.ReadObject(/*lang=json,strict*/ "{\"number\":\"A1\"}").GetProperty("number").GetString());
        Assert.Empty(PreservationJson.ReadObject(null).EnumerateObject());
        Assert.Empty(PreservationJson.ReadObject(" ").EnumerateObject());
        Assert.Empty(PreservationJson.ReadObject("oops").EnumerateObject());
    }

    /// <summary>Notes are trimmed and a blank note is no note.</summary>
    [Fact]
    public void Notes_AreCleaned()
    {
        Assert.Null(TrustNoteRules.Clean(null));
        Assert.Null(TrustNoteRules.Clean("   "));
        Assert.Equal("Why", TrustNoteRules.Clean("  Why "));
    }

    /// <summary>An assessment without a reason is eligible.</summary>
    [Fact]
    public void Assessment_IsEligibleWithoutAReason()
    {
        var package = new PreservationPackage();

        Assert.True(new DisposalAssessment(package, new DateOnly(2020, 1, 1), BlockedReason: null).Eligible);
        Assert.False(new DisposalAssessment(package, new DateOnly(2020, 1, 1), DisposalBlocks.LegalHold).Eligible);
    }

    /// <summary>The catalogues list every value once.</summary>
    [Fact]
    public void Catalogues_ListEveryValue()
    {
        Assert.Equal(7, PreservationDocumentClasses.All.Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(["open", "closed", "disposed"], PreservationPackageStatuses.All);
        Assert.Equal(["pending", "approved", "rejected", "executed"], PreservationProposalStatuses.All);
    }
}
