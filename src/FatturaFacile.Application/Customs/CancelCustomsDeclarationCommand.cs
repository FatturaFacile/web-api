// <copyright file="CancelCustomsDeclarationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs;

/// <summary>Cancels a declaration customs has not accepted.</summary>
/// <param name="Id">The declaration.</param>
public sealed record CancelCustomsDeclarationCommand(Guid Id) : ICommand<CustomsDeclarationDto>, ITransactionalRequest;
