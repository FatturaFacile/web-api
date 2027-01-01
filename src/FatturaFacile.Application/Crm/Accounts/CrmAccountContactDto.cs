// <copyright file="CrmAccountContactDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Accounts;

/// <summary>The master data of the contact an account is linked to.</summary>
public sealed class CrmAccountContactDto
{
    /// <summary>Gets or sets the id.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the type.</summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>Gets or sets the country.</summary>
    public string Country { get; set; } = string.Empty;

    /// <summary>Gets or sets the company name.</summary>
    public string? CompanyName { get; set; }

    /// <summary>Gets or sets the first name.</summary>
    public string? FirstName { get; set; }

    /// <summary>Gets or sets the last name.</summary>
    public string? LastName { get; set; }

    /// <summary>Gets or sets the email.</summary>
    public string? Email { get; set; }

    /// <summary>Gets or sets the phone.</summary>
    public string? Phone { get; set; }

    /// <summary>Gets or sets the vat number.</summary>
    public string? VatNumber { get; set; }

    /// <summary>Gets or sets the fiscal code.</summary>
    public string? FiscalCode { get; set; }

    /// <summary>Gets or sets the pec.</summary>
    public string? Pec { get; set; }

    /// <summary>Gets or sets the sdi code.</summary>
    public string? SdiCode { get; set; }
}
