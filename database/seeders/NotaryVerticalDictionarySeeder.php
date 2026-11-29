<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\Translations\NotaryCatalogTranslations;
use Database\Seeders\Translations\NotaryUiFrontendTranslations;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;
use Modules\NotaryVertical\Models\FeeBracket;

/**
 * Global dictionary and reference data of the notary vertical (Mod 361): every text of the NOTARY group (UI labels, section titles, buttons, enumeration
 * labels, tax and fee codes, AML factors, validation and API messages) in it / en / de / fr, served by GET /api/v1/verticals/notary/dictionary, and the
 * reference repertory fee brackets of Italy and Switzerland (config notary_vertical.fee_brackets). Idempotent: the rows are replaced by their natural key.
 */
final class NotaryVerticalDictionarySeeder extends GlobalDataSeeder
{
    protected function seedGlobalData(): void
    {
        $this->seedTexts();
        $this->seedFeeBrackets();
    }

    private function seedTexts(): void
    {
        $now = now();

        foreach (TranslationSeeder::LOCALES as $locale) {
            $texts = NotaryCatalogTranslations::all($locale) + NotaryUiFrontendTranslations::all($locale);
            $texts = array_filter($texts, static fn (string $key): bool => str_starts_with($key, 'NOTARY.'), ARRAY_FILTER_USE_KEY);

            DB::transaction(function () use ($locale, $texts, $now): void {
                DB::table('translations')->whereNull('tenant_id')->where('locale', $locale)->where('group', 'NOTARY')->delete();

                $rows = [];

                foreach ($texts as $key => $value) {
                    $rows[] = ['tenant_id' => null, 'locale' => $locale, 'group' => 'NOTARY', 'key' => $key, 'value' => $value, 'is_locked' => false, 'created_at' => $now, 'updated_at' => $now];
                }

                foreach (array_chunk($rows, 500) as $chunk) {
                    DB::table('translations')->insert($chunk);
                }
            });

            Cache::forget("translations_global_{$locale}");
        }
    }

    private function seedFeeBrackets(): void
    {
        foreach ((array) config('notary_vertical.fee_brackets') as $jurisdiction => $brackets) {
            foreach ($brackets as $bracket) {
                FeeBracket::query()->updateOrCreate(
                    ['tenant_id' => null, 'jurisdiction' => $jurisdiction, 'from_value' => $bracket['from']],
                    ['to_value' => $bracket['to'], 'fixed_fee' => $bracket['fixed'], 'percent' => $bracket['percent']],
                );
            }
        }
    }
}
