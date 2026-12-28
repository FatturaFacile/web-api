// <copyright file="CorporateGroupValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CorporateGroup;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.UnitTests.Application.CorporateGroup;

public sealed class CorporateGroupValidatorTests
{
    [Fact]
    public void Update_NothingSent_IsValid() =>
        Assert.True(new UpdateGroupCompanyCommandValidator().Validate(new UpdateGroupCompanyCommand()).IsValid);

    [Fact]
    public void Update_InvalidFields_AreReported()
    {
        var command = new UpdateGroupCompanyCommand
        {
            LegalName = new Optional<string?>(string.Empty),
            ConsolidationMethod = new Optional<string?>("other"),
            OwnershipPercentage = new Optional<decimal?>(101m),
            SharesMasterData = new Optional<bool?>(value: null),
            IsActive = new Optional<bool?>(value: null),
        };

        var errors = new UpdateGroupCompanyCommandValidator().Validate(command).Errors.Select(e => e.PropertyName).Distinct().ToList();

        Assert.Equal(["LegalName", "ConsolidationMethod", "OwnershipPercentage", "SharesMasterData", "IsActive"], errors);
    }

    [Fact]
    public void Site_InvalidFields_AreReported()
    {
        var command = new CreateCompanySiteCommand { Code = new string('a', 31), Name = string.Empty, SiteType = "shed", Country = "CHE" };

        var errors = new CreateCompanySiteCommandValidator().Validate(command).Errors.Select(e => e.PropertyName).Distinct().ToList();

        Assert.Equal(["Code", "Name", "SiteType", "Country"], errors);
    }

    [Fact]
    public void Member_InvalidFields_AreReported()
    {
        var command = new SaveCompanyMemberCommand { Role = "boss", Permissions = ["companies.view", "everything"] };

        var errors = new SaveCompanyMemberCommandValidator().Validate(command).Errors.Select(e => e.PropertyName).Distinct().ToList();

        Assert.Equal(["UserId", "Role", "Permissions[1]"], errors);
    }
}
