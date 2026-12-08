// <copyright file="DependencyGraphTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Application;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace FatturaFacile.IntegrationTests.Api;

/// <summary>
/// Validates the dependency graph of the API host, which is built here but never started: every registration and every
/// controller can be constructed, and every request used by the API has a handler.
/// </summary>
public sealed class DependencyGraphTests
{
    [Fact]
    public async Task Host_BuildsWithValidationAndConstructsEveryController()
    {
        var builder = CreateBuilder();
        await using var app = builder.Build();
        await using var scope = app.Services.CreateAsyncScope();

        var controllers = typeof(ApiPipeline).Assembly.GetTypes()
            .Where(t => !t.IsAbstract && typeof(ControllerBase).IsAssignableFrom(t))
            .ToList();

        Assert.NotEmpty(controllers);
        Assert.All(controllers, controller => Assert.NotNull(ActivatorUtilities.CreateInstance(scope.ServiceProvider, controller)));
    }

    [Fact]
    public void Host_HandlesEveryRequestUsedByTheApi()
    {
        var builder = CreateBuilder();
        var handled = builder.Services
            .Where(d => d.ServiceType.IsGenericType
                && (d.ServiceType.GetGenericTypeDefinition() == typeof(IRequestHandler<,>)
                    || d.ServiceType.GetGenericTypeDefinition() == typeof(IRequestHandler<>)))
            .Select(d => d.ServiceType.GetGenericArguments()[0])
            .ToHashSet();

        var unhandled = RequestsUsedByTheApi().Where(r => !handled.Contains(r)).Select(r => r.FullName).ToList();

        Assert.Empty(unhandled);
    }

    private static WebApplicationBuilder CreateBuilder()
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ApplicationName = typeof(ApiPipeline).Assembly.GetName().Name,
            EnvironmentName = "Testing",
        });
        _ = builder.Host.UseDefaultServiceProvider(options =>
        {
            options.ValidateOnBuild = true;
            options.ValidateScopes = true;
        });
        _ = builder.AddApiHost();
        return builder;
    }

    private static List<Type> RequestsUsedByTheApi()
    {
        var application = typeof(ApplicationLayerRegistration).Assembly;
        using var stream = File.OpenRead(typeof(ApiPipeline).Assembly.Location);
        using var executable = new PEReader(stream);
        var metadata = executable.GetMetadataReader();
        var requests = metadata.TypeReferences
            .Select(metadata.GetTypeReference)
            .Select(r => application.GetType($"{metadata.GetString(r.Namespace)}.{metadata.GetString(r.Name)}"))
            .OfType<Type>()
            .Where(t => !t.IsAbstract && !t.IsGenericTypeDefinition && typeof(IBaseRequest).IsAssignableFrom(t))
            .ToList();
        Assert.NotEmpty(requests);
        return requests;
    }
}
