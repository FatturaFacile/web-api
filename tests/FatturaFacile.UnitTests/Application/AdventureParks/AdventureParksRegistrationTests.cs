// <copyright file="AdventureParksRegistrationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application;
using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Application.AdventureParks.Ppe;
using FatturaFacile.Application.AdventureParks.SchoolBookings;
using FatturaFacile.Application.AdventureParks.Waivers;
using FatturaFacile.Application.AdventureParks.Workshops;
using FatturaFacile.Domain.Exceptions;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application.AdventureParks;

public sealed class AdventureParksRegistrationTests
{
    [Fact]
    public void AddAdventureParks_RegistersTheServicesAndTheDefaultUsageCheckers()
    {
        var services = new ServiceCollection();

        Assert.Same(services, services.AddAdventureParks());

        Assert.Contains(services, d => d.ServiceType == typeof(PpeLookup) && d.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(services, d => d.ServiceType == typeof(WorkshopCatalogue));
        Assert.Contains(services, d => d.ServiceType == typeof(IPpeUsageChecker) && d.ImplementationType == typeof(PpeAssignmentUsageChecker));
        Assert.Contains(services, d => d.ServiceType == typeof(IWorkshopUsageChecker) && d.ImplementationType == typeof(SchoolBookingUsageChecker));
        Assert.Contains(services, d => d.ServiceType == typeof(ISchoolInvoiceIssuer) && d.ImplementationType == typeof(SchoolInvoiceIssuer));
        Assert.Contains(services, d => d.ServiceType == typeof(WaiverAccess));
        Assert.Throws<ArgumentNullException>(() => AdventureParksRegistration.AddAdventureParks(null!));
    }

    [Fact]
    public void AddAdventureParks_KeepsAUsageCheckerRegisteredBeforeIt()
    {
        var services = new ServiceCollection();
        _ = services.AddScoped(_ => Mock.Of<IPpeUsageChecker>());

        _ = services.AddAdventureParks();

        Assert.NotNull(Assert.Single(services, d => d.ServiceType == typeof(IPpeUsageChecker)).ImplementationFactory);
    }

    [Fact]
    public void TheModuleNamespaceIsRegisteredWithTheApplication() =>
        Assert.True(ApplicationLayerRegistration.IsRegistered(typeof(CreatePpeCommand)));

    [Fact]
    public void TheModuleNamesMatchTheAccessConfiguration()
    {
        Assert.Equal("adventure_parks", AdventureParksModule.Name);
        Assert.Equal("adventure_parks_manage", AdventureParksModule.Manage);
    }

    [Fact]
    public void TheErrorsCarryTheirStableCodes()
    {
        Assert.Equal("adventure_parks_ppe_not_found", AdventureParksErrors.Ppe().Code);
        Assert.Equal("adventure_parks_workshop_not_found", AdventureParksErrors.Workshop().Code);
        Assert.Equal(("adventure_parks_serial_taken", "serial_code"), (AdventureParksErrors.Serial().Code, AdventureParksErrors.Serial().Field));
        Assert.Equal(("adventure_parks_range_invalid", "max_height_cm"), (AdventureParksErrors.Range("max_height_cm").Code, AdventureParksErrors.Range("max_height_cm").Field));
        Assert.Equal("AD-1", AdventureParksErrors.InUse("AD-1").Parameters["serial_code"]);
        Assert.Equal("ppe_in_use", AdventureParksErrors.InUse("AD-1").Code);
        Assert.Equal("workshop_code_taken", AdventureParksErrors.CodeTaken("X").Code);
        Assert.Equal("workshop_global", AdventureParksErrors.Global("X").Code);
        Assert.Equal("workshop_in_use", AdventureParksErrors.Booked("X").Code);
        Assert.IsType<DomainException>(AdventureParksErrors.Booked("X"), exactMatch: false);
    }

}
