// <copyright file="ErpCalendarItems.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;
using FatturaFacile.Domain.Treasury;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Reads the ERP records a member publishes. Absences carry dates only; CRM meetings and field visits are not held by this platform.</summary>
/// <param name="employees">The employees.</param>
/// <param name="leaves">The leave requests.</param>
/// <param name="delegations">The F24 delegations.</param>
/// <param name="installments">The Swiss tax installments.</param>
/// <param name="gate">The module access gate.</param>
/// <param name="translator">The translator.</param>
public sealed class ErpCalendarItems(
    IRepository<Employee> employees,
    IRepository<LeaveRequest> leaves,
    IRepository<F24Delegation> delegations,
    IRepository<TaxSwissInstallment> installments,
    IModuleAccessGate gate,
    ITranslator translator)
{
    private const string TaxModule = "tax_payments";

    /// <summary>Lists the records of a kind inside the window.</summary>
    /// <param name="type">The record kind.</param>
    /// <param name="userId">The member.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="window">The window.</param>
    /// <param name="locale">The language of the titles.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The records.</returns>
    public Task<IReadOnlyList<ErpCalendarItem>> ListAsync(string type, Guid userId, Guid tenantId, CalendarWindow window, LocaleCode locale, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(window);
        return string.Equals(type, CalendarEntityTypes.Leave, StringComparison.Ordinal)
            ? LeavesAsync(userId, window, locale, cancellationToken)
            : DeadlinesAsync(userId, tenantId, window, locale, cancellationToken);
    }

    private static DateTime Midnight(DateOnly day) => day.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

    private static ErpCalendarItem Deadline(Guid id, string title, DateOnly day) =>
        new(id, new CalendarEventContent(title, string.Empty, Midnight(day), Midnight(day.AddDays(1)), AllDay: true, "free"));

    private async Task<string> TextAsync(string key, string fallback, LocaleCode locale, CancellationToken cancellationToken) =>
        await translator.TranslateAsync("collaboration_workspace.calendar." + key, locale, parameters: null, cancellationToken).ConfigureAwait(false) ?? fallback;

    private async Task<IReadOnlyList<ErpCalendarItem>> LeavesAsync(Guid userId, CalendarWindow window, LocaleCode locale, CancellationToken cancellationToken)
    {
        var mine = await employees.ListAsync(e => e.UserId == userId, cancellationToken).ConfigureAwait(false);
        if (mine.Count == 0)
        {
            return [];
        }

        List<Guid> ids = [.. mine.Select(e => e.Id)];
        var first = DateOnly.FromDateTime(window.From);
        var last = DateOnly.FromDateTime(window.To);
        var rows = await leaves.ListAsync(
            l => ids.Contains(l.EmployeeId) && l.Status == LeaveRequestStatuses.Approved && l.StartDate <= last && l.EndDate >= first,
            cancellationToken).ConfigureAwait(false);
        var title = await TextAsync("out_of_office", "Out of office", locale, cancellationToken).ConfigureAwait(false);

        // Only the dates reach the calendar: an absence is a masked out of office block.
        return [.. rows.Select(l => new ErpCalendarItem(l.Id, new CalendarEventContent(title, string.Empty, Midnight(l.StartDate), Midnight(l.EndDate.AddDays(1)), AllDay: true, "oof")))];
    }

    private async Task<IReadOnlyList<ErpCalendarItem>> DeadlinesAsync(Guid userId, Guid tenantId, CalendarWindow window, LocaleCode locale, CancellationToken cancellationToken)
    {
        if (!await gate.AllowsAsync(userId, tenantId, TaxModule, ModuleAccessLevel.Read, cancellationToken).ConfigureAwait(false))
        {
            return [];
        }

        var first = DateOnly.FromDateTime(window.From);
        var last = DateOnly.FromDateTime(window.To);
        var forms = await delegations.ListAsync(
            d => d.PaymentDate >= first && d.PaymentDate <= last && d.Status != F24DelegationStatuses.Paid && d.Status != F24DelegationStatuses.Settled,
            cancellationToken).ConfigureAwait(false);
        var due = await installments.ListAsync(
            i => i.DueDate >= first && i.DueDate <= last && i.Status != TaxInstallmentStatuses.Paid,
            cancellationToken).ConfigureAwait(false);
        var f24 = await TextAsync("f24_deadline", "Tax deadline: F24 payment", locale, cancellationToken).ConfigureAwait(false);
        var swiss = await TextAsync("swiss_deadline", "Tax deadline: tax installment", locale, cancellationToken).ConfigureAwait(false);
        return
        [
            .. forms.Select(d => Deadline(d.Id, f24, d.PaymentDate)),
            .. due.Select(i => Deadline(i.Id, swiss, i.DueDate)),
        ];
    }
}
