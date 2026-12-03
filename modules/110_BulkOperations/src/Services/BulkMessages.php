<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Services;

use App\Models\Translation;

/**
 * Localized texts of the bulk engine (field headers, error and warning messages, status labels). Every text lives in the translation table
 * (seeded by BulkOperationsCatalogTranslations in it, de, fr and en; the regional variants share the text of their language) and may be
 * overridden by a tenant, so nothing is hardcoded here: a missing key is returned as the key itself.
 */
final class BulkMessages
{
    /**
     * @var array<string, array<string, string>> locale => key => text
     */
    private array $loaded = [];

    public function baseLocale(?string $locale = null): string
    {
        return Translation::baseLocale(Translation::normalizeLocale($locale ?? app()->getLocale()));
    }

    /**
     * @param  array<string, scalar|null>  $params  replace {name} placeholders
     */
    public function text(string $key, array $params = [], ?string $locale = null): string
    {
        $text = $this->dictionary($this->baseLocale($locale))[$key] ?? $key;

        foreach ($params as $name => $value) {
            $text = str_replace('{'.$name.'}', (string) $value, $text);
        }

        return $text;
    }

    public function has(string $key, ?string $locale = null): bool
    {
        return isset($this->dictionary($this->baseLocale($locale))[$key]);
    }

    /**
     * Message of an issue code (BULK.ERR.<code>).
     *
     * @param  array<string, scalar|null>  $params
     */
    public function issue(string $code, array $params = [], ?string $locale = null): string
    {
        return $this->text('BULK.ERR.'.$code, $params, $locale);
    }

    /**
     * Header label of a field in the language of the template.
     */
    public function fieldLabel(string $field, ?string $locale = null): string
    {
        $key = 'BULK.FIELD.'.$field;

        return $this->has($key, $locale) ? $this->text($key, [], $locale) : $field;
    }

    /**
     * Every label a field is known by (technical name and the label in each supported language), used to auto-map file columns.
     *
     * @return list<string>
     */
    public function fieldAliases(string $field): array
    {
        $aliases = [$field];

        foreach (Translation::SUPPORTED_LOCALES as $locale) {
            if ($this->has('BULK.FIELD.'.$field, $locale)) {
                $aliases[] = $this->text('BULK.FIELD.'.$field, [], $locale);
            }
        }

        return array_values(array_unique($aliases));
    }

    /**
     * @return array<string, string>
     */
    private function dictionary(string $locale): array
    {
        if (isset($this->loaded[$locale])) {
            return $this->loaded[$locale];
        }

        $rows = Translation::query()
            ->where('locale', $locale)
            ->where('group', 'BULK')
            ->get(['tenant_id', 'key', 'value'])
            ->sortBy(static fn (Translation $row): int => $row->tenant_id === null ? 0 : 1);

        $dictionary = [];

        foreach ($rows as $row) {
            $dictionary[(string) $row->key] = (string) $row->value;
        }

        return $this->loaded[$locale] = $dictionary;
    }
}
