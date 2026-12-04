<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\EamTranslations;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;

/**
 * Global dictionary of the industrial EAM module (issue 395): API messages and errors, notifications, enumeration labels, ISO 14224 labels, the SUVA / EKAS and
 * D.Lgs. 81/08 checklists, the register export and the screens, in it / en / de / fr. The frontend dictionary (FrontendTranslationSeeder) serves the same keys plus
 * NAV.* and PAGE_TITLE.*. Idempotent: the rows of the group are replaced.
 */
final class EamTranslationsSeeder extends GlobalDataSeeder
{
    public const string GROUP = 'EAM';

    protected function seedGlobalData(): void
    {
        $now = now();

        foreach (TranslationSeeder::LOCALES as $locale) {
            $texts = array_filter(EamTranslations::all($locale), static fn (string $key): bool => str_starts_with($key, self::GROUP.'.'), ARRAY_FILTER_USE_KEY);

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
