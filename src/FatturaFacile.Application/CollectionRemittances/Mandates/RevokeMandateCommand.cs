// <copyright file="RevokeMandateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.Mandates;

/// <summary>Revokes a mandate.</summary>
/// <param name="Id">The mandate.</param>
/// <param name="Reason">The reason.</param>
public sealed record RevokeMandateCommand(Guid Id, Optional<string?> Reason) : ICommand<MandateDto>, ITransactionalRequest;
