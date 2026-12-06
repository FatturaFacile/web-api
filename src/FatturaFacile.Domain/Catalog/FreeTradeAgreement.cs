// <copyright file="FreeTradeAgreement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Catalog;

/// <summary>
/// A free trade agreement (table "free_trade_agreements"): reference data shared by every tenant with the partner
/// countries, the accepted origin proofs and the declaration texts by locale.
/// </summary>
/// <param name="code">The code (trimmed, at most <see cref="FreeTradeAgreement.CodeMaxLength"/> characters).</param>
public sealed class FreeTradeAgreement(string code) : BaseEnterpriseEntity
{
    /// <summary>
    /// The maximum length of the code.
    /// </summary>
    public const int CodeMaxLength = 255;

    /// <summary>
    /// The maximum length of a proof type.
    /// </summary>
    public const int ProofTypeMaxLength = 50;

    /// <summary>
    /// The smallest number of partner countries.
    /// </summary>
    public const int MinPartnerCountries = 2;

    private readonly Dictionary<string, string> _name = [with(StringComparer.OrdinalIgnoreCase)];
    private readonly List<string> _partnerCountries = [];
    private readonly List<string> _proofTypes = [];
    private readonly Dictionary<string, string> _declarationTemplates = [with(StringComparer.OrdinalIgnoreCase)];
    private readonly Dictionary<string, string> _declarationTemplatesNoAuth = [with(StringComparer.OrdinalIgnoreCase)];

    /// <summary>
    /// Gets the tenant column of the table; always <see langword="null"/>, the table is shared by every tenant.
    /// </summary>
    public Guid? TenantId { get; }

    /// <summary>
    /// Gets the code, unique among all rows.
    /// </summary>
    public string Code { get; private set; } = CatalogText.Required(code, CodeMaxLength, nameof(code));

    /// <summary>
    /// Gets the names by locale.
    /// </summary>
    public IReadOnlyDictionary<string, string> Name => _name;

    /// <summary>
    /// Gets the ISO 3166-1 alpha-2 codes of the partner countries.
    /// </summary>
    public IReadOnlyList<string> PartnerCountries => _partnerCountries.AsReadOnly();

    /// <summary>
    /// Gets the maximum value in euro an origin declaration may cover, when limited.
    /// </summary>
    public decimal? ValueThresholdEur { get; private set; }

    /// <summary>
    /// Gets the maximum value in Swiss francs an origin declaration may cover, when limited.
    /// </summary>
    public decimal? ValueThresholdChf { get; private set; }

    /// <summary>
    /// Gets the accepted proofs of origin.
    /// </summary>
    public IReadOnlyList<string> ProofTypes => _proofTypes.AsReadOnly();

    /// <summary>
    /// Gets a value indicating whether the agreement recognizes approved exporters.
    /// </summary>
    public bool SupportsApprovedExporter { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the agreement recognizes REX registered exporters.
    /// </summary>
    public bool SupportsRex { get; private set; }

    /// <summary>
    /// Gets the declaration texts by locale for exporters with an authorization.
    /// </summary>
    public IReadOnlyDictionary<string, string> DeclarationTemplates => _declarationTemplates;

    /// <summary>
    /// Gets the declaration texts by locale for exporters without an authorization.
    /// </summary>
    public IReadOnlyDictionary<string, string> DeclarationTemplatesNoAuth => _declarationTemplatesNoAuth;

    /// <summary>
    /// Gets the free notes, when any.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the agreement is in use.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Changes the code.
    /// </summary>
    /// <param name="code">The new code.</param>
    public void Recode(string code) => Code = CatalogText.Required(code, CodeMaxLength, nameof(code));

    /// <summary>
    /// Replaces the names; a null text is dropped.
    /// </summary>
    /// <param name="name">The names by locale.</param>
    public void Rename(IReadOnlyDictionary<string, string?> name) => Replace(_name, name);

    /// <summary>
    /// Replaces the partner countries.
    /// </summary>
    /// <param name="countries">The two-letter uppercase codes (at least <see cref="MinPartnerCountries"/>).</param>
    /// <exception cref="ArgumentException">Too few countries or a malformed code.</exception>
    public void SetPartnerCountries(IEnumerable<string> countries)
    {
        ArgumentNullException.ThrowIfNull(countries);
        var list = countries.ToList();
        if (list.Count < MinPartnerCountries || list.Exists(c => c is not { Length: 2 } || !c.All(char.IsAsciiLetterUpper)))
        {
            throw new ArgumentException("An agreement needs at least two partner countries given as two uppercase letters.", nameof(countries));
        }

        _partnerCountries.Clear();
        _partnerCountries.AddRange(list);
    }

    /// <summary>
    /// Sets the value thresholds.
    /// </summary>
    /// <param name="eur">The threshold in euro (not negative), or <see langword="null"/>.</param>
    /// <param name="chf">The threshold in Swiss francs (not negative), or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">A threshold is negative.</exception>
    public void SetThresholds(decimal? eur, decimal? chf)
    {
        if (eur < 0 || chf < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(eur), eur, "A threshold cannot be negative.");
        }

        ValueThresholdEur = eur;
        ValueThresholdChf = chf;
    }

    /// <summary>
    /// Replaces the accepted proofs of origin.
    /// </summary>
    /// <param name="proofTypes">The proof types (at least one, each at most <see cref="ProofTypeMaxLength"/> characters).</param>
    /// <exception cref="ArgumentException">No proof type is supplied.</exception>
    public void SetProofTypes(IEnumerable<string> proofTypes)
    {
        ArgumentNullException.ThrowIfNull(proofTypes);
        var list = proofTypes.Select(p => CatalogText.Required(p, ProofTypeMaxLength, nameof(proofTypes))).ToList();
        if (list.Count == 0)
        {
            throw new ArgumentException("At least one proof type is required.", nameof(proofTypes));
        }

        _proofTypes.Clear();
        _proofTypes.AddRange(list);
    }

    /// <summary>
    /// Sets which exporter statuses the agreement recognizes.
    /// </summary>
    /// <param name="approvedExporter">Whether approved exporters are recognized.</param>
    /// <param name="rex">Whether REX registered exporters are recognized.</param>
    public void SetExporterSupport(bool approvedExporter, bool rex)
    {
        SupportsApprovedExporter = approvedExporter;
        SupportsRex = rex;
    }

    /// <summary>
    /// Replaces the declaration texts for exporters with an authorization; a null text is dropped.
    /// </summary>
    /// <param name="templates">The texts by locale.</param>
    public void SetDeclarationTemplates(IReadOnlyDictionary<string, string?> templates) =>
        Replace(_declarationTemplates, templates);

    /// <summary>
    /// Replaces the declaration texts for exporters without an authorization; a null text is dropped.
    /// </summary>
    /// <param name="templates">The texts by locale.</param>
    public void SetDeclarationTemplatesNoAuth(IReadOnlyDictionary<string, string?> templates) =>
        Replace(_declarationTemplatesNoAuth, templates);

    /// <summary>
    /// Sets the notes.
    /// </summary>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    public void SetNotes(string? notes) => Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();

    /// <summary>
    /// Enables or disables the agreement.
    /// </summary>
    /// <param name="isActive">The new state.</param>
    public void SetActive(bool isActive) => IsActive = isActive;

    private static void Replace(Dictionary<string, string> target, IReadOnlyDictionary<string, string?> source)
    {
        ArgumentNullException.ThrowIfNull(source);
        target.Clear();
        foreach (var (locale, text) in source.Where(pair => pair.Value is not null))
        {
            target[locale] = text!;
        }
    }
}
