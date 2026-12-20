// <copyright file="TransmitSwissdecDeclarationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Hands the salary declaration of a year over for the transmission and records the receipt.</summary>
/// <param name="Year">The year.</param>
/// <param name="Version">The version of the declaration (the default one when it is not sent).</param>
public sealed record TransmitSwissdecDeclarationCommand(int? Year, string? Version) : ICommand<SwissdecReceiptDto>, ITransactionalRequest;
