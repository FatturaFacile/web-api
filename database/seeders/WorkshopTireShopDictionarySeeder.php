<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\WorkshopTireShopCatalogTranslations;
use Database\Seeders\Translations\WorkshopTireShopUiFrontendTranslations;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;

/**
 * Global dictionary of the workshop and tire shop vertical (Mod 124): every text of the workshopTireShop group (UI labels, enumeration labels, inspection
 * rules, API messages, errors and warnings) in it / en / de / fr, served by GET /api/v1/workshop-tire-shop/dictionary. Idempotent: the rows of the group
 * are replaced. The menu and page title keys (NAV.*, PAGE_TITLE.*) are written by FrontendTranslationSeeder.
 */
final class WorkshopTireShopDictionarySeeder extends GlobalDataSeeder
{
    public const string GROUP = 'workshopTireShop';

    protected function seedGlobalData(): void
    {
        $now = now();

        foreach (TranslationSeeder::LOCALES as $locale) {
            $texts = WorkshopTireShopCatalogTranslations::all($locale) + WorkshopTireShopUiFrontendTranslations::all($locale);
            $texts = array_filter($texts, static fn (string $key): bool => str_starts_with($key, self::GROUP.'.'), ARRAY_FILTER_USE_KEY);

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
