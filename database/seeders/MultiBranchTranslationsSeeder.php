<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\MultiBranchTranslations;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;

/**
 * Global dictionary of the multi-branch module (Mod 185): API messages and errors and the labels of the screens in it / en / de / fr. The frontend dictionary
 * (FrontendTranslationSeeder) serves the same keys plus NAV.* and PAGE_TITLE.*. Idempotent: the rows of the group are replaced.
 */
final class MultiBranchTranslationsSeeder extends GlobalDataSeeder
{
    public const string GROUP = 'BRANCH';

    protected function seedGlobalData(): void
    {
        $now = now();

        foreach (TranslationSeeder::LOCALES as $locale) {
            $texts = array_filter(MultiBranchTranslations::all($locale), static fn (string $key): bool => str_starts_with($key, self::GROUP.'.'), ARRAY_FILTER_USE_KEY);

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
