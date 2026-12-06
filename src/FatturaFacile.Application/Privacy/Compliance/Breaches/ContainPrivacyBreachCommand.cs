// <copyright file="ContainPrivacyBreachCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Breaches;

/// <summary>
/// Marks a breach as contained ("POST /api/v1/settings/privacy/breaches/{id}/contain").
/// </summary>
/// <param name="Id">The breach identifier.</param>
/// <param name="MitigationMeasures">The measures taken, kept as they are when <see langword="null"/>.</param>
public sealed record ContainPrivacyBreachCommand(Guid Id, string? MitigationMeasures) : ICommand<PrivacyDataBreachDto>, ITransactionalRequest;
