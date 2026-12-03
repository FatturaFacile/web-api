<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\PackagingComplianceTranslations;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;

/**
 * Global dictionary of the packaging module (Mod 151): every text of the PKG group (API messages and errors, legal notices, lines of the generated documents,
 * declaration exports, enumeration labels, tariff labels) in it / en / de / fr. The frontend dictionary (FrontendTranslationSeeder) serves the same keys plus
 * the labels of the screens. Idempotent: the rows of the group are replaced.
 */
final class PackagingComplianceTranslationsSeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        $now = now();

        foreach (TranslationSeeder::LOCALES as $locale) {
            $texts = array_filter(PackagingComplianceTranslations::all($locale), static fn (string $key): bool => str_starts_with($key, 'PKG.'), ARRAY_FILTER_USE_KEY);

            DB::transaction(function () use ($locale, $texts, $now): void {
                DB::table('translations')->whereNull('tenant_id')->where('locale', $locale)->where('group', 'PKG')->delete();

                $rows = [];

                foreach ($texts as $key => $value) {
                    $rows[] = ['tenant_id' => null, 'locale' => $locale, 'group' => 'PKG', 'key' => $key, 'value' => $value, 'is_locked' => false, 'created_at' => $now, 'updated_at' => $now];
                }

                foreach (array_chunk($rows, 500) as $chunk) {
                    DB::table('translations')->insert($chunk);
                }
            });

            Cache::forget("translations_global_{$locale}");
        }
    }
}
