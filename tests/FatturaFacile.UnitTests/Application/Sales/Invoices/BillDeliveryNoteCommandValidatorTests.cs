// <copyright file="BillDeliveryNoteCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class BillDeliveryNoteCommandValidatorTests
{
    private readonly BillDeliveryNoteCommandValidator _validator = new();

    [Fact]
    public async Task ACommandWithoutOverridesIsValid() =>
        Assert.True((await _validator.ValidateAsync(new BillDeliveryNoteCommand(Guid.NewGuid()))).IsValid);

    [Fact]
    public async Task TheOverridesAreChecked()
    {
        var command = new BillDeliveryNoteCommand(Guid.NewGuid())
        {
            Overrides = new BillingOverrides
            {
                Date = new Optional<DateOnly?>(new DateOnly(2026, 6, 15)),
                DueDate = new Optional<DateOnly?>(new DateOnly(2026, 6, 1)),
                PaymentMethod = new Optional<string?>("TOOLONG"),
            },
        };

        var result = await _validator.ValidateAsync(command);

        Assert.Equal(["due_date", "payment_method"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }
}
