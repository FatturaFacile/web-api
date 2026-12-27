// <copyright file="ArubaTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Aruba;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Seeds and helpers of the Aruba e-invoicing HTTP tests.</summary>
public static class ArubaTestSupport
{
    /// <summary>The root of the routes.</summary>
    public const string Root = "/api/v1/aruba";

    /// <summary>Gets the in-process Aruba service of the host.</summary>
    /// <param name="factory">The API factory.</param>
    /// <returns>The service.</returns>
    public static InProcessArubaGateway Gateway(this ApiFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.Services.GetRequiredService<InProcessArubaGateway>();
    }

    /// <summary>Adds a member of the company who is denied the invoicing module.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <returns>The e-mail of the member.</returns>
    public static Task<string> AddInvoicingDeniedMemberAsync(this ApiFactory factory, Guid tenant)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return AddDeniedCoreAsync(factory, tenant);
    }

    /// <summary>Stores an invoice transmission of a company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="direction">The direction.</param>
    /// <param name="configure">Changes the row before it is stored.</param>
    /// <returns>The row.</returns>
    public static Task<SeededAruba> AddTransmissionAsync(this ApiFactory factory, Guid tenant, string direction = ArubaDirections.In, Action<ArubaTransmission>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var transmission = new ArubaTransmission
            {
                Direction = direction,
                ArubaId = "ARU-" + suffix,
                Filename = $"IT01234567890_{suffix}.xml",
                SdiId = "SDI-" + suffix,
                Status = ArubaInvoiceStatuses.Received,
                InvoiceNumber = "FT-" + suffix,
                InvoiceDate = new DateOnly(2026, 3, 5),
            };
            configure?.Invoke(transmission);
            transmission.AssignTenant(tenant);
            ctx.Set<ArubaTransmission>().Add(transmission);
            _ = await ctx.SaveChangesAsync();
            return new SeededAruba(transmission.Id, transmission.ArubaId ?? string.Empty);
        });
    }

    /// <summary>Stores a download request of a company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="configure">Changes the row before it is stored.</param>
    /// <returns>The identifier of the row.</returns>
    public static Task<Guid> AddDownloadAsync(this ApiFactory factory, Guid tenant, Action<ArubaDownload>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var download = new ArubaDownload { Direction = ArubaDirections.In, InvoiceIds = [Guid.NewGuid()], Types = [ArubaDownloadTypes.Xml], RequestedAt = DateTime.UtcNow };
            configure?.Invoke(download);
            download.AssignTenant(tenant);
            ctx.Set<ArubaDownload>().Add(download);
            _ = await ctx.SaveChangesAsync();
            return download.Id;
        });
    }

    /// <summary>Stores a financial communication of a company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="configure">Changes the row before it is stored.</param>
    /// <returns>The identifier of the row.</returns>
    public static Task<Guid> AddFinancialCommunicationAsync(this ApiFactory factory, Guid tenant, Action<ArubaFinancialCommunication>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var communication = new ArubaFinancialCommunication { ComunicationType = ArubaFinancialCommunicationTypes.Issued, FileName = "seed.zip" };
            configure?.Invoke(communication);
            communication.AssignTenant(tenant);
            ctx.Set<ArubaFinancialCommunication>().Add(communication);
            _ = await ctx.SaveChangesAsync();
            return communication.Id;
        });
    }

    /// <summary>Stores a notification of an invoice.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="transmission">The invoice.</param>
    /// <param name="type">The type of the notification.</param>
    /// <param name="notifiedAt">When the SDI sent it, or <see langword="null"/> for a fixed day.</param>
    /// <param name="filename">The name of the file, or <see langword="null"/> for a fixed name.</param>
    /// <param name="direction">The direction of the invoice.</param>
    /// <returns>The identifier of the notification.</returns>
    public static Task<Guid> AddNotificationAsync(
        this ApiFactory factory,
        Guid tenant,
        Guid transmission,
        string type = "RC",
        DateTime? notifiedAt = null,
        string? filename = null,
        string direction = ArubaDirections.In)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var notification = new ArubaNotification
            {
                ArubaTransmissionId = transmission,
                Direction = direction,
                NotifyType = type,
                Filename = filename ?? $"IT01_{type}_001.xml",
                SdiId = "SDI-N",
                NotifiedAt = notifiedAt ?? new DateTime(2026, 3, 6, 9, 0, 0, DateTimeKind.Utc),
                XmlContent = "<xml/>",
            };
            notification.AssignTenant(tenant);
            ctx.Set<ArubaNotification>().Add(notification);
            _ = await ctx.SaveChangesAsync();
            return notification.Id;
        });
    }

    /// <summary>Reads a stored row.</summary>
    /// <typeparam name="T">The entity type.</typeparam>
    /// <param name="factory">The API factory.</param>
    /// <param name="id">The identifier.</param>
    /// <returns>The row.</returns>
    public static Task<T> ReadRowAsync<T>(this ApiFactory factory, Guid id)
        where T : class, FatturaFacile.Domain.Primitives.IEntity
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.Set<T>().IgnoreQueryFilters().AsNoTracking().SingleAsync(row => row.Id == id));
    }

    /// <summary>Posts a JSON body.</summary>
    /// <param name="client">The signed in client.</param>
    /// <param name="path">The path.</param>
    /// <param name="body">The body.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> PostJsonAsync(this HttpClient client, string path, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync(new Uri(path, UriKind.Relative), body);
    }

    /// <summary>Gets the data of a response that succeeded.</summary>
    /// <param name="response">The response.</param>
    /// <param name="expected">The status the response must have.</param>
    /// <returns>The data.</returns>
    public static Task<JsonElement> DataAsync(this HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        ArgumentNullException.ThrowIfNull(response);
        return DataCoreAsync(response, expected);
    }

    /// <summary>Uploads a financial communication.</summary>
    /// <param name="client">The signed in client.</param>
    /// <param name="type">The type, or <see langword="null"/> to leave it out.</param>
    /// <param name="content">The file, or <see langword="null"/> to leave it out.</param>
    /// <param name="user">The user of Aruba, if any.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> UploadCommunicationAsync(this HttpClient client, string? type, byte[]? content, string? user = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return UploadCommunicationCoreAsync(client, type, content, user);
    }

    private static async Task<string> AddDeniedCoreAsync(ApiFactory factory, Guid tenant)
    {
        var (_, email) = await factory.AddMemberAsync(tenant, "ArubaDenied", TenantRoles.Member, "deny:invoicing");
        return email;
    }

    private static async Task<JsonElement> DataCoreAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        var body = await response.ReadJsonAsync();
        Assert.Equal(expected, response.StatusCode);
        return body.GetProperty("data");
    }

    private static async Task<HttpResponseMessage> UploadCommunicationCoreAsync(HttpClient client, string? type, byte[]? content, string? user)
    {
        using var form = new MultipartFormDataContent();
        if (type is not null)
        {
            form.Add(new StringContent(type), "comunication_type");
        }

        if (user is not null)
        {
            form.Add(new StringContent(user), "aruba_user_id");
        }

        if (content is not null)
        {
            var file = new ByteArrayContent(content);
            file.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/zip");
            form.Add(file, "file", "comunicazione.zip");
        }

        return await client.PostAsync(new Uri(Root + "/financial-communications", UriKind.Relative), form);
    }
}
