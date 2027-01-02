// <copyright file="SubmitCrmQuoteConfigurationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Prices a quote again and asks for the approval its discount needs; without one it is approved at once.</summary>
/// <param name="Id">The quote.</param>
public sealed record SubmitCrmQuoteConfigurationCommand(Guid Id) : ICommand<CrmQuoteConfigurationDto>;
