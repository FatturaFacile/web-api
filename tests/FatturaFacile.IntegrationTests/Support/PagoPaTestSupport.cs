// <copyright file="PagoPaTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.PagoPaEbillHub;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Seeds and helpers of the PagoPA HTTP tests.</summary>
public static class PagoPaTestSupport
{
    /// <summary>The root of the routes.</summary>
    public const string Root = "/api/v1/fiscal/pagopa";

    /// <summary>The fiscal code of the creditor of the seeded configurations.</summary>
    public const string Creditor = "12345678901";

    /// <summary>A valid IBAN.</summary>
    public const string Iban = "IT60X0542811101000000123456";

    /// <summary>A second valid IBAN.</summary>
    public const string OtherIban = "IT02L1234512345123456789012";

    /// <summary>A fiscal code of a person, as the App IO needs it.</summary>
    public const string PersonFiscalCode = "RSSMRA80A01H501U";

    /// <summary>Creates a PagoPA configuration through the API.</summary>
    /// <param name="client">The client of the owner.</param>
    /// <param name="configure">Changes the body.</param>
    /// <returns>The identifier of the configuration.</returns>
    public static Task<string> CreateConfigAsync(this HttpClient client, Action<Dictionary<string, object?>>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateConfigCoreAsync(client, configure);
    }

    /// <summary>Creates a draft debt position through the API.</summary>
    /// <param name="client">The client of the owner.</param>
    /// <param name="config">The configuration.</param>
    /// <param name="configure">Changes the body.</param>
    /// <returns>The debt position.</returns>
    public static Task<JsonElement> CreatePositionAsync(this HttpClient client, string config, Action<Dictionary<string, object?>>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreatePositionCoreAsync(client, config, configure);
    }

    /// <summary>Adds a member of the company who is denied the PagoPA module.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <returns>The e-mail of the member.</returns>
    public static Task<string> AddPagoPaDeniedMemberAsync(this ApiFactory factory, Guid tenant) => factory.AddHubDeniedMemberAsync(tenant);

    /// <summary>Stores a PagoPA configuration of a company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="configure">Changes the row before it is stored.</param>
    /// <returns>The identifier of the row.</returns>
    public static Task<Guid> AddConfigRowAsync(this ApiFactory factory, Guid tenant, Action<PagoPaIntermediaryConfig>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var config = new PagoPaIntermediaryConfig
            {
                CreditorFiscalCode = Creditor,
                CreditorName = "Seeded creditor",
                StationId = "SEEDED" + Guid.NewGuid().ToString("N")[..8],
                IntermediaryId = "INTERM",
                SegregationCode = "01",
                WebhookSlug = Guid.NewGuid().ToString("N"),
            };
            configure?.Invoke(config);
            config.AssignTenant(tenant);
            ctx.Set<PagoPaIntermediaryConfig>().Add(config);
            _ = await ctx.SaveChangesAsync();
            return config.Id;
        });
    }

    /// <summary>Stores a debt position of a configuration.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="config">The configuration.</param>
    /// <param name="configure">Changes the row before it is stored.</param>
    /// <returns>The identifier of the row.</returns>
    public static Task<Guid> AddPositionRowAsync(this ApiFactory factory, Guid tenant, Guid config, Action<PagoPaDebtPosition>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var position = new PagoPaDebtPosition
            {
                ConfigId = config,
                Iuv = Guid.NewGuid().ToString("N")[..15],
                NoticeNumber = "3" + Guid.NewGuid().ToString("N")[..17],
                DebtorFullName = "Seeded debtor",
                AmountCents = 1000,
                DueDate = new DateOnly(2026, 7, 31),
            };
            configure?.Invoke(position);
            position.AssignTenant(tenant);
            ctx.Set<PagoPaDebtPosition>().Add(position);
            _ = await ctx.SaveChangesAsync();
            return position.Id;
        });
    }

    /// <summary>Stores the last number given out for a configuration.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="config">The configuration.</param>
    /// <param name="last">The last number.</param>
    /// <returns>A task.</returns>
    public static Task SetSequenceAsync(this ApiFactory factory, Guid tenant, Guid config, long last)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var sequence = new PagoPaIuvSequence { ConfigId = config, LastSequence = last };
            sequence.AssignTenant(tenant);
            ctx.Set<PagoPaIuvSequence>().Add(sequence);
            return await ctx.SaveChangesAsync();
        });
    }

    /// <summary>Reads the stored configurations of a tenant, without the query filters.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The tenant.</param>
    /// <returns>The rows, deleted ones included.</returns>
    public static Task<IReadOnlyList<PagoPaIntermediaryConfig>> ReadConfigRowsAsync(this ApiFactory factory, Guid tenant)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyList<PagoPaIntermediaryConfig>>(async ctx =>
            await ctx.Set<PagoPaIntermediaryConfig>().IgnoreQueryFilters().AsNoTracking().Where(c => c.TenantId == tenant).ToListAsync());
    }

    /// <summary>Reads the stored installments of a debt position, in order.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="position">The debt position.</param>
    /// <returns>The rows.</returns>
    public static Task<IReadOnlyList<PagoPaInstallment>> ReadInstallmentRowsAsync(this ApiFactory factory, Guid position)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyList<PagoPaInstallment>>(async ctx =>
            await ctx.Set<PagoPaInstallment>().IgnoreQueryFilters().AsNoTracking().Where(i => i.DebtPositionId == position).OrderBy(i => i.InstallmentNumber).ToListAsync());
    }

    /// <summary>Counts the stored debt positions of a tenant.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The tenant.</param>
    /// <returns>The number of rows.</returns>
    public static Task<int> CountPositionRowsAsync(this ApiFactory factory, Guid tenant)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.Set<PagoPaDebtPosition>().IgnoreQueryFilters().CountAsync(p => p.TenantId == tenant));
    }

    /// <summary>Stores a company of a tenant.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The tenant.</param>
    /// <returns>The identifier of the company.</returns>
    public static Task<Guid> AddPagoPaCompanyAsync(this ApiFactory factory, Guid tenant) => factory.AddCompanyRowAsync(tenant, "PagoPA Company AG");

    private static async Task<string> CreateConfigCoreAsync(HttpClient client, Action<Dictionary<string, object?>>? configure)
    {
        var body = new Dictionary<string, object?>
        {
            ["creditor_fiscal_code"] = Creditor,
            ["creditor_name"] = "Comune di Test",
            ["station_id"] = "STATION01",
            ["intermediary_id"] = "INTERM01",
            ["aux_digit"] = "3",
            ["segregation_code"] = "01",
            ["cbill_code"] = "ABC123",
            ["default_iban"] = Iban,
            ["api_key"] = "gpd-secret-key",
            ["app_io_service_id"] = "SERVICE01",
            ["app_io_api_key"] = "io-secret-key",
        };
        configure?.Invoke(body);
        using var response = await client.PostAsJsonAsync(new Uri(Root + "/configs", UriKind.Relative), body);
        return (await response.DataAsync(HttpStatusCode.Created)).Id();
    }

    private static async Task<JsonElement> CreatePositionCoreAsync(HttpClient client, string config, Action<Dictionary<string, object?>>? configure)
    {
        var body = new Dictionary<string, object?>
        {
            ["config_id"] = config,
            ["debtor_full_name"] = "Mario Rossi",
            ["debtor_fiscal_code"] = PersonFiscalCode,
            ["amount_cents"] = 12200,
            ["causale"] = "Rent",
            ["due_date"] = "2026-07-31",
        };
        configure?.Invoke(body);
        using var response = await client.PostAsJsonAsync(new Uri(Root + "/debt-positions", UriKind.Relative), body);
        return await response.DataAsync(HttpStatusCode.Created);
    }
}
