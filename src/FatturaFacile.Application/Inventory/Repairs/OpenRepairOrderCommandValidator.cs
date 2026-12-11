// <copyright file="OpenRepairOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Repairs;

/// <summary>
/// Validates <see cref="OpenRepairOrderCommand"/>.
/// </summary>
public sealed class OpenRepairOrderCommandValidator : AbstractValidator<OpenRepairOrderCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="OpenRepairOrderCommandValidator"/> class.
    /// </summary>
    /// <param name="serials">The serial numbers.</param>
    /// <param name="contacts">The contacts.</param>
    public OpenRepairOrderCommandValidator(IRepository<StockSerialNumber> serials, IRepository<Contact> contacts)
    {
        this.Required(c => c.StockSerialNumberId.Value, "stock_serial_number_id");
        this.Exists(c => c.StockSerialNumberId.Value, "stock_serial_number_id", serials);
        this.Exists(c => c.ContactId.Value, "contact_id", contacts);
        _ = RuleFor(c => c.FaultDescription.Value)
            .Must(v => !string.IsNullOrWhiteSpace(v))
            .WithMessage("The fault description field is required.")
            .OverridePropertyName("fault_description");
        this.MaxLength(c => c.FaultDescription.Value, "fault_description", RepairOrder.TextMaxLength);
    }
}
