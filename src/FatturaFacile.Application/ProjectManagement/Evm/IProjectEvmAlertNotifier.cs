// <copyright file="IProjectEvmAlertNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>Delivers the earned value threshold alerts; a transport failure must not fail the computation.</summary>
public interface IProjectEvmAlertNotifier
{
    /// <summary>Delivers one alert.</summary>
    /// <param name="alert">The alert.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task NotifyAsync(ProjectEvmAlert alert, CancellationToken cancellationToken);
}
