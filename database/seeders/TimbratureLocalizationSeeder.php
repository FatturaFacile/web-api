<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\TimbratureFrontendTranslations;
use Illuminate\Database\Seeder;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;
use Modules\Platform\Localization\Infrastructure\Cache\DictionaryCache;

/**
 * Idempotent 5-locale seeder for Issue #10 (Timbrature — Mod 072):
 * seeds all TIMBRATURE.* keys across it-CH, de-CH, fr-CH, en, and it-IT (plus base fallbacks it, de, fr).
 */
final class TimbratureLocalizationSeeder extends Seeder
{
    /**
     * @var list<string>
     */
    public const array FIVE_LOCALES = ['it-CH', 'de-CH', 'fr-CH', 'en', 'it-IT'];

    public function run(): void
    {
        $localesToSeed = array_values(array_unique([...self::FIVE_LOCALES, 'it', 'de', 'fr']));
        $now = now();

        DB::transaction(function () use ($localesToSeed, $now): void {
            foreach ($localesToSeed as $locale) {
                $translations = TimbratureFrontendTranslations::all($locale);
                $keys = array_keys($translations);

                foreach (array_chunk($keys, 500) as $chunkKeys) {
                    DB::table('translations')
                        ->whereNull('tenant_id')
                        ->where('locale', $locale)
                        ->whereIn('key', $chunkKeys)
                        ->delete();
                }

                $rows = [];
                foreach ($translations as $key => $value) {
                    $rows[] = [
                        'tenant_id' => null,
                        'locale' => $locale,
                        'group' => explode('.', (string) $key, 2)[0],
                        'key' => $key,
                        'value' => $value,
                        'is_locked' => false,
                        'created_at' => $now,
                        'updated_at' => $now,
                    ];
                }

                foreach (array_chunk($rows, 200) as $chunk) {
                    DB::table('translations')->insert($chunk);
                }
            }
        });

        foreach ($localesToSeed as $locale) {
            Cache::forget("translations_global_{$locale}");
        }

        if (app()->bound(DictionaryCache::class)) {
            app(DictionaryCache::class)->flushSystem();
        }
    }
}
