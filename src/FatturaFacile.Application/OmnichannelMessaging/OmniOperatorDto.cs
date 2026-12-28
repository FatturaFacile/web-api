// <copyright file="OmniOperatorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>A member a conversation can be assigned to.</summary>
/// <param name="Id">The user.</param>
/// <param name="Name">The name.</param>
public sealed record OmniOperatorDto(Guid Id, string Name);
