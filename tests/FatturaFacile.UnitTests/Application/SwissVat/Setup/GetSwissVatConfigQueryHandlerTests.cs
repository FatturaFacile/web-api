// <copyright file="GetSwissVatConfigQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.SwissVat;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat.Setup;

public sealed class GetSwissVatConfigQueryHandlerTests
{
    private readonly InMemoryRepository<SwissVatConfig> _configs = new();
    private readonly Mock<ITenantProvider> _tenants = new();

    [Fact]
    public async Task Handle_ShowsTheDefaultsOfTheTenantWhenNothingWasSaved()
    {
        var tenant = Guid.NewGuid();
        _ = _tenants.SetupGet(t => t.TenantId).Returns(tenant);

        var dto = await Handler().Handle(new GetSwissVatConfigQuery(), CancellationToken.None);

        Assert.Null(dto.Id);
        Assert.Equal(tenant, dto.TenantId);
    }

    [Fact]
    public async Task Handle_ShowsTheStoredConfiguration()
    {
        var config = new SwissVatConfig(SwissVatConfigValues.Defaults with { Canton = "GE" });
        _configs.Items.Add(config);

        var dto = await Handler().Handle(new GetSwissVatConfigQuery(), CancellationToken.None);

        Assert.Equal((config.Id, "GE"), (dto.Id, dto.Canton));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetSwissVatConfigQueryHandler Handler() => new(new SwissVatConfigProvider(_configs), _tenants.Object);
}
