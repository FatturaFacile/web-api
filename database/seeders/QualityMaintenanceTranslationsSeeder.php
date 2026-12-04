<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\QualityMaintenanceCatalogTranslations;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;

/**
 * Global dictionary of the quality and maintenance module (Mod 066): the QMC group (API messages and errors, alert labels, enumeration labels) in it / en / de / fr.
 * The frontend dictionary (FrontendTranslationSeeder) serves the labels of the screens. Idempotent: the rows of the group are replaced.
 */
final class QualityMaintenanceTranslationsSeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        $now = now();

        foreach (TranslationSeeder::LOCALES as $locale) {
            $texts = array_filter(QualityMaintenanceCatalogTranslations::all($locale), static fn (string $key): bool => str_starts_with($key, 'QMC.'), ARRAY_FILTER_USE_KEY);

            DB::transaction(function () use ($locale, $texts, $now): void {
                DB::table('translations')->whereNull('tenant_id')->where('locale', $locale)->where('group', 'QMC')->delete();

                $rows = [];

                foreach ($texts as $key => $value) {
                    $rows[] = ['tenant_id' => null, 'locale' => $locale, 'group' => 'QMC', 'key' => $key, 'value' => $value, 'is_locked' => false, 'created_at' => $now, 'updated_at' => $now];
                }

                foreach (array_chunk($rows, 500) as $chunk) {
                    DB::table('translations')->insert($chunk);
                }
            });

            Cache::forget("translations_global_{$locale}");
        }
    }
}
