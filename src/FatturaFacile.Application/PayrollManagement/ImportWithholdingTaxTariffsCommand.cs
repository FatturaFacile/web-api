// <copyright file="ImportWithholdingTaxTariffsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Imports a withholding tax tariff file of the federal tax administration: the rows of the cantons and dates of the file are replaced.</summary>
/// <param name="Content">The content of the file.</param>
public sealed record ImportWithholdingTaxTariffsCommand(string? Content) : ICommand<PayrollTariffImportDto>, ITransactionalRequest
{
    /// <summary>The largest file accepted, in characters (100 MiB).</summary>
    public const int MaximumLength = 100 * 1024 * 1024;
}
