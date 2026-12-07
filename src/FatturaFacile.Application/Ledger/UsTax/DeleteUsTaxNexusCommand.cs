// <copyright file="DeleteUsTaxNexusCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Deletes a sales tax nexus (Laravel "UsTaxController@destroyNexus").
/// </summary>
/// <param name="Id">The nexus identifier.</param>
public sealed record DeleteUsTaxNexusCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
