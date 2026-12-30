// <copyright file="SweepClient.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Sweeps;

/// <summary>Signs the sweeps in and sends one request, reporting only an unhandled server error.</summary>
public static class SweepClient
{
    private static readonly TimeSpan RequestTimeout = TimeSpan.FromSeconds(30);

    public static Task<HttpClient> OwnerAsync(ApiFactory factory, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SignInOwnerAsync(factory, label);
    }

    public static Task<string?> SendAsync(HttpClient client, ApiRoute route, string suffix = "", string? json = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(route);
        return SendRequestAsync(client, route, suffix, json);
    }

    private static async Task<HttpClient> SignInOwnerAsync(ApiFactory factory, string label)
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var email = $"{label}-owner-{suffix}@api.test";
        await factory.InGlobalScopeAsync(async context =>
        {
            var tenant = await TestData.AddTenantAsync(context, $"Sweep {label} {suffix}");
            var owner = await TestData.AddUserAsync(context, email, activeTenantId: tenant.Id);
            await TestData.AddMembershipAsync(context, tenant.Id, owner.Id, TenantRoles.Owner);
            return tenant.Id;
        });
        return await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(email);
    }

    private static async Task<string?> SendRequestAsync(HttpClient client, ApiRoute route, string suffix, string? json)
    {
        using var request = new HttpRequestMessage(new HttpMethod(route.Method), new Uri(route.Path + suffix, UriKind.Relative));
        if (json is not null)
        {
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        using var timeout = new CancellationTokenSource(RequestTimeout);
        try
        {
            using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeout.Token);
            return response.StatusCode == HttpStatusCode.InternalServerError
                ? $"500 {route.Method} {route.Pattern}{suffix} {json}"
                : null;
        }
        catch (OperationCanceledException) when (timeout.IsCancellationRequested)
        {
            // A route that keeps its response open (event stream) is not a failure.
            return null;
        }
        catch (HttpRequestException exception)
        {
            return $"{exception.GetType().Name} {route.Method} {route.Pattern}{suffix} {json}";
        }
    }
}
