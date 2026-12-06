// <copyright file="ProcurementErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ProcurementErrorsTests
{
    [Fact]
    public void TheNotFoundErrors_CarryTheirCodes()
    {
        Assert.Equal("supplier_catalog_not_found", ProcurementErrors.CatalogMissing().Code);
        Assert.Equal("supplier_contract_not_found", ProcurementErrors.ContractMissing().Code);
        Assert.Equal("approval_matrix_not_found", ProcurementErrors.ApprovalMatrixMissing().Code);
        Assert.IsType<EntityNotFoundException>(ProcurementErrors.CatalogMissing());
    }

    [Fact]
    public void ContractIsLocked_IsAForbiddenError()
    {
        var error = ProcurementErrors.ContractIsLocked();

        Assert.IsType<ForbiddenAccessException>(error);
        Assert.Equal("supplier_contract_locked", error.Code);
    }

    [Fact]
    public void RuleViolation_ReportsTheMessageOnTheField()
    {
        var error = ProcurementErrors.RuleViolation("valid_from", "Overlap.");

        Assert.Equal(["Overlap."], error.Errors["valid_from"]);
        Assert.IsType<RequestValidationException>(error);
    }
}
