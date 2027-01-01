// <copyright file="SupplierPortalAccessHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.SupplierCatalogs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The buyer side of supplier access: links, portal users and the activity log.</summary>
/// <param name="links">The links.</param>
/// <param name="users">The portal users.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="accessLinks">The link issuer.</param>
/// <param name="activity">The activity recorder.</param>
/// <param name="paging">The paging.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SupplierPortalAccessHandlers(
    IRepository<SupplierMagicLink> links,
    IRepository<SupplierPortalUser> users,
    IRepository<Supplier> suppliers,
    SupplierPortalAccessLinks accessLinks,
    SupplierActivityRecorder activity,
    CatalogPaging paging,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ListMagicLinksQuery, GridPagedResult<MagicLinkDto>>,
      IRequestHandler<IssueMagicLinkCommand, MagicLinkDto>,
      IRequestHandler<RevokeMagicLinkCommand, MagicLinkDto>,
      IRequestHandler<ListPortalUsersQuery, IReadOnlyList<PortalUserDto>>,
      IRequestHandler<InvitePortalUserCommand, PortalUserDto>,
      IRequestHandler<ChangePortalUserCommand, PortalUserDto>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<MagicLinkDto>> Handle(ListMagicLinksQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = links.Query();
        if (request.SupplierId is { } supplierId)
        {
            query = query.Where(l => l.SupplierId == supplierId);
        }

        var now = DateTime.UtcNow;
        query = request.Status switch
        {
            "active" => query.Where(l => l.RedeemedAt == null && l.RevokedAt == null && l.ExpiresAt > now),
            "redeemed" => query.Where(l => l.RedeemedAt != null),
            "revoked" => query.Where(l => l.RevokedAt != null),
            "expired" => query.Where(l => l.RedeemedAt == null && l.RevokedAt == null && l.ExpiresAt <= now),
            _ => query,
        };

        return paging.PageAsync<SupplierMagicLink, MagicLinkDto>(
            query.OrderByDescending(l => l.CreatedAt).ThenByDescending(l => l.Id),
            request.Page,
            request.PerPage,
            rows => Task.FromResult<IReadOnlyList<MagicLinkDto>>([.. rows.Select(l => ToDto(l, now))]),
            cancellationToken);
    }

    /// <inheritdoc/>
    public Task<MagicLinkDto> Handle(IssueMagicLinkCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<MagicLinkDto> Handle(RevokeMagicLinkCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<PortalUserDto>> Handle(ListPortalUsersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PortalUserDto> Handle(InvitePortalUserCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PortalUserDto> Handle(ChangePortalUserCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static PortalUserDto ToDto(SupplierPortalUser u) =>
        new(u.Id, u.SupplierId, u.Name, u.Email, u.OrgRole, u.Status, u.Locale, u.InvitedAt, u.SuspendedAt, u.LastLoginAt, u.LastLoginIp);

    private static MagicLinkDto ToDto(SupplierMagicLink l, DateTime now) =>
        new(l.Id, l.SupplierId, l.Purpose, l.SubjectId, l.SentTo, l.ExpiresAt, l.RedeemedAt, l.RevokedAt, l.RedeemedAt is null && l.RevokedAt is null && l.ExpiresAt > now, l.CreatedAt);

    private async Task<MagicLinkDto> HandleCoreAsync(IssueMagicLinkCommand request, CancellationToken cancellationToken)
    {
        var supplier = await SupplierAsync(request.SupplierId, cancellationToken).ConfigureAwait(false);
        var link = await accessLinks.IssueAsync(supplier, request.Purpose, request.SubjectId, request.Email, cancellationToken).ConfigureAwait(false);
        await activity.BuyerAsync(supplier.Id, "MAGIC_LINK_ISSUED", "magic_link", link.Id, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ToDto(link, DateTime.UtcNow);
    }

    private async Task<MagicLinkDto> HandleCoreAsync(RevokeMagicLinkCommand request, CancellationToken cancellationToken)
    {
        var link = await links.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("magic_link");
        link.RevokedAt ??= DateTime.UtcNow;
        links.Update(link);
        await activity.BuyerAsync(link.SupplierId, "MAGIC_LINK_REVOKED", "magic_link", link.Id, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ToDto(link, DateTime.UtcNow);
    }

    private async Task<IReadOnlyList<PortalUserDto>> HandleCoreAsync(ListPortalUsersQuery request, CancellationToken cancellationToken)
    {
        var supplier = await SupplierAsync(request.SupplierId, cancellationToken).ConfigureAwait(false);
        var rows = await users.ListAsync(u => u.SupplierId == supplier.Id, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(u => u.Name, StringComparer.OrdinalIgnoreCase).Select(ToDto)];
    }

    private async Task<PortalUserDto> HandleCoreAsync(InvitePortalUserCommand request, CancellationToken cancellationToken)
    {
        var supplier = await SupplierAsync(request.SupplierId, cancellationToken).ConfigureAwait(false);
        var normalized = SupplierPortalVocabulary.NormalizeEmail(request.Email);
        if (await users.AnyAsync(u => u.SupplierId == supplier.Id && u.NormalizedEmail == normalized, cancellationToken).ConfigureAwait(false))
        {
            throw SupplierPortalErrors.Invalid("email_taken", "email", "This address already has a portal account.");
        }

        var user = new SupplierPortalUser
        {
            SupplierId = supplier.Id,
            Name = request.Name.Trim(),
            Email = request.Email.Trim(),
            NormalizedEmail = normalized,
            OrgRole = request.OrgRole,
            Status = SupplierPortalVocabulary.UserInvited,
            Locale = request.Locale,
            InvitedAt = DateTime.UtcNow,
        };
        user.AssignTenant(supplier.TenantId);
        await users.AddAsync(user, cancellationToken).ConfigureAwait(false);
        _ = await accessLinks.IssueAsync(supplier, SupplierPortalVocabulary.LoginPurpose, subjectId: null, user.Email, cancellationToken).ConfigureAwait(false);
        await activity.BuyerAsync(supplier.Id, "PORTAL_USER_INVITED", "portal_user", user.Id, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ToDto(user);
    }

    private async Task<PortalUserDto> HandleCoreAsync(ChangePortalUserCommand request, CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("portal_user");
        var supplier = await SupplierAsync(user.SupplierId, cancellationToken).ConfigureAwait(false);
        switch (request.Action)
        {
            case "suspend":
                user.Status = SupplierPortalVocabulary.UserSuspended;
                user.SuspendedAt = DateTime.UtcNow;
                break;
            case "reactivate" when string.Equals(user.Status, SupplierPortalVocabulary.UserSuspended, StringComparison.Ordinal):
                user.Status = user.LastLoginAt is null ? SupplierPortalVocabulary.UserInvited : SupplierPortalVocabulary.UserActive;
                user.SuspendedAt = null;
                break;
            case "resend-invitation" when !string.Equals(user.Status, SupplierPortalVocabulary.UserSuspended, StringComparison.Ordinal):
                user.InvitedAt = DateTime.UtcNow;
                _ = await accessLinks.IssueAsync(supplier, SupplierPortalVocabulary.LoginPurpose, subjectId: null, user.Email, cancellationToken).ConfigureAwait(false);
                break;
            default:
                throw SupplierPortalErrors.Invalid("action_not_allowed", "status", "The action is not allowed in the current status.");
        }

        users.Update(user);
        await activity.BuyerAsync(supplier.Id, "PORTAL_USER_CHANGED:" + request.Action, "portal_user", user.Id, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ToDto(user);
    }

    private async Task<Supplier> SupplierAsync(Guid id, CancellationToken cancellationToken) =>
        await suppliers.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("supplier");
}
