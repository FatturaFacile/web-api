<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\GrantsCatalogTranslations;
use Database\Seeders\Translations\GrantsUiFrontendTranslations;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;

/**
 * Global dictionary of the grants and innovation module (Mod 385): every text of the GRANTS group (UI labels, KPI cards, table headers, buttons, tooltips,
 * enumeration labels, regularisation steps, pillar reasons, validation texts and API messages) in it / en / de / fr, served by GET /api/v1/grants/dictionary.
 * Idempotent: the rows of the group are replaced.
 */
final class GrantsDictionarySeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        $now = now();

        foreach (TranslationSeeder::LOCALES as $locale) {
            $texts = GrantsCatalogTranslations::all($locale) + GrantsUiFrontendTranslations::all($locale);
            $texts = array_filter($texts, static fn (string $key): bool => str_starts_with($key, 'GRANTS.'), ARRAY_FILTER_USE_KEY);

            DB::transaction(function () use ($locale, $texts, $now): void {
                DB::table('translations')->whereNull('tenant_id')->where('locale', $locale)->where('group', 'GRANTS')->delete();

                $rows = [];

                foreach ($texts as $key => $value) {
                    $rows[] = ['tenant_id' => null, 'locale' => $locale, 'group' => 'GRANTS', 'key' => $key, 'value' => $value, 'is_locked' => false, 'created_at' => $now, 'updated_at' => $now];
                }

                foreach (array_chunk($rows, 500) as $chunk) {
                    DB::table('translations')->insert($chunk);
                }
            });

            Cache::forget("translations_global_{$locale}");
        }
    }
}
