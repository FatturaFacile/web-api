// <copyright file="ResetDashboardLayoutCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Dashboard;

/// <summary>
/// Removes the saved layouts of the current user, so that the factory layout applies again.
/// </summary>
public sealed record ResetDashboardLayoutCommand : ICommand<DashboardLayoutDto>, ITransactionalRequest;
