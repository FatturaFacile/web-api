// <copyright file="GetCustomFieldDictionaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Reads the texts and lists of the module in the language of the request.</summary>
public sealed record GetCustomFieldDictionaryQuery : IRequest<CustomFieldDictionaryDto>;
