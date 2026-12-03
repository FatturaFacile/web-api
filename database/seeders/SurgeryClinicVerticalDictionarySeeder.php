<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\SurgeryClinicCatalogTranslations;
use Database\Seeders\Translations\SurgeryClinicUiFrontendTranslations;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;

/**
 * Global dictionary of the outpatient surgery clinic vertical (Mod 309): every text of the SURGERY_CLINIC group (UI labels, section titles, buttons,
 * enumeration labels, WHO checklist items, tariff labels, validation and API messages) in it / en / de / fr, served by
 * GET /api/v1/verticals/surgery-clinic/dictionary. Idempotent: the rows of the group are replaced.
 */
final class SurgeryClinicVerticalDictionarySeeder extends GlobalDataSeeder
{
    public const string GROUP = 'SURGERY_CLINIC';

    protected function seedGlobalData(): void
    {
        $now = now();

        foreach (TranslationSeeder::LOCALES as $locale) {
            $texts = SurgeryClinicCatalogTranslations::all($locale) + SurgeryClinicUiFrontendTranslations::all($locale);
            $texts = array_filter($texts, static fn (string $key): bool => str_starts_with($key, 'SURGERY.'), ARRAY_FILTER_USE_KEY);

            DB::transaction(function () use ($locale, $texts, $now): void {
                DB::table('translations')->whereNull('tenant_id')->where('locale', $locale)->where('group', self::GROUP)->delete();

                $rows = [];

                foreach ($texts as $key => $value) {
                    $rows[] = ['tenant_id' => null, 'locale' => $locale, 'group' => self::GROUP, 'key' => $key, 'value' => $value, 'is_locked' => false, 'created_at' => $now, 'updated_at' => $now];
                }

                foreach (array_chunk($rows, 500) as $chunk) {
                    DB::table('translations')->insert($chunk);
                }
            });

            Cache::forget("translations_global_{$locale}");
        }
    }
}
