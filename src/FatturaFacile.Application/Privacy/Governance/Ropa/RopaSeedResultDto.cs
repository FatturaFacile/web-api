// <copyright file="RopaSeedResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Governance.Ropa;

/// <summary>
/// The outcome of seeding the default templates.
/// </summary>
/// <param name="RopaCreated">The processing activities created.</param>
/// <param name="RopaExisting">The processing activities that already existed.</param>
/// <param name="RulesCreated">The retention rules created.</param>
/// <param name="RulesExisting">The retention rules that already existed.</param>
public sealed record RopaSeedResultDto(int RopaCreated, int RopaExisting, int RulesCreated, int RulesExisting);
