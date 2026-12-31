// <copyright file="AssociationFeePaymentRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Common;

/// <summary>
/// Records a payment of an instalment: numbered receipt, accounting through the sales flow, payment row and instalment state.
/// </summary>
/// <param name="settings">The settings.</param>
/// <param name="assignments">The fee assignments.</param>
/// <param name="members">The members.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="addresses">The addresses.</param>
/// <param name="receipts">The receipts.</param>
/// <param name="payments">The payments.</param>
/// <param name="sequence">The document sequence that numbers the receipts.</param>
/// <param name="protector">The secret protector.</param>
/// <param name="plans">The fee plans.</param>
/// <param name="courses">The courses.</param>
/// <param name="bridge">The accounting of the payment.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class AssociationFeePaymentRecorder(
    IRepository<AssociationSetting> settings,
    IRepository<AssociationFeeAssignment> assignments,
    IRepository<AssociationMember> members,
    IRepository<Contact> contacts,
    IRepository<ContactAddress> addresses,
    IRepository<AssociationReceipt> receipts,
    IRepository<AssociationFeePayment> payments,
    IDocumentSequence sequence,
    ISecretProtector protector,
    IRepository<AssociationFeePlan> plans,
    IRepository<AssociationCourse> courses,
    AssociationFeeLedgerBridge bridge)
{
    private const string ReceiptSequence = "association_receipt";

    private const string FullKind = "full";

    /// <summary>Records a payment. The caller runs it in a transaction and saves the changes.</summary>
    /// <param name="instalment">The tracked instalment.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="paidOn">The payment date.</param>
    /// <param name="method">The method.</param>
    /// <param name="reference">The external reference.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="receiptKind">The receipt kind asked for; the default of the settings when null.</param>
    /// <returns>The payment.</returns>
    public Task<AssociationFeePayment> RecordAsync(
        AssociationFeeInstalment instalment,
        decimal amount,
        DateOnly paidOn,
        string method,
        string? reference,
        CancellationToken cancellationToken,
        string? receiptKind = null)
    {
        ArgumentNullException.ThrowIfNull(instalment);
        return RecordCoreAsync(instalment, amount, paidOn, method, reference, receiptKind, cancellationToken);
    }

    private async Task<AssociationFeePayment> RecordCoreAsync(
        AssociationFeeInstalment instalment,
        decimal amount,
        DateOnly paidOn,
        string method,
        string? reference,
        string? receiptKind,
        CancellationToken cancellationToken)
    {
        if (string.Equals(instalment.Status, AssociationFeeInstalment.PaidStatus, StringComparison.Ordinal)
            || string.Equals(instalment.Status, AssociationFeeInstalment.CancelledStatus, StringComparison.Ordinal))
        {
            throw AssociationErrors.Conflict("associations.instalment_closed", "This fee is already closed.");
        }

        if (amount <= 0m || amount > instalment.Outstanding)
        {
            throw AssociationErrors.RuleViolation("associations.payment_exceeds_outstanding", "The payment exceeds what is still due.");
        }

        var assignment = await assignments.GetByIdAsync(instalment.FeeAssignmentId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Fee assignment not found.");
        var rows = await settings.ListAsync(_ => true, cancellationToken).ConfigureAwait(false);
        var setting = rows.Count > 0 ? rows[0] : new AssociationSetting();
        var kind = string.Equals(receiptKind ?? setting.DefaultReceiptKind, FullKind, StringComparison.Ordinal) ? FullKind : "simple";
        var holder = await HolderAsync(assignment, kind, cancellationToken).ConfigureAwait(false);
        var number = await sequence.NextAsync(ReceiptSequence, paidOn.Year, cancellationToken).ConfigureAwait(false);

        var receipt = new AssociationReceipt
        {
            Number = string.Create(CultureInfo.InvariantCulture, $"{setting.ReceiptPrefix}{paidOn.Year}-{number.SequentialNumber:0000}"),
            FiscalYear = paidOn.Year,
            SequentialNumber = number.SequentialNumber,
            Kind = kind,
            MemberId = assignment.MemberId,
            IssuedOn = paidOn,
            Amount = amount,
            Description = assignment.Description.Length > 255 ? assignment.Description[..255] : assignment.Description,
            HolderProtected = protector.Protect(JsonSerializer.Serialize(holder)),
        };
        await receipts.AddAsync(receipt, cancellationToken).ConfigureAwait(false);

        var payment = new AssociationFeePayment
        {
            FeeInstalmentId = instalment.Id,
            MemberId = assignment.MemberId,
            Amount = amount,
            PaidOn = paidOn,
            Method = method,
            Reference = reference is { Length: > 100 } ? reference[..100] : reference,
            ReceiptId = receipt.Id,
        };
        if (setting.LedgerEnabled)
        {
            var plan = assignment.FeePlanId is { } planId
                ? await plans.GetByIdAsync(planId, cancellationToken).ConfigureAwait(false)
                : null;
            var course = assignment.CourseId is { } courseId
                ? await courses.GetByIdAsync(courseId, cancellationToken).ConfigureAwait(false)
                : null;
            var accounting = await bridge.PostAsync(
                assignment,
                receipt.Number,
                amount,
                paidOn,
                method,
                payment.Reference,
                plan?.TaxRate ?? 0m,
                plan?.RevenueAccountId ?? setting.DefaultRevenueAccountId,
                course?.CostCenterId,
                cancellationToken).ConfigureAwait(false);
            payment.InvoiceId = accounting.InvoiceId;
            payment.PaymentId = accounting.PaymentId;
        }

        await payments.AddAsync(payment, cancellationToken).ConfigureAwait(false);

        instalment.PaidAmount += amount;
        instalment.Status = instalment.PaidAmount >= instalment.Amount ? AssociationFeeInstalment.PaidStatus : AssociationFeeInstalment.PartialStatus;
        return payment;
    }

    private async Task<ReceiptHolder> HolderAsync(AssociationFeeAssignment assignment, string kind, CancellationToken cancellationToken)
    {
        var member = await members.GetByIdAsync(assignment.MemberId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Member not found.");
        var contact = await contacts.GetByIdAsync(member.ContactId, cancellationToken).ConfigureAwait(false);
        var payer = assignment.PayerContactId == member.ContactId
            ? null
            : await contacts.GetByIdAsync(assignment.PayerContactId, cancellationToken).ConfigureAwait(false);
        var holder = new ReceiptHolder(contact?.DisplayName ?? string.Empty, payer?.DisplayName);
        if (!string.Equals(kind, FullKind, StringComparison.Ordinal))
        {
            return holder;
        }

        var billing = await addresses.ListAsync(a => a.ContactId == member.ContactId && a.Type == ContactAddressTypes.Billing, cancellationToken).ConfigureAwait(false);
        var address = billing.Count > 0 ? billing[0] : null;
        return holder with
        {
            TaxCode = protector.Reveal(member.TaxCodeProtected),
            BirthDate = protector.Reveal(member.BirthDateProtected),
            Email = contact?.Email,
            Address = address is null ? null : $"{address.Street} {address.HouseNumber}, {address.PostalCode} {address.City}",
        };
    }
}
