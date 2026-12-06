// <copyright file="OneClickRequisitionActionCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class OneClickRequisitionActionCommandValidatorTests
{
    private static readonly string Token = new('t', 40);

    [Theory]
    [InlineData("approve", null)]
    [InlineData("approve", "Looks fine")]
    [InlineData("reject", "Too expensive")]
    public void Validate_AValidActionPasses(string action, string? comment) =>
        Assert.True(Validate(new OneClickRequisitionActionCommand(Token, action, comment)).IsValid);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("short-token")]
    public void Validate_TheTokenNeedsTwentyCharacters(string? token) =>
        Assert.Contains("token", Validate(new OneClickRequisitionActionCommand(token, "approve")).Errors.Select(e => e.PropertyName));

    [Fact]
    public void Validate_TheTokenHasALengthLimit()
    {
        Assert.True(Validate(new OneClickRequisitionActionCommand(new string('t', 4096), "approve")).IsValid);
        Assert.False(Validate(new OneClickRequisitionActionCommand(new string('t', 4097), "approve")).IsValid);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("accept")]
    [InlineData("APPROVE")]
    public void Validate_TheActionIsApproveOrReject(string? action) =>
        Assert.Contains("action", Validate(new OneClickRequisitionActionCommand(Token, action)).Errors.Select(e => e.PropertyName));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Validate_ARejectionNeedsAComment(string? comment) =>
        Assert.Contains("comment", Validate(new OneClickRequisitionActionCommand(Token, "reject", comment)).Errors.Select(e => e.PropertyName));

    [Theory]
    [InlineData("ab", false)]
    [InlineData("abc", true)]
    [InlineData(2000, true)]
    [InlineData(2001, false)]
    public void Validate_ACommentHasThreeToTwoThousandCharacters(object comment, bool valid)
    {
        var text = comment is int length ? new string('c', length) : (string)comment;

        Assert.Equal(valid, Validate(new OneClickRequisitionActionCommand(Token, "approve", text)).IsValid);
    }

    private static FluentValidation.Results.ValidationResult Validate(OneClickRequisitionActionCommand command) =>
        new OneClickRequisitionActionCommandValidator().Validate(command);
}
