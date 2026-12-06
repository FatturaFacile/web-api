// <copyright file="ICurrentUserService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Abstractions;

/// <summary>
/// The authenticated caller of the current operation: the HTTP user in the Web API, the signed-in user in the WPF client.
/// </summary>
public interface ICurrentUserService
{
    /// <summary>
    /// Gets the identifier of the caller, or <see langword="null"/> when anonymous.
    /// </summary>
    public Guid? UserId { get; }

    /// <summary>
    /// Gets a value indicating whether the caller is authenticated.
    /// </summary>
    public bool IsAuthenticated { get; }

    /// <summary>
    /// Gets the e-mail address of the caller, when authenticated.
    /// </summary>
    public string? Email { get; }

    /// <summary>
    /// Gets a value indicating whether the caller is a platform administrator.
    /// </summary>
    public bool IsPlatformAdmin { get; }

    /// <summary>
    /// Gets the preferred locale of the caller, when known.
    /// </summary>
    public string? Locale { get; }
}
