// <copyright file="SealPayslipsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Seals the payslips of a month in the preservation archive, one file per payslip.</summary>
/// <param name="Year">The calendar year (2000 to 2100).</param>
/// <param name="Month">The month (1 to 12).</param>
/// <param name="FolderId">The folder of the document manager that also receives the files.</param>
/// <param name="PackageId">The open payslip package that takes the files; when it is absent a package is opened and closed.</param>
public sealed record SealPayslipsCommand(int? Year, int? Month, Guid? FolderId, Guid? PackageId) : ICommand<PreservationSealDto>, ITransactionalRequest;
