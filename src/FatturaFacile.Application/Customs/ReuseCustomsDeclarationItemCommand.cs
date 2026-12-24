// <copyright file="ReuseCustomsDeclarationItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs;

/// <summary>Adds to a declaration a line copied from an earlier one, without its masses and values.</summary>
/// <param name="Id">The declaration.</param>
/// <param name="ItemId">The line to copy.</param>
public sealed record ReuseCustomsDeclarationItemCommand(Guid Id, Guid ItemId) : ICommand<CustomsDeclarationDto>, ITransactionalRequest;
