// <copyright file="TranslationEntryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.UnitTests.Domain.Platform;

public sealed class TranslationEntryTests
{
    [Fact]
    public void Constructor_SetsTrimmedValues()
    {
        var entry = new TranslationEntry(LocaleCode.GermanSwitzerland, " messages ", " hello ", " Hallo ");

        Assert.Equal("de-CH", entry.Locale);
        Assert.Equal("messages", entry.Group);
        Assert.Equal("hello", entry.Key);
        Assert.Equal(" Hallo ", entry.Value);
        Assert.Equal("messages.hello", entry.QualifiedKey);
        Assert.False(entry.IsLocked);
        Assert.False(entry.IsDeprecated);
        Assert.Null(entry.ModuleScope);
        Assert.Null(entry.TenantId);
    }

    [Fact]
    public void Constructor_InvalidArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => new TranslationEntry(null!, "g", "k", "v"));
        Assert.Throws<ArgumentException>(() => new TranslationEntry(LocaleCode.English, " ", "k", "v"));
        Assert.Throws<ArgumentException>(() => new TranslationEntry(LocaleCode.English, "g", string.Empty, "v"));
        Assert.Throws<ArgumentNullException>(() => new TranslationEntry(LocaleCode.English, "g", "k", null!));
    }

    [Fact]
    public void Constructor_EmptyValue_IsAllowed() =>
        Assert.Equal(string.Empty, new TranslationEntry(LocaleCode.English, "g", "k", string.Empty).Value);

    [Fact]
    public void MaterializationConstructor_UsesDefaultGroup()
    {
        var entry = (TranslationEntry)Activator.CreateInstance(typeof(TranslationEntry), nonPublic: true)!;

        Assert.Equal(TranslationEntry.DefaultGroup, entry.Group);
        Assert.Equal(string.Empty, entry.Locale);
        Assert.Equal(string.Empty, entry.Key);
        Assert.Equal(string.Empty, entry.Value);
    }

    [Fact]
    public void ChangeValue_UnlockedEntry_UpdatesValue()
    {
        var entry = new TranslationEntry(LocaleCode.English, "g", "k", "v");

        entry.ChangeValue("new");

        Assert.Equal("new", entry.Value);
        Assert.Throws<ArgumentNullException>(() => entry.ChangeValue(null!));
    }

    [Fact]
    public void ChangeValue_LockedEntry_Throws()
    {
        var entry = new TranslationEntry(LocaleCode.English, "g", "k", "v");
        entry.SetLocked(locked: true);

        Assert.True(entry.IsLocked);
        Assert.Throws<InvalidOperationException>(() => entry.ChangeValue("new"));
        Assert.Equal("v", entry.Value);
    }

    [Fact]
    public void Flags_AndScope_CanBeChanged()
    {
        var entry = new TranslationEntry(LocaleCode.English, "g", "k", "v");
        var tenant = Guid.NewGuid();

        entry.SetDeprecated(deprecated: true);
        entry.ScopeToModule(" sales ");
        entry.AssignTenant(tenant);

        Assert.True(entry.IsDeprecated);
        Assert.Equal("sales", entry.ModuleScope);
        Assert.Equal(tenant, entry.TenantId);

        entry.ScopeToModule("  ");

        Assert.Null(entry.ModuleScope);
    }
}
