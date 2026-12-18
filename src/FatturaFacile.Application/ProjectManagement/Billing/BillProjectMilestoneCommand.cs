// <copyright file="BillProjectMilestoneCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Invoices a completed milestone of a project without billing contract.</summary>
public sealed record BillProjectMilestoneCommand : ICommand<InvoiceDraftDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the milestone.</summary>
    public Guid MilestoneId { get; init; }

    /// <summary>Gets the VAT rate of the invoice line.</summary>
    public Optional<decimal?> TaxRate { get; init; }
}
