// <copyright file="SubmitCustomsDeclarationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs;

/// <summary>
/// Hands a validated declaration to the customs channel of the company. It is not transactional: the message sent stays
/// on record when the channel fails.
/// </summary>
/// <param name="Id">The declaration.</param>
public sealed record SubmitCustomsDeclarationCommand(Guid Id) : ICommand<CustomsDeclarationDto>;
