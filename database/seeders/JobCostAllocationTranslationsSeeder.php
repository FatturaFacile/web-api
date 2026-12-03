<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\JobCostAllocationTranslations;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;

/**
 * Global dictionary of the job cost allocation module (Mod 204): API messages and errors and the labels of the export in it / en / de / fr (the Italian text
 * serves it-IT and it-CH, the German text de-CH and the French text fr-CH). The frontend dictionary (FrontendTranslationSeeder) serves the same keys plus the
 * texts of the screens (NAV.*, PAGE_TITLE.*, JOBCOST.UI.*, JOBCOST.V.*). Idempotent: the rows of the group are replaced.
 */
final class JobCostAllocationTranslationsSeeder extends GlobalDataSeeder
{
    public const string GROUP = 'JOBCOST';

    protected function seedGlobalData(): void
    {
        $now = now();

        foreach (TranslationSeeder::LOCALES as $locale) {
            $texts = array_filter(
                JobCostAllocationTranslations::all($locale),
                static fn (string $key): bool => preg_match('/^JOBCOST\.(ERR|MSG|EXPORT)\./', $key) === 1,
                ARRAY_FILTER_USE_KEY,
            );

            DB::transaction(function () use ($locale, $texts, $now): void {
                // Only the API keys are replaced: the screen texts of the group belong to the frontend dictionary.
                DB::table('translations')->whereNull('tenant_id')->where('locale', $locale)->where('group', self::GROUP)
                    ->where(static fn ($query) => $query->where('key', 'like', 'JOBCOST.ERR.%')->orWhere('key', 'like', 'JOBCOST.MSG.%')->orWhere('key', 'like', 'JOBCOST.EXPORT.%'))
                    ->delete();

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
