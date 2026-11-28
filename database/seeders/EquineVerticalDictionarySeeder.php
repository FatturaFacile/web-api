<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\EquineCatalogTranslations;
use Database\Seeders\Translations\EquineUiFrontendTranslations;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;
use Modules\EquineVertical\Models\Substance;

/**
 * Global dictionary and reference data of the equine vertical (Mod 377): every text of the EQUINE group (UI labels, section titles, buttons, validation
 * and API messages, PPE stage checklists, AAEP lameness grades, farrier shoeing types, uterine edema grades, DPA / NON-DPA legal warnings, antidoping
 * substance names) in it / en / de / fr, served by GET /api/v1/verticals/equine/dictionary, and the FEI Clean Sport / DPA substance catalogue with its
 * detection and withdrawal times (config equine_vertical.substances). Idempotent: the rows are replaced by their natural key.
 */
final class EquineVerticalDictionarySeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        $this->seedTexts();
        $this->seedSubstances();
    }

    private function seedTexts(): void
    {
        $now = now();

        foreach (TranslationSeeder::LOCALES as $locale) {
            $texts = EquineCatalogTranslations::all($locale) + EquineUiFrontendTranslations::all($locale);
            $texts = array_filter($texts, static fn (string $key): bool => str_starts_with($key, 'EQUINE.'), ARRAY_FILTER_USE_KEY);

            DB::transaction(function () use ($locale, $texts, $now): void {
                DB::table('translations')->whereNull('tenant_id')->where('locale', $locale)->where('group', 'EQUINE')->delete();

                $rows = [];

                foreach ($texts as $key => $value) {
                    $rows[] = ['tenant_id' => null, 'locale' => $locale, 'group' => 'EQUINE', 'key' => $key, 'value' => $value, 'is_locked' => false, 'created_at' => $now, 'updated_at' => $now];
                }

                foreach (array_chunk($rows, 500) as $chunk) {
                    DB::table('translations')->insert($chunk);
                }
            });

            Cache::forget("translations_global_{$locale}");
        }
    }

    private function seedSubstances(): void
    {
        foreach ((array) config('equine_vertical.substances') as $row) {
            Substance::query()->updateOrCreate(
                ['tenant_id' => null, 'code' => $row['code']],
                [
                    'category' => $row['category'],
                    'detection_time_hours' => $row['detection'],
                    'ia_detection_time_hours' => $row['ia'],
                    'withdrawal_time_hours' => $row['withdrawal'],
                    'meat_withdrawal_days' => $row['meat_days'],
                    'banned_for_dpa' => $row['dpa_banned'],
                    'essential_substance' => $row['essential'],
                ],
            );
        }
    }
}
