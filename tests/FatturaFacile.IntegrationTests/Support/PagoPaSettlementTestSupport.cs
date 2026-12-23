// <copyright file="PagoPaSettlementTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.PagoPaEbillHub;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Seeds and helpers of the HTTP tests of the receipts, the flows of the settlement and the reconciliation of PagoPA.</summary>
public static class PagoPaSettlementTestSupport
{
    /// <summary>The receipts route.</summary>
    public const string Receipts = PagoPaTestSupport.Root + "/rt-receipts";

    /// <summary>The flows route.</summary>
    public const string Flows = PagoPaTestSupport.Root + "/fdr-flows";

    /// <summary>The reconciliation route.</summary>
    public const string Reconciliation = PagoPaTestSupport.Root + "/reconciliation";

    /// <summary>Builds the JSON of a receipt.</summary>
    /// <param name="config">The configuration.</param>
    /// <param name="iuv">The payment identifier.</param>
    /// <param name="cents">What was paid.</param>
    /// <param name="ccp">The payment context code.</param>
    /// <returns>The body of the request.</returns>
    public static IDictionary<string, object?> ReceiptBody(string config, string iuv, long cents, string ccp = "CCP-1") => new Dictionary<string, object?>(StringComparer.Ordinal)
    {
        ["config_id"] = config,
        ["format"] = "json",
        ["payload"] = JsonSerializer.Serialize(new Dictionary<string, object?>
        {
            ["iuv"] = iuv,
            ["ccp"] = ccp,
            ["paid_amount_cents"] = cents,
            ["fee_cents"] = 25,
            ["psp_id"] = "PSP1",
            ["psp_name"] = "Bank",
            ["payment_timestamp"] = "2026-05-04T10:00:00Z",
        }),
    };

    /// <summary>Builds the JSON of a flow of the settlement.</summary>
    /// <param name="flowId">The identifier of the flow.</param>
    /// <param name="total">The total the flow states.</param>
    /// <param name="lines">The payment lines: payment identifier and amount in cents.</param>
    /// <returns>The JSON.</returns>
    public static string FlowJson(string flowId, long total, params (string Iuv, long Cents)[] lines) =>
        JsonSerializer.Serialize(new Dictionary<string, object?>
        {
            ["flow_id"] = flowId,
            ["iur"] = "IUR-" + flowId,
            ["flow_date"] = "2026-05-05",
            ["regulation_date"] = "2026-05-06",
            ["psp_id"] = "PSP1",
            ["psp_name"] = "Bank",
            ["total_payments_count"] = lines.Length,
            ["total_amount_cents"] = total,
            ["payments"] = lines.Select(l => new Dictionary<string, object?> { ["iuv"] = l.Iuv, ["paid_amount_cents"] = l.Cents, ["outcome_code"] = "0" }).ToArray(),
        });

    /// <summary>Imports a flow of the settlement through the API.</summary>
    /// <param name="client">The client of the owner.</param>
    /// <param name="config">The configuration.</param>
    /// <param name="json">The flow.</param>
    /// <returns>The imported flow.</returns>
    public static Task<JsonElement> ImportFlowAsync(this HttpClient client, string config, string json)
    {
        ArgumentNullException.ThrowIfNull(client);
        return SendFlowAsync(client, config, json);
    }

    /// <summary>Stores a line of a bank statement.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The company.</param>
    /// <param name="amount">The amount of the movement.</param>
    /// <param name="direction">"credit" or "debit".</param>
    /// <param name="bookingDate">The booking date.</param>
    /// <param name="reference">The reference of the movement, which carries the IUR of a flow.</param>
    /// <returns>The identifier of the line.</returns>
    public static Task<Guid> AddBankCreditAsync(this ApiFactory factory, Guid tenant, decimal amount, string direction = BankingVocabulary.Credit, DateOnly? bookingDate = null, string? reference = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var date = bookingDate ?? new DateOnly(2026, 5, 6);
            var statement = new BankStatement(BankingVocabulary.Camt053, "CH9300762011623852957", date, "EUR");
            statement.AssignTenant(tenant);
            _ = ctx.Set<BankStatement>().Add(statement);
            var line = new BankStatementLine(statement.Id, 1, date, direction, amount, "EUR", "dedupe-" + Guid.NewGuid().ToString("N"));
            line.AssignTenant(tenant);
            line.SetDetails(reference, qrReference: null, description: null, counterpartName: null, counterpartIban: null, entryReference: null, feeAmount: 0m);
            _ = ctx.Set<BankStatementLine>().Add(line);
            _ = await ctx.SaveChangesAsync();
            return line.Id;
        });
    }

    /// <summary>Reads a stored line of a bank statement.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="id">The line.</param>
    /// <returns>The stored line.</returns>
    public static Task<BankStatementLine> ReadBankLineAsync(this ApiFactory factory, Guid id)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.Set<BankStatementLine>().IgnoreQueryFilters().AsNoTracking().SingleAsync(l => l.Id == id));
    }

    /// <summary>Reads a stored debt position.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="id">The debt position.</param>
    /// <returns>The row.</returns>
    public static Task<PagoPaDebtPosition> ReadPositionRowAsync(this ApiFactory factory, Guid id)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.Set<PagoPaDebtPosition>().IgnoreQueryFilters().AsNoTracking().SingleAsync(p => p.Id == id));
    }

    private static async Task<JsonElement> SendFlowAsync(HttpClient client, string config, string json)
    {
        using var response = await client.PostJsonAsync(Flows + "/import", new { config_id = config, payload = json });
        return await response.HubDataAsync(HttpStatusCode.Created);
    }
}
