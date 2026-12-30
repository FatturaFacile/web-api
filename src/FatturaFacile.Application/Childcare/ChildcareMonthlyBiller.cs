// <copyright file="ChildcareMonthlyBiller.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Childcare;

/// <summary>
/// Bills one child for a month: fee plan, meals and activities, less the cantonal subsidy, invoiced to the billing contact. The
/// invoice carries the reference code of the child, never the name, and follows the ordinary e-invoicing rules.
/// </summary>
/// <param name="repositories">The childcare records read by the calculation.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="tenants">The companies.</param>
/// <param name="tenantProvider">The active company.</param>
/// <param name="protector">The field protection.</param>
/// <param name="issuer">The service that numbers and issues a sales document.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ChildcareMonthlyBiller(
    ChildcareBillingStores repositories,
    IRepository<Contact> contacts,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    ISecretProtector protector,
    InvoiceIssuer issuer,
    IUnitOfWork unitOfWork)
{
    private const int DueDays = 30;

    /// <summary>Bills a child in its own transaction.</summary>
    /// <param name="child">The child.</param>
    /// <param name="period">The month, yyyy-MM.</param>
    /// <param name="start">The first day of the month.</param>
    /// <param name="invoiceDate">The date of the invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bill, or null when the month is already billed.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The bill cannot be computed safely.</exception>
    public Task<ChildcareMonthlyBill?> BillAsync(ChildcareChild child, string period, DateOnly start, DateOnly invoiceDate, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(child);
        ArgumentNullException.ThrowIfNull(period);
        return BillInTransactionAsync(child, period, start, invoiceDate, cancellationToken);
    }

    private static decimal Round(decimal value) => decimal.Round(value, 2, MidpointRounding.AwayFromZero);

    private async Task<ChildcareMonthlyBill?> BillInTransactionAsync(ChildcareChild child, string period, DateOnly start, DateOnly invoiceDate, CancellationToken cancellationToken)
    {
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            try
            {
                var bill = await ComputeAsync(child, period, start, invoiceDate, cancellationToken).ConfigureAwait(false);
                if (bill is not null)
                {
                    await repositories.Bills.AddAsync(bill, cancellationToken).ConfigureAwait(false);
                    _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                    await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
                }

                return bill;
            }
            catch (Exception)
            {
                unitOfWork.DiscardChanges();
                throw;
            }
        }
    }

    private async Task<ChildcareMonthlyBill?> ComputeAsync(ChildcareChild child, string period, DateOnly start, DateOnly invoiceDate, CancellationToken cancellationToken)
    {
        if (await repositories.Bills.AnyAsync(b => b.ChildId == child.Id && b.Period == period, cancellationToken).ConfigureAwait(false))
        {
            return null;
        }

        var end = start.AddMonths(1).AddDays(-1);
        var fees = await repositories.ChildFees
            .ListAsync(f => f.ChildId == child.Id && f.ValidFrom <= end && (f.ValidTo == null || f.ValidTo >= start), cancellationToken)
            .ConfigureAwait(false);
        var fee = fees.OrderByDescending(f => f.ValidFrom).ThenByDescending(f => f.CreatedAt).FirstOrDefault()
            ?? throw ChildcareErrors.RuleViolation("childcare.no_fee_plan", "No fee plan for the month.");
        var plan = await repositories.FeePlans.GetByIdAsync(fee.FeePlanId, cancellationToken).ConfigureAwait(false)
            ?? throw ChildcareErrors.RuleViolation("childcare.no_fee_plan", "No fee plan for the month.");

        var presentDays = (await repositories.Attendances
                .ListAsync(a => a.ChildId == child.Id && a.Status == ChildcareAttendanceStatuses.Present && a.Date >= start && a.Date <= end, cancellationToken)
                .ConfigureAwait(false))
            .Select(a => a.Date)
            .ToList();
        var weeklyPlans = await repositories.WeeklyPlans.ListAsync(p => p.ChildId == child.Id, cancellationToken).ConfigureAwait(false);
        var meals = presentDays.Sum(day => ChildcareDayReader.PlannedMeals(weeklyPlans, day).Count);
        var reference = $"{child.ReferenceCode} {period}";

        List<InvoiceLineDraft> lines = [];
        if (string.Equals(plan.Basis, "monthly_flat", StringComparison.Ordinal))
        {
            lines.Add(new InvoiceLineDraft($"Fee {reference}", 1m, plan.Amount, plan.TaxRate));
        }
        else if (presentDays.Count > 0)
        {
            lines.Add(new InvoiceLineDraft($"Days of care {reference}", presentDays.Count, plan.Amount, plan.TaxRate));
        }

        if (meals > 0 && plan.MealAmount > 0)
        {
            lines.Add(new InvoiceLineDraft($"Meals {reference}", meals, plan.MealAmount, plan.TaxRate));
        }

        await AddActivitiesAsync(lines, child.Id, reference, start, end, cancellationToken).ConfigureAwait(false);
        var gross = lines.Sum(l => Round(l.Quantity * l.UnitPrice));
        var (rule, subsidy) = await SubsidyAsync(child, start, presentDays.Count, gross, cancellationToken).ConfigureAwait(false);
        if (subsidy > 0)
        {
            lines.Add(new InvoiceLineDraft($"Subsidy {rule!.Canton} {reference}", 1m, -subsidy, plan.TaxRate));
        }

        var net = gross - subsidy;
        var invoiceId = net > 0
            ? await IssueInvoiceAsync(child, plan.Currency, invoiceDate, "Childcare " + reference, lines, cancellationToken).ConfigureAwait(false)
            : (Guid?)null;
        return new ChildcareMonthlyBill
        {
            ChildId = child.Id,
            Period = period,
            AttendedDays = presentDays.Count,
            Meals = meals,
            GrossAmount = gross,
            SubsidyAmount = subsidy,
            NetAmount = net,
            SubsidyRuleId = rule?.Id,
            InvoiceId = invoiceId,
        };
    }

    private async Task AddActivitiesAsync(List<InvoiceLineDraft> lines, Guid childId, string reference, DateOnly start, DateOnly end, CancellationToken cancellationToken)
    {
        var enrolments = await repositories.Enrolments
            .ListAsync(e => e.ChildId == childId && e.ValidFrom <= end && (e.ValidTo == null || e.ValidTo >= start), cancellationToken)
            .ConfigureAwait(false);
        var ids = enrolments.Select(e => e.ActivityId).ToList();
        var activities = (await repositories.Activities.ListAsync(a => ids.Contains(a.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(a => a.Id);
        foreach (var enrolment in enrolments)
        {
            if (activities.TryGetValue(enrolment.ActivityId, out var activity) && activity.MonthlyFee > 0)
            {
                lines.Add(new InvoiceLineDraft($"{activity.Name} {reference}", 1m, activity.MonthlyFee, activity.TaxRate));
            }
        }
    }

    private async Task<(ChildcareSubsidyRule? Rule, decimal Subsidy)> SubsidyAsync(ChildcareChild child, DateOnly start, int attendedDays, decimal gross, CancellationToken cancellationToken)
    {
        if (child.SubsidyCanton is not { } canton)
        {
            return (null, 0m);
        }

        var rules = await repositories.SubsidyRules
            .ListAsync(r => r.Canton == canton && r.ValidFrom <= start && (r.ValidTo == null || r.ValidTo >= start), cancellationToken)
            .ConfigureAwait(false);
        var rule = rules.OrderByDescending(r => r.ValidFrom).ThenByDescending(r => r.CreatedAt).FirstOrDefault()
            ?? throw ChildcareErrors.RuleViolation(
                "childcare.no_subsidy_rule",
                $"No subsidy rule of canton {canton} for the month.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["canton"] = canton });
        var inputs = child.SubsidyInputsProtected is { } stored
            ? JsonSerializer.Deserialize<Dictionary<string, decimal>>(protector.Unprotect(stored))
            : null;
        return (rule, ChildcareSubsidyCalculator.Calculate(rule, inputs, child.ReferenceCode, attendedDays, gross));
    }

    private async Task<Guid> IssueInvoiceAsync(ChildcareChild child, string currency, DateOnly date, string notes, IReadOnlyList<InvoiceLineDraft> lines, CancellationToken cancellationToken)
    {
        var contact = await contacts.GetByIdAsync(child.BillingContactId, cancellationToken).ConfigureAwait(false)
            ?? throw ChildcareErrors.RuleViolation("childcare.no_billing_contact", "The billing contact no longer exists.");
        var tenant = tenantProvider.TenantId is { } tenantId ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        var jurisdiction = string.Equals(tenant?.Country, Invoice.JurisdictionSwitzerland, StringComparison.OrdinalIgnoreCase)
            ? Invoice.JurisdictionSwitzerland
            : Invoice.JurisdictionItaly;
        var invoice = await issuer.IssueAsync(
            contact.Id,
            InvoiceTypes.Standard,
            date,
            currency,
            created =>
            {
                created.SetFiscalFlags(jurisdiction, splitPayment: false, reverseCharge: false);
                created.SetFiscalOptions(stampDutyApplied: false, stampDutyCharged: true, enasarcoEnabled: false, enasarcoAgentType: null);
                created.SetDueDate(date.AddDays(DueDays));
                created.SetNotes(notes);
                created.SetLocale(contact.DocumentLanguage);
            },
            lines,
            cancellationToken).ConfigureAwait(false);
        return invoice.Id;
    }
}
