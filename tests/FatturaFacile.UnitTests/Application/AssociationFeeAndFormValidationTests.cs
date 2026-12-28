// <copyright file="AssociationFeeAndFormValidationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Associations.Enrolment;
using FatturaFacile.Application.Associations.EnrolmentForms;
using FatturaFacile.Application.Associations.FeeAssignments;
using FatturaFacile.Application.Associations.FivePerMille;
using FatturaFacile.Application.Associations.Payments;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Application;

/// <summary>Validation of enrolment forms, fees, reversals and the 5x1000 (T2-13).</summary>
public sealed class AssociationFeeAndFormValidationTests
{
    /// <summary>A form needs a title, a year and a type, and its fields are checked.</summary>
    [Fact]
    public void SaveEnrolmentForm_ChecksTheValues()
    {
        var validator = new SaveEnrolmentFormCommandValidator();
        var valid = new EnrolmentFormFields { Title = "Join", YearId = Guid.NewGuid(), MembershipTypeId = Guid.NewGuid() };
        Assert.True(validator.Validate(new SaveEnrolmentFormCommand(Id: null, valid)).IsValid);

        var wrong = new EnrolmentFormFields
        {
            ApprovalMode = "vote",
            OpensAt = new DateTime(2027, 1, 2, 0, 0, 0, DateTimeKind.Utc),
            ClosesAt = new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            Fields = [new EnrolmentFieldDefinition("a", "A", "text", Required: false, Options: null), new EnrolmentFieldDefinition("a", "B", "color", Required: false, Options: null)],
        };
        var names = validator.Validate(new SaveEnrolmentFormCommand(Id: null, wrong)).Errors.Select(e => e.PropertyName).ToHashSet(StringComparer.Ordinal);

        Assert.Superset(new HashSet<string>(["title", "year_id", "membership_type_id", "approval_mode", "closes_at", "fields"], StringComparer.Ordinal), names);
    }

    /// <summary>A download-only document needs a file of an accepted type.</summary>
    [Fact]
    public void AddFormDocument_ChecksTheFile()
    {
        var validator = new AddFormDocumentCommandValidator(Options.Create(new AssociationOptions { UploadMaxKilobytes = 1 }));
        var document = new AddFormDocumentCommand(Guid.NewGuid(), "Rules", "download_only", 0, FileName: null, Content: null);

        Assert.False(validator.Validate(document).IsValid);
        Assert.True(validator.Validate(document with { FileName = "rules.PDF", Content = new byte[10] }).IsValid);
        Assert.False(validator.Validate(document with { FileName = "rules.exe", Content = new byte[10] }).IsValid);
        Assert.False(validator.Validate(document with { FileName = "rules.pdf", Content = new byte[2000] }).IsValid);
    }

    /// <summary>A fee needs a member and a plan, and cannot end before it starts.</summary>
    [Fact]
    public void AssignFee_ChecksTheValues()
    {
        var validator = new AssignFeeCommandValidator();
        var command = new AssignFeeCommand(Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2027, 2, 1), new DateOnly(2027, 1, 1), CourseId: null, MembershipId: null, PayerContactId: null, ApplyFamilyDiscount: null);

        Assert.Contains(validator.Validate(command).Errors, e => string.Equals(e.PropertyName, "ends_on", StringComparison.Ordinal));
        Assert.True(validator.Validate(command with { EndsOn = null }).IsValid);
    }

    /// <summary>A reversal needs a reason and cannot be dated in the future; the 5x1000 needs a positive amount.</summary>
    [Fact]
    public void ReversalAndFivePerMille_CheckTheValues()
    {
        var reversal = new ReverseFeePaymentCommandValidator(TimeProvider.System);
        Assert.False(reversal.Validate(new ReverseFeePaymentCommand(Guid.NewGuid(), Reason: null, ReversedOn: null)).IsValid);
        Assert.False(reversal.Validate(new ReverseFeePaymentCommand(Guid.NewGuid(), "x", DateOnly.MaxValue)).IsValid);

        var allocation = new RecordFivePerMilleCommandValidator();
        var command = new RecordFivePerMilleCommand("2025", new DateOnly(2026, 1, 1), 10m, "bank", Notes: null);
        Assert.True(allocation.Validate(command).IsValid);
        Assert.False(allocation.Validate(command with { Amount = 0m, PaymentMethod = "card" }).IsValid);
    }
}
