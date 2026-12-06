// <copyright file="CreateCompanyCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Platform.Companies;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Platform.Companies;

public sealed class CreateCompanyCommandHandlerTests
{
    private readonly InMemoryRepository<Company> _companies = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_NewCompany_PersistsAndReturnsNormalizedDto()
    {
        var command = new CreateCompanyCommand
        {
            Code = " acme ",
            LegalName = " Acme SA ",
            TradeName = " Acme ",
            VatNumber = " ",
            TaxCode = "TX1",
            Country = "ch",
            Currency = "chf",
        };

        var dto = await CreateHandler().Handle(command, CancellationToken.None);

        var stored = Assert.Single(_companies.Added);
        Assert.Equal(stored.Id, dto.Id);
        Assert.Equal("ACME", dto.Code);
        Assert.Equal("Acme SA", dto.LegalName);
        Assert.Equal("Acme", dto.TradeName);
        Assert.Null(dto.VatNumber);
        Assert.Equal("TX1", dto.TaxCode);
        Assert.Equal("CH", dto.Country);
        Assert.Equal("CHF", dto.Currency);
        Assert.Null(dto.ParentCompanyId);
        Assert.True(dto.IsActive);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ExistingParent_LinksParent()
    {
        var parent = new Company("PARENT", "Parent SA");
        _companies.Items.Add(parent);

        var dto = await CreateHandler().Handle(
            new CreateCompanyCommand { Code = "CHILD", LegalName = "Child SA", ParentCompanyId = parent.Id },
            CancellationToken.None);

        Assert.Equal(parent.Id, dto.ParentCompanyId);
    }

    [Fact]
    public async Task Handle_DuplicateCode_ThrowsConflict()
    {
        _companies.Items.Add(new Company("ACME", "Existing"));

        var exception = await Assert.ThrowsAsync<ConflictException>(
            () => CreateHandler().Handle(new CreateCompanyCommand { Code = "acme", LegalName = "New" }, CancellationToken.None));

        Assert.Equal("company_code_taken", exception.Code);
        Assert.Equal("ACME", exception.Parameters["code"]);
        Assert.Empty(_companies.Added);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_UnknownParent_ThrowsValidationError()
    {
        var exception = await Assert.ThrowsAsync<RequestValidationException>(
            () => CreateHandler().Handle(
                new CreateCompanyCommand { Code = "CHILD", LegalName = "Child", ParentCompanyId = Guid.NewGuid() },
                CancellationToken.None));

        Assert.True(exception.Errors.ContainsKey("parent_company_id"));
        Assert.Empty(_companies.Added);
    }

    [Fact]
    public Task Handle_InvalidDomainValues_PropagateArgumentException() =>
        Assert.ThrowsAsync<ArgumentException>(
            () => CreateHandler().Handle(new CreateCompanyCommand { Code = " ", LegalName = "Name" }, CancellationToken.None));

    [Fact]
    public void Command_Defaults_AreItalianEuro()
    {
        var command = new CreateCompanyCommand();

        Assert.Equal(string.Empty, command.Code);
        Assert.Equal(string.Empty, command.LegalName);
        Assert.Equal("IT", command.Country);
        Assert.Equal("EUR", command.Currency);
        Assert.Null(command.IdempotencyKey);
    }

    private CreateCompanyCommandHandler CreateHandler() => new(_companies, _unitOfWork.Object, TestMapper.Create());
}
