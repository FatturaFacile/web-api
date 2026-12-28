// <copyright file="NotificationThresholdEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Sdi;
using Invoice = FatturaFacile.Domain.Sales.Invoice;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>
/// Evaluates the active rules of the company. A rule notifies once per subject when the figure crosses the threshold, and
/// again only after it has dropped back and crossed it anew.
/// </summary>
/// <param name="rules">The rules.</param>
/// <param name="hits">The raised subjects.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="reorderRules">The stock rules.</param>
/// <param name="documents">The electronic documents.</param>
/// <param name="contacts">The customers.</param>
/// <param name="memberships">The members.</param>
/// <param name="dispatcher">The dispatcher.</param>
/// <param name="translator">The translator.</param>
/// <param name="tenant">The active company.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The injected collaborators of the evaluation.")]
public sealed class NotificationThresholdEvaluator(
    IRepository<NotificationAlertRule> rules,
    IRepository<NotificationAlertHit> hits,
    IRepository<Invoice> invoices,
    IRepository<StockReorderRule> reorderRules,
    IRepository<FpaDocument> documents,
    IRepository<Contact> contacts,
    IRepository<TenantMembership> memberships,
    NotificationDispatcher dispatcher,
    ITranslator translator,
    ITenantProvider tenant,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Runs one round.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of alerts raised.</returns>
    public async Task<int> EvaluateAsync(CancellationToken cancellationToken)
    {
        if (tenant.TenantId is not { } tenantId)
        {
            return 0;
        }

        var raised = 0;
        foreach (var rule in await rules.ListAsync(r => r.IsActive, cancellationToken).ConfigureAwait(false))
        {
            var ruleId = rule.Id;
            var breaches = await BreachesAsync(rule, tenantId, cancellationToken).ConfigureAwait(false);
            var known = await hits.ListAsync(h => h.RuleId == ruleId, cancellationToken).ConfigureAwait(false);

            // Subjects back under the threshold are rearmed.
            foreach (var hit in known.Where(h => !breaches.ContainsKey(h.SubjectId)))
            {
                hits.Remove(hit);
            }

            var fresh = breaches.Where(b => known.All(h => h.SubjectId != b.Key)).ToList();
            foreach (var (subject, _) in fresh)
            {
                await hits.AddAsync(new NotificationAlertHit { RuleId = ruleId, SubjectId = subject, FiredAt = clock.UtcNow }, cancellationToken).ConfigureAwait(false);
            }

            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            if (fresh.Count == 0)
            {
                continue;
            }

            var recipients = await RecipientsAsync(rule, tenantId, cancellationToken).ConfigureAwait(false);
            foreach (var (subject, value) in fresh)
            {
                var (body, url) = await MessageAsync(rule, subject, value, cancellationToken).ConfigureAwait(false);
                foreach (var userId in recipients)
                {
                    await dispatcher.DispatchAsync(new NotificationDispatch(userId, "notification_alert", rule.Category, rule.Name, body, url), cancellationToken).ConfigureAwait(false);
                }

                raised++;
            }
        }

        return raised;
    }

    private static bool IsAdministrator(TenantMembership member) =>
        string.Equals(member.Role, TenantRoles.Owner, StringComparison.Ordinal) || string.Equals(member.Role, TenantRoles.Admin, StringComparison.Ordinal);

    private static Dictionary<Guid, decimal> Single(Guid subject, decimal value, decimal threshold) =>
        value > threshold ? new Dictionary<Guid, decimal> { [subject] = value } : [];

    private async Task<Dictionary<Guid, decimal>> BreachesAsync(NotificationAlertRule rule, Guid tenantId, CancellationToken cancellationToken)
    {
        switch (rule.Metric)
        {
            case NotificationAlertMetrics.LowStockItemsCount:
                var low = await reorderRules.CountAsync(r => r.BelowMinimumSince != null, cancellationToken).ConfigureAwait(false);
                return Single(tenantId, low, rule.Threshold);
            case NotificationAlertMetrics.SdiRejectedCount:
                var rejected = await documents.CountAsync(d => d.Status == FpaStatuses.Rejected, cancellationToken).ConfigureAwait(false);
                return Single(tenantId, rejected, rule.Threshold);
            default:
                return await InvoiceBreachesAsync(rule, tenantId, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<Dictionary<Guid, decimal>> InvoiceBreachesAsync(NotificationAlertRule rule, Guid tenantId, CancellationToken cancellationToken)
    {
        var currency = rule.Currency;
        string[] excluded = [InvoiceTypes.Proforma, InvoiceTypes.CreditNote];
        var unpaid = await invoices.ListAsync(
            i => i.PaymentStatus != InvoiceStatuses.Paid && i.Status != InvoiceStatuses.Draft && !excluded.Contains(i.InvoiceType),
            cancellationToken).ConfigureAwait(false);
        var open = unpaid.Where(i => currency is null || string.Equals(i.Currency, currency, StringComparison.Ordinal)).ToList();
        if (!string.Equals(rule.Metric, NotificationAlertMetrics.CustomerOverdueTotal, StringComparison.Ordinal))
        {
            return Single(tenantId, open.Sum(i => i.TotalGross - i.TotalPaid), rule.Threshold);
        }

        var today = DateOnly.FromDateTime(clock.UtcNow);
        return open.Where(i => i.DueDate < today)
            .GroupBy(i => i.ContactId)
            .Select(g => (Contact: g.Key, Due: g.Sum(i => i.TotalGross - i.TotalPaid)))
            .Where(g => g.Due > rule.Threshold)
            .ToDictionary(g => g.Contact, g => g.Due);
    }

    private async Task<List<Guid>> RecipientsAsync(NotificationAlertRule rule, Guid tenantId, CancellationToken cancellationToken)
    {
        var chosen = JsonSerializer.Deserialize<List<Guid>>(rule.RecipientsJson) ?? [];
        var members = await memberships.ListAsync(m => m.TenantId == tenantId && m.SuspendedAt == null, cancellationToken).ConfigureAwait(false);
        return [.. members.Where(m => chosen.Count > 0 ? chosen.Contains(m.UserId) : IsAdministrator(m)).Select(m => m.UserId)];
    }

    private async Task<(string Body, string Url)> MessageAsync(NotificationAlertRule rule, Guid subject, decimal value, CancellationToken cancellationToken)
    {
        var isCount = string.Equals(rule.Metric, NotificationAlertMetrics.LowStockItemsCount, StringComparison.Ordinal)
            || string.Equals(rule.Metric, NotificationAlertMetrics.SdiRejectedCount, StringComparison.Ordinal);
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["value"] = value.ToString(isCount ? "0" : "0.00", CultureInfo.InvariantCulture),
            ["limit"] = rule.Threshold.ToString("0.##", CultureInfo.InvariantCulture),
            ["currency"] = rule.Currency ?? string.Empty,
        };
        var url = rule.Metric switch
        {
            NotificationAlertMetrics.LowStockItemsCount => "/inventory/stock",
            NotificationAlertMetrics.SdiRejectedCount => "/sdi/documents",
            NotificationAlertMetrics.OpenInvoicesTotal => "/invoicing/invoices",
            _ => "/crm/clients",
        };
        if (string.Equals(rule.Metric, NotificationAlertMetrics.CustomerOverdueTotal, StringComparison.Ordinal))
        {
            var customer = await contacts.GetByIdAsync(subject, cancellationToken).ConfigureAwait(false);
            parameters["customer"] = customer?.DisplayName ?? subject.ToString();
        }

        var body = await translator.TranslateAsync("platform_notifications.alert." + rule.Metric, locale: null, parameters, cancellationToken).ConfigureAwait(false)
            ?? $"{rule.Metric}: {parameters["value"]} (limit {parameters["limit"]})";
        return (body, url);
    }
}
