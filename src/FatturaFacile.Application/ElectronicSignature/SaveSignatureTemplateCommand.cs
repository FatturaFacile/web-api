// <copyright file="SaveSignatureTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Creates a signature template or, with an identifier, replaces one.</summary>
/// <param name="Id">The template to change, or <see langword="null"/> to create one.</param>
/// <param name="Name">The name.</param>
/// <param name="DocumentType">The kind of document.</param>
/// <param name="RequiredLevel">The tier required.</param>
/// <param name="Jurisdiction">The legal framework.</param>
/// <param name="ProviderConfigId">The provider configuration.</param>
/// <param name="RoutingMode">The routing.</param>
/// <param name="ExpirationDays">The days the links live.</param>
/// <param name="ReminderDays">The days before the expiry on which a reminder is sent.</param>
/// <param name="MinAmount">The amount from which the template applies.</param>
/// <param name="AmountCurrency">The currency of the amount.</param>
/// <param name="IsActive">Whether the template is in use.</param>
public sealed record SaveSignatureTemplateCommand(
    Guid? Id,
    string? Name,
    string? DocumentType,
    string? RequiredLevel,
    string? Jurisdiction,
    Guid? ProviderConfigId,
    string? RoutingMode,
    int? ExpirationDays,
    IReadOnlyList<int>? ReminderDays,
    decimal? MinAmount,
    string? AmountCurrency,
    bool? IsActive) : ICommand<SignatureTemplateDto>, ITransactionalRequest;
