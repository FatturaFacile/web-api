// <copyright file="ContactInsightHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Insights;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.CrmFixtures;

namespace FatturaFacile.UnitTests.Application.Crm.Insights;

public sealed class ContactInsightHandlersTests
{
    private readonly InMemoryRepository<Contact> _contacts = new();
    private readonly InMemoryRepository<ContactAddress> _addresses = new();
    private readonly InMemoryRepository<ContactPerson> _persons = new();
    private readonly Mock<IContactLedger> _ledger = new();
    private readonly Mock<IStatementMailer> _mailer = new();
    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly Contact _contact = Contact("Acme");

    public ContactInsightHandlersTests()
    {
        _clock.SetupGet(c => c.UtcNow).Returns(Now);
        _contacts.Items.Add(_contact);
        _ledger
            .Setup(l => l.GetTotalsAsync(It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ContactFinancialTotals(2, 100m, 40m, 60m, 10m, Now));
    }

    [Fact]
    public async Task Overview_CountsTheChildrenAndSumsTheGroupWhenAsked()
    {
        var child = Contact("Child", parent: _contact.Id);
        _contacts.Items.Add(child);
        _addresses.Items.Add(Address(_contact.Id));
        _persons.Items.Add(Person(_contact.Id, "Doe"));
        _persons.Items.Add(Person(_contact.Id, "Roe"));
        var handler = new GetContactOverviewQueryHandler(_contacts, _addresses, _persons, new ContactHierarchyWalker(_contacts), _ledger.Object);

        var single = await handler.Handle(new GetContactOverviewQuery(_contact.Id), CancellationToken.None);
        var group = await handler.Handle(new GetContactOverviewQuery(_contact.Id, Group: true), CancellationToken.None);

        Assert.Equal(1, single.AddressesCount);
        Assert.Equal(2, single.PersonsCount);
        Assert.Equal(1, single.ChildrenCount);
        Assert.False(single.IncludesGroup);
        Assert.Equal(60m, single.Financials.TotalOutstanding);
        Assert.True(group.IncludesGroup);
        _ledger.Verify(l => l.GetTotalsAsync(It.Is<IReadOnlyCollection<Guid>>(ids => ids.Count == 1), It.IsAny<CancellationToken>()), Times.Once);
        _ledger.Verify(l => l.GetTotalsAsync(It.Is<IReadOnlyCollection<Guid>>(ids => ids.Count == 2), It.IsAny<CancellationToken>()), Times.Once);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetContactOverviewQuery(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Statistics_ReturnsTheLedgerTotals()
    {
        var handler = new GetContactStatisticsQueryHandler(_contacts, _ledger.Object);

        var dto = await handler.Handle(new GetContactStatisticsQuery(_contact.Id), CancellationToken.None);

        Assert.Equal(_contact.Id, dto.ContactId);
        Assert.Equal(2, dto.Totals.InvoicesCount);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetContactStatisticsQuery(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Statement_UsesTheLastLineBalanceAndDefaultsTheDateToToday()
    {
        _ledger
            .Setup(l => l.GetStatementAsync(_contact.Id, Now.Date, It.IsAny<CancellationToken>()))
            .ReturnsAsync([new ContactStatementLine(Now, "invoice", "INV-1", 100m, 0m, 100m), new ContactStatementLine(Now, "payment", "P-1", 0m, 30m, 70m)]);
        var handler = new GetContactStatementQueryHandler(CreateBuilder());

        var dto = await handler.Handle(new GetContactStatementQuery(_contact.Id), CancellationToken.None);

        Assert.Equal(70m, dto.TotalDue);
        Assert.Equal(2, dto.Lines.Count);
        Assert.Equal(Now.Date, dto.AsOf);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Statement_WithoutMovements_IsZeroAtTheRequestedDate()
    {
        var asOf = new DateTime(2026, 1, 31, 18, 0, 0, DateTimeKind.Utc);
        _ledger.Setup(l => l.GetStatementAsync(_contact.Id, asOf.Date, It.IsAny<CancellationToken>())).ReturnsAsync([]);

        var dto = await CreateBuilder().BuildAsync(_contact.Id, asOf, CancellationToken.None);

        Assert.Equal(0m, dto.TotalDue);
        Assert.Equal(asOf.Date, dto.AsOf);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateBuilder().BuildAsync(Guid.NewGuid(), null, CancellationToken.None));
    }

    [Fact]
    public async Task EmailStatement_SendsToTheRequestedOrTheContactAddress()
    {
        _contact.SetChannels("contact@x.ch", null);
        _ledger.Setup(l => l.GetStatementAsync(It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>())).ReturnsAsync([]);
        var handler = new EmailContactStatementCommandHandler(CreateBuilder(), _mailer.Object, _clock.Object);

        var defaulted = await handler.Handle(new EmailContactStatementCommand(_contact.Id), CancellationToken.None);
        var explicitTo = await handler.Handle(new EmailContactStatementCommand(_contact.Id, To: " other@x.ch "), CancellationToken.None);

        Assert.Equal("contact@x.ch", defaulted.To);
        Assert.Equal("other@x.ch", explicitTo.To);
        Assert.Equal(Now, defaulted.SentAt);
        _mailer.Verify(m => m.SendAsync(It.IsAny<ContactStatementDto>(), "contact@x.ch", It.IsAny<CancellationToken>()), Times.Once);
        _mailer.Verify(m => m.SendAsync(It.IsAny<ContactStatementDto>(), "other@x.ch", It.IsAny<CancellationToken>()), Times.Once);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task EmailStatement_WithoutAnyRecipient_IsAValidationError()
    {
        _ledger.Setup(l => l.GetStatementAsync(It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>())).ReturnsAsync([]);
        var handler = new EmailContactStatementCommandHandler(CreateBuilder(), _mailer.Object, _clock.Object);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new EmailContactStatementCommand(_contact.Id, To: " "), CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("to"));
        _mailer.Verify(m => m.SendAsync(It.IsAny<ContactStatementDto>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task StatementValidators_CheckTheRecipient()
    {
        var query = new GetContactStatementQueryValidator();
        var command = new EmailContactStatementCommandValidator();
        var tooLong = new string('a', StatementRules.RecipientMaxLength) + "@x.ch";

        Assert.True((await query.ValidateAsync(new GetContactStatementQuery(Guid.NewGuid()))).IsValid);
        Assert.True((await query.ValidateAsync(new GetContactStatementQuery(Guid.NewGuid(), To: "a@b.ch"))).IsValid);
        Assert.Equal(["to"], (await query.ValidateAsync(new GetContactStatementQuery(Guid.NewGuid(), To: "nope"))).Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal));
        Assert.False((await query.ValidateAsync(new GetContactStatementQuery(Guid.NewGuid(), To: tooLong))).IsValid);
        Assert.True((await command.ValidateAsync(new EmailContactStatementCommand(Guid.NewGuid()))).IsValid);
        Assert.True((await command.ValidateAsync(new EmailContactStatementCommand(Guid.NewGuid(), To: "a@b.ch"))).IsValid);
        Assert.False((await command.ValidateAsync(new EmailContactStatementCommand(Guid.NewGuid(), To: "nope"))).IsValid);
        Assert.False((await command.ValidateAsync(new EmailContactStatementCommand(Guid.NewGuid(), To: tooLong))).IsValid);
    }

    private ContactStatementBuilder CreateBuilder() => new(_contacts, _ledger.Object, _clock.Object);
}
