// <copyright file="RtiStatementService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Reports.Links;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.VatCompliance;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ReturnableItems;
using Microsoft.Extensions.Options;
using ITabularPdfRenderer = FatturaFacile.Application.Common.Interfaces.ITabularPdfRenderer;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Builds, prints and sends the custody statement.</summary>
/// <param name="movements">Custody movements of the company.</param>
/// <param name="allocations">Links between returns and the dispatches they close.</param>
/// <param name="units">Serialized units of the company.</param>
/// <param name="balances">Custody balances of the company.</param>
/// <param name="links">The links.</param>
/// <param name="contacts">Contacts of the company.</param>
/// <param name="views">Builds the read models.</param>
/// <param name="texts">Reads the seeded texts.</param>
/// <param name="calendar">Calendar of the company.</param>
/// <param name="clock">Supplies the current time.</param>
/// <param name="renderer">The renderer.</param>
/// <param name="mailer">The mailer.</param>
/// <param name="options">The options.</param>
[method: System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "Injected dependencies.")]
public sealed class RtiStatementService(
    IRepository<RtiCustodyMovement> movements,
    IRepository<RtiMovementAllocation> allocations,
    IRepository<RtiSerializedUnit> units,
    IRepository<RtiCustodyBalance> balances,
    IRepository<RtiPortalLink> links,
    IRepository<Contact> contacts,
    RtiViews views,
    RtiTexts texts,
    ITenantCalendar calendar,
    IDateTimeProvider clock,
    ITabularPdfRenderer renderer,
    IRtiStatementMailer mailer,
    IOptions<ReportLinkOptions> options)
{
    private const int LinkTtlDays = 30;

    /// <summary>The hash under which a portal token is stored.</summary>
    /// <param name="token">Token of the portal link.</param>
    /// <returns>The hash stored in place of the token.</returns>
    public static string Hash(string token)
    {
        ArgumentNullException.ThrowIfNull(token);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }

    /// <summary>The statement of a counterparty today.</summary>
    /// <param name="counterpartyType">Counterparty kind: customer, supplier or carrier.</param>
    /// <param name="counterpartyId">Identifier of the counterparty contact.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the statement.</returns>
    /// <exception cref="EntityNotFoundException">Thrown when the operation is refused.</exception>
    public async Task<RtiStatementDto> BuildAsync(string counterpartyType, Guid counterpartyId, CancellationToken cancellationToken)
    {
        var contact = await contacts.GetByIdAsync(counterpartyId, cancellationToken).ConfigureAwait(false) ?? throw RtiViolations.NotFound("COUNTERPARTY_NOT_FOUND");
        var asOf = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var types = await views.TypesAsync(cancellationToken).ConfigureAwait(false);
        var all = await movements.ListAsync(m => m.CounterpartyType == counterpartyType && m.CounterpartyId == counterpartyId, cancellationToken).ConfigureAwait(false);
        var open = all
            .Where(m => !m.IsFullyClosed && m.RemainingOpenQuantity > 0m && RtiVocabulary.OpeningMovements.Contains(m.MovementType, StringComparer.Ordinal) && m.MovementDate <= asOf)
            .OrderBy(m => m.MovementDate).ThenBy(m => m.MovementNumber, StringComparer.Ordinal)
            .ToList();
        var unitIds = open.Where(m => m.UnitId != null).Select(m => m.UnitId!.Value).ToList();
        var serials = (await units.ListAsync(u => unitIds.Contains(u.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(u => u.Id, u => u.SerialNumber);
        var aging = new Dictionary<string, decimal>(StringComparer.Ordinal)
        {
            ["within_free"] = 0m,
            ["overdue_1_30"] = 0m,
            ["overdue_31_60"] = 0m,
            ["overdue_61_90"] = 0m,
            ["overdue_over_90"] = 0m,
        };
        var accrued = new Dictionary<string, decimal>(StringComparer.Ordinal);
        var lines = new List<RtiStatementLineDto>();
        foreach (var m in open)
        {
            var type = types[m.ContainerTypeId];
            var held = DemurrageMath.DaysHeld(m.MovementDate, asOf);
            var overdue = DemurrageMath.OverdueDays(held, m.FreeDaysApplied, m.GraceDaysApplied);
            var amount = DemurrageMath.Amount(m.RemainingOpenQuantity, DemurrageMath.BillableDays(held, m.FreeDaysApplied, m.GraceDaysApplied, m.DemurrageBilledDays), m.DailyRateApplied);
            lines.Add(new RtiStatementLineDto(
                m.Id,
                m.MovementNumber,
                type.Id,
                type.Code,
                type.Name,
                m.UnitId is { } unitId ? serials.GetValueOrDefault(unitId) : null,
                m.RemainingOpenQuantity,
                m.MovementDate,
                m.FreeDaysApplied + m.GraceDaysApplied,
                m.FreeUntilDate,
                held,
                m.FreeDaysApplied + m.GraceDaysApplied - held,
                overdue,
                overdue > 0,
                m.DailyRateApplied,
                amount,
                m.Currency));
            var bucket = overdue switch
            {
                0 => "within_free",
                <= 30 => "overdue_1_30",
                <= 60 => "overdue_31_60",
                <= 90 => "overdue_61_90",
                _ => "overdue_over_90",
            };
            aging[bucket] += m.RemainingOpenQuantity;
            accrued[m.Currency] = accrued.GetValueOrDefault(m.Currency) + amount;
        }

        var byId = all.ToDictionary(m => m.Id);
        var ids = byId.Keys.ToList();
        foreach (var a in await allocations.ListAsync(a => a.BillingId == null && ids.Contains(a.OutboundMovementId), cancellationToken).ConfigureAwait(false))
        {
            var outbound = byId[a.OutboundMovementId];
            var amount = DemurrageMath.Amount(a.Quantity, DemurrageMath.BillableDays(a.DaysHeld, outbound.FreeDaysApplied, outbound.GraceDaysApplied, a.AlreadyBilledDays), outbound.DailyRateApplied);
            accrued[outbound.Currency] = accrued.GetValueOrDefault(outbound.Currency) + amount;
        }

        return new RtiStatementDto(
            counterpartyType,
            counterpartyId,
            contact.DisplayName,
            contact.Email,
            asOf,
            lines,
            aging,
            lines.Sum(l => l.Quantity),
            lines.Where(l => l.IsOverdue).Sum(l => l.Quantity),
            accrued);
    }

    /// <summary>The printable statement.</summary>
    /// <param name="statement">The statement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the bytes of the document.</returns>
    public Task<byte[]> PdfAsync(RtiStatementDto statement, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(statement);
        return PdfCoreAsync(statement, cancellationToken);
    }

    /// <summary>Creates a portal link and mails it with the statement.</summary>
    /// <param name="counterpartyType">Counterparty kind: customer, supplier or carrier.</param>
    /// <param name="counterpartyId">Identifier of the counterparty contact.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the statement sent.</returns>
    /// <exception cref="BusinessRuleViolationException">Thrown when the operation is refused.</exception>
    public async Task<RtiStatementSentDto> SendAsync(string counterpartyType, Guid counterpartyId, CancellationToken cancellationToken)
    {
        var statement = await BuildAsync(counterpartyType, counterpartyId, cancellationToken).ConfigureAwait(false);
        var email = statement.CounterpartyEmail?.Trim();
        if (string.IsNullOrEmpty(email))
        {
            throw RtiViolations.Rule("COUNTERPARTY_HAS_NO_EMAIL", ("counterparty_id", counterpartyId));
        }

        var token = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(24));
        var expires = clock.UtcNow.AddDays(LinkTtlDays);
        await links.AddAsync(
            new RtiPortalLink { CounterpartyType = counterpartyType, CounterpartyId = counterpartyId, TokenHash = Hash(token), ExpiresAt = expires },
            cancellationToken).ConfigureAwait(false);
        var url = options.Value.FrontendUrl.TrimEnd('/') + "/rti-portal/" + token;
        var subject = await texts.TextAsync("STATEMENT.MAIL_SUBJECT", cancellationToken).ConfigureAwait(false);
        var body = await texts.TextAsync("STATEMENT.MAIL_BODY", cancellationToken, ("name", statement.CounterpartyName)).ConfigureAwait(false);
        var pdf = await PdfAsync(statement, cancellationToken).ConfigureAwait(false);
        var sent = await mailer.SendAsync(email, subject, body + "\n" + url, pdf, cancellationToken).ConfigureAwait(false);
        if (sent)
        {
            var held = await balances.ListAsync(b => b.CounterpartyType == counterpartyType && b.CounterpartyId == counterpartyId, cancellationToken).ConfigureAwait(false);
            foreach (var balance in held)
            {
                balance.LastStatementSentAt = clock.UtcNow;
                balances.Update(balance);
            }
        }

        return new RtiStatementSentDto(sent, email, url);
    }

    private static IReadOnlyList<string> Row(RtiStatementLineDto l) =>
    [
        l.MovementNumber,
        l.ContainerTypeName,
        l.SerialNumber ?? string.Empty,
        l.Quantity.ToString("0.###", CultureInfo.InvariantCulture),
        l.Since.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
        l.FreeUntil?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) ?? string.Empty,
        l.DaysRemaining.ToString(CultureInfo.InvariantCulture),
        l.Accrued.ToString("0.00", CultureInfo.InvariantCulture) + " " + l.Currency,
    ];

    private async Task<byte[]> PdfCoreAsync(RtiStatementDto statement, CancellationToken cancellationToken)
    {
        var headers = new List<string>();
        foreach (var key in new[] { "COL_MOVEMENT", "COL_TYPE", "COL_SERIAL", "COL_QUANTITY", "COL_SINCE", "COL_FREE_UNTIL", "COL_DAYS_LEFT", "COL_ACCRUED" })
        {
            headers.Add(await texts.TextAsync("STATEMENT." + key, cancellationToken).ConfigureAwait(false));
        }

        var rows = statement.Lines.Select(Row).ToList();
        var title = await texts.TextAsync("STATEMENT.TITLE", cancellationToken).ConfigureAwait(false);
        var asOf = await texts.TextAsync("STATEMENT.AS_OF", cancellationToken, ("date", statement.AsOf.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture))).ConfigureAwait(false);
        var note = await texts.TextAsync("STATEMENT.NOTE", cancellationToken).ConfigureAwait(false);
        return await renderer.RenderAsync(new TabularPdfDocument(title, statement.CounterpartyName + " - " + asOf, headers, rows, [note]), 1, cancellationToken).ConfigureAwait(false);
    }
}
