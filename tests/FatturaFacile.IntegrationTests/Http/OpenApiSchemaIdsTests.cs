// <copyright file="OpenApiSchemaIdsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Application;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class OpenApiSchemaIdsTests
{
    [Theory]
    [InlineData(typeof(Application.HumanResources.Shifts.ShiftDto), "HumanResourcesShiftsShiftDto")]
    [InlineData(typeof(Application.Mobile.Workforce.ShiftDto), "MobileWorkforceShiftDto")]
    [InlineData(typeof(Application.Portal.PortalInvoiceDto), "PortalPortalInvoiceDto")]
    [InlineData(typeof(Application.SubscriptionBilling.Common.PortalInvoiceDto), "SubscriptionBillingCommonPortalInvoiceDto")]
    [InlineData(typeof(Application.HumanResources.Onboarding.OnboardingTaskDto), "OnboardingTaskDto")]
    public void Create_PrefixesOnlyAmbiguousNamesWithTheirModule(Type type, string expected) =>
        Assert.Equal(expected, Create(type));

    [Fact]
    public void Create_QualifiesTheGenericArgumentsOfAWrapper()
    {
        // A bare list is inlined and has no id, so the list is read through an envelope that has one
        var hr = Create(typeof(Application.Responses.ApiResponse<List<Application.HumanResources.Shifts.ShiftDto>[]>));
        var mobile = Create(typeof(Application.Responses.ApiResponse<List<Application.Mobile.Workforce.ShiftDto>[]>));

        Assert.NotEqual(hr, mobile);
    }

    [Fact]
    public void Create_GivesEveryApplicationTypeItsOwnId()
    {
        var ids = typeof(ApplicationLayerRegistration).Assembly.GetTypes()
            .Where(IsConcreteDto)
            .Select(Create)
            .ToList();

        Assert.Equal(ids.Count, ids.Distinct(StringComparer.Ordinal).Count());
    }

    private static bool IsConcreteDto(Type type) =>
        type is { IsVisible: true, IsGenericType: false, IsInterface: false, IsAbstract: false }
        && type.Name.EndsWith("Dto", StringComparison.Ordinal);

    private static string? Create(Type type) => OpenApiSchemaIds.Create(JsonSerializerOptions.Default.GetTypeInfo(type));
}
