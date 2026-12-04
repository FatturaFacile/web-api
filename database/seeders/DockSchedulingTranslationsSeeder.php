<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\DockSchedulingTranslations;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;

/**
 * Global dictionary of the dock scheduling module (Mod 237): API messages and errors, the notifications to the driver, the labels of the screens in it / en /
 * de / fr and the texts of the carrier portal and gate kiosk also in pl / ro. The frontend dictionary (FrontendTranslationSeeder) serves the Angular labels plus
 * NAV.* and PAGE_TITLE.*. Idempotent: the rows of the group are replaced.
 */
final class DockSchedulingTranslationsSeeder extends GlobalDataSeeder
{
    public const string GROUP = 'DOCK_SCHEDULING';

    protected function seedGlobalData(): void
    {
        $now = now();

        foreach (array_keys(DockSchedulingTranslations::Languages) as $locale) {
            $texts = DockSchedulingTranslations::forLocale($locale);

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
