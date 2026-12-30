// <copyright file="DigitalPreservationAdministrationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.DigitalPreservation;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.DigitalPreservation;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The proofs, the validators and the views of the configuration, the dossiers and the documents of the digital preservation.</summary>
public sealed class DigitalPreservationAdministrationTests
{
    private const string PublicUrl = "https://93.184.216.34/tsa";

    private readonly Mock<IOutboundHostChecker> _hosts = new();

    /// <summary>Initializes a new instance of the <see cref="DigitalPreservationAdministrationTests"/> class.</summary>
    public DigitalPreservationAdministrationTests()
    {
        _ = _hosts.Setup(h => h.IsPublicHostAsync("93.184.216.34", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _ = _hosts.Setup(h => h.IsPublicHostAsync("localhost", It.IsAny<CancellationToken>())).ReturnsAsync(false);
    }

    /// <summary>Every leaf of trees of every size folds into the root through its proof.</summary>
    [Fact]
    public void Proof_FoldsEveryLeafIntoTheRoot()
    {
        for (var count = 1; count <= 9; count++)
        {
            var leaves = Enumerable.Range(0, count).Select(Leaf).ToList();
            var root = PreservationMerkleTree.Root(leaves);
            for (var index = 0; index < count; index++)
            {
                var proof = PreservationMerkleTree.Proof(leaves, index);

                Assert.True(PreservationMerkleTree.VerifyProof(leaves[index], proof, root));
            }
        }

        Assert.Empty(PreservationMerkleTree.Proof([Leaf(0)], 0));
        Assert.Equal(PreservationMerkleTree.Right, PreservationMerkleTree.Proof([Leaf(0), Leaf(1)], 0)[0].Position);
        Assert.Equal(PreservationMerkleTree.Left, PreservationMerkleTree.Proof([Leaf(0), Leaf(1)], 1)[0].Position);
    }

    /// <summary>A proof of another leaf, a tampered step, a wrong side, a missing root or a malformed hash does not verify.</summary>
    [Fact]
    public void VerifyProof_RefusesWhatDoesNotFold()
    {
        var leaves = Enumerable.Range(0, 5).Select(Leaf).ToList();
        var root = PreservationMerkleTree.Root(leaves);
        var proof = PreservationMerkleTree.Proof(leaves, 2);
        var flipped = proof.Select(s => s with { Position = string.Equals(s.Position, PreservationMerkleTree.Left, StringComparison.Ordinal) ? PreservationMerkleTree.Right : PreservationMerkleTree.Left }).ToList();
        var tampered = proof.Select((s, i) => i == 0 ? s with { Hash = Leaf(99) } : s).ToList();

        Assert.False(PreservationMerkleTree.VerifyProof(leaves[3], proof, root));
        Assert.False(PreservationMerkleTree.VerifyProof(leaves[2], flipped, root));
        Assert.False(PreservationMerkleTree.VerifyProof(leaves[2], tampered, root));
        Assert.False(PreservationMerkleTree.VerifyProof(leaves[2], proof, null));
        Assert.False(PreservationMerkleTree.VerifyProof(leaves[2], proof, string.Empty));
        Assert.False(PreservationMerkleTree.VerifyProof("not-hex", proof, root));
        Assert.False(PreservationMerkleTree.VerifyProof(leaves[2], [new PreservationMerkleStep("zz", PreservationMerkleTree.Left)], root));
        Assert.Throws<ArgumentNullException>(() => PreservationMerkleTree.VerifyProof(null!, proof, root));
        Assert.Throws<ArgumentNullException>(() => PreservationMerkleTree.VerifyProof(leaves[0], null!, root));
    }

    /// <summary>A proof needs the leaves and a place among them.</summary>
    [Fact]
    public void Proof_ChecksItsArguments()
    {
        var leaves = new[] { Leaf(0), Leaf(1) };

        Assert.Throws<ArgumentNullException>(() => PreservationMerkleTree.Proof(null!, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => PreservationMerkleTree.Proof(leaves, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => PreservationMerkleTree.Proof(leaves, 2));
    }

    /// <summary>The configuration validator accepts a complete configuration and the limits.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Configuration_AcceptsTheLimits()
    {
        var validator = new SavePreservationConfigurationCommandValidator(_hosts.Object);
        var valid = ValidConfiguration();

        Assert.True((await validator.ValidateAsync(valid)).IsValid);
        Assert.True((await validator.ValidateAsync(valid with { DefaultRetentionYears = 10 })).IsValid);
        Assert.True((await validator.ValidateAsync(valid with { DefaultRetentionYears = 50 })).IsValid);
        Assert.True((await validator.ValidateAsync(valid with { TsaUrl = null, Credentials = null, TsaCredentials = null })).IsValid);
        Assert.True((await validator.ValidateAsync(valid with { TsaUrl = "  " })).IsValid);
        Assert.True((await validator.ValidateAsync(valid with { Credentials = new Dictionary<string, string?>() })).IsValid);
        Assert.True((await validator.ValidateAsync(valid with { Credentials = new Dictionary<string, string?> { ["key"] = null } })).IsValid);
        Assert.True((await validator.ValidateAsync(valid with { PreservationOfficerName = new string('n', 200), PreservationOfficerTaxCode = new string('t', 32) })).IsValid);
        Assert.Throws<ArgumentNullException>(() => new SavePreservationConfigurationCommandValidator(null!));
    }

    /// <summary>The configuration validator names the field that is wrong.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Configuration_NamesTheInvalidFields()
    {
        var validator = new SavePreservationConfigurationCommandValidator(_hosts.Object);
        var valid = ValidConfiguration();
        var cases = new (string Field, SavePreservationConfigurationCommand Command)[]
        {
            ("jurisdiction", valid with { Jurisdiction = null }),
            ("jurisdiction", valid with { Jurisdiction = " " }),
            ("jurisdiction", valid with { Jurisdiction = "de" }),
            ("provider", valid with { Provider = null }),
            ("provider", valid with { Provider = "unknown" }),
            ("auto_seal_frequency", valid with { AutoSealFrequency = null }),
            ("auto_seal_frequency", valid with { AutoSealFrequency = "hourly" }),
            ("default_retention_years", valid with { DefaultRetentionYears = null }),
            ("default_retention_years", valid with { DefaultRetentionYears = 9 }),
            ("default_retention_years", valid with { DefaultRetentionYears = 51 }),
            ("is_active", valid with { IsActive = null }),
            ("preservation_officer_name", valid with { PreservationOfficerName = new string('n', 201) }),
            ("preservation_officer_tax_code", valid with { PreservationOfficerTaxCode = new string('t', 33) }),
            ("tsa_url", valid with { TsaUrl = "http://93.184.216.34/tsa" }),
            ("tsa_url", valid with { TsaUrl = "https://localhost/tsa" }),
            ("tsa_url", valid with { TsaUrl = "not a url" }),
            ("tsa_url", valid with { TsaUrl = "https://user:pass@93.184.216.34/tsa" }),
            ("tsa_url", valid with { TsaUrl = "https://93.184.216.34/ts a" }),
            ("tsa_url", valid with { TsaUrl = PublicUrl + new string('a', 500) }),
            ("credentials", valid with { Credentials = Enumerable.Range(0, 21).ToDictionary(i => string.Create(CultureInfo.InvariantCulture, $"k{i}"), _ => (string?)"v") }),
            ("credentials", valid with { Credentials = new Dictionary<string, string?> { [string.Empty] = "v" } }),
            ("credentials", valid with { Credentials = new Dictionary<string, string?> { ["k"] = new string('v', 1001) } }),
            ("tsa_credentials", valid with { TsaCredentials = new Dictionary<string, string?> { [new string('k', 101)] = "v" } }),
        };

        foreach (var (field, command) in cases)
        {
            var result = await validator.ValidateAsync(command);

            Assert.Contains(result.Errors, e => string.Equals(e.PropertyName, field, StringComparison.Ordinal));
        }
    }

    /// <summary>The dossier validator needs every text within its limit and a date.</summary>
    [Fact]
    public void Dossier_ChecksTheTextsAndTheDate()
    {
        var validator = new CreateProcedureDossierCommandValidator();
        var valid = ValidDossier();
        var cases = new (string Field, CreateProcedureDossierCommand Command)[]
        {
            ("title", valid with { Title = null }),
            ("title", valid with { Title = "  " }),
            ("title", valid with { Title = new string('t', 201) }),
            ("organisation_description", valid with { OrganisationDescription = null }),
            ("organisation_description", valid with { OrganisationDescription = new string('a', 20001) }),
            ("responsibilities", valid with { Responsibilities = null }),
            ("process_description", valid with { ProcessDescription = null }),
            ("technical_description", valid with { TechnicalDescription = null }),
            ("security_measures", valid with { SecurityMeasures = null }),
            ("periodic_check_policy", valid with { PeriodicCheckPolicy = null }),
            ("valid_from", valid with { ValidFrom = null }),
        };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.True(validator.Validate(valid with { Title = new string('t', 200), OrganisationDescription = new string('a', 20000) }).IsValid);
        foreach (var (field, command) in cases)
        {
            Assert.Contains(validator.Validate(command).Errors, e => string.Equals(e.PropertyName, field, StringComparison.Ordinal));
        }
    }

    /// <summary>The list of documents knows the search length and the page size.</summary>
    [Fact]
    public void Items_ChecksTheFilters()
    {
        var validator = new ListPreservationItemsQueryValidator();
        var none = new ListPreservationItemsQuery(new GridRequest(), null, null, null);

        Assert.True(validator.Validate(none).IsValid);
        Assert.True(validator.Validate(none with { Search = new string('s', 100), BatchId = Guid.NewGuid() }).IsValid);
        Assert.Equal("search", Assert.Single(validator.Validate(none with { Search = new string('s', 101) }).Errors).PropertyName);
        Assert.Equal("per_page", Assert.Single(validator.Validate(none with { Grid = new GridRequest(1, 101) }).Errors).PropertyName);
        // The constructor turns a non-positive size into the default, so the size is set directly
        Assert.Equal("per_page", Assert.Single(validator.Validate(none with { Grid = new GridRequest() with { PerPage = 0 } }).Errors).PropertyName);
    }

    /// <summary>The hash of a dossier follows its content, not its version, its state or its approval.</summary>
    [Fact]
    public void Hasher_FollowsTheContent()
    {
        var dossier = new PreservationProcedureDossier { Title = "Procedure", ProcessDescription = "Process", ValidFrom = new DateOnly(2026, 1, 1) };
        var same = new PreservationProcedureDossier { Title = "Procedure", ProcessDescription = "Process", ValidFrom = new DateOnly(2026, 1, 1), Version = 4, Status = PreservationDossierStatuses.Approved };
        var changed = new PreservationProcedureDossier { Title = "Procedure", ProcessDescription = "Another", ValidFrom = new DateOnly(2026, 1, 1) };
        var later = new PreservationProcedureDossier { Title = "Procedure", ProcessDescription = "Process", ValidFrom = new DateOnly(2026, 1, 2) };

        Assert.Equal(ProcedureDossierHasher.Compute(dossier), ProcedureDossierHasher.Compute(same));
        Assert.NotEqual(ProcedureDossierHasher.Compute(dossier), ProcedureDossierHasher.Compute(changed));
        Assert.NotEqual(ProcedureDossierHasher.Compute(dossier), ProcedureDossierHasher.Compute(later));
        Assert.Equal(64, ProcedureDossierHasher.Compute(dossier).Length);
        Assert.Throws<ArgumentNullException>(() => ProcedureDossierHasher.Compute(null!));
    }

    /// <summary>The view of the configuration hides the credentials and has defaults for a company that never saved one.</summary>
    [Fact]
    public void Presenter_HidesTheCredentials()
    {
        var defaults = PreservationConfigurationPresenter.Present(null);
        var configuration = new PreservationConfiguration
        {
            Jurisdiction = "ch",
            Provider = "swisscom",
            Credentials = "protected",
            TsaCredentials = string.Empty,
            DefaultRetentionYears = 20,
            IsActive = true,
        };
        var view = PreservationConfigurationPresenter.Present(configuration);
        var described = PreservationConfigurationPresenter.Describe(view);

        Assert.Equal("it", defaults.Jurisdiction);
        Assert.Equal("local", defaults.Provider);
        Assert.Equal(PreservationConfigurationPresenter.DefaultYears, defaults.DefaultRetentionYears);
        Assert.False(defaults.IsActive);
        Assert.True(view.HasCredentials);
        Assert.False(view.HasTsaCredentials);
        Assert.Equal(20, view.DefaultRetentionYears);
        Assert.True((bool)described["has_credentials"]!);
        Assert.DoesNotContain("credentials", described.Keys);
        Assert.Throws<ArgumentNullException>(() => PreservationConfigurationPresenter.Describe(null!));
    }

    /// <summary>The modes, the providers, the frequencies and the states list their values.</summary>
    [Fact]
    public void Vocabularies_ListTheirValues()
    {
        Assert.Equal(new[] { "it", "ch", "both" }, PreservationJurisdictionModes.All);
        Assert.Contains("local", PreservationProviders.All);
        Assert.Equal(new[] { "manual", "daily", "weekly", "monthly" }, PreservationAutoSealFrequencies.All);
        Assert.Equal(new[] { "draft", "approved", "superseded" }, PreservationDossierStatuses.All);
    }

    private static string Leaf(int index) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Create(CultureInfo.InvariantCulture, $"leaf-{index}"))));

    private static SavePreservationConfigurationCommand ValidConfiguration() => new(
        "both",
        "local",
        new Dictionary<string, string?> { ["api_key"] = "secret" },
        "Mario Rossi",
        "RSSMRA80A01H501U",
        PublicUrl,
        new Dictionary<string, string?> { ["user"] = "tsa" },
        "weekly",
        12,
        IsActive: true);

    private static CreateProcedureDossierCommand ValidDossier() => new("Title", "Organisation", "Responsibilities", "Process", "Technical", "Security", "Policy", new DateOnly(2026, 1, 1));
}
