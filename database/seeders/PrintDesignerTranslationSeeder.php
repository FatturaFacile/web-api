<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\PrintDesignerCatalogFrontendTranslations;
use Database\Seeders\Translations\PrintDesignerUiFrontendTranslations;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;
use Modules\Platform\Localization\Infrastructure\Cache\DictionaryCache;

/**
 * Seeds only the dictionary of the print designer (PRINTD.* and the NAV / PAGE_TITLE keys of its menu) in it, en, de and fr, without rebuilding the whole
 * frontend dictionary. A full `FrontendTranslationSeeder` run contains the same texts, so the two never disagree.
 */
final class PrintDesignerTranslationSeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        $now = now();

        DB::transaction(function () use ($now): void {
            foreach (TranslationSeeder::LOCALES as $locale) {
                $texts = PrintDesignerCatalogFrontendTranslations::all($locale) + PrintDesignerUiFrontendTranslations::all($locale);

                foreach (array_chunk(array_keys($texts), 500) as $keys) {
                    DB::table('translations')->whereNull('tenant_id')->where('locale', $locale)->whereIn('key', $keys)->delete();
                }

                $rows = [];

                foreach ($texts as $key => $value) {
                    $rows[] = [
                        'tenant_id' => null, 'locale' => $locale, 'group' => explode('.', (string) $key, 2)[0], 'key' => $key, 'value' => $value,
                        'is_locked' => false, 'created_at' => $now, 'updated_at' => $now,
                    ];
                }

                foreach (array_chunk($rows, 500) as $chunk) {
                    DB::table('translations')->insert($chunk);
                }

                Cache::forget("translations_global_{$locale}");
            }
        });

        app(DictionaryCache::class)->flushSystem();
    }
}
