// <copyright file="CrmConversionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Accounts;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>The result of a lead conversion.</summary>
public sealed class CrmConversionDto
{
    /// <summary>Gets or sets the account.</summary>
    public CrmAccountDto Account { get; set; } = new();

    /// <summary>Gets or sets the contact id.</summary>
    public Guid ContactId { get; set; }

    /// <summary>Gets or sets the contact.</summary>
    public CrmAccountContactDto? Contact { get; set; } = null;

    /// <summary>Gets or sets a value indicating whether the record has the "contact linked" flag.</summary>
    public bool ContactLinked { get; set; }

    /// <summary>Gets or sets the opportunity.</summary>
    public CrmOpportunityDto? Opportunity { get; set; } = null;
}
