// <copyright file="OfficeRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.ValueObjects;
using FluentValidation.Results;

namespace FatturaFacile.Application.DebtCollection.Offices;

/// <summary>The rules of an enforcement office (Laravel "OfficeRequest").</summary>
public static class OfficeRules
{
    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, IOfficeBody body)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "name", body.Name, Presence.Required, 200);
        ContractRules.Text(failures, "postal_code_from", body.PostalCodeFrom, Presence.Optional, 10);
        ContractRules.Text(failures, "postal_code_to", body.PostalCodeTo, Presence.Optional, 10);
        ContractRules.Text(failures, "address", body.Address, Presence.Optional, 255);
        ContractRules.Text(failures, "postal_code", body.PostalCode, Presence.Optional, 10);
        ContractRules.Text(failures, "city", body.City, Presence.Optional, 120);
        ClmValidation.ExactLength(failures, "canton", body.Canton, Presence.Optional, 2);
        ContractRules.Text(failures, "email", body.Email, Presence.Optional, 255);
        if (body.Email.Value is { Length: > 0 } email && !EmailAddress.TryCreate(email, out _))
        {
            ContractRules.Add(failures, "email", "The email field must be a valid email address.");
        }
    }

    /// <summary>Copies the fields to an office.</summary>
    /// <param name="office">The office.</param>
    /// <param name="body">The fields.</param>
    public static void Apply(EnforcementOffice office, IOfficeBody body)
    {
        ArgumentNullException.ThrowIfNull(office);
        ArgumentNullException.ThrowIfNull(body);
        office.Name = body.Name.Value ?? office.Name;
        office.PostalCodeFrom = body.PostalCodeFrom.Value;
        office.PostalCodeTo = body.PostalCodeTo.Value;
        office.Address = body.Address.Value;
        office.PostalCode = body.PostalCode.Value;
        office.City = body.City.Value;
        office.Canton = body.Canton.Value;
        office.Email = body.Email.Value;
    }
}
