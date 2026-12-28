// <copyright file="DeleteCampaignCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Communication;

/// <summary>Removes a campaign that never sent.</summary>
/// <param name="Id">The campaign.</param>
public sealed record DeleteCampaignCommand(Guid Id) : ICommand<bool>;
