// <copyright file="DecideRequisitionCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class DecideRequisitionCommandValidatorTests
{
    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("no", false)]
    [InlineData("nah", true)]
    public void Validate_AV1RejectionNeedsACommentOfThreeCharacters(string? comment, bool valid) =>
        Assert.Equal(valid, Validate(new DecideRequisitionCommand(Guid.NewGuid(), Approve: false, comment)).IsValid);

    [Fact]
    public void Validate_ALegacyRejectionNeedsNoComment() =>
        Assert.True(Validate(new DecideRequisitionCommand(Guid.NewGuid(), Approve: false, Comment: null, Legacy: true)).IsValid);

    [Fact]
    public void Validate_AnApprovalNeedsNoComment() =>
        Assert.True(Validate(new DecideRequisitionCommand(Guid.NewGuid(), Approve: true)).IsValid);

    [Theory]
    [InlineData(2000, true)]
    [InlineData(2001, false)]
    public void Validate_TheCommentHasALengthLimit(int length, bool valid) =>
        Assert.Equal(valid, Validate(new DecideRequisitionCommand(Guid.NewGuid(), Approve: true, new string('c', length))).IsValid);

    [Theory]
    [InlineData(null, true)]
    [InlineData("web", true)]
    [InlineData("mobile", true)]
    [InlineData("email_one_click", false)]
    public void Validate_TheChannelIsWebOrMobile(string? channel, bool valid) =>
        Assert.Equal(valid, Validate(new DecideRequisitionCommand(Guid.NewGuid(), Approve: true, Channel: channel)).IsValid);

    private static FluentValidation.Results.ValidationResult Validate(DecideRequisitionCommand command) =>
        new DecideRequisitionCommandValidator().Validate(command);
}
