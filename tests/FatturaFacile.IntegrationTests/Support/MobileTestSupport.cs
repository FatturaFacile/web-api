// <copyright file="MobileTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable SA1202 // The private helper sits next to its public wrapper.

using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding and request helpers shared by the mobile HTTP tests.
/// </summary>
public static class MobileTestSupport
{
    public const string Root = "/api/v1/mobile";

    public const string DeviceHeader = "X-Device-Id";

    private static readonly byte[] PdfBytes = Encoding.ASCII.GetBytes("%PDF-1.4\n%mock\n");

    public static Task<MobileWorld> SeedMobileWorldAsync(this ApiFactory factory, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await TestData.AddTenantAsync(ctx, $"{label} {suffix}");
            var foreign = await TestData.AddTenantAsync(ctx, $"Foreign {label} {suffix}");
            var owner = await TestData.AddUserAsync(ctx, $"{label}-owner-{suffix}@api.test", activeTenantId: tenant.Id);
            var member = await TestData.AddUserAsync(ctx, $"{label}-member-{suffix}@api.test", activeTenantId: tenant.Id);
            var reader = await TestData.AddUserAsync(ctx, $"{label}-reader-{suffix}@api.test", activeTenantId: tenant.Id);
            var denied = await TestData.AddUserAsync(ctx, $"{label}-denied-{suffix}@api.test", activeTenantId: tenant.Id);
            var payroll = await TestData.AddUserAsync(ctx, $"{label}-payroll-{suffix}@api.test", activeTenantId: tenant.Id);
            var stranger = await TestData.AddUserAsync(ctx, $"{label}-stranger-{suffix}@api.test", activeTenantId: foreign.Id);
            await TestData.AddMembershipAsync(ctx, tenant.Id, owner.Id, TenantRoles.Owner);
            await TestData.AddMembershipAsync(ctx, tenant.Id, member.Id, TenantRoles.Member);
            await TestData.AddMembershipAsync(ctx, tenant.Id, reader.Id, TenantRoles.AccountantReadonly);
            await TestData.AddMembershipAsync(ctx, tenant.Id, denied.Id, TenantRoles.Member, "deny:" + MobileModule.Name);
            await TestData.AddMembershipAsync(ctx, tenant.Id, payroll.Id, TenantRoles.Member, "mobile.manage_payslips");
            await TestData.AddMembershipAsync(ctx, foreign.Id, stranger.Id, TenantRoles.Owner);
            return new MobileWorld(tenant.Id, foreign.Id, owner.Id, owner.Email!, member.Id, member.Email!, reader.Email!, denied.Email!, payroll.Email!, stranger.Email!, stranger.Id);
        });
    }

    public static object DeviceBody(string deviceId, string platform = "android") => new
    {
        device_id = deviceId,
        device_name = "Test phone",
        platform,
        app_version = "1.2.3",
        biometric_enrolled = false,
        push_token = "push-" + deviceId,
    };

    public static HttpRequestMessage WithDevice(this HttpRequestMessage request, string deviceId)
    {
        ArgumentNullException.ThrowIfNull(request);
        request.Headers.Add(DeviceHeader, deviceId);
        return request;
    }

    public static Task<HttpResponseMessage> SendJsonAsync(this HttpClient client, HttpMethod method, string path, object? body, string? deviceId = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        var request = new HttpRequestMessage(method, path);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        if (deviceId is not null)
        {
            request.Headers.Add(DeviceHeader, deviceId);
        }

        return client.SendAsync(request);
    }

    public static Task<JsonElement> RegisterDeviceAsync(this HttpClient client, string deviceId, string platform = "android")
    {
        ArgumentNullException.ThrowIfNull(client);
        return RegisterCoreAsync(client, deviceId, platform);
    }

    private static async Task<JsonElement> RegisterCoreAsync(HttpClient client, string deviceId, string platform)
    {
        using var response = await client.SendJsonAsync(HttpMethod.Post, Root + "/devices", DeviceBody(deviceId, platform));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    public static string NewVerifier() => Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");

    public static Task<HttpResponseMessage> PkceAuthorizeAsync(this HttpClient client, string email, string verifier, string password = TestData.Password)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.SendJsonAsync(HttpMethod.Post, Root + "/auth/pkce/authorize", new
        {
            email,
            password,
            code_challenge = PkceChallenge.For(verifier),
            code_challenge_method = "S256",
        });
    }

    public static Task<HttpResponseMessage> ExchangeAsync(this HttpClient client, string code, string verifier, string deviceId) =>
        client.SendJsonAsync(HttpMethod.Post, Root + "/auth/pkce/token", new
        {
            code,
            code_verifier = verifier,
            device_id = deviceId,
            device_name = "Test phone",
            platform = "ios",
            app_version = "1.0.0",
        });

    public static Task<HttpResponseMessage> UploadPayslipAsync(this HttpClient client, Guid userId, byte[]? content = null, string documentType = "payslip")
    {
        ArgumentNullException.ThrowIfNull(client);
        var form = new MultipartFormDataContent
        {
            { new StringContent(userId.ToString()), "user_id" },
            { new StringContent(documentType), "document_type" },
            { new StringContent("2026"), "period_year" },
            { new StringContent("3"), "period_month" },
            { new StringContent("March payslip"), "title" },
            { new StringContent("IT"), "country" },
        };
        var file = new ByteArrayContent(content ?? PdfBytes);
        file.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
        form.Add(file, "file", "payslip.pdf");
        return client.PostAsync(new Uri(Root + "/admin/payslips", UriKind.Relative), form);
    }
}
