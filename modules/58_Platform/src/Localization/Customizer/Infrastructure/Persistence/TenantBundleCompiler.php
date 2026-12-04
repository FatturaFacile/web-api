<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Infrastructure\Persistence;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Platform\Localization\Customizer\Domain\Enums\CustomizerLocale;
use Modules\Platform\Localization\Customizer\Domain\Services\BundleDeltaManifest;
use Modules\Platform\Localization\Infrastructure\Cache\DictionaryCache;
use Modules\Platform\Localization\Infrastructure\Persistence\DictionaryBuilder;

/**
 * Compiles the merged bundle of a tenant and locale (system dictionary, presets, overrides, fallback chain), keeps it in the
 * versioned dictionary cache (Redis in production) and in `translation_bundle_caches` together with its delta manifest.
 *
 * @phpstan-import-type Manifest from BundleDeltaManifest
 */
final class TenantBundleCompiler
{
    public function __construct(
        private readonly DictionaryCache $cache,
        private readonly DictionaryBuilder $builder,
        private readonly BundleDeltaManifest $manifests,
    ) {}

    /**
     * @return array{entries: array<string, string>, version_hash: string, manifest: Manifest}
     */
    public function compile(string $tenantId, CustomizerLocale $code): array
    {
        $locale = $code->dictionaryLocale();
        $payload = $this->cache->remember($tenantId, $locale->value(), fn (): array => $this->builder->build($tenantId, $locale));
        $systemVersion = (int) $this->cache->version(null);

        $row = DB::table('translation_bundle_caches')->where('tenant_id', $tenantId)->where('locale_code', $code->value)->first();
        $stored = $row === null ? null : $this->decode($row->delta_manifest_json);

        if ($row !== null && (string) $row->etag_hash === $payload['version_hash'] && $stored !== null && (int) ($stored['system_version'] ?? -1) === $systemVersion) {
            /** @var Manifest $stored */
            return ['entries' => $payload['entries'], 'version_hash' => $payload['version_hash'], 'manifest' => $stored];
        }

        $manifest = $this->manifests->build($stored, $payload['entries'], $this->builder->system($locale), $systemVersion, $payload['version_hash'], time());
        $now = now();
        $values = [
            'etag_hash' => $payload['version_hash'],
            'compiled_flat_json_payload' => json_encode($payload['entries'], JSON_UNESCAPED_UNICODE | JSON_THROW_ON_ERROR),
            'delta_manifest_json' => json_encode($manifest, JSON_UNESCAPED_UNICODE | JSON_THROW_ON_ERROR),
            'updated_at' => $now,
        ];

        if ($row === null) {
            DB::table('translation_bundle_caches')->insert($values + ['id' => (string) Str::uuid7(), 'tenant_id' => $tenantId, 'locale_code' => $code->value, 'created_at' => $now]);
        } else {
            DB::table('translation_bundle_caches')->where('id', $row->id)->update($values);
        }

        return ['entries' => $payload['entries'], 'version_hash' => $payload['version_hash'], 'manifest' => $manifest];
    }

    /**
     * Stamps the invalidation moment of the bundle after a change (the cache version itself is bumped by TranslationsChanged).
     */
    public function markInvalidated(string $tenantId, CustomizerLocale $code): void
    {
        DB::table('translation_bundle_caches')
            ->where('tenant_id', $tenantId)
            ->where('locale_code', $code->value)
            ->update(['last_invalidated_at' => now()]);
    }

    /**
     * @return array<string, mixed>|null
     */
    private function decode(mixed $json): ?array
    {
        if (is_array($json)) {
            return $json;
        }

        $decoded = is_string($json) ? json_decode($json, true) : null;

        return is_array($decoded) ? $decoded : null;
    }
}
