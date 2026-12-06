// <copyright file="SendCustomerStatementCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Application.Sales.Receivables.Items;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Items;

public sealed class SendCustomerStatementCommandHandlerTests
{
    private static readonly DateOnly From = new(2026, 1, 1);
    private static readonly DateOnly To = new(2026, 3, 31);
    private readonly ReceivablesCoreScenario _scenario = new();
    private readonly InMemoryRepository<CustomerStatementDispatch> _dispatches = new();

    private ReceivablesHarness Harness => _scenario.Harness;

    [Fact]
    public Task Send_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Send_QueuesTheStatementForTheEmailOfTheCustomer()
    {
        GiveRole(TenantRoles.Owner);
        SetEmail("ar@acme.test");

        var dto = await Handler().Handle(Command(null, null), CancellationToken.None);

        var dispatch = Assert.Single(_dispatches.Added);
        Assert.Equal((dispatch.Id, CustomerStatementDispatch.StatusQueued, "ar@acme.test"), (dto.Id, dto.Status, dto.Recipient));
        Assert.Equal((_scenario.Customer, From, To, "en", Harness.UserId), (dispatch.CustomerId, dispatch.PeriodFrom, dispatch.PeriodTo, dispatch.Locale, dispatch.RequestedBy));
    }

    [Fact]
    public async Task Send_PrefersATrimmedExplicitRecipientAndLocale()
    {
        GiveRole(TenantRoles.Accountant);
        SetEmail("ar@acme.test");

        var dto = await Handler().Handle(Command("  other@acme.test ", "de"), CancellationToken.None);

        Assert.Equal("other@acme.test", dto.Recipient);
        Assert.Equal("de", Assert.Single(_dispatches.Added).Locale);
    }

    [Fact]
    public async Task Send_FallsBackOnTheCustomerEmailWhenTheRecipientIsBlank()
    {
        GiveRole(CreditManagerGuard.SalesManagerRole);
        SetEmail("ar@acme.test");

        var dto = await Handler().Handle(Command("   ", string.Empty), CancellationToken.None);

        Assert.Equal("ar@acme.test", dto.Recipient);
        Assert.Equal("en", Assert.Single(_dispatches.Added).Locale);
    }

    [Fact]
    public async Task Send_WithoutAnyEmail_IsRefusedOnTheRecipientField()
    {
        GiveRole(TenantRoles.Owner);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Handler().Handle(Command(" ", null), CancellationToken.None));

        Assert.True(error.Errors.ContainsKey("recipient"));
        Assert.Empty(_dispatches.Added);
    }

    [Fact]
    public async Task Send_ToAnUnknownCustomer_IsNotFound()
    {
        GiveRole(TenantRoles.Owner);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(Command("a@b.test", null, Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task Send_ByANonManager_IsForbidden()
    {
        GiveRole("sales");
        SetEmail("ar@acme.test");

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(Command(null, null), CancellationToken.None));

        Assert.Empty(_dispatches.Added);
    }

    private SendCustomerStatementCommand Command(string? recipient, string? locale, Guid? customer = null) =>
        new(customer ?? _scenario.Customer)
        {
            From = new Optional<DateOnly?>(From),
            To = new Optional<DateOnly?>(To),
            Recipient = new Optional<string?>(recipient),
            Locale = new Optional<string?>(locale),
        };

    private void GiveRole(string role) =>
        Harness.Memberships.Items.Add(new TenantMembership(Harness.Tenant.Id, Harness.UserId, role));

    private void SetEmail(string email) =>
        Harness.Contacts.Items.Single(c => c.Id == _scenario.Customer).SetChannels(email, null);

    private SendCustomerStatementCommandHandler Handler() =>
        new(Harness.Guard, Harness.Contacts, _dispatches, Harness.CurrentUser.Object);
}
