// <copyright file="OcrPipeline.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.OcrExtraction;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>
/// Reads the document of a job with the engines the company chose: the primary one first, the fallback one when it fails. The
/// engines run one after the other inside the request, so a job leaves here ready for review or failed. Nothing is saved.
/// </summary>
/// <param name="providers">The engines this installation can run.</param>
/// <param name="configurations">The configuration of the company.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="versionFinder">The version finder.</param>
/// <param name="reader">The vault reader.</param>
/// <param name="matcher">The supplier matcher.</param>
public sealed class OcrPipeline(
    IEnumerable<IOcrProvider> providers,
    OcrConfigurationStore configurations,
    ISecretProtector secrets,
    DmsVersionFinder versionFinder,
    DmsFileReader reader,
    OcrVendorMatcher matcher)
{
    /// <summary>The reason given when the file of the document is not in the vault.</summary>
    public const string FileMissingReason = "file_missing";

    /// <summary>The reason given when no engine of the chain can run in this installation.</summary>
    public const string ProviderUnavailableReason = "provider_unavailable";

    /// <summary>Reads the document of a job and fills the job.</summary>
    /// <param name="job">The job.</param>
    /// <param name="document">The document of the job.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RunAsync(OcrExtractionJob job, DmsDocument document, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(job);
        ArgumentNullException.ThrowIfNull(document);
        return RunCoreAsync(job, document, cancellationToken);
    }

    private static void Fail(OcrExtractionJob job, string reason)
    {
        job.Status = OcrJobStatuses.Failed;
        job.FailureReason = reason;
    }

    private async Task RunCoreAsync(OcrExtractionJob job, DmsDocument document, CancellationToken cancellationToken)
    {
        job.Attempts++;
        job.Status = OcrJobStatuses.Processing;
        DmsFileDto file;
        try
        {
            var version = await versionFinder.RequireCurrentAsync(document, cancellationToken).ConfigureAwait(false);
            file = await reader.ReadAsync(version, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception unread) when (unread is EntityNotFoundException or FieldRuleViolationException)
        {
            Fail(job, FileMissingReason);
            return;
        }

        var configuration = await configurations.FindAsync(cancellationToken).ConfigureAwait(false);
        var settings = OcrProviderSettingsStore.Read(configuration?.ProviderSettingsJson);
        var chain = new[] { configuration?.PrimaryProvider ?? OcrProviders.Native, configuration?.FallbackProvider }
            .OfType<string>()
            .Distinct(StringComparer.Ordinal);
        var reason = ProviderUnavailableReason;
        foreach (var name in chain)
        {
            var provider = providers.FirstOrDefault(p => string.Equals(p.Name, name, StringComparison.Ordinal));
            if (provider is null)
            {
                reason = ProviderUnavailableReason;
                continue;
            }

            var request = new OcrProviderRequest(file.Content, file.ContentType, file.FileName, Settings(settings, name));
            OcrProviderResult result;
            try
            {
                result = await provider.ExtractAsync(request, cancellationToken).ConfigureAwait(false);
            }
            catch (OcrProviderException exception)
            {
                reason = exception.Message;
                continue;
            }

            if (result.FailureReason is not null)
            {
                reason = result.FailureReason;
                continue;
            }

            await ApplyAsync(job, provider.Name, result, cancellationToken).ConfigureAwait(false);
            return;
        }

        Fail(job, reason);
    }

    private async Task ApplyAsync(OcrExtractionJob job, string provider, OcrProviderResult result, CancellationToken cancellationToken)
    {
        job.OcrProviderUsed = provider;
        job.ExtractionMethod = string.Equals(provider, OcrProviders.Native, StringComparison.Ordinal) ? OcrExtractionMethods.Rules : OcrExtractionMethods.Provider;
        job.ExtractedJson = OcrJson.BuildExtracted(result);
        job.OverallConfidenceScore = OcrJson.Confidence(result);
        job.LlmTokensUsed = result.TokensUsed;
        job.VendorId ??= await matcher.FindAsync(OcrJson.VendorVatNumber(result), cancellationToken).ConfigureAwait(false);
        job.FailureReason = null;
        job.Status = OcrJobStatuses.ReadyForReview;
    }

    private OcrProviderSettings Settings(IReadOnlyDictionary<string, OcrStoredProviderSettings> stored, string name)
    {
        if (!stored.TryGetValue(name, out var item))
        {
            return new OcrProviderSettings(Endpoint: null, Model: null, ApiKey: null, Languages: null);
        }

        var key = string.IsNullOrEmpty(item.ProtectedApiKey) ? null : secrets.Unprotect(item.ProtectedApiKey);
        return new OcrProviderSettings(item.Endpoint, item.Model, key, item.Languages);
    }
}
