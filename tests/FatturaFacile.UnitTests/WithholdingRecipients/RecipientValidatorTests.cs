// <copyright file="RecipientValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.WithholdingRecipients;
using Moq;

namespace FatturaFacile.UnitTests.WithholdingRecipients;

/// <summary>Tests the validators of the withholding recipients module.</summary>
public sealed class RecipientValidatorTests
{
    /// <summary>A new recipient needs a name and a regime; the other fields are bounded.</summary>
    [Fact]
    public void Recipient_IsValidated()
    {
        var clock = new Mock<IDateTimeProvider>();
        _ = clock.Setup(c => c.UtcNow).Returns(new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc));
        var validator = new SaveRecipientCommandValidator(clock.Object);
        var command = new SaveRecipientCommand
        {
            CountryOfResidence = "ITA",
            BirthDate = new DateOnly(2027, 1, 1),
            ThirdPartyYtdIncome = 10m,
            CuCausal = "Z",
        };

        var errors = validator.Validate(command).Errors.Select(e => e.PropertyName).ToList();

        Assert.Equal(["display_name", "regime", "cu_causal", "country_of_residence", "birth_date", "third_party_income_year"], errors);
    }

    /// <summary>A declaration needs its dates in order.</summary>
    [Fact]
    public void Certificate_IsValidated()
    {
        var validator = new SaveRecipientCertificateCommandValidator();
        var command = new SaveRecipientCertificateCommand { ValidFrom = new DateOnly(2026, 2, 1), ValidTo = new DateOnly(2026, 1, 1) };

        var errors = validator.Validate(command).Errors.Select(e => e.PropertyName).ToList();

        Assert.Equal(["fiscal_year", "received_on", "valid_to"], errors);
    }

    /// <summary>The items of a batch are reported by index.</summary>
    [Fact]
    public void Batch_ReportsTheItems()
    {
        var validator = new PostRecipientPaymentBatchCommandValidator();

        var empty = validator.Validate(new PostRecipientPaymentBatchCommand([]));
        var bad = validator.Validate(new PostRecipientPaymentBatchCommand([new RecipientPaymentInput { GrossAmount = 0m }]));

        Assert.Equal("items", Assert.Single(empty.Errors).PropertyName);
        Assert.Equal(["items.0.recipient_profile_id", "items.0.gross_amount", "items.0.payment_date"], bad.Errors.Select(e => e.PropertyName));
    }

    /// <summary>The filters of the simulator and of the register are bounded.</summary>
    [Fact]
    public void SimulatorAndRegister_AreValidated()
    {
        var facts = new CompensationFacts { ServiceDate = new DateOnly(2026, 2, 1), PaymentDate = new DateOnly(2026, 1, 1), PerformanceDays = 0, Canton = "ZHH" };
        var simulation = new SimulateCompensationQueryValidator().Validate(new SimulateCompensationQuery(RecipientProfileId: null, facts));
        var register = new ListRecipientSettlementsQueryValidator()
            .Validate(new ListRecipientSettlementsQuery(new GridRequest(), RecipientProfileId: null, "x", "DE", 1999, "2026-13"));

        Assert.Equal(["regime", "gross_amount", "service_date", "performance_days", "canton"], simulation.Errors.Select(e => e.PropertyName));
        Assert.Equal(["regime", "jurisdiction", "tax_year", "accrual_month"], register.Errors.Select(e => e.PropertyName));
    }
}
