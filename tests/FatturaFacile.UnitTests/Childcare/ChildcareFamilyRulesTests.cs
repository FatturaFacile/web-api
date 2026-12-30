// <copyright file="ChildcareFamilyRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Childcare;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.UnitTests.Childcare;

/// <summary>Validation and errors of the childcare family portal.</summary>
public sealed class ChildcareFamilyRulesTests
{
    /// <summary>The month and the date of a family request have a fixed format.</summary>
    /// <param name="month">The month.</param>
    /// <param name="valid">Whether it is accepted.</param>
    [Theory]
    [InlineData("2026-03", true)]
    [InlineData("2026-13", false)]
    [InlineData(null, false)]
    public void Attendance_Month(string? month, bool valid)
    {
        var result = new GetChildcareFamilyAttendanceQueryValidator().Validate(new GetChildcareFamilyAttendanceQuery("t", Guid.NewGuid(), month));

        Assert.Equal(valid, result.IsValid);
    }

    /// <summary>The daily report needs a calendar date.</summary>
    /// <param name="date">The date.</param>
    /// <param name="valid">Whether it is accepted.</param>
    [Theory]
    [InlineData("2026-03-02", true)]
    [InlineData("2026-02-30", false)]
    [InlineData(null, false)]
    public void DailyReport_Date(string? date, bool valid)
    {
        var result = new GetChildcareFamilyDailyReportQueryValidator().Validate(new GetChildcareFamilyDailyReportQuery("t", Guid.NewGuid(), date));

        Assert.Equal(valid, result.IsValid);
    }

    /// <summary>A signature needs a name of at least three characters and the acceptance.</summary>
    /// <param name="name">The name.</param>
    /// <param name="accept">The acceptance.</param>
    /// <param name="valid">Whether it is accepted.</param>
    [Theory]
    [InlineData("Anna Rossi", true, true)]
    [InlineData("An", true, false)]
    [InlineData("Anna Rossi", false, false)]
    [InlineData("Anna Rossi", null, false)]
    public void Sign_NameAndAcceptance(string name, bool? accept, bool valid)
    {
        var result = new SignChildcareFamilyDocumentCommandValidator().Validate(new SignChildcareFamilyDocumentCommand(name, accept));

        Assert.Equal(valid, result.IsValid);
    }

    /// <summary>A message needs a child and a text.</summary>
    [Fact]
    public void Message_RequiresChildAndBody()
    {
        var validator = new SendChildcareFamilyMessageCommandValidator();

        Assert.True(validator.Validate(new SendChildcareFamilyMessageCommand(Guid.NewGuid(), "Hi")).IsValid);
        Assert.False(validator.Validate(new SendChildcareFamilyMessageCommand(ChildId: null, "Hi")).IsValid);
        Assert.False(validator.Validate(new SendChildcareFamilyMessageCommand(Guid.NewGuid(), new string('x', 5001))).IsValid);
    }

    /// <summary>The token errors carry their own codes.</summary>
    [Fact]
    public void TokenErrors_HaveCodes()
    {
        Assert.IsType<UnauthenticatedException>(ChildcareErrors.FamilyTokenRequired());
        Assert.Equal("childcare.family_token_invalid", ChildcareErrors.FamilyTokenInvalid().Code);
    }
}
