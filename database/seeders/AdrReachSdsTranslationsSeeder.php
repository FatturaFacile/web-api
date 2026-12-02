<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\AdrReachSdsTranslations;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;

/**
 * Global dictionary of the dangerous goods module (Mod 236): every text of the ADR group (API messages and errors, ADR warnings, printed documents, e-mails,
 * enumeration labels, GHS pictograms and H / P statements, labels of the screens) in it / en / de / fr. The frontend dictionary (FrontendTranslationSeeder)
 * serves the same keys plus NAV.* and PAGE_TITLE.*. Idempotent: the rows of the group are replaced.
 */
final class AdrReachSdsTranslationsSeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        $now = now();

        foreach (TranslationSeeder::LOCALES as $locale) {
            $texts = array_filter(AdrReachSdsTranslations::all($locale), static fn (string $key): bool => str_starts_with($key, 'ADR.'), ARRAY_FILTER_USE_KEY);

            DB::transaction(function () use ($locale, $texts, $now): void {
                DB::table('translations')->whereNull('tenant_id')->where('locale', $locale)->where('group', 'ADR')->delete();

                $rows = [];

                foreach ($texts as $key => $value) {
                    $rows[] = ['tenant_id' => null, 'locale' => $locale, 'group' => 'ADR', 'key' => $key, 'value' => $value, 'is_locked' => false, 'created_at' => $now, 'updated_at' => $now];
                }

                foreach (array_chunk($rows, 500) as $chunk) {
                    DB::table('translations')->insert($chunk);
                }
            });

            Cache::forget("translations_global_{$locale}");
        }
    }
}
