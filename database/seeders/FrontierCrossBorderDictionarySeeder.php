<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\FrontierCrossBorderDocumentTranslations;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;

/**
 * Global dictionary (group XBORDER_PDF) of the cross-border frontier documents (issue #289): the salary certificate with the
 * box 15 annotations, the border return attestation, the Art. 165 TUIR statement and the cantonal compensation file, in
 * it / en / de / fr. Idempotent: the rows of the group are replaced, the rows of a tenant are never touched.
 */
final class FrontierCrossBorderDictionarySeeder extends GlobalDataSeeder
{
    public const string Group = 'XBORDER_PDF';

    protected function seedGlobalData(): void
    {
        $now = now();

        foreach (TranslationSeeder::LOCALES as $locale) {
            $texts = FrontierCrossBorderDocumentTranslations::all($locale);

            DB::transaction(function () use ($locale, $texts, $now): void {
                DB::table('translations')->whereNull('tenant_id')->where('locale', $locale)->where('group', self::Group)->delete();

                $rows = [];

                foreach ($texts as $key => $value) {
                    $rows[] = ['tenant_id' => null, 'locale' => $locale, 'group' => self::Group, 'key' => $key, 'value' => $value, 'is_locked' => false, 'created_at' => $now, 'updated_at' => $now];
                }

                foreach (array_chunk($rows, 500) as $chunk) {
                    DB::table('translations')->insert($chunk);
                }
            });

            Cache::forget("translations_global_{$locale}");
        }
    }
}
