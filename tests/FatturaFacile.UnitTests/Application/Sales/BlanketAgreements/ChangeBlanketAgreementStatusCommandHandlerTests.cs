// <copyright file="ChangeBlanketAgreementStatusCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.BlanketAgreements;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.BlanketAgreements;

public sealed class ChangeBlanketAgreementStatusCommandHandlerTests
{
    private readonly BlanketAgreementHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.StatusHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Activate_AMissingAgreement_IsNotFound() =>
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.StatusHandler().Handle(new ChangeBlanketAgreementStatusCommand(Guid.NewGuid(), "active"), CancellationToken.None));

    [Fact]
    public async Task Activate_ADraft_StampsTheActivationAndAssemblesTheAgreement()
    {
        var contact = _harness.Sales.AddContact("Acme");
        var agreement = _harness.AddAgreement(contact: contact.Id);
        var line = _harness.AddLine(agreement);

        var dto = await _harness.StatusHandler().Handle(new ChangeBlanketAgreementStatusCommand(agreement.Id, "active"), CancellationToken.None);

        Assert.Equal(("active", SalesFixtures.Now, null, "Acme"), (dto.Status, dto.ActivatedAt, dto.ClosedAt, dto.CustomerName));
        Assert.Equal("active", agreement.Status);
        Assert.Equal(line.Id, Assert.Single(dto.Lines!).Id);
        _harness.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Activate_ASuspendedAgreement_ResumesIt()
    {
        var agreement = _harness.AddAgreement(status: "suspended");

        var dto = await _harness.StatusHandler().Handle(new ChangeBlanketAgreementStatusCommand(agreement.Id, "active"), CancellationToken.None);

        Assert.Equal("active", dto.Status);
    }

    [Fact]
    public async Task Suspend_AnActiveAgreement_SuspendsIt()
    {
        var agreement = _harness.AddAgreement(status: "active");

        var dto = await _harness.StatusHandler().Handle(new ChangeBlanketAgreementStatusCommand(agreement.Id, "suspended"), CancellationToken.None);

        Assert.Equal(("suspended", SalesFixtures.Now, null), (dto.Status, dto.ActivatedAt, dto.ClosedAt));
    }

    [Theory]
    [InlineData("draft")]
    [InlineData("active")]
    [InlineData("suspended")]
    [InlineData("exhausted")]
    [InlineData("expired")]
    public async Task Close_AnAgreementThatIsNotClosed_StampsTheClosure(string status)
    {
        var agreement = _harness.AddAgreement(status: status);

        var dto = await _harness.StatusHandler().Handle(new ChangeBlanketAgreementStatusCommand(agreement.Id, "closed"), CancellationToken.None);

        Assert.Equal(("closed", SalesFixtures.Now), (dto.Status, dto.ClosedAt));
    }

    [Theory]
    [InlineData("active", "active")]
    [InlineData("draft", "suspended")]
    [InlineData("exhausted", "active")]
    [InlineData("expired", "active")]
    [InlineData("closed", "active")]
    [InlineData("closed", "suspended")]
    [InlineData("closed", "closed")]
    [InlineData("active", "draft")]
    [InlineData("active", "exhausted")]
    [InlineData("active", "expired")]
    public async Task Change_AnInvalidTransition_IsRefusedOnTheStatus(string from, string to)
    {
        var agreement = _harness.AddAgreement(status: from);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            _harness.StatusHandler().Handle(new ChangeBlanketAgreementStatusCommand(agreement.Id, to), CancellationToken.None));

        Assert.Contains("status", error.Errors.Keys);
        Assert.Equal(from, agreement.Status);
        _harness.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
