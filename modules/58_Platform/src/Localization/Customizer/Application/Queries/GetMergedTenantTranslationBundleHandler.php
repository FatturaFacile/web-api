<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Application\Queries;

use Modules\Platform\Localization\Customizer\Application\Data\BundleData;
use Modules\Platform\Localization\Customizer\Application\Services\BundleMetadataBuilder;
use Modules\Platform\Localization\Customizer\Domain\Services\BundleDeltaManifest;
use Modules\Platform\Localization\Customizer\Infrastructure\Persistence\TenantBundleCompiler;
use Modules\Platform\Localization\Infrastructure\Cache\DictionaryCache;
use Modules\Platform\Localization\Infrastructure\Persistence\DictionaryBuilder;

final class GetMergedTenantTranslationBundleHandler
{
    public function __construct(
        private readonly DictionaryCache $cache,
        private readonly DictionaryBuilder $builder,
        private readonly TenantBundleCompiler $compiler,
        private readonly BundleDeltaManifest $manifests,
        private readonly BundleMetadataBuilder $metadata,
    ) {}

    public function __invoke(GetMergedTenantTranslationBundleQuery $query): BundleData
    {
        $locale = $query->locale->dictionaryLocale();

        if ($query->tenantId === null) {
            $payload = $this->cache->remember(null, $locale->value(), fn (): array => $this->builder->build(null, $locale));

            return new BundleData($query->locale->value, $payload['version_hash'], $payload['entries']);
        }

        $compiled = $this->compiler->compile($query->tenantId, $query->locale);
        $metadata = $query->includeMetadata
            ? $this->metadata->build($query->tenantId, $query->locale, $compiled['entries'], $this->builder->system($locale))
            : null;

        if (! $query->isDelta()) {
            return new BundleData($query->locale->value, $compiled['version_hash'], $compiled['entries'], null, false, $metadata);
        }

        $delta = $this->manifests->delta($compiled['manifest'], $compiled['entries'], $query->sinceVersion, $query->sinceTimestamp);

        if ($delta === null) {
            // Unknown version, or the system dictionary changed: the client downloads the whole bundle again.
            return new BundleData($query->locale->value, $compiled['version_hash'], $compiled['entries'], null, true, $metadata);
        }

        return new BundleData($query->locale->value, $compiled['version_hash'], [], $delta, false, $metadata);
    }
}
