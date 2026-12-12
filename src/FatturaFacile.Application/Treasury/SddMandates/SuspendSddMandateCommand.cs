// <copyright file="SuspendSddMandateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>Suspends an active mandate.</summary>
/// <param name="Id">The mandate.</param>
/// <param name="Reason">Why.</param>
public sealed record SuspendSddMandateCommand(Guid Id, Optional<string?> Reason) : ICommand<SddMandateDto>, ITransactionalRequest;
