// <copyright file="UpdateArubaConfigurationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Saves the configuration of the company (owners and administrators). A value left out keeps the stored one.</summary>
/// <param name="Environment">The environment.</param>
/// <param name="Username">The user name, or <see langword="null"/> to keep it.</param>
/// <param name="Password">The password, or <see langword="null"/> to keep it.</param>
/// <param name="CodiceDestinatario">The code the SDI uses to deliver invoices.</param>
/// <param name="SenderVatCode">The VAT number of the sender; a value that is present but empty clears it, one that is left out keeps it.</param>
/// <param name="SenderCountryCode">The country of the sender.</param>
/// <param name="AutoSign">Whether Aruba signs plain files.</param>
/// <param name="Enabled">Whether the connection is in use.</param>
/// <param name="Tier">The plan.</param>
/// <param name="ActivateChannel">Whether the company starts to send its invoices through Aruba.</param>
public sealed record UpdateArubaConfigurationCommand(
    string? Environment,
    string? Username,
    string? Password,
    string? CodiceDestinatario,
    Optional<string?> SenderVatCode,
    string? SenderCountryCode,
    bool? AutoSign,
    bool? Enabled,
    int? Tier,
    bool ActivateChannel) : ICommand<ArubaConfigurationDto>, ITransactionalRequest;
