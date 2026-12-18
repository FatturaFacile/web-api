// <copyright file="BillMilestoneCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Invoices a completed milestone of a fixed price contract and withholds the guarantee retention of the contract.</summary>
public sealed record BillMilestoneCommand : ICommand<InvoiceDraftDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the milestone.</summary>
    public Guid MilestoneId { get; init; }

    /// <summary>Gets the VAT rate of the invoice line.</summary>
    public Optional<decimal?> TaxRate { get; init; }
}
