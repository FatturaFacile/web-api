// <copyright file="RevokeItalianVatDeclarationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Plafond;

/// <summary>
/// Revokes a declaration of intent: it covers no new sale, the sales already issued keep their consumption.
/// </summary>
/// <param name="Id">The declaration.</param>
/// <param name="Reason">The reason.</param>
public sealed record RevokeItalianVatDeclarationCommand(Guid Id, string? Reason) : ICommand<ItalianVatRevokedDeclarationDto>, ITransactionalRequest;
