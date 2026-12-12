// <copyright file="SubmitF24Command.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Records that the exported flow was sent to the channel.</summary>
/// <param name="Id">The delegation.</param>
/// <param name="Reference">The reference the channel gave.</param>
public sealed record SubmitF24Command(Guid Id, Optional<string?> Reference) : ICommand<F24DelegationDto>, ITransactionalRequest;
