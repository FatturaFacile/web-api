// <copyright file="SupplierProfileChangeHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The buyer review of master data changes.</summary>
/// <param name="changes">The requests.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="activity">The activity recorder.</param>
/// <param name="context">The acting user, clock and paging.</param>
public sealed class SupplierProfileChangeHandlers(
    IRepository<SupplierProfileChange> changes,
    IRepository<Supplier> suppliers,
    IRepository<Contact> contacts,
    SupplierActivityRecorder activity,
    SupplierPortalContext context)
    : IRequestHandler<ListProfileChangesQuery, GridPagedResult<ProfileChangeDto>>,
      IRequestHandler<ReviewProfileChangeCommand, ProfileChangeDto>
{
    /// <summary>Presents a change request.</summary>
    /// <param name="c">The request.</param>
    /// <returns>The view.</returns>
    public static ProfileChangeDto ToDto(SupplierProfileChange c)
    {
        ArgumentNullException.ThrowIfNull(c);
        (string Field, string? Previous, string? Requested)[] values =
        [
            ("company_name", c.PreviousCompanyName, c.CompanyName),
            ("email", c.PreviousEmail, c.Email),
            ("phone", c.PreviousPhone, c.Phone),
            ("pec", c.PreviousPec, c.Pec),
            ("sdi_code", c.PreviousSdiCode, c.SdiCode),
        ];
        var changed = values.Where(v => !string.IsNullOrWhiteSpace(v.Requested)).ToList();
        return new ProfileChangeDto(
            c.Id,
            c.SupplierId,
            c.Status,
            changed.ToDictionary(v => v.Field, v => v.Previous, StringComparer.Ordinal),
            changed.ToDictionary(v => v.Field, v => v.Requested, StringComparer.Ordinal),
            c.Reason,
            c.DecidedAt,
            c.RejectionReason,
            c.CreatedAt);
    }

    /// <inheritdoc/>
    public Task<GridPagedResult<ProfileChangeDto>> Handle(ListProfileChangesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = changes.Query();
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(c => c.Status == request.Status);
        }

        if (request.SupplierId is { } supplierId)
        {
            query = query.Where(c => c.SupplierId == supplierId);
        }

        return context.Paging.PageAsync<SupplierProfileChange, ProfileChangeDto>(
            query.OrderByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id),
            request.Page,
            request.PerPage,
            rows => Task.FromResult<IReadOnlyList<ProfileChangeDto>>([.. rows.Select(ToDto)]),
            cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ProfileChangeDto> Handle(ReviewProfileChangeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProfileChangeDto> HandleCoreAsync(ReviewProfileChangeCommand request, CancellationToken cancellationToken)
    {
        var change = await changes.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("profile_change");
        if (!string.Equals(change.Status, SupplierPortalVocabulary.Pending, StringComparison.Ordinal))
        {
            throw SupplierPortalErrors.Invalid("already_decided", "status", "It has already been decided.");
        }

        if (request.Approve)
        {
            await ApplyAsync(change, cancellationToken).ConfigureAwait(false);
        }

        change.Status = request.Approve ? SupplierPortalVocabulary.Approved : SupplierPortalVocabulary.Rejected;
        change.RejectionReason = request.Reason;
        change.DecidedAt = context.Now;
        change.DecidedBy = context.UserId;
        changes.Update(change);
        await activity.BuyerAsync(change.SupplierId, request.Approve ? "PROFILE_CHANGE_APPROVED" : "PROFILE_CHANGE_REJECTED", "profile_change", change.Id, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ToDto(change);
    }

    private async Task ApplyAsync(SupplierProfileChange change, CancellationToken cancellationToken)
    {
        var supplier = await suppliers.GetByIdAsync(change.SupplierId, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("supplier");
        var contact = supplier.ContactId is { } contactId ? await contacts.GetByIdAsync(contactId, cancellationToken).ConfigureAwait(false) : null;
        if (change.CompanyName is { Length: > 0 } name)
        {
            supplier.SetIdentity(supplier.SupplierCode, name, supplier.VatNumber, supplier.FiscalCode);
            suppliers.Update(supplier);
        }

        if (contact is not null)
        {
            contact.SetChannels(change.Email ?? contact.Email, change.Phone ?? contact.Phone);
            contact.SetInvoicing(change.SdiCode ?? contact.SdiCode, change.Pec ?? contact.Pec, contact.DefaultIncoterm);
            contacts.Update(contact);
        }
    }
}
