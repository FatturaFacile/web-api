// <copyright file="IAssociationMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Common;

/// <summary>Sends the notices of the associations module.</summary>
public interface IAssociationMailer
{
    /// <summary>Sends a plain notice; a delivery failure never fails the operation that asked for it.</summary>
    /// <param name="recipient">The address.</param>
    /// <param name="subject">The subject.</param>
    /// <param name="line">The text.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task SendAsync(string recipient, string subject, string line, CancellationToken cancellationToken);
}
