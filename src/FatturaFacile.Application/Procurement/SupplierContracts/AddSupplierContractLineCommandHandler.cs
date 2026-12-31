// <copyright file="AddSupplierContractLineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Adds an item to a framework agreement (Laravel "FrameworkAgreementService::addLine"): the catalogue entry has to belong to
/// the supplier of the agreement and the price validity has to stay within the agreement period.
/// </summary>
/// <param name="access">The contract access.</param>
/// <param name="lines">The agreement lines.</param>
/// <param name="catalogs">The catalogue entries.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddSupplierContractLineCommandHandler(SupplierContractAccess access, IRepository<SupplierContractLine> lines, IRepository<SupplierCatalog> catalogs, IUnitOfWork unitOfWork)
    : IRequestHandler<AddSupplierContractLineCommand, SupplierContractLineDto>
{
    /// <summary>
    /// The field a catalogue entry of another supplier is reported on.
    /// </summary>
    public const string CatalogField = "supplier_catalog_id";

    /// <summary>
    /// The field a price validity outside the agreement is reported on.
    /// </summary>
    public const string ValidityField = "price_valid_from";

    /// <inheritdoc />
    public Task<SupplierContractLineDto> Handle(AddSupplierContractLineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(SupplierContractLine line, SupplierContractLineInput input)
    {
        line.SetCatalog(input.SupplierCatalogId.Value);
        if (ProcurementInputs.Text(input.Uom.Value) is { } uom)
        {
            line.SetUom(uom);
        }

        if (input.TaxRate.Value is { } taxRate)
        {
            line.SetTaxRate(taxRate);
        }

        line.SetCommittedQuantity(input.CommittedQuantity.Value);
        line.SetPriceValidTo(input.PriceValidTo.Value);
    }

    private async Task<SupplierContractLineDto> HandleCoreAsync(AddSupplierContractLineCommand request, CancellationToken cancellationToken)
    {
        var contract = await access.RequireEditableAsync(request.ContractId, cancellationToken).ConfigureAwait(false);
        var input = request.Input;
        if (input.SupplierCatalogId.Value is { } catalogId
            && !await catalogs.AnyAsync(c => c.Id == catalogId && c.SupplierId == contract.SupplierId, cancellationToken).ConfigureAwait(false))
        {
            throw ProcurementErrors.RuleViolation(CatalogField, "The catalogue entry belongs to another supplier.");
        }

        var validFrom = input.PriceValidFrom.Value!.Value;
        if (validFrom < contract.StartsAt || (input.PriceValidTo.Value ?? contract.EndsAt) > contract.EndsAt)
        {
            throw ProcurementErrors.RuleViolation(ValidityField, "The price validity must stay within the agreement period.");
        }

        var line = new SupplierContractLine(contract.Id, ProcurementInputs.Text(input.Description.Value)!, input.UnitPrice.Value!.Value, validFrom);
        line.AssignTenant(contract.TenantId);
        Apply(line, input);
        await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SupplierContractLinePresenter.Map(line);
    }
}
