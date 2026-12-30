// <copyright file="FieldNamesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Behaviors;

namespace FatturaFacile.UnitTests.Application.Behaviors;

public sealed class FieldNamesTests
{
    [Theory]
    [InlineData("LegalName", "legal_name")]
    [InlineData("Code", "code")]
    [InlineData("Address.PostalCode", "address.postal_code")]
    [InlineData("Lines[0].UnitPrice", "lines[0].unit_price")]
    [InlineData("Parent..ChildName", "parent.child_name")]
    [InlineData("settings.statuses.DONE", "settings.statuses.DONE")]
    [InlineData("rules.CF.patterns.0", "rules.CF.patterns.0")]
    [InlineData("minimum_wages.A.Qualified.monthly", "minimum_wages.A.Qualified.monthly")]
    [InlineData("lines[0].UnitPrice", "lines[0].unit_price")]
    [InlineData("", "")]
    [InlineData("WageTypeAccounts.TFR", "wage_type_accounts.TFR")]
    public void ToSnakeCase_ConvertsEverySegment(string input, string expected) =>
        Assert.Equal(expected, FieldNames.ToSnakeCase(input));

    [Fact]
    public void ToSnakeCase_Null_Throws() =>
        Assert.Throws<ArgumentNullException>(() => FieldNames.ToSnakeCase(null!));
}
