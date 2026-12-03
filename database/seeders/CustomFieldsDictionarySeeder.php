<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\CustomFieldsCatalogTranslations;
use Database\Seeders\Translations\CustomFieldsUiFrontendTranslations;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;

/**
 * Global dictionary of the custom fields and print template module (Mod 010): every text of the CUSTOM_FIELDS group (API messages, domain errors,
 * validation texts, field names, field types, entities, rule operators, template blocks, printed labels, system template names and UI labels) in
 * it / en / de / fr, served by GET /api/v1/custom-fields/dictionary. Idempotent: the global rows of the group are replaced.
 */
final class CustomFieldsDictionarySeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        $now = now();

        foreach (TranslationSeeder::LOCALES as $locale) {
            $texts = CustomFieldsCatalogTranslations::all($locale) + CustomFieldsUiFrontendTranslations::all($locale);
            $texts = array_filter($texts, static fn (string $key): bool => str_starts_with($key, 'CUSTOM_FIELDS.'), ARRAY_FILTER_USE_KEY);

            DB::transaction(function () use ($locale, $texts, $now): void {
                DB::table('translations')->whereNull('tenant_id')->where('locale', $locale)->where('group', 'CUSTOM_FIELDS')->delete();

                $rows = [];

                foreach ($texts as $key => $value) {
                    $rows[] = ['tenant_id' => null, 'locale' => $locale, 'group' => 'CUSTOM_FIELDS', 'key' => $key, 'value' => $value, 'is_locked' => false, 'created_at' => $now, 'updated_at' => $now];
                }

                foreach (array_chunk($rows, 500) as $chunk) {
                    DB::table('translations')->insert($chunk);
                }
            });

            Cache::forget("translations_global_{$locale}");
        }
    }
}
