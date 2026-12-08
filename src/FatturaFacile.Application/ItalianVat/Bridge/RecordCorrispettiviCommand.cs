// <copyright file="RecordCorrispettiviCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Bridge;

/// <summary>
/// Brings the closed days of corrispettivi of a period to the receipts register
/// ("POST /api/v1/italian-vat/register-bridge/corrispettivi"). Every line is saved in its own transaction.
/// </summary>
public sealed record RecordCorrispettiviCommand : ICommand<ItalianVatBridgeResultDto>
{
    /// <summary>Gets the first day.</summary>
    public DateOnly? From { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly? To { get; init; }
}
