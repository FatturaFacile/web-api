// <copyright file="SubmitRequisitionCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class SubmitRequisitionCommandValidatorTests
{
    [Theory]
    [InlineData(null, true)]
    [InlineData("web", true)]
    [InlineData("mobile", true)]
    [InlineData("email_one_click", false)]
    [InlineData("WEB", false)]
    public void Validate_TheChannelIsWebOrMobile(string? channel, bool valid)
    {
        var result = new SubmitRequisitionCommandValidator().Validate(new SubmitRequisitionCommand(Guid.NewGuid(), channel));

        Assert.Equal(valid, result.IsValid);
        Assert.All(result.Errors, error => Assert.Equal("channel", error.PropertyName));
    }
}
