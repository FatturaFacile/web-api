// <copyright file="CourseMemberPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>A reference to a member.</summary>
/// <param name="MemberId">The member.</param>
public sealed record CourseMemberPayload(
    Guid? MemberId);
