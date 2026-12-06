// <copyright file="ClosePrivacyBreachCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Breaches;

/// <summary>
/// Closes a breach ("POST /api/v1/settings/privacy/breaches/{id}/close").
/// </summary>
/// <param name="Id">The breach identifier.</param>
public sealed record ClosePrivacyBreachCommand(Guid Id) : ICommand<PrivacyDataBreachDto>, ITransactionalRequest;
