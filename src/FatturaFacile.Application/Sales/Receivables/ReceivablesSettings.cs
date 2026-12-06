// <copyright file="ReceivablesSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The receivables and credit settings of the tenant: the credit check mode and the overdue days that block a customer (the
/// "sales" preference group) and the default currency of the tenant.
/// </summary>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The current tenant.</param>
public sealed class ReceivablesSettings(IRepository<Tenant> tenants, ITenantProvider tenantProvider)
{
    private const string SalesGroup = "sales";
    private const string ModeKey = "credit_check_mode";
    private const string BlockDaysKey = "credit_block_overdue_days";
    private const string FallbackCurrency = "EUR";
    private static readonly string[] ValidModes = [CreditStatuses.ModeBlock, CreditStatuses.ModeWarn, CreditStatuses.ModeOff];

    /// <summary>
    /// Gets the credit check mode ("block", "warn" or "off"); "block" when none is stored or the value is not valid.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The mode.</returns>
    public async Task<string> CreditCheckModeAsync(CancellationToken cancellationToken)
    {
        var value = await SalesOptionAsync(ModeKey, cancellationToken).ConfigureAwait(false);
        var mode = value is { ValueKind: JsonValueKind.String } ? value.Value.GetString() : null;
        return mode is not null && ValidModes.Contains(mode, StringComparer.Ordinal) ? mode : CreditStatuses.ModeBlock;
    }

    /// <summary>
    /// Gets the days of delay after which a customer is blocked, when the tenant set them.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The days, or <see langword="null"/> when no threshold is set.</returns>
    public async Task<int?> BlockOverdueDaysAsync(CancellationToken cancellationToken)
    {
        var value = await SalesOptionAsync(BlockDaysKey, cancellationToken).ConfigureAwait(false);
        return value switch
        {
            { ValueKind: JsonValueKind.Number } number when number.TryGetInt32(out var days) => days,
            { ValueKind: JsonValueKind.String } text when int.TryParse(text.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var days) => days,
            _ => null,
        };
    }

    /// <summary>
    /// Gets the default currency of the tenant.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ISO code; "EUR" when the tenant has none.</returns>
    public async Task<string> DefaultCurrencyAsync(CancellationToken cancellationToken)
    {
        var tenant = await FindTenantAsync(cancellationToken).ConfigureAwait(false);
        return string.IsNullOrWhiteSpace(tenant?.DefaultCurrency) ? FallbackCurrency : tenant.DefaultCurrency;
    }

    private async Task<Tenant?> FindTenantAsync(CancellationToken cancellationToken) =>
        tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;

    private async Task<JsonElement?> SalesOptionAsync(string key, CancellationToken cancellationToken)
    {
        var tenant = await FindTenantAsync(cancellationToken).ConfigureAwait(false);
        var group = default(JsonElement);
        var found = tenant is not null && tenant.Preferences().TryGetValue(SalesGroup, out group);
        return found && group.ValueKind == JsonValueKind.Object && group.TryGetProperty(key, out var value) ? value : null;
    }
}
