<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\PublicAdministrationTranslations;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;

/**
 * Global dictionary of the public administration invoicing, CIG / CUP traceability and NSO orders (Issue #285): every text of the PA group (API messages,
 * blocking rules, NSO errors, enumeration labels and UI labels) in it / en / de / fr, served by GET /api/v1/public-administration/dictionary and used by the
 * validation messages of the API. Idempotent: the rows of the group are replaced.
 */
final class PublicAdministrationDictionarySeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        $now = now();

        foreach (TranslationSeeder::LOCALES as $locale) {
            $texts = array_filter(
                PublicAdministrationTranslations::all($locale),
                static fn (string $key): bool => str_starts_with($key, 'PA.'),
                ARRAY_FILTER_USE_KEY,
            );

            DB::transaction(function () use ($locale, $texts, $now): void {
                DB::table('translations')->whereNull('tenant_id')->where('locale', $locale)->where('group', 'PA')->delete();

                $rows = [];

                foreach ($texts as $key => $value) {
                    $rows[] = ['tenant_id' => null, 'locale' => $locale, 'group' => 'PA', 'key' => $key, 'value' => $value, 'is_locked' => false, 'created_at' => $now, 'updated_at' => $now];
                }

                foreach (array_chunk($rows, 500) as $chunk) {
                    DB::table('translations')->insert($chunk);
                }
            });

            Cache::forget("translations_global_{$locale}");
        }
    }
}
