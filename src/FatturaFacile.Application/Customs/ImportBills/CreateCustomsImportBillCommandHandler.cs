// <copyright file="CreateCustomsImportBillCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Customs.Dossiers;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.ImportBills;

/// <summary>Handles <see cref="CreateCustomsImportBillCommand"/>.</summary>
/// <param name="bills">The bills.</param>
/// <param name="declarations">The declarations.</param>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="store">The presentation of a bill.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateCustomsImportBillCommandHandler(
    IRepository<CustomsImportBill> bills,
    IRepository<CustomsDeclaration> declarations,
    IRepository<PassiveInvoice> invoices,
    CustomsImportBillStore store,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateCustomsImportBillCommand, CustomsImportBillDto>
{
    /// <inheritdoc/>
    public Task<CustomsImportBillDto> Handle(CreateCustomsImportBillCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static CustomsImportBill Build(CreateCustomsImportBillCommand request)
    {
        var value = request.CustomsValue.Value.GetValueOrDefault();
        var duty = request.DutyAmount.Value.GetValueOrDefault();
        var costs = request.AncillaryCosts.Value ?? 0m;
        var rate = request.VatRate.Value.GetValueOrDefault();
        return new CustomsImportBill
        {
            BillNumber = request.BillNumber.Value!,
            BillDate = request.BillDate.Value.GetValueOrDefault(),
            DeclarationId = request.DeclarationId.Value,
            PassiveInvoiceId = request.PassiveInvoiceId.Value,
            BrokerInvoiceReference = request.BrokerInvoiceReference.Value,
            Currency = request.Currency.Value!.ToUpperInvariant(),
            CustomsValue = value,
            DutyAmount = duty,
            AncillaryCosts = costs,
            VatRate = rate,
            ImportVatAmount = request.ImportVatAmount.Value ?? CustomsDossierCalculator.Round((value + duty + costs) * rate / 100m),
            Notes = request.Notes.Value,
        };
    }

    private async Task<CustomsImportBillDto> HandleCoreAsync(CreateCustomsImportBillCommand request, CancellationToken cancellationToken)
    {
        var number = request.BillNumber.Value;
        if (await bills.AnyAsync(b => b.BillNumber == number, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("bill_number", "The bill number has already been taken.");
        }

        if (request.DeclarationId.Value is { } declaration && !await declarations.AnyAsync(d => d.Id == declaration, cancellationToken).ConfigureAwait(false))
        {
            throw CustomsErrors.InvalidReference("declaration_id");
        }

        if (request.PassiveInvoiceId.Value is { } invoice && !await invoices.AnyAsync(i => i.Id == invoice, cancellationToken).ConfigureAwait(false))
        {
            throw CustomsErrors.InvalidReference("passive_invoice_id");
        }

        var bill = Build(request);
        await bills.AddAsync(bill, cancellationToken).ConfigureAwait(false);

        // Saved before presenting, so that the answer carries the creation time.
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(bill);
    }
}
