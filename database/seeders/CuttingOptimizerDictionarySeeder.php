<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\CuttingOptimizerTranslations;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;

/**
 * Global dictionary of the cutting optimizer (Mod 359): every text of the CUTTING group (UI labels, enumeration labels, validation and API messages)
 * in it / en / de / fr, served by GET /api/v1/manufacturing/cutting-dictionary. Idempotent: the rows are replaced by their natural key.
 */
final class CuttingOptimizerDictionarySeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        $now = now();

        foreach (TranslationSeeder::LOCALES as $locale) {
            $texts = array_filter(CuttingOptimizerTranslations::all($locale), static fn (string $key): bool => str_starts_with($key, 'CUTTING.'), ARRAY_FILTER_USE_KEY);

            DB::transaction(function () use ($locale, $texts, $now): void {
                DB::table('translations')->whereNull('tenant_id')->where('locale', $locale)->where('group', 'CUTTING')->delete();

                $rows = [];

                foreach ($texts as $key => $value) {
                    $rows[] = ['tenant_id' => null, 'locale' => $locale, 'group' => 'CUTTING', 'key' => $key, 'value' => $value, 'is_locked' => false, 'created_at' => $now, 'updated_at' => $now];
                }

                foreach (array_chunk($rows, 500) as $chunk) {
                    DB::table('translations')->insert($chunk);
                }
            });

            Cache::forget("translations_global_{$locale}");
        }
    }
}
