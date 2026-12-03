<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\CollaborationWorkspaceTranslations;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;

/**
 * Global dictionary of the collaboration module (Mod 120): the approval cards of Teams and Slack, the link previews, the Copilot wrapper, the calendar titles
 * (with the masked "Out of Office" block) and the API messages in it / en / de / fr. The frontend dictionary (FrontendTranslationSeeder) serves the same keys
 * plus the labels of the screens. Idempotent: the rows of the group are replaced.
 */
final class CollaborationWorkspaceTranslationsSeeder extends GlobalDataSeeder
{
    public const string GROUP = 'COLLAB_WS';

    protected function seedGlobalData(): void
    {
        $now = now();

        foreach (TranslationSeeder::LOCALES as $locale) {
            $texts = array_filter(CollaborationWorkspaceTranslations::all($locale), static fn (string $key): bool => str_starts_with($key, self::GROUP.'.'), ARRAY_FILTER_USE_KEY);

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
