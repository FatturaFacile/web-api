// <copyright file="ReactivateSddMandateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>Reactivates a suspended mandate.</summary>
/// <param name="Id">The mandate.</param>
public sealed record ReactivateSddMandateCommand(Guid Id) : ICommand<SddMandateDto>, ITransactionalRequest;
