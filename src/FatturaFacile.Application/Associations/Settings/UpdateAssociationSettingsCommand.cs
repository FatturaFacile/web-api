// <copyright file="UpdateAssociationSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using MediatR;

namespace FatturaFacile.Application.Associations.Settings;

/// <summary>Changes the settings given; a setting that is not sent stays as it is.</summary>
/// <param name="Values">The settings sent, by name.</param>
public sealed record UpdateAssociationSettingsCommand(IReadOnlyDictionary<string, JsonElement> Values) : IRequest<AssociationSettingsDto>;
