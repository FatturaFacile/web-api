// <copyright file="CostingFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ManufacturingCosting.Orders;
using FatturaFacile.Application.ManufacturingCosting.Structure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>A host whose manufacturing structure and orders are in memory.</summary>
public sealed class CostingFactory : ApiFactory
{
    /// <summary>Gets the structure.</summary>
    public CostingStructureStub Structure { get; } = new();

    /// <summary>Gets the production orders.</summary>
    public CostingOrderStub Orders { get; } = new();

    /// <inheritdoc/>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        base.ConfigureWebHost(builder);
        _ = builder.ConfigureTestServices(services => services
            .AddSingleton<IProductionStructureSource>(Structure)
            .AddSingleton<IProductionOrderSource>(Orders));
    }
}
