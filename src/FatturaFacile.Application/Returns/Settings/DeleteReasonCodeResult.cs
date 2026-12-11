// <copyright file="DeleteReasonCodeResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.Settings;

/// <summary>
/// The outcome of removing a reason code.
/// </summary>
/// <param name="Deleted">
/// <see langword="true"/> when the code was removed; <see langword="false"/> when a return uses it and it was deactivated instead.
/// </param>
public sealed record DeleteReasonCodeResult(bool Deleted);
