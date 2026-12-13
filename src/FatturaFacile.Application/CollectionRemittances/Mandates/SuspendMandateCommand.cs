// <copyright file="SuspendMandateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.Mandates;

/// <summary>Suspends an active mandate.</summary>
/// <param name="Id">The mandate.</param>
public sealed record SuspendMandateCommand(Guid Id) : ICommand<MandateDto>, ITransactionalRequest;
