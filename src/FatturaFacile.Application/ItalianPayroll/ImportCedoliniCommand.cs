// <copyright file="ImportCedoliniCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Documents;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Splits the PDF bundle of the payslips the consultant returned and hands each payslip to its employee.</summary>
public sealed record ImportCedoliniCommand : ICommand<CedoliniImportDto>, ITransactionalRequest
{
    /// <summary>Gets the period.</summary>
    public Guid PeriodId { get; init; }

    /// <summary>Gets the PDF bundle.</summary>
    public EmployeeDocumentUpload? BundlePdf { get; init; }
}
