<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Application\Services;

use App\Services\Tenancy\TenantContext;
use Database\Seeders\TranslationSeeder;
use Illuminate\Support\Facades\DB;

/**
 * Reads the texts of the PA group of the translation store (it, en, de, fr): the global rows first, then the overrides of the company. The dictionary
 * endpoint serves them to the frontend and the API messages and validation errors use the same rows, so no text lives outside the seeders. A key the store
 * does not have is returned as it is, so a missing text is visible instead of replaced.
 */
final class PaDictionary
{
    public const string GROUP = 'PA';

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
    public function texts(?string $locale = null): array
    {
        $language = $this->language($locale ?? (string) app()->getLocale());
        $tenantId = $this->tenantContext->getTenantId();
        $memo = (string) $tenantId.'|'.$language;

        if (isset($this->loaded[$memo])) {
            return $this->loaded[$memo];
        }

        $rows = DB::table('translations')
            ->where('locale', $language)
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
     * The text of a key with its placeholders ({name}) replaced.
     *
     * @param  array<string, scalar|null>  $params
     */
    public function text(string $key, array $params = [], ?string $locale = null): string
    {
        $text = $this->texts($locale)[$key] ?? $key;

        foreach ($params as $name => $value) {
            $text = str_replace('{'.$name.'}', (string) $value, $text);
        }

        return $text;
    }

    /**
     * The message of a blocking rule broken by a document.
     *
     * @param  array<string, scalar|null>  $params
     */
    public function error(string $code, array $params = []): string
    {
        return $this->text('PA.ERR.'.$code, $params);
    }

    /**
     * The message of an NSO order rule broken (PA.NSO.ERR.<code>).
     *
     * @param  array<string, scalar|null>  $params
     */
    public function nsoError(string $code, array $params = []): string
    {
        return $this->text('PA.NSO.ERR.'.$code, $params);
    }

    public function message(string $key): string
    {
        return $this->text('PA.MSG.'.$key);
    }
}
