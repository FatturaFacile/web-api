// <copyright file="SupplierBankChangeDesk.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Common.Validation;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Bank detail changes of suppliers, the classic payment fraud vector, so nothing is applied on a single word: a well
/// formed IBAN and one open request per supplier, a callback on a number already on file, and two different approvers,
/// none of them the requester. Only then the account of the supplier contact changes, with the last approval.
/// </summary>
/// <param name="store">The tables.</param>
/// <param name="context">The acting user, clock and paging.</param>
public sealed class SupplierBankChangeDesk(SupplierBankChangeStore store, SupplierPortalContext context)
{
    /// <summary>Approvals a change needs.</summary>
    public const int ApprovalsRequired = 2;

    /// <summary>Hides the middle of an IBAN.</summary>
    /// <param name="iban">The IBAN.</param>
    /// <returns>The first and last four characters around asterisks.</returns>
    public static string Mask(string iban)
    {
        ArgumentNullException.ThrowIfNull(iban);
        return iban.Length <= 8 ? new string('*', iban.Length) : string.Concat(iban.AsSpan(0, 4), new string('*', iban.Length - 8), iban.AsSpan(iban.Length - 4));
    }

    /// <summary>Presents a request to its supplier.</summary>
    /// <param name="change">The request.</param>
    /// <returns>The view.</returns>
    public static OwnBankChangeDto ToOwnDto(SupplierBankChange change)
    {
        ArgumentNullException.ThrowIfNull(change);
        var rejected = string.Equals(change.Status, SupplierPortalVocabulary.Rejected, StringComparison.Ordinal);
        return new OwnBankChangeDto(change.Id, change.Status, change.AccountHolder, Mask(change.Iban), change.CreatedAt, rejected ? change.RejectionReason : null);
    }

    /// <summary>Opens a request; the caller saves.</summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="input">The data.</param>
    /// <param name="source">internal or portal.</param>
    /// <param name="requestedBy">The user who entered it, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request.</returns>
    public Task<SupplierBankChange> OpenAsync(Supplier supplier, SupplierBankChangeInput input, string source, Guid? requestedBy, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        ArgumentNullException.ThrowIfNull(input);
        return OpenCoreAsync(supplier, input, source, requestedBy, cancellationToken);
    }

    /// <summary>Presents requests to the staff.</summary>
    /// <param name="changes">The requests.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views.</returns>
    public Task<IReadOnlyList<SupplierBankChangeDto>> PresentAsync(IReadOnlyList<SupplierBankChange> changes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(changes);
        return PresentCoreAsync(changes, cancellationToken);
    }

    /// <summary>Changes the account of the supplier; the caller saves.</summary>
    /// <param name="change">The fully approved request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ApplyAsync(SupplierBankChange change, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(change);
        return ApplyCoreAsync(change, cancellationToken);
    }

    private async Task<IReadOnlyList<SupplierBankChangeDto>> PresentCoreAsync(IReadOnlyList<SupplierBankChange> changes, CancellationToken cancellationToken)
    {
        var ids = changes.Select(c => c.Id).ToList();
        var supplierIds = changes.Select(c => c.SupplierId).ToList();
        var approvals = await store.Approvals.ListAsync(a => ids.Contains(a.RequestId), cancellationToken).ConfigureAwait(false);
        var names = (await store.Suppliers.ListAsync(s => supplierIds.Contains(s.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Id, s => s.CompanyName);
        return
        [
            .. changes.Select(c => new SupplierBankChangeDto(
                c.Id,
                c.SupplierId,
                names.GetValueOrDefault(c.SupplierId),
                c.Source,
                c.RequestedBy,
                c.AccountHolder,
                c.Iban,
                c.Bic,
                c.BankName,
                c.PreviousIban,
                c.Reason,
                c.Status,
                c.CallbackVerifiedAt,
                c.CallbackVerifiedBy,
                c.CallbackNote,
                ApprovalsRequired,
                [.. approvals.Where(a => a.RequestId == c.Id).OrderBy(a => a.DecidedAt).Select(a => new SupplierBankApprovalDto(a.UserId, a.Decision, a.Comment, a.DecidedAt))],
                c.DecidedAt,
                c.AppliedAt,
                c.RejectionReason,
                c.CreatedAt)),
        ];
    }

    private async Task<SupplierBankChange> OpenCoreAsync(Supplier supplier, SupplierBankChangeInput input, string source, Guid? requestedBy, CancellationToken cancellationToken)
    {
        var iban = IbanValidator.Normalize(input.Iban);
        if (!IbanValidator.IsValid(iban))
        {
            throw SupplierPortalErrors.Invalid("iban_invalid", "iban", "The IBAN is not valid.");
        }

        var contact = await ContactAsync(supplier, cancellationToken).ConfigureAwait(false);
        var previous = IbanValidator.Normalize(contact.Iban);
        if (string.Equals(previous, iban, StringComparison.Ordinal))
        {
            throw SupplierPortalErrors.Invalid("iban_unchanged", "iban", "The IBAN is the one already on file.");
        }

        var supplierId = supplier.Id;
        if (await store.Changes.AnyAsync(c => c.SupplierId == supplierId && c.Status == SupplierPortalVocabulary.Pending, cancellationToken).ConfigureAwait(false))
        {
            throw SupplierPortalErrors.Invalid("bank_change_open", "iban", "A bank detail request is already open.");
        }

        var change = new SupplierBankChange
        {
            SupplierId = supplier.Id,
            Source = source,
            RequestedBy = requestedBy,
            AccountHolder = input.AccountHolder ?? string.Empty,
            Iban = iban,
            Bic = string.IsNullOrWhiteSpace(input.Bic) ? null : input.Bic.ToUpperInvariant(),
            BankName = input.BankName,
            PreviousIban = previous.Length == 0 ? null : previous,
            Reason = input.Reason,
            Status = SupplierPortalVocabulary.Pending,
        };
        change.AssignTenant(supplier.TenantId);
        await store.Changes.AddAsync(change, cancellationToken).ConfigureAwait(false);
        return change;
    }

    private async Task<Contact> ContactAsync(Supplier supplier, CancellationToken cancellationToken)
    {
        var contact = await store.Contacts.GetByIdAsync(supplier.ContactId ?? supplier.Id, cancellationToken).ConfigureAwait(false);
        return contact ?? throw SupplierPortalErrors.Invalid("contact_missing", "supplier_id", "The supplier has no contact record to hold the account.");
    }

    private async Task ApplyCoreAsync(SupplierBankChange change, CancellationToken cancellationToken)
    {
        var supplier = await store.Suppliers.GetByIdAsync(change.SupplierId, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("supplier");
        var contact = await ContactAsync(supplier, cancellationToken).ConfigureAwait(false);

        // The old QR account must not stay behind the new one: payments with a QR reference would still reach it.
        var isQr = IbanValidator.IsSwissQrIban(change.Iban);
        contact.SetBanking(change.Iban, isQr ? change.Iban : null);
        store.Contacts.Update(contact);

        var supplierId = supplier.Id;
        foreach (var profile in await store.Profiles.ListAsync(p => p.SupplierId == supplierId, cancellationToken).ConfigureAwait(false))
        {
            profile.Iban = change.Iban;
            profile.IsQrIban = isQr;
            store.Profiles.Update(profile);
        }

        var metadata = JsonNode.Parse(supplier.Metadata) as JsonObject ?? [];
        metadata["bank"] = new JsonObject
        {
            ["account_holder"] = change.AccountHolder,
            ["bic"] = change.Bic,
            ["bank_name"] = change.BankName,
            ["changed_at"] = context.Now.ToString("O", CultureInfo.InvariantCulture),
        };
        supplier.SetMetadata(metadata.ToJsonString());
        store.Suppliers.Update(supplier);

        change.Status = "applied";
        change.DecidedAt = context.Now;
        change.AppliedAt = context.Now;
    }
}
