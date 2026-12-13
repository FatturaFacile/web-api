// <copyright file="ActivateMandateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.Mandates;

/// <summary>Activates a mandate with a signed document.</summary>
/// <param name="Id">The mandate.</param>
public sealed record ActivateMandateCommand(Guid Id) : ICommand<MandateDto>, ITransactionalRequest;
