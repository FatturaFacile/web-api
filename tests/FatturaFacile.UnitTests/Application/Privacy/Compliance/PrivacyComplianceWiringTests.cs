// <copyright file="PrivacyComplianceWiringTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.Privacy.Compliance;
using FatturaFacile.Application.Privacy.Compliance.Activities;
using FatturaFacile.Application.Privacy.Compliance.Breaches;
using FatturaFacile.Application.Privacy.Compliance.Requests;
using FatturaFacile.Application.Privacy.Compliance.Retention;
using FatturaFacile.Application.Privacy.Compliance.Subjects;
using FatturaFacile.Domain.Privacy;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application.Privacy.Compliance;

public sealed class PrivacyComplianceWiringTests
{
    private static readonly DateTime Now = new(2026, 6, 15, 10, 30, 0, DateTimeKind.Utc);

    [Fact]
    public void MappingProfile_IsValid()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<PrivacyComplianceMappingProfile>(), NullLoggerFactory.Instance);

        configuration.AssertConfigurationIsValid();
    }

    [Fact]
    public void MappingProfile_MapsEntitiesToDtos()
    {
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<PrivacyComplianceMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();
        var request = new PrivacyDataSubjectRequest(PrivacyRequestTypes.Access, PrivacySubjectTypes.Contact, Guid.NewGuid(), Now.AddDays(30));
        request.Register(null, 30, null, null, null);
        request.Extend(10, "complex");

        var breach = mapper.Map<PrivacyDataBreachDto>(new PrivacyDataBreach("Leak", PrivacyBreachSeverities.High, Now));
        var dto = mapper.Map<PrivacyDataSubjectRequestDto>(request);
        var policy = mapper.Map<PrivacyRetentionPolicyDto>(new PrivacyRetentionPolicy("contacts"));
        var activity = mapper.Map<PrivacyProcessingActivityDto>(new PrivacyProcessingActivity("T", "P", "contract", "10y"));

        Assert.Equal("Leak", breach.Title);
        Assert.Equal(request.EffectiveDeadline, dto.EffectiveDeadlineAt);
        Assert.Equal("contacts", policy.EntryKey);
        Assert.Equal("T", activity.Title);
    }

    [Fact]
    public void Registration_AddsTheSharedServices()
    {
        var services = new ServiceCollection();

        var returned = services.AddPrivacyCompliance();

        Assert.Same(services, returned);
        Assert.Contains(services, d => d.ServiceType == typeof(PrivacyBreachOperator));
        Assert.Contains(services, d => d.ServiceType == typeof(PrivacyErasureService));
        Assert.Contains(services, d => d.ServiceType == typeof(PrivacyRetentionRunner));
        Assert.Throws<ArgumentNullException>(() => PrivacyComplianceRegistration.AddPrivacyCompliance(null!));
    }
}
