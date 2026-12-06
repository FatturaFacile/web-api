// <copyright file="PrivacyWorkflowException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// A privacy workflow step that the current state of the breach or request does not allow.
/// </summary>
/// <param name="message">The reason, shown to the caller.</param>
public sealed class PrivacyWorkflowException(string message) : DomainException(message);
