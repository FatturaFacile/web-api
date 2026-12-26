// <copyright file="CustomFieldSearchStub.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CustomFields;
using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.CustomFields;

/// <summary>The custom field search of list handlers tested without custom field parameters.</summary>
internal static class CustomFieldSearchStub
{
    /// <summary>Creates the search over empty repositories.</summary>
    /// <returns>The search.</returns>
    public static CustomFieldListSearch Create() => new(
        new CustomFieldLayouts(Mock.Of<IRepository<CustomFieldDefinition>>(), Mock.Of<IRepository<CustomFormLayout>>()),
        Mock.Of<IRepository<CustomFieldValue>>());
}
