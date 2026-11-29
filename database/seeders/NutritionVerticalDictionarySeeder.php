<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\NutritionCatalogTranslations;
use Database\Seeders\Translations\NutritionUiFrontendTranslations;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;

/**
 * Global dictionary of the nutrition practice vertical (Mod 270): every text of the NUTRITION group (UI labels, section titles, buttons, enumeration
 * labels, food names, report headings, validation and API messages) in it / en / de / fr, served by GET /api/v1/verticals/nutrition/dictionary and used by
 * the PDF report. Idempotent: the rows of the group are replaced.
 */
final class NutritionVerticalDictionarySeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        $now = now();

        foreach (TranslationSeeder::LOCALES as $locale) {
            $texts = NutritionCatalogTranslations::all($locale) + NutritionUiFrontendTranslations::all($locale);
            $texts = array_filter($texts, static fn (string $key): bool => str_starts_with($key, 'NUTRITION.'), ARRAY_FILTER_USE_KEY);

            DB::transaction(function () use ($locale, $texts, $now): void {
                DB::table('translations')->whereNull('tenant_id')->where('locale', $locale)->where('group', 'NUTRITION')->delete();

                $rows = [];

                foreach ($texts as $key => $value) {
                    $rows[] = ['tenant_id' => null, 'locale' => $locale, 'group' => 'NUTRITION', 'key' => $key, 'value' => $value, 'is_locked' => false, 'created_at' => $now, 'updated_at' => $now];
                }

                foreach (array_chunk($rows, 500) as $chunk) {
                    DB::table('translations')->insert($chunk);
                }
            });

            Cache::forget("translations_global_{$locale}");
        }
    }
}
