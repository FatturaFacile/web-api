// <copyright file="SplitPayslipsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Documents;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Payslips;

/// <summary>Splits a cumulative payroll PDF and publishes one document per employee.</summary>
public sealed record SplitPayslipsCommand : ICommand<PayslipBatchDto>, ITransactionalRequest
{
    /// <summary>Gets the file.</summary>
    public EmployeeDocumentUpload? File { get; init; }

    /// <summary>Gets the legal entity.</summary>
    public Optional<Guid?> LegalEntityId { get; init; }

    /// <summary>Gets the document type.</summary>
    public Optional<string?> DocumentType { get; init; }

    /// <summary>Gets the year.</summary>
    public Optional<int?> PeriodYear { get; init; }

    /// <summary>Gets the month.</summary>
    public Optional<int?> PeriodMonth { get; init; }
}
