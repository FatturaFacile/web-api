// <copyright file="PaymentTermProjectionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PaymentTerms;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.PaymentTerms;

public sealed class PaymentTermProjectionTests
{
    [Fact]
    public void Assemble_OrdersTheInstallmentsBySequence()
    {
        var term = new PaymentTerm("30", "Thirty");
        PaymentTermInstallment[] installments =
        [
            new(term.Id, null, 3, 30m, 90),
            new(term.Id, null, 1, 30m, 30),
            new(term.Id, null, 2, 40m, 60),
        ];

        var dto = PaymentTermProjection.Assemble(TestMapper.Create(), term, installments);

        Assert.Equal("30", dto.Code);
        Assert.Equal([1, 2, 3], dto.Installments.Select(i => i.Sequence));
        Assert.Equal(term.Id, dto.Installments[0].PaymentTermId);
    }

    [Fact]
    public void Assemble_NullArguments_Throw()
    {
        var mapper = TestMapper.Create();
        var term = new PaymentTerm("30", "Thirty");

        Assert.Throws<ArgumentNullException>(() => PaymentTermProjection.Assemble(null!, term, []));
        Assert.Throws<ArgumentNullException>(() => PaymentTermProjection.Assemble(mapper, null!, []));
        Assert.Throws<ArgumentNullException>(() => PaymentTermProjection.Assemble(mapper, term, null!));
    }
}
