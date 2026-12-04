<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Application\Services;

use App\Services\Tenancy\TenantContext;
use Database\Seeders\TranslationSeeder;
use Illuminate\Support\Facades\DB;

/**
 * Reads the texts of the CONS group of the translation store (it, en, de, fr): the global rows first, then the overrides of the company. The exports and the
 * journal texts use the same rows the frontend gets, so no text lives outside the seeders.
 */
final class ConsolidationDictionary
{
    public const string GROUP = 'CONS';

    /** @var array<string, array<string, string>> texts loaded in this request, by company and language */
    private array $loaded = [];

    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * Supported language of a locale tag ("de-CH" becomes "de"); English when unknown.
     */
    public function language(string $locale): string
    {
        $language = strtolower(substr($locale, 0, 2));

        return in_array($language, TranslationSeeder::LOCALES, true) ? $language : 'en';
    }

    /**
     * @return array<string, string>
     */
    public function texts(string $locale): array
    {
        $tenantId = $this->tenantContext->getTenantId();
        $memo = (string) $tenantId.'|'.$this->language($locale);

        if (isset($this->loaded[$memo])) {
            return $this->loaded[$memo];
        }

        $rows = DB::table('translations')
            ->where('locale', $this->language($locale))
            ->where('group', self::GROUP)
            ->where(static fn ($inner) => $inner->whereNull('tenant_id')->orWhere('tenant_id', $tenantId))
            ->orderByRaw('CASE WHEN tenant_id IS NULL THEN 0 ELSE 1 END')
            ->get(['key', 'value']);

        $texts = [];

        foreach ($rows as $row) {
            $texts[(string) $row->key] = (string) $row->value;
        }

        return $this->loaded[$memo] = $texts;
    }

    /**
     * Text of a key with the {placeholders} replaced; the key itself when it has no text.
     *
     * @param  array<string, scalar>  $params
     */
    public function text(string $key, string $locale, array $params = []): string
    {
        $text = $this->texts($locale)[$key] ?? $key;

        foreach ($params as $name => $value) {
            $text = str_replace('{'.$name.'}', (string) $value, $text);
        }

        return $text;
    }

    /**
     * Name of a group account in the language; the code itself when the account is not part of the chart.
     */
    public function accountName(string $code, string $locale): string
    {
        return $this->texts($locale)['CONS.ACC.'.$code] ?? $code;
    }
}
