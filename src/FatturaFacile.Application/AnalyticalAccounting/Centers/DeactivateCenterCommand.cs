// <copyright file="DeactivateCenterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Centers;

/// <summary>Deactivates a center and, when asked, its whole subtree.</summary>
/// <param name="Id">The center.</param>
/// <param name="WithDescendants">Whether the descendants are deactivated too.</param>
public sealed record DeactivateCenterCommand(Guid Id, bool WithDescendants) : ICommand<CenterDto>, ITransactionalRequest;
