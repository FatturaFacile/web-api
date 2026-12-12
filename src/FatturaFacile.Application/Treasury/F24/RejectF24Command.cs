// <copyright file="RejectF24Command.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Records that the channel or the bank refused the flow.</summary>
/// <param name="Id">The delegation.</param>
/// <param name="Reason">Why it was refused.</param>
public sealed record RejectF24Command(Guid Id, Optional<string?> Reason) : ICommand<F24DelegationDto>, ITransactionalRequest;
