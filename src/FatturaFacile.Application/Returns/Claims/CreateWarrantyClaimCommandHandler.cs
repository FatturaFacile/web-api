// <copyright file="CreateWarrantyClaimCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Returns.Warranties;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.Claims;

/// <summary>
/// Handles <see cref="CreateWarrantyClaimCommand"/> (Laravel "WarrantyService::createClaim"): the warranty must exist, the return
/// authorisation must be one of the customer of the warranty, and the claim freezes whether the warranty covered the claim date.
/// </summary>
/// <param name="claims">The warranty claims.</param>
/// <param name="warranties">The warranties.</param>
/// <param name="rmas">The return authorisations.</param>
/// <param name="numbering">The claim numbers.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="events">The document events.</param>
/// <param name="reader">The claim reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateWarrantyClaimCommandHandler(
    IRepository<WarrantyClaim> claims,
    IRepository<Warranty> warranties,
    IRepository<Rma> rmas,
    WarrantyClaimNumbering numbering,
    ITenantCalendar calendar,
    ITenantProvider tenants,
    IDocumentEventRecorder events,
    WarrantyClaimReader reader,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateWarrantyClaimCommand, WarrantyClaimDto>
{
    /// <summary>The name of the document type of the events of a warranty claim.</summary>
    public const string EventType = "warranty_claim";

    /// <inheritdoc/>
    public Task<WarrantyClaimDto> Handle(CreateWarrantyClaimCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WarrantyClaimDto> HandleCoreAsync(CreateWarrantyClaimCommand command, CancellationToken cancellationToken)
    {
        var warrantyId = command.WarrantyId.Value!.Value;
        var warranty = await warranties.GetByIdAsync(warrantyId, cancellationToken).ConfigureAwait(false) ?? throw ReturnsErrors.ClaimWarranty();
        var rmaId = command.RmaId.Value;
        if (rmaId is { } linked)
        {
            var rma = await rmas.GetByIdAsync(linked, cancellationToken).ConfigureAwait(false);
            if (rma is null || rma.ContactId != warranty.ContactId)
            {
                throw ReturnsErrors.ClaimRma();
            }
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var claimDate = command.ClaimDate.Value ?? today;
        var validity = WarrantyValidityCalculator.Check(warranty, claimDate);
        var number = await numbering.NextAsync(today.Year, cancellationToken).ConfigureAwait(false);
        var claim = new WarrantyClaim(warranty.Id, number, claimDate, command.Description.Value!, validity.Valid, validity.Reason);
        claim.AssignTenant(tenants.TenantId);
        claim.LinkRma(rmaId);
        await claims.AddAsync(claim, cancellationToken).ConfigureAwait(false);
        await events.RecordAsync(
            EventType,
            claim.Id,
            "claim_raised",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["is_valid"] = claim.IsValid },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(claim, cancellationToken).ConfigureAwait(false);
    }
}
