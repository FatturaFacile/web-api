// <copyright file="ApproveSalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Records the customer approval of a SAL certificate and invoices it.</summary>
public sealed record ApproveSalCommand : ICommand<SalCertificateDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the certificate.</summary>
    public Guid SalId { get; init; }

    /// <summary>Gets the VAT rate of the invoice lines.</summary>
    public Optional<decimal?> TaxRate { get; init; }

    /// <summary>Gets who approved on the customer side.</summary>
    public Optional<string?> ApprovedBy { get; init; }
}
