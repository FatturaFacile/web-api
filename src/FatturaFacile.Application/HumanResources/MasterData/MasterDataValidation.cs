// <copyright file="MasterDataValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net.Mail;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.MasterData;

/// <summary>The input rules of emergency contacts and residence permits.</summary>
public static class MasterDataValidation
{
    /// <summary>Checks an emergency contact.</summary>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="fields">The sent fields.</param>
    /// <param name="presence">Whether name and phone must be sent (creation) or only filled when sent (change).</param>
    public static void Check(ICollection<ValidationFailure> failures, EmergencyContactFields fields, Presence presence)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        ContractRules.Text(failures, "name", fields.Name, presence, 160);
        ContractRules.Text(failures, "relationship", fields.Relationship, Presence.Optional, 80);
        ContractRules.Text(failures, "phone", fields.Phone, presence, 40);
        ContractRules.Text(failures, "alternate_phone", fields.AlternatePhone, Presence.Optional, 40);
        ContractRules.Text(failures, "email", fields.Email, Presence.Optional, 191);
        if (fields.Email.Or(fallback: null) is { Length: > 0 } email && !(MailAddress.TryCreate(email, out var address) && string.Equals(address.Address, email, StringComparison.Ordinal)))
        {
            ContractRules.Add(failures, "email", "The email field must be a valid email address.");
        }

        ContractRules.Text(failures, "notes", fields.Notes, Presence.Optional, 1000);
        if (fields.Priority.HasValue && fields.Priority.Value is not (>= 1 and <= 99))
        {
            ContractRules.Add(failures, "priority", "The priority field must be between 1 and 99.");
        }
    }

    /// <summary>Checks a new residence permit: the dates are required unless the permit never expires.</summary>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="fields">The sent fields.</param>
    public static void CheckNewPermit(ICollection<ValidationFailure> failures, ResidencePermitFields fields)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        Common(failures, fields, Presence.Required);
        if (string.Equals(fields.PermitType.Or(fallback: null), ResidencePermitTypes.EuLongTerm, StringComparison.Ordinal))
        {
            return;
        }

        _ = ContractRules.Filled(failures, "issued_on", fields.IssuedOn, Presence.Required);
        _ = ContractRules.Filled(failures, "expires_on", fields.ExpiresOn, Presence.Required);
    }

    /// <summary>Checks a change of a residence permit.</summary>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="fields">The sent fields.</param>
    public static void CheckPermitChange(ICollection<ValidationFailure> failures, ResidencePermitFields fields)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        Common(failures, fields, Presence.RequiredWhenSent);
    }

    private static void Common(ICollection<ValidationFailure> failures, ResidencePermitFields fields, Presence type)
    {
        ContractRules.OneOf(failures, "permit_type", fields.PermitType, type, ResidencePermitTypes.All);
        ContractRules.Text(failures, "permit_number", fields.PermitNumber, Presence.Optional, 60);
        ContractRules.Text(failures, "notes", fields.Notes, Presence.Optional, 1000);
        if (fields.IssuedOn.Or(fallback: null) is { } issued && fields.ExpiresOn.Or(fallback: null) is { } expires && expires <= issued)
        {
            ContractRules.Add(failures, "expires_on", "The expires on field must be a date after issued on.");
        }

        if (fields.RenewalRequested.Or(fallback: null) == true && fields.RenewalRequestedOn.Or(fallback: null) is null)
        {
            ContractRules.Add(failures, "renewal_requested_on", "The renewal requested on field is required when renewal requested is true.");
        }
    }
}
