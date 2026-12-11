// <copyright file="PublicCommentCreatedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Portal;

/// <summary>
/// The comment a customer posted.
/// </summary>
/// <param name="Id">The comment.</param>
public sealed record PublicCommentCreatedDto(Guid Id);
