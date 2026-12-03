<?php

declare(strict_types=1);

namespace Modules\Payroll\Services\Frontier;

use Illuminate\Support\Facades\DB;

/**
 * The labels of the frontier PDF documents and CSV files, from the global dictionary of the `XBORDER_PDF` group (seeded in
 * it, en, de and fr). A key missing from the dictionary shows as the key itself: nothing is written here in a language.
 */
final class FrontierDocumentLabels
{
    public const string Group = 'XBORDER_PDF';

    /**
     * @return array<string, string>
     */
    public function forLocale(string $locale): array
    {
        $language = strtolower(substr($locale, 0, 2));
        $language = in_array($language, ['it', 'en', 'de', 'fr'], true) ? $language : 'it';

        /** @var array<string, string> $labels */
        $labels = DB::table('translations')
            ->whereNull('tenant_id')
            ->where('locale', $language)
            ->where('group', self::Group)
            ->pluck('value', 'key')
            ->all();

        return $labels;
    }

    /**
     * @param  array<string, string>  $labels
     * @param  array<string, string>  $replacements  Placeholders written {name}.
     */
    public static function text(array $labels, string $key, array $replacements = []): string
    {
        $text = $labels[$key] ?? $key;

        foreach ($replacements as $name => $value) {
            $text = str_replace('{'.$name.'}', $value, $text);
        }

        return $text;
    }
}
