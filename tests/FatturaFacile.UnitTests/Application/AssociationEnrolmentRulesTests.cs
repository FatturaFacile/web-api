// <copyright file="AssociationEnrolmentRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.AccessAdmin;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Associations.Enrolment;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.UnitTests.Application;

/// <summary>Tests of the pure rules of enrolment, fees and readers (T2-8).</summary>
public sealed class AssociationEnrolmentRulesTests
{
    /// <summary>The cents that do not divide go to the last instalment.</summary>
    [Fact]
    public void Split_GivesRemainderToTheLastPart() =>
        Assert.Equal([33.33m, 33.33m, 33.34m], AssociationFeeAssigner.Split(100m, 3));

    /// <summary>Only the calendar frequencies have a length.</summary>
    [Fact]
    public void MonthsOf_KnowsTheCalendarFrequencies()
    {
        Assert.Equal(3, AssociationFeeAssigner.MonthsOf("quarterly"));
        Assert.Null(AssociationFeeAssigner.MonthsOf("per_attendance"));
    }

    /// <summary>The blind index ignores case and depends on the company.</summary>
    [Fact]
    public void BlindIndex_IsTenantBound()
    {
        var tenant = Guid.NewGuid();
        Assert.Equal(AssociationBlindIndex.TaxCode(" abc ", tenant, "secret"), AssociationBlindIndex.TaxCode("ABC", tenant, "secret"));
        Assert.NotEqual(AssociationBlindIndex.TaxCode("ABC", tenant, "secret"), AssociationBlindIndex.TaxCode("ABC", Guid.NewGuid(), "secret"));
    }

    /// <summary>The window of a form and its publication decide whether it is open.</summary>
    [Fact]
    public void IsOpen_FollowsTheWindow()
    {
        var now = new DateTime(2026, 6, 1, 12, 0, 0, DateTimeKind.Utc);
        Assert.True(EnrolmentFormRules.IsOpen(new AssociationEnrolmentForm { IsActive = true }, now));
        Assert.False(EnrolmentFormRules.IsOpen(new AssociationEnrolmentForm { IsActive = false }, now));
        Assert.False(EnrolmentFormRules.IsOpen(new AssociationEnrolmentForm { IsActive = true, OpensAt = now.AddDays(1) }, now));
        Assert.False(EnrolmentFormRules.IsOpen(new AssociationEnrolmentForm { IsActive = true, ClosesAt = now }, now));
    }

    /// <summary>Extra fields and files are checked against the form.</summary>
    [Fact]
    public void Check_ReportsEveryBrokenFieldAndFile()
    {
        var required = new AssociationEnrolmentFormDocument { Mode = AssociationEnrolmentFormDocument.RequiredMode };
        var optional = new AssociationEnrolmentFormDocument { Mode = AssociationEnrolmentFormDocument.OptionalMode };
        EnrolmentFieldDefinition[] fields =
        [
            new("n", Label: null, "number", Required: false, Options: null),
            new("d", Label: null, "date", Required: false, Options: null),
            new("b", Label: null, "boolean", Required: false, Options: null),
            new("s", Label: null, "select", Required: true, Options: ["S"]),
        ];
        var command = new SubmitEnrolmentCommand(
            "token",
            new EnrolmentPerson(null, null, null, null, null, null, null, null, PrivacyAccepted: false, null, null, null, null, null, null),
            new Dictionary<string, string>(StringComparer.Ordinal) { ["n"] = "x", ["d"] = "x", ["b"] = "x" },
            [new EnrolmentUploadInput(optional.Id, "a.txt", "plain"u8.ToArray())],
            IpAddress: null);

        var failures = EnrolmentSubmissionCheck.Check(command, fields, [required, optional], maxKilobytes: 1);

        Assert.Equal(6, failures.Count);
        Assert.Equal("png", EnrolmentSubmissionCheck.Recognise([0x89, 0x50, 0x4E, 0x47])?.Extension);
        Assert.Equal("jpg", EnrolmentSubmissionCheck.Recognise([0xFF, 0xD8, 0xFF])?.Extension);
    }

    /// <summary>A reader needs an area, a name and a known direction.</summary>
    [Fact]
    public void RegisterDevice_Validates()
    {
        var validator = new RegisterAccessDeviceCommandValidator();
        Assert.True(validator.Validate(new RegisterAccessDeviceCommand(Guid.NewGuid(), "Gate", Direction: null)).IsValid);
        Assert.Equal(3, validator.Validate(new RegisterAccessDeviceCommand(Guid.Empty, string.Empty, "up")).Errors.Count);
    }
}
