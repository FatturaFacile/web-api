<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Services;

use Illuminate\Support\Facades\DB;

/**
 * Looks up a text of the STATSURVEY translation group (seeded in the database, never hardcoded) in the language of the request, with the `{name}`
 * placeholders replaced. The Swiss variants (de-CH, fr-CH, it-CH) use the language of the region.
 */
final class StatisticalSurveyTexts
{
    /** @var array<string, array<string, string>> */
    private array $cache = [];

    /**
     * @param  array<string, string|int|float>  $replace
     */
    public function text(string $key, array $replace = []): string
    {
        $text = $this->dictionary($this->locale())[$key] ?? $key;

        foreach ($replace as $name => $value) {
            $text = str_replace('{'.$name.'}', (string) $value, $text);
        }

        return $text;
    }

    private function locale(): string
    {
        $locale = strtolower(substr(app()->getLocale(), 0, 2));

        return in_array($locale, ['it', 'en', 'de', 'fr'], true) ? $locale : 'en';
    }

    /**
     * @return array<string, string>
     */
    private function dictionary(string $locale): array
    {
        return $this->cache[$locale] ??= DB::table('translations')
            ->whereNull('tenant_id')
            ->where('locale', $locale)
            ->where('group', 'STATSURVEY')
            ->pluck('value', 'key')
            ->all();
    }
}
