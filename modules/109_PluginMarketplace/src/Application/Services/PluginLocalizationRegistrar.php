<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Services;

use Database\Seeders\TranslationSeeder;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;
use Modules\PluginMarketplace\Domain\ValueObjects\PluginIdentity;
use Modules\PluginMarketplace\Models\MarketplacePluginManifest;

/**
 * Registers the localization bundle of a plugin (it, en, de, fr and the regional codes it-CH, it-IT, de-CH, fr-CH) in the translation store of the company,
 * under the group PLG and the prefix `PLG.<plugin id>.`, so the web client resolves plugin labels through the same API dictionary as every other text. A
 * plugin can only write keys under its own prefix: it can never override a text of the core. The regional codes map to the language rows of the store
 * (it-CH and it-IT to it, de-CH to de, fr-CH to fr) and a regional text wins over the plain language text of the bundle.
 */
final class PluginLocalizationRegistrar
{
    public const string GROUP = 'PLG';

    /**
     * @return int the number of rows written
     */
    public function register(string $tenantId, MarketplacePluginManifest $manifest): int
    {
        $this->unregister($tenantId, $manifest->plugin_id);

        $prefix = PluginIdentity::translationPrefix($manifest->plugin_id);
        $texts = [];

        foreach ($this->bundleByLanguage((array) ($manifest->entry_points_json['localization'] ?? [])) as $language => $entries) {
            foreach ($entries as $key => $text) {
                $texts[$language][$prefix.$key] = $text;
            }
        }

        $now = now();
        $rows = [];

        foreach ($texts as $language => $entries) {
            foreach ($entries as $key => $value) {
                $rows[] = [
                    'tenant_id' => $tenantId, 'locale' => $language, 'group' => self::GROUP, 'key' => $key, 'value' => $value,
                    'is_locked' => false, 'created_at' => $now, 'updated_at' => $now,
                ];
            }
        }

        foreach (array_chunk($rows, 200) as $chunk) {
            DB::table('translations')->insert($chunk);
        }

        $this->forgetCache($tenantId);

        return count($rows);
    }

    public function unregister(string $tenantId, string $pluginId): void
    {
        $prefix = PluginIdentity::translationPrefix($pluginId);
        $ids = DB::table('translations')->where('tenant_id', $tenantId)->where('group', self::GROUP)->get(['id', 'key'])
            ->filter(static fn (object $row): bool => str_starts_with((string) $row->key, $prefix))
            ->pluck('id')->all();

        foreach (array_chunk($ids, 200) as $chunk) {
            DB::table('translations')->whereIn('id', $chunk)->delete();
        }

        $this->forgetCache($tenantId);
    }

    /**
     * @param  array<string, mixed>  $bundle
     * @return array<string, array<string, string>>
     */
    private function bundleByLanguage(array $bundle): array
    {
        $byLanguage = [];
        $locales = array_keys($bundle);
        usort($locales, static fn (string|int $a, string|int $b): int => strlen((string) $a) <=> strlen((string) $b));

        foreach ($locales as $locale) {
            $language = strtolower(substr((string) $locale, 0, 2));

            if (! in_array($language, TranslationSeeder::LOCALES, true) || ! is_array($bundle[$locale])) {
                continue;
            }

            foreach ($bundle[$locale] as $key => $text) {
                $byLanguage[$language][(string) $key] = (string) $text;
            }
        }

        return $byLanguage;
    }

    private function forgetCache(string $tenantId): void
    {
        foreach (TranslationSeeder::LOCALES as $locale) {
            Cache::forget("translations_{$tenantId}_{$locale}");
        }
    }
}
