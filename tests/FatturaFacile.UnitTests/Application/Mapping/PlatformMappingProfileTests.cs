// <copyright file="PlatformMappingProfileTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Branches;
using FatturaFacile.Application.Platform.Companies;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Mapping;

public sealed class PlatformMappingProfileTests
{
    [Fact]
    public void Configuration_IsValid() => TestMapper.CreateConfiguration().AssertConfigurationIsValid();

    [Fact]
    public void Map_Company_CopiesEveryField()
    {
        var parent = Guid.NewGuid();
        var company = new Company("ACME", "Acme SA", "CH", "CHF");
        company.UpdateRegistry("Acme SA", "Acme", "CHE-1", "TX");
        company.SetParent(parent);
        company.Deactivate();

        var dto = TestMapper.Create().Map<CompanyDto>(company);

        Assert.Equal(company.Id, dto.Id);
        Assert.Equal(parent, dto.ParentCompanyId);
        Assert.Equal("ACME", dto.Code);
        Assert.Equal("Acme SA", dto.LegalName);
        Assert.Equal("Acme", dto.TradeName);
        Assert.Equal("CHE-1", dto.VatNumber);
        Assert.Equal("TX", dto.TaxCode);
        Assert.Equal("CH", dto.Country);
        Assert.Equal("CHF", dto.Currency);
        Assert.False(dto.IsActive);
        Assert.Null(dto.CreatedAt);
    }

    [Theory]
    [InlineData(BranchType.Headquarters, BranchTypeCodes.Headquarters)]
    [InlineData(BranchType.RegisteredBranch, BranchTypeCodes.RegisteredBranch)]
    [InlineData(BranchType.WarehouseHub, BranchTypeCodes.WarehouseHub)]
    public void Map_Branch_ConvertsBranchTypeToCode(BranchType type, string code)
    {
        var company = Guid.NewGuid();
        var branch = new Branch("B1", "Branch", type);
        branch.AssignCompany(company);

        var dto = TestMapper.Create().Map<BranchDto>(branch);

        Assert.Equal(code, dto.BranchType);
        Assert.Equal(company, dto.CompanyId);
        Assert.Equal("B1", dto.BranchCode);
        Assert.Equal("Branch", dto.Name);
    }
}
