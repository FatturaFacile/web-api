// <copyright file="GetAssociationSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Settings;

/// <summary>Shows the settings of the module.</summary>
public sealed record GetAssociationSettingsQuery : IRequest<AssociationSettingsDto>;
