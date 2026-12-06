// <copyright file="OneClickRequisitionActionCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class OneClickRequisitionActionCommandHandlerTests
{
    [Theory]
    [InlineData("approve")]
    [InlineData("reject")]
    public async Task Handle_EveryTokenIsRefusedBecauseNoneIsIssued(string action)
    {
        var command = new OneClickRequisitionActionCommand(new string('t', 40), action, "Reason");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => new OneClickRequisitionActionCommandHandler().Handle(command, CancellationToken.None));

        Assert.Equal("token", Assert.Single(error.Errors).Key);
        Assert.Equal(OneClickRequisitionActionCommandHandler.InvalidTokenMessage, Assert.Single(error.Errors["token"]));
    }

    [Fact]
    public async Task Handle_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => new OneClickRequisitionActionCommandHandler().Handle(null!, CancellationToken.None));
}
