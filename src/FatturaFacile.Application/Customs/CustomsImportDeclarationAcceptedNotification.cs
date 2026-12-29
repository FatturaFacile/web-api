// <copyright file="CustomsImportDeclarationAcceptedNotification.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs;

/// <summary>
/// Published after customs accepted a declaration; other modules decide whether it concerns them.
/// </summary>
/// <param name="DeclarationId">The declaration.</param>
/// <param name="Trigger">What made it accepted.</param>
public sealed record CustomsImportDeclarationAcceptedNotification(Guid DeclarationId, string Trigger) : INotification;
