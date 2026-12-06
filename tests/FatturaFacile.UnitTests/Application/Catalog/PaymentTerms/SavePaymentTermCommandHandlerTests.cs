// <copyright file="SavePaymentTermCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Catalog.PaymentTerms;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.PaymentTerms;

public sealed class SavePaymentTermCommandHandlerTests
{
    private static readonly Guid Tenant = Guid.NewGuid();
    private readonly InMemoryRepository<PaymentTerm> _terms = new();
    private readonly InMemoryRepository<PaymentTermInstallment> _installments = new();
    private readonly Mock<ITenantProvider> _tenants = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    public SavePaymentTermCommandHandlerTests()
    {
        _tenants.SetupGet(t => t.TenantId).Returns(Tenant);
    }

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_WithoutId_CreatesTheTermWithEveryField()
    {
        var command = new SavePaymentTermCommand
        {
            Code = Set<string?>("30DF"),
            Name = Set<string?>("Thirty"),
            Days = Set<int?>(60),
            EndOfMonth = Set<bool?>(true),
            DiscountPercent = Set<decimal?>(2m),
            DiscountDays = Set<int?>(10),
            SdiTermsCode = Set<string?>("TP02"),
            Installments = Set<IReadOnlyList<PaymentTermInstallmentInput>?>(
            [
                new PaymentTermInstallmentInput(40m, 30),
                new PaymentTermInstallmentInput(60m, 60),
            ]),
        };

        var dto = await CreateHandler().Handle(command, CancellationToken.None);

        var stored = Assert.Single(_terms.Added);
        Assert.Equal(stored.Id, dto.Id);
        Assert.Equal("30DF", dto.Code);
        Assert.Equal("Thirty", dto.Name);
        Assert.Equal(60, dto.Days);
        Assert.True(dto.EndOfMonth);
        Assert.Equal(2m, dto.DiscountPercent);
        Assert.Equal(10, dto.DiscountDays);
        Assert.Equal("TP02", dto.SdiTermsCode);
        Assert.Equal([1, 2], dto.Installments.Select(i => i.Sequence));
        Assert.Equal([40m, 60m], dto.Installments.Select(i => i.Percent));
        Assert.All(_installments.Added, i => Assert.Equal(Tenant, i.TenantId));
        Assert.All(_installments.Added, i => Assert.Equal(stored.Id, i.PaymentTermId));
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithoutId_AndOnlyCodeAndName_CreatesTheDefaults()
    {
        var dto = await CreateHandler().Handle(new SavePaymentTermCommand { Code = Set<string?>("C"), Name = Set<string?>("N") }, CancellationToken.None);

        Assert.Equal(PaymentTerm.DefaultDays, dto.Days);
        Assert.False(dto.EndOfMonth);
        Assert.Null(dto.DiscountPercent);
        Assert.Empty(dto.Installments);
        Assert.Empty(_installments.Added);
    }

    [Fact]
    public async Task Handle_WithId_UpdatesTheFieldsAndKeepsTheInstallmentsWhenNoneAreSupplied()
    {
        var term = new PaymentTerm("OLD", "Old");
        var installment = new PaymentTermInstallment(term.Id, null, 1, 100m, 30);
        var handler = CreateHandler(term, installment);

        var dto = await handler.Handle(
            new SavePaymentTermCommand(term.Id)
            {
                Code = Set<string?>("NEW"),
                Name = Set<string?>("New"),
                Days = Set<int?>(null),
                EndOfMonth = Set<bool?>(null),
                SdiTermsCode = Set<string?>(null),
            },
            CancellationToken.None);

        Assert.Equal("NEW", dto.Code);
        Assert.Equal("New", dto.Name);
        Assert.Equal(PaymentTerm.DefaultDays, dto.Days);
        Assert.False(dto.EndOfMonth);
        Assert.Single(dto.Installments);
        Assert.Contains(installment, _installments.Items);
        Assert.Empty(_terms.Added);
    }

    [Fact]
    public async Task Handle_WithIdAndNoFields_ChangesNothing()
    {
        var term = new PaymentTerm("OLD", "Old");

        var dto = await CreateHandler(term).Handle(new SavePaymentTermCommand(term.Id), CancellationToken.None);

        Assert.Equal("OLD", dto.Code);
        Assert.Empty(dto.Installments);
    }

    [Fact]
    public async Task Handle_SuppliedInstallments_ReplaceTheStoredOnesAndUseTheTermTenant()
    {
        var termTenant = Guid.NewGuid();
        var term = new PaymentTerm("OLD", "Old");
        term.AssignTenant(termTenant);
        var stale = new PaymentTermInstallment(term.Id, termTenant, 1, 100m, 30);
        var handler = CreateHandler(term, stale);

        var dto = await handler.Handle(
            new SavePaymentTermCommand(term.Id) { Installments = Set<IReadOnlyList<PaymentTermInstallmentInput>?>([new PaymentTermInstallmentInput(100m, 90)]) },
            CancellationToken.None);

        Assert.DoesNotContain(stale, _installments.Items);
        var created = Assert.Single(_installments.Added);
        Assert.Equal(termTenant, created.TenantId);
        Assert.Equal(90, created.Days);
        Assert.Equal(90, Assert.Single(dto.Installments).Days);
    }

    [Fact]
    public async Task Handle_NullInstallments_RemoveEveryInstallment()
    {
        var term = new PaymentTerm("OLD", "Old");
        var stale = new PaymentTermInstallment(term.Id, null, 1, 100m, 30);
        var handler = CreateHandler(term, stale);

        var dto = await handler.Handle(new SavePaymentTermCommand(term.Id) { Installments = Set<IReadOnlyList<PaymentTermInstallmentInput>?>(null) }, CancellationToken.None);

        Assert.Empty(dto.Installments);
        Assert.Empty(_installments.Items);
    }

    [Fact]
    public async Task Handle_DiscountMergedWithTheStoredValue()
    {
        var term = new PaymentTerm("C", "N");
        term.SetDiscount(2m, 10);
        var handler = CreateHandler(term);

        var days = await handler.Handle(new SavePaymentTermCommand(term.Id) { DiscountDays = Set<int?>(20) }, CancellationToken.None);
        var percent = await handler.Handle(new SavePaymentTermCommand(term.Id) { DiscountPercent = Set<decimal?>(5m) }, CancellationToken.None);

        Assert.Equal((2m, 20), (days.DiscountPercent, days.DiscountDays));
        Assert.Equal((5m, 20), (percent.DiscountPercent, percent.DiscountDays));
    }

    [Fact]
    public async Task Handle_DiscountPartiallyCleared_ClearsBothValues()
    {
        var term = new PaymentTerm("C", "N");
        term.SetDiscount(2m, 10);

        var dto = await CreateHandler(term).Handle(new SavePaymentTermCommand(term.Id) { DiscountPercent = Set<decimal?>(null) }, CancellationToken.None);

        Assert.Null(dto.DiscountPercent);
        Assert.Null(dto.DiscountDays);
    }

    [Fact]
    public async Task Handle_UnknownId_ThrowsNotFound()
    {
        var id = Guid.NewGuid();

        var exception = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new SavePaymentTermCommand(id), CancellationToken.None));

        Assert.Equal(id, exception.Key);
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private SavePaymentTermCommandHandler CreateHandler(PaymentTerm? term = null, params PaymentTermInstallment[] installments)
    {
        if (term is not null)
        {
            _terms.Items.Add(term);
        }

        foreach (var installment in installments)
        {
            _installments.Items.Add(installment);
        }

        return new SavePaymentTermCommandHandler(_terms, _installments, _tenants.Object, _unitOfWork.Object, TestMapper.Create());
    }
}
