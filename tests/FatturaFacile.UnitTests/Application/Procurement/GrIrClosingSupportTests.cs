// <copyright file="GrIrClosingSupportTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.GrIrClosings;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GrIrClosingSupportTests
{
    [Fact]
    public void ClosingMissing_IsANotFoundErrorWithItsCode()
    {
        var error = GrIrClosingErrors.ClosingMissing();

        Assert.Equal(GrIrClosingErrors.ClosingNotFound, error.Code);
    }

    [Fact]
    public async Task NoGrIrInvoicedQuantities_ReportsNothingInvoiced()
    {
        var result = await new NoGrIrInvoicedQuantities().ReadAsync(Guid.NewGuid(), new DateOnly(2026, 11, 30), [Guid.NewGuid()], CancellationToken.None);

        Assert.Empty(result);
    }

    [Fact]
    public void AddGrIrClosings_RegistersTheServicesAndKeepsAnExistingReader()
    {
        var services = new ServiceCollection();
        var custom = new NoGrIrInvoicedQuantities();
        _ = services.AddScoped<IGrIrInvoicedQuantityReader>(_ => custom);

        Assert.Same(services, services.AddGrIrClosings());

        Assert.NotNull(services.Single(s => s.ServiceType == typeof(IGrIrInvoicedQuantityReader)).ImplementationFactory);
        Assert.Contains(services, s => s.ServiceType == typeof(GrIrPeriodCloser));
        Assert.Contains(services, s => s.ServiceType == typeof(GrIrOpenItemReader));
        Assert.Contains(services, s => s.ServiceType == typeof(GrIrMovementReader));
        Assert.Contains(services, s => s.ServiceType == typeof(GrIrAccountMappingResolver));
        Assert.Contains(services, s => s.ServiceType == typeof(GrIrClosingLoader));
        Assert.Contains(services, s => s.ServiceType == typeof(GrIrClosingReverser));
    }

    [Fact]
    public void AddGrIrClosings_DefaultsToNothingInvoiced()
    {
        var services = new ServiceCollection().AddGrIrClosings();

        Assert.Equal(typeof(NoGrIrInvoicedQuantities), services.Single(s => s.ServiceType == typeof(IGrIrInvoicedQuantityReader)).ImplementationType);
    }

    [Fact]
    public void AddGrIrClosings_RejectsNullServices() => Assert.Throws<ArgumentNullException>(() => GrIrClosingRegistration.AddGrIrClosings(null!));

    [Fact]
    public void Columns_ExposeTheSortableFields() =>
        Assert.NotNull(GrIrClosingListing.Columns);
}
