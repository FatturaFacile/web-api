// <copyright file="CreateCaseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.CreditManagement;
using FluentValidation;

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>Validates <see cref="CreateCaseCommand"/> (Laravel "CollectionCaseRequest").</summary>
public sealed class CreateCaseCommandValidator : AbstractValidator<CreateCaseCommand>
{
    /// <summary>The most invoices a case can be opened on at once.</summary>
    public const int MaxInvoices = 500;

    /// <summary>Initializes a new instance of the <see cref="CreateCaseCommandValidator"/> class.</summary>
    public CreateCaseCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "customer_id", command.CustomerId, Presence.Required);
            CheckInvoices(failures, command.InvoiceIds.Value);
            ContractRules.OneOf(failures, "priority", command.Priority, Presence.Optional, CreditCasePriorities.All);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 2000);
        });
    }

    private static void CheckInvoices(ICollection<FluentValidation.Results.ValidationFailure> failures, IReadOnlyList<string>? ids)
    {
        if (ids is null)
        {
            return;
        }

        if (ids.Count > MaxInvoices)
        {
            ContractRules.Add(failures, "invoice_ids", "The invoice ids field must not have more than 500 items.");
        }

        var seen = new HashSet<Guid>();
        for (var index = 0; index < ids.Count; index++)
        {
            var key = "invoice_ids." + index.ToString(CultureInfo.InvariantCulture);
            if (!Guid.TryParse(ids[index], out var id))
            {
                ContractRules.Add(failures, key, "The " + key + " field must be a valid UUID.");
            }
            else if (!seen.Add(id))
            {
                ContractRules.Add(failures, key, "The " + key + " field has a duplicate value.");
            }
        }
    }
}
