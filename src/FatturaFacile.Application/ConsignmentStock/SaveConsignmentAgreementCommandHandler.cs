// <copyright file="SaveConsignmentAgreementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Handles <see cref="SaveConsignmentAgreementCommand"/>.
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="lots">The lots.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The tenantProvider.</param>
/// <param name="clock">The clock.</param>
/// <param name="views">The views.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class SaveConsignmentAgreementCommandHandler(
    IRepository<ConsignmentAgreement> agreements,
    IRepository<ConsignmentLotPosition> lots,
    IRepository<Contact> contacts,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    IDateTimeProvider clock,
    ConsignmentViews views,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveConsignmentAgreementCommand, ConsignmentAgreementDto>
{
    /// <inheritdoc/>
    public Task<ConsignmentAgreementDto> Handle(SaveConsignmentAgreementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool StructureChanges(ConsignmentAgreement agreement, SaveConsignmentAgreementCommand request)
    {
        var partnerChanges = request.PartnerId.Value is { } partner && partner != agreement.PartnerId;
        var typeChanges = Differs(request.Direction.Value, agreement.Direction) || Differs(request.AgreementType.Value, agreement.AgreementType);
        return partnerChanges || typeChanges || Differs(request.FiscalJurisdiction.Value, agreement.FiscalJurisdiction);
    }

    private static bool Differs(string? wanted, string current) => wanted is not null && !string.Equals(wanted, current, StringComparison.Ordinal);

    private static void Apply(ConsignmentAgreement agreement, SaveConsignmentAgreementCommand request)
    {
        agreement.PartnerId = request.PartnerId.Value ?? agreement.PartnerId;
        agreement.Direction = request.Direction.Value ?? agreement.Direction;
        agreement.AgreementType = request.AgreementType.Value ?? agreement.AgreementType;
        agreement.FiscalJurisdiction = request.FiscalJurisdiction.Value ?? agreement.FiscalJurisdiction;
        agreement.StatutoryMaxDaysLimit = request.StatutoryMaxDaysLimit.Value ?? agreement.StatutoryMaxDaysLimit;
        agreement.AutoInvoiceOnExpiry = request.AutoInvoiceOnExpiry.Value ?? agreement.AutoInvoiceOnExpiry;
        agreement.MinStockThreshold = request.MinStockThreshold.HasValue ? request.MinStockThreshold.Value : agreement.MinStockThreshold;
        agreement.MaxStockThreshold = request.MaxStockThreshold.HasValue ? request.MaxStockThreshold.Value : agreement.MaxStockThreshold;
        agreement.Status = request.Status.Value ?? agreement.Status;
    }

    private async Task<ConsignmentAgreement> NewAsync(CancellationToken cancellationToken)
    {
        var tenant = await tenants.GetByIdAsync(tenantProvider.TenantId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
        var agreement = new ConsignmentAgreement
        {
            FiscalJurisdiction = ConsignmentRules.JurisdictionFor(tenant?.Country),
        };
        var suffix = agreement.Id.ToString("N")[^6..].ToUpperInvariant();
        agreement.AgreementNumber = string.Create(CultureInfo.InvariantCulture, $"CSA-{clock.UtcNow.Year}-{suffix}");
        agreement.AssignTenant(tenantProvider.TenantId);
        return agreement;
    }

    private async Task EnsureNothingOpenAsync(Guid agreementId, CancellationToken cancellationToken)
    {
        var rows = await lots.ListAsync(l => l.AgreementId == agreementId, cancellationToken).ConfigureAwait(false);
        if (rows.Any(l => l.RemainingQuantity > 0m && ConsignmentVocabulary.OpenLotStatuses.Contains(l.Status, StringComparer.Ordinal)))
        {
            throw ConsignmentViolations.Rule("AGREEMENT_HAS_OPEN_LOTS");
        }
    }

    private async Task<ConsignmentAgreementDto> HandleCoreAsync(SaveConsignmentAgreementCommand request, CancellationToken cancellationToken)
    {
        var agreement = request.Id is { } id
            ? await agreements.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ConsignmentStockErrors.AgreementNotFound()
            : await NewAsync(cancellationToken).ConfigureAwait(false);
        if (request.PartnerId.Value is { } partnerId && !await contacts.AnyAsync(c => c.Id == partnerId, cancellationToken).ConfigureAwait(false))
        {
            throw ConsignmentStockErrors.UnknownReference("partner_id");
        }

        if (request.Id is not null && StructureChanges(agreement, request)
            && await lots.AnyAsync(l => l.AgreementId == agreement.Id, cancellationToken).ConfigureAwait(false))
        {
            throw ConsignmentViolations.Rule("AGREEMENT_HAS_LOTS");
        }

        if (string.Equals(request.Status.Value, ConsignmentVocabulary.Terminated, StringComparison.Ordinal))
        {
            await EnsureNothingOpenAsync(agreement.Id, cancellationToken).ConfigureAwait(false);
        }

        Apply(agreement, request);
        if (agreement.MaxStockThreshold is { } maximum && agreement.MinStockThreshold is { } minimum && maximum < minimum)
        {
            throw ConsignmentViolations.Rule("MAX_BELOW_MIN");
        }

        if (request.Id is null)
        {
            await agreements.AddAsync(agreement, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            agreements.Update(agreement);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await views.AgreementsAsync([agreement], cancellationToken).ConfigureAwait(false))[0];
    }
}
