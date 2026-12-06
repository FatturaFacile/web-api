// <copyright file="UpdateSupplierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Changes the fields that were sent of a supplier that is not locked (Laravel "SupplierController::update"). Suspending or
/// blocking the supplier cancels its draft and pending purchase orders.
/// </summary>
/// <param name="access">The supplier access.</param>
/// <param name="enforcer">The suspension enforcer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateSupplierCommandHandler(SupplierAccess access, SupplierSuspensionEnforcer enforcer, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateSupplierCommand, SupplierDto>
{
    /// <inheritdoc />
    public Task<SupplierDto> Handle(UpdateSupplierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(Supplier supplier, SupplierInput input)
    {
        supplier.SetIdentity(
            input.SupplierCode.HasValue ? ProcurementInputs.Text(input.SupplierCode.Value)! : supplier.SupplierCode,
            input.CompanyName.HasValue ? ProcurementInputs.Text(input.CompanyName.Value)! : supplier.CompanyName,
            input.VatNumber.HasValue ? ProcurementInputs.Text(input.VatNumber.Value) : supplier.VatNumber,
            input.FiscalCode.HasValue ? ProcurementInputs.Text(input.FiscalCode.Value) : supplier.FiscalCode);
        supplier.SetCommercialTerms(
            input.Currency.HasValue ? ProcurementInputs.Text(input.Currency.Value)! : supplier.Currency,
            input.PaymentTermsCode.HasValue ? ProcurementInputs.Text(input.PaymentTermsCode.Value) : supplier.PaymentTermsCode,
            input.Incoterms.HasValue ? ProcurementInputs.Text(input.Incoterms.Value) : supplier.Incoterms,
            input.CreditLimit.HasValue ? input.CreditLimit.Value ?? 0m : supplier.CreditLimit,
            input.Rating.HasValue ? ProcurementInputs.Text(input.Rating.Value) ?? SupplierRatings.B : supplier.Rating);
        if (input.SupplierCategoryId.HasValue)
        {
            supplier.SetCategory(input.SupplierCategoryId.Value);
        }

        if (input.ContactId.HasValue)
        {
            supplier.SetContact(input.ContactId.Value);
        }

        if (input.IsApprovedVendor.HasValue)
        {
            supplier.SetApprovedVendor(input.IsApprovedVendor.Value == true);
        }

        if (input.Metadata.HasValue)
        {
            supplier.SetMetadata(SupplierRegistrar.MetadataJson(input.Metadata.Value));
        }
    }

    private async Task<SupplierDto> HandleCoreAsync(UpdateSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = await access.RequireEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        Apply(supplier, request.Input);
        var statusChanged = request.Input.Status.HasValue && supplier.ChangeStatus(ProcurementInputs.Text(request.Input.Status.Value)!);
        if (statusChanged && SupplierStatuses.StopsPurchasing(supplier.Status))
        {
            _ = await enforcer.CancelOpenOrdersAsync(supplier.Id, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await access.PresentAsync(supplier, cancellationToken).ConfigureAwait(false);
    }
}
