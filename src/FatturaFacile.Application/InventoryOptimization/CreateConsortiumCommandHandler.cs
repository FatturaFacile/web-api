// <copyright file="CreateConsortiumCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The create consortium command handler.</summary>
/// <param name="consortia">The consortia.</param>
/// <param name="members">The members.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="views">The views.</param>
/// <param name="tenantProvider">The tenant provider.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateConsortiumCommandHandler(
    IRepository<PurchasingConsortium> consortia,
    IRepository<ConsortiumMember> members,
    IRepository<Supplier> suppliers,
    ConsortiumViews views,
    ITenantProvider tenantProvider,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateConsortiumCommand, ConsortiumDto>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<ConsortiumDto> Handle(CreateConsortiumCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConsortiumDto> HandleCoreAsync(CreateConsortiumCommand request, CancellationToken cancellationToken)
    {
        var code = request.Code!;
        if (await consortia.AnyAsync(c => c.Code == code, cancellationToken).ConfigureAwait(false))
        {
            throw OptimizationErrors.Rule("consortium_code_taken", ("code", code));
        }

        if (request.SupplierId is { } supplier && !await suppliers.AnyAsync(s => s.Id == supplier, cancellationToken).ConfigureAwait(false))
        {
            throw OptimizationErrors.Rule("supplier_unknown");
        }

        var now = clock.UtcNow;
        var consortium = new PurchasingConsortium
        {
            CreatedAt = now,
            Code = code,
            Name = request.Name!,
            SupplierId = request.SupplierId,
            Currency = request.Currency?.ToUpperInvariant() ?? "EUR",
            AllocationMethod = request.AllocationMethod ?? OptimizationVocabulary.ByQuantity,
            Notes = request.Notes,
        };
        await consortia.AddAsync(consortium, cancellationToken).ConfigureAwait(false);

        // The coordinating company takes part in its own consortium: its consent is the creation.
        await members.AddAsync(
            new ConsortiumMember
            {
                CreatedAt = now,
                ConsortiumId = consortium.Id,
                MemberTenantId = tenantProvider.TenantId.GetValueOrDefault(),
                Status = OptimizationVocabulary.MemberAccepted,
                IsCoordinator = true,
                InvitedBy = currentUser.UserId,
                InvitedAt = now,
                ConsentedBy = currentUser.UserId,
                ConsentedAt = now,
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.ConsortiumAsync(consortium, withPriceBreaks: true, cancellationToken).ConfigureAwait(false);
    }
}
