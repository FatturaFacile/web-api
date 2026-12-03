<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\PluginMarketplaceFrontendTranslations;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;

/**
 * Global dictionary of the plugin framework (Mod 106): every text of the PLUGINS group (labels, permission names and descriptions, circuit breaker states,
 * messages, domain errors, validation texts) in it / en / de / fr. The API messages, the domain errors and the validation messages read these rows, and the
 * web client reads them through the translation endpoint. Idempotent: the rows of the group are replaced.
 */
final class PluginMarketplaceDictionarySeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        $now = now();

        foreach (TranslationSeeder::LOCALES as $locale) {
            $texts = array_filter(
                PluginMarketplaceFrontendTranslations::all($locale),
                static fn (string $key): bool => str_starts_with($key, 'PLUGINS.'),
                ARRAY_FILTER_USE_KEY,
            );

            DB::transaction(function () use ($locale, $texts, $now): void {
                DB::table('translations')->whereNull('tenant_id')->where('locale', $locale)->where('group', 'PLUGINS')->delete();

                $rows = [];

                foreach ($texts as $key => $value) {
                    $rows[] = ['tenant_id' => null, 'locale' => $locale, 'group' => 'PLUGINS', 'key' => $key, 'value' => $value, 'is_locked' => false, 'created_at' => $now, 'updated_at' => $now];
                }

                foreach (array_chunk($rows, 500) as $chunk) {
                    DB::table('translations')->insert($chunk);
                }
            });

            Cache::forget("translations_global_{$locale}");
        }
    }
}
