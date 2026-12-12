// <copyright file="RevokeSddMandateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>Revokes a mandate for good.</summary>
/// <param name="Id">The mandate.</param>
/// <param name="Reason">Why.</param>
public sealed record RevokeSddMandateCommand(Guid Id, Optional<string?> Reason) : ICommand<SddMandateDto>, ITransactionalRequest;
