// <copyright file="AssociationNonProfitValidationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.DonorCertificates;
using FatturaFacile.Application.Associations.NonProfit;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The validation rules of the donor certificates and the non-profit overview.</summary>
public sealed class AssociationNonProfitValidationTests
{
    /// <summary>The defaults accept known categories with at most two decimals and a discount up to 100.</summary>
    /// <param name="category">The category.</param>
    /// <param name="amount">The annual fee.</param>
    /// <param name="discount">The family discount.</param>
    /// <param name="valid">The expected outcome.</param>
    [Theory]
    [InlineData("ACTIVE", "50.25", "10", true)]
    [InlineData("ACTIVE", "50.255", "10", false)]
    [InlineData("ACTIVE", "-1", "10", false)]
    [InlineData("NOPE", "1", "10", false)]
    [InlineData("ACTIVE", "1", "0", false)]
    [InlineData("ACTIVE", "1", "101", false)]
    public void Defaults_AreValidated(string category, string amount, string discount, bool valid)
    {
        var command = new ApplyNonProfitDefaultsCommand(
            new Dictionary<string, decimal> { [category] = decimal.Parse(amount, System.Globalization.CultureInfo.InvariantCulture) },
            decimal.Parse(discount, System.Globalization.CultureInfo.InvariantCulture),
            FundTemplates: false);

        Assert.Equal(valid, new ApplyNonProfitDefaultsCommandValidator().Validate(command).IsValid);
    }

    /// <summary>Certificates need a year in range, a day of issue that is not in the future and a bounded donor list.</summary>
    [Fact]
    public void Generation_IsValidated()
    {
        var validator = new GenerateDonorCertificatesCommandValidator(TimeProvider.System);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var tooMany = Enumerable.Range(0, 1001).Select(_ => Guid.NewGuid()).ToList();

        Assert.True(validator.Validate(new GenerateDonorCertificatesCommand(2025, DonorIds: null, today)).IsValid);
        Assert.False(validator.Validate(new GenerateDonorCertificatesCommand(Year: null, DonorIds: null, IssuedOn: null)).IsValid);
        Assert.False(validator.Validate(new GenerateDonorCertificatesCommand(1999, DonorIds: null, IssuedOn: null)).IsValid);
        Assert.False(validator.Validate(new GenerateDonorCertificatesCommand(2025, DonorIds: null, today.AddDays(2))).IsValid);
        Assert.False(validator.Validate(new GenerateDonorCertificatesCommand(2025, tooMany, IssuedOn: null)).IsValid);
    }

    /// <summary>A cancellation needs a reason and the years of the queries are bounded.</summary>
    [Fact]
    public void CancellationAndYears_AreValidated()
    {
        var cancel = new CancelDonorCertificateCommandValidator();

        Assert.True(cancel.Validate(new CancelDonorCertificateCommand(Guid.NewGuid(), "Wrong name")).IsValid);
        Assert.False(cancel.Validate(new CancelDonorCertificateCommand(Guid.NewGuid(), Reason: null)).IsValid);
        Assert.False(cancel.Validate(new CancelDonorCertificateCommand(Guid.NewGuid(), new string('x', 501))).IsValid);
        Assert.False(new ExportAdeDonationsQueryValidator().Validate(new ExportAdeDonationsQuery(1999)).IsValid);
        Assert.False(new PreviewDonorCertificatesQueryValidator().Validate(new PreviewDonorCertificatesQuery(2101, DonorId: null)).IsValid);
        Assert.True(new PreviewDonorCertificatesQueryValidator().Validate(new PreviewDonorCertificatesQuery(Year: null, DonorId: null)).IsValid);
        Assert.False(new GetNonProfitDashboardQueryValidator().Validate(new GetNonProfitDashboardQuery(1)).IsValid);
    }
}
