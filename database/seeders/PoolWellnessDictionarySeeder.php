<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\PoolWellnessCatalogTranslations;
use Database\Seeders\Translations\PoolWellnessUiFrontendTranslations;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;
use Modules\PoolWellness\Models\ChemicalDosingRule;

/**
 * Global dictionary and reference data of the swimming pools, wellness centers and water treatment vertical (Mod 362): every text of the POOL group
 * (UI labels, enum labels, parameters, chemicals, checklist steps, corrective actions, dosing instructions, report labels, API messages and errors)
 * in it / en / de / fr, served by GET /api/v1/verticals/pool-wellness/dictionary (the Italian text serves it-CH and it-IT, the German de-CH, the
 * French fr-CH), and the default dosing rules of every company (global rows of pool_chemical_dosing_rules, so the calculator works out of the box).
 * Idempotent: the rows are replaced by their natural key.
 */
final class PoolWellnessDictionarySeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        $this->seedTexts();
        $this->seedDosingRules();
    }

    private function seedTexts(): void
    {
        $now = now();

        foreach (TranslationSeeder::LOCALES as $locale) {
            $texts = PoolWellnessCatalogTranslations::all($locale) + PoolWellnessUiFrontendTranslations::all($locale);
            $texts = array_filter($texts, static fn (string $key): bool => str_starts_with($key, 'POOL.'), ARRAY_FILTER_USE_KEY);

            DB::transaction(function () use ($locale, $texts, $now): void {
                DB::table('translations')->whereNull('tenant_id')->where('locale', $locale)->where('group', 'POOL')->delete();

                $rows = [];

                foreach ($texts as $key => $value) {
                    $rows[] = ['tenant_id' => null, 'locale' => $locale, 'group' => 'POOL', 'key' => $key, 'value' => $value, 'is_locked' => false, 'created_at' => $now, 'updated_at' => $now];
                }

                foreach (array_chunk($rows, 500) as $chunk) {
                    DB::table('translations')->insert($chunk);
                }
            });

            Cache::forget("translations_global_{$locale}");
        }
    }

    private function seedDosingRules(): void
    {
        foreach ((array) config('pool_wellness.dosing_rules') as $rule) {
            ChemicalDosingRule::query()->updateOrCreate(
                ['tenant_id' => null, 'code' => $rule['code']],
                [
                    'chemical_code' => $rule['chemical_code'],
                    'target' => $rule['target'],
                    'calculation_mode' => $rule['mode'],
                    'amount_per_m3' => $rule['amount_per_m3'],
                    'per_delta' => $rule['per_delta'],
                    'unit' => $rule['unit'],
                    'concentration_percent' => $rule['concentration'],
                    'priority' => $rule['priority'],
                    'is_active' => true,
                ],
            );
        }
    }
}
