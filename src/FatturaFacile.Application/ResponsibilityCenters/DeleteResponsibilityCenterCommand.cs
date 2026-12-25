// <copyright file="DeleteResponsibilityCenterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Deletes a center without children and transfers.</summary>
/// <param name="Id">The center.</param>
public sealed record DeleteResponsibilityCenterCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
