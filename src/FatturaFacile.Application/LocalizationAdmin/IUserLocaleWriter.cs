// <copyright file="IUserLocaleWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Stores the interface language of an account.</summary>
public interface IUserLocaleWriter
{
    /// <summary>Stores the language.</summary>
    /// <param name="userId">The account.</param>
    /// <param name="locale">The locale code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task SetAsync(Guid userId, string locale, CancellationToken cancellationToken);
}
