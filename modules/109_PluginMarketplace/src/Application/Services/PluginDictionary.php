<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Services;

use App\Services\Tenancy\TenantContext;
use Database\Seeders\TranslationSeeder;
use Illuminate\Support\Facades\DB;

/**
 * Reads the texts of the PLUGINS group of the translation store (it, en, de, fr; the Italian text serves it-CH and it-IT, the German de-CH and the French
 * fr-CH): the global rows first, then the overrides of the company. API messages, domain errors and validation messages come from the same rows the web
 * client reads, so no text of the module lives outside the seeders. A missing text answers its key, never a hardcoded sentence.
 */
final class PluginDictionary
{
    public const string GROUP = 'PLUGINS';

    /** @var array<string, array<string, string>> texts loaded in this request, by company and language */
    private array $loaded = [];

    public function __construct(private readonly TenantContext $tenantContext) {}

    public function language(?string $locale = null): string
    {
        $language = strtolower(substr($locale ?? (string) app()->getLocale(), 0, 2));

        return in_array($language, TranslationSeeder::LOCALES, true) ? $language : 'en';
    }

    /**
     * @return array<string, string>
     */
    public function texts(?string $locale = null): array
    {
        $language = $this->language($locale);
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

    public function text(string $key, ?string $locale = null): string
    {
        return $this->texts($locale)[$key] ?? $key;
    }

    /** API message of a successful action (PLUGINS.MSG.<key>). */
    public function message(string $key): string
    {
        return $this->text('PLUGINS.MSG.'.$key);
    }

    /**
     * Text of a domain error with its {placeholders} replaced from the context (PLUGINS.ERR.<code>).
     *
     * @param  array<string, mixed>  $context
     */
    public function error(string $code, array $context = []): string
    {
        $text = $this->text('PLUGINS.ERR.'.$code);

        foreach ($context as $name => $value) {
            if (is_scalar($value)) {
                $text = str_replace('{'.$name.'}', (string) $value, $text);
            }
        }

        return $text;
    }

    /**
     * Texts of the validation rules (PLUGINS.VAL.<rule>) and of the attributes (PLUGINS.FIELD.<name>).
     *
     * @return array<string, string>
     */
    public function prefixed(string $prefix): array
    {
        $texts = [];

        foreach ($this->texts() as $key => $value) {
            if (str_starts_with($key, $prefix)) {
                $texts[substr($key, strlen($prefix))] = $value;
            }
        }

        return $texts;
    }
}
