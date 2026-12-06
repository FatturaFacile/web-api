// <copyright file="GetCompanyQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Companies;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Platform.Companies;

public sealed class GetCompanyQueryHandlerTests
{
    private readonly Company _company = new("ACME", "Acme SA");

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_ExistingCompany_ReturnsDto()
    {
        _company.UpdateRegistry("Acme SA", "Acme", "CHE-1", "TX");
        _company.StampCreated(new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), by: null);

        var dto = await CreateHandler().Handle(new GetCompanyQuery(_company.Id), CancellationToken.None);

        Assert.Equal(_company.Id, dto.Id);
        Assert.Equal("ACME", dto.Code);
        Assert.Equal("Acme", dto.TradeName);
        Assert.Equal("CHE-1", dto.VatNumber);
        Assert.Equal("TX", dto.TaxCode);
        Assert.Equal(_company.CreatedAt, dto.CreatedAt);
    }

    [Fact]
    public async Task Handle_MissingCompany_ThrowsNotFound()
    {
        var id = Guid.NewGuid();

        var exception = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new GetCompanyQuery(id), CancellationToken.None));

        Assert.Equal("not_found", exception.Code);
        Assert.Equal(nameof(Company), exception.EntityName);
        Assert.Equal(id, exception.Key);
    }

    private GetCompanyQueryHandler CreateHandler() => new(new InMemoryRepository<Company>(_company), TestMapper.Create());
}
