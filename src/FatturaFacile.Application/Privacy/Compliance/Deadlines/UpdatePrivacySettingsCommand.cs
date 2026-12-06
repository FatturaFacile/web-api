// <copyright file="UpdatePrivacySettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Deadlines;

/// <summary>
/// Sets the answer period of the data subject requests ("PUT /api/v1/settings/privacy/settings").
/// </summary>
/// <param name="DsrDeadlineDays">The days, from 1 to 90.</param>
public sealed record UpdatePrivacySettingsCommand(int? DsrDeadlineDays) : ICommand<PrivacySettingsDto>, ITransactionalRequest;
