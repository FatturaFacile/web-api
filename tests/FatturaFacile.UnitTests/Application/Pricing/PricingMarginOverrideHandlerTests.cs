// <copyright file="PricingMarginOverrideHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Application.Pricing.MarginOverrides;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Pricing;

public sealed class PricingMarginOverrideHandlerTests
{
    private static readonly Guid User = Guid.NewGuid();
    private static readonly DateTime Now = new(2026, 6, 15, 9, 30, 0, DateTimeKind.Utc);
    private readonly PricingEngineHarness _world = new();
    private readonly Mock<ICurrentUserService> _user = new();
    private readonly Mock<ITenantProvider> _tenants = new();
    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    public PricingMarginOverrideHandlerTests()
    {
        _ = _user.SetupGet(u => u.UserId).Returns(User);
        _ = _tenants.SetupGet(t => t.TenantId).Returns(PricingEngineHarness.Tenant);
        _ = _clock.SetupGet(c => c.UtcNow).Returns(Now);
    }

    [Fact]
    public async Task Check_JudgesAStoredQuote()
    {
        var product = _world.AddProduct(cost: 80m, sale: 100m);
        _ = _world.AddPolicy("GLOBAL", null, 30m, role: "sales_manager");
        var (quote, _) = _world.AddQuote(product.Id, 1m, 100m);

        var check = await CheckHandler().Handle(new CheckMarginOverrideQuery("sales_quote", quote.Id), CancellationToken.None);

        Assert.Equal(("BLOCKED", "20.00", "30.00", false), (check.Status, check.MarginPercent, check.ThresholdPercent, check.HasApproval));
        var line = Assert.Single(check.Lines);
        Assert.Equal(("20.00", "BLOCKED", "30.00", "80.0000", true, "sales_manager"), (line.MarginPercent, line.Status, line.ThresholdPercent, line.Cost, line.BlockOnViolation, line.RequiresApprovalRole));
    }

    [Fact]
    public async Task Check_JudgesAStoredOrder_AndReportsTheApproval()
    {
        var product = _world.AddProduct(cost: 60m, sale: 100m);
        _ = _world.AddPolicy("GLOBAL", null, 30m);
        var (order, _) = _world.AddOrder(product.Id, 2m, 100m, cost: 90m);
        AddApproval("sales_order", order.Id, 10m);

        var check = await CheckHandler().Handle(new CheckMarginOverrideQuery("sales_order", order.Id), CancellationToken.None);

        Assert.Equal(("BLOCKED", "10.00", true), (check.Status, check.MarginPercent, check.HasApproval));
    }

    [Fact]
    public async Task Check_OfADocumentWithoutKnownProducts_IsOk()
    {
        var (quote, _) = _world.AddQuote(Guid.NewGuid(), 1m, 100m);

        var check = await CheckHandler().Handle(new CheckMarginOverrideQuery("sales_quote", quote.Id), CancellationToken.None);

        Assert.Equal(("OK", null, null, 0), (check.Status, check.MarginPercent, check.ThresholdPercent, check.Lines.Count));
    }

    [Fact]
    public async Task Check_WithAnUnknownDocumentOrType_Fails()
    {
        var (quote, _) = _world.AddQuote(Guid.NewGuid(), 1m, 100m);

        var unknown = await Assert.ThrowsAsync<EntityNotFoundException>(() => CheckHandler().Handle(new CheckMarginOverrideQuery("sales_quote", Guid.NewGuid()), CancellationToken.None));
        var unknownOrder = await Assert.ThrowsAsync<EntityNotFoundException>(() => CheckHandler().Handle(new CheckMarginOverrideQuery("sales_order", quote.Id), CancellationToken.None));
        var type = await Assert.ThrowsAsync<EntityNotFoundException>(() => CheckHandler().Handle(new CheckMarginOverrideQuery("invoice", quote.Id), CancellationToken.None));

        Assert.All(new[] { unknown, unknownOrder, type }, error => Assert.Equal(PricingErrors.MarginDocumentNotFound, error.Code));
        await Assert.ThrowsAsync<ArgumentNullException>(() => CheckHandler().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Approve_RecordsTheApprovalOfABlockedDocument()
    {
        var (quote, _) = BlockedQuote();
        AddMembership(TenantRoles.Owner);

        var dto = await ApproveHandler().Handle(Approve("sales_quote", quote.Id, "Key account"), CancellationToken.None);

        var approval = Assert.Single(_world.Approvals.Added);
        Assert.Equal((PricingEngineHarness.Tenant, "sales_quote", quote.Id, 20m, 30m, User, Now, "Key account"), (approval.TenantId, approval.DocumentType, approval.DocumentId, approval.CalculatedMarginPercent, approval.ThresholdPercent, approval.ApprovedByUserId, approval.ApprovedAt, approval.Notes));
        Assert.Equal((approval.Id, "20.00"), (dto.Id, dto.CalculatedMarginPercent.ToString("F2", System.Globalization.CultureInfo.InvariantCulture)));
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData("admin", null)]
    [InlineData("sales_manager", null)]
    [InlineData("member", "pricing.approve")]
    [InlineData("member", "*")]
    public async Task Approve_AllowsTheAdministratorsTheRequiredRoleAndThePermission(string role, string? permission)
    {
        var (quote, _) = BlockedQuote();
        var membership = AddMembership(role);
        if (permission is not null)
        {
            membership.Grant(permission);
        }

        var dto = await ApproveHandler().Handle(Approve("sales_quote", quote.Id, null), CancellationToken.None);

        Assert.Equal(quote.Id, dto.DocumentId);
        Assert.Null(dto.Notes);
    }

    [Theory]
    [InlineData("member")]
    [InlineData("accountant")]
    [InlineData("sales")]
    public async Task Approve_RefusesAnotherRole(string role)
    {
        var (quote, _) = BlockedQuote();
        AddMembership(role);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => ApproveHandler().Handle(Approve("sales_quote", quote.Id, null), CancellationToken.None));

        Assert.Empty(_world.Approvals.Added);
    }

    [Fact]
    public async Task Approve_RefusesASuspendedMemberAnAnonymousCallerAndANonMember()
    {
        var (quote, _) = BlockedQuote();
        var suspended = AddMembership(TenantRoles.Owner);
        suspended.Suspend(Now);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => ApproveHandler().Handle(Approve("sales_quote", quote.Id, null), CancellationToken.None));

        _ = _user.SetupGet(u => u.UserId).Returns((Guid?)null);
        await Assert.ThrowsAsync<ForbiddenAccessException>(() => ApproveHandler().Handle(Approve("sales_quote", quote.Id, null), CancellationToken.None));

        _ = _user.SetupGet(u => u.UserId).Returns(Guid.NewGuid());
        await Assert.ThrowsAsync<ForbiddenAccessException>(() => ApproveHandler().Handle(Approve("sales_quote", quote.Id, null), CancellationToken.None));
    }

    [Fact]
    public async Task Approve_OfADocumentThatMeetsItsMargin_Fails()
    {
        var product = _world.AddProduct(cost: 50m, sale: 100m);
        _ = _world.AddPolicy("GLOBAL", null, 30m);
        var (quote, _) = _world.AddQuote(product.Id, 1m, 100m);
        AddMembership(TenantRoles.Owner);

        var error = await Assert.ThrowsAsync<FieldRuleViolationException>(() => ApproveHandler().Handle(Approve("sales_quote", quote.Id, null), CancellationToken.None));

        Assert.Equal((PricingErrors.MarginOverrideNotRequired, "document_id"), (error.Code, error.Field));
        Assert.Empty(_world.Approvals.Added);
    }

    [Fact]
    public async Task Approve_WithAnUnknownDocument_Fails()
    {
        AddMembership(TenantRoles.Owner);

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => ApproveHandler().Handle(Approve("sales_order", Guid.NewGuid(), null), CancellationToken.None));

        Assert.Equal(PricingErrors.MarginDocumentNotFound, error.Code);
        await Assert.ThrowsAsync<ArgumentNullException>(() => ApproveHandler().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task List_ShowsTheLatestApprovalFirstAndFiltersByDocument()
    {
        var document = Guid.NewGuid();
        var older = AddApproval("sales_quote", document, 5m, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        var newer = AddApproval("sales_quote", document, 6m, new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc));
        var other = AddApproval("sales_order", Guid.NewGuid(), 7m, new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc));
        var handler = new ListMarginOverridesQueryHandler(_world.Approvals, new GridQuery(new FakeQueryExecutor()));

        var all = await handler.Handle(new ListMarginOverridesQuery(new GridRequest(), null), CancellationToken.None);
        var byDocument = await handler.Handle(new ListMarginOverridesQuery(new GridRequest(), document), CancellationToken.None);
        var values = await handler.Handle(new ListMarginOverridesQuery(new GridRequest { ValuesColumn = "document_type" }, null), CancellationToken.None);

        Assert.Equal([other.Id, newer.Id, older.Id], [.. all.Page!.Items.Select(a => a.Id)]);
        Assert.Equal([newer.Id, older.Id], [.. byDocument.Page!.Items.Select(a => a.Id)]);
        Assert.True(values.IsValues);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    private static ApproveMarginOverrideCommand Approve(string type, Guid document, string? notes) => new()
    {
        DocumentType = new Optional<string?>(type),
        DocumentId = new Optional<Guid?>(document),
        Notes = new Optional<string?>(notes),
    };

    private (Quote Quote, QuoteItem Line) BlockedQuote()
    {
        var product = _world.AddProduct(cost: 80m, sale: 100m);
        _ = _world.AddPolicy("GLOBAL", null, 30m, role: "sales_manager");
        return _world.AddQuote(product.Id, 1m, 100m);
    }

    private TenantMembership AddMembership(string role)
    {
        var membership = new TenantMembership(PricingEngineHarness.Tenant, User, role);
        _world.Memberships.Items.Add(membership);
        return membership;
    }

    private MarginOverrideApproval AddApproval(string type, Guid document, decimal margin, DateTime? at = null)
    {
        var approval = new MarginOverrideApproval(type, document, margin, 30m, User, at ?? Now);
        approval.AssignTenant(PricingEngineHarness.Tenant);
        _world.Approvals.Items.Add(approval);
        return approval;
    }

    private CheckMarginOverrideQueryHandler CheckHandler() => new(_world.Documents, _world.Guardrail);

    private ApproveMarginOverrideCommandHandler ApproveHandler() =>
        new(_world.Documents, _world.Guardrail, _world.Approvals, _world.Memberships, _user.Object, _tenants.Object, _clock.Object, _unitOfWork.Object);
}
