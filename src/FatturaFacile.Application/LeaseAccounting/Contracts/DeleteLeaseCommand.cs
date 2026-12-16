// <copyright file="DeleteLeaseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>Deletes a draft lease.</summary>
/// <param name="Id">The lease.</param>
public sealed record DeleteLeaseCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
