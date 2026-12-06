// <copyright file="SbcEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.UnitTests.Domain.Sales.BoundedContext;

public sealed class SbcEntitiesTests
{
    [Fact]
    public void Quote_IsAcceptedWhenSigned_AndConvertedWhenItBecomesAnOrder()
    {
        var quote = new SbcCpqQuote();
        var order = Guid.NewGuid();

        quote.Sign("QES", "[]");
        Assert.Equal(("QES", SbcCpqQuote.SignatureSigned, "[]", SbcCpqQuote.StatusAccepted), (quote.SignatureStandard, quote.SignatureStatus, quote.SignatureAuditTrail, quote.Status));

        quote.MarkConvertedToOrder(order);
        Assert.Equal((order, SbcCpqQuote.StatusConverted), (quote.ConvertedOrderId, quote.Status));
    }

    [Fact]
    public void Tender_RecordsItsFrameworkAgreement()
    {
        var tender = new SbcPublicPrivateTender();
        var order = Guid.NewGuid();

        tender.ConvertToContract(order);

        Assert.Equal((order, SbcPublicPrivateTender.StageContractConverted), (tender.ConvertedOrderId, tender.PipelineStage));
    }

    [Fact]
    public void GdoRebate_RecordsItsSettlementCreditNote()
    {
        var agreement = new SbcGdoRebateAgreement();
        var note = Guid.NewGuid();

        agreement.SettleWithCreditNote(note);

        Assert.Equal(note, agreement.SettlementCreditNoteId);
    }

    [Fact]
    public void Entities_TakeTheirTenantFromAssignTenant()
    {
        var tenant = Guid.NewGuid();
        var dossier = new SbcCustomerDossier();

        dossier.AssignTenant(tenant);

        Assert.Equal(tenant, dossier.TenantId);
    }
}
