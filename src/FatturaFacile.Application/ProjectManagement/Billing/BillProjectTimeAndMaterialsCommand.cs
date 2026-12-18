// <copyright file="BillProjectTimeAndMaterialsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Invoices the billable hours and costs in the billing queue of a project without billing contract up to a date, at the rate of the hours and at cost.</summary>
public sealed record BillProjectTimeAndMaterialsCommand : ICommand<InvoiceDraftDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the VAT rate of the invoice lines.</summary>
    public Optional<decimal?> TaxRate { get; init; }

    /// <summary>Gets the last day billed; today when not sent.</summary>
    public Optional<DateOnly?> UpToDate { get; init; }
}
