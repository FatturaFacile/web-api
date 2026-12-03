<?php

declare(strict_types=1);

namespace Modules\CustomFields\Application\Services;

use App\Services\Tenancy\TenantContext;
use Database\Seeders\TranslationSeeder;
use Illuminate\Support\Facades\DB;

/**
 * Texts of the CUSTOM_FIELDS group of the translation store (it, en, de, fr): the global rows first, then the overrides of the company. They feed the
 * dictionary endpoint (the form builder and the template designer keep no text of their own), the API messages, the domain errors, the validation texts
 * and the labels printed by the templates (CUSTOM_FIELDS.LBL.*). A missing text answers its key, never a hardcoded sentence.
 */
final class CustomFieldsDictionary
{
    public const string GROUP = 'CUSTOM_FIELDS';

    /** @var array<string, array<string, string>> */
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

    public function message(string $key): string
    {
        return $this->text('CUSTOM_FIELDS.MSG.'.$key);
    }

    /**
     * @param  array<string, mixed>  $context  placeholders written {name}
     */
    public function error(string $code, array $context = []): string
    {
        $text = $this->text('CUSTOM_FIELDS.ERR.'.$code);

        foreach ($context as $name => $value) {
            if (is_scalar($value)) {
                $text = str_replace('{'.$name.'}', (string) $value, $text);
            }
        }

        return $text;
    }

    /**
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
