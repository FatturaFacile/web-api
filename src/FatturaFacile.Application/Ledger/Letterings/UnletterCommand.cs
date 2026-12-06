// <copyright file="UnletterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Letterings;

/// <summary>
/// Removes a lettering: its lines become unlettered again (Laravel "JournalLetteringController@destroy").
/// </summary>
/// <param name="Code">The lettering code.</param>
public sealed record UnletterCommand(string Code) : ICommand<bool>, ITransactionalRequest;
