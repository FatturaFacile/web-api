<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Services;

use App\Services\Tenancy\TenantContext;
use Database\Seeders\TranslationSeeder;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;

/**
 * Reads the texts of the quality-maintenance module (translation group QMC) in it / de / fr / en: API messages (QMC.MSG.<key>), validation errors
 * (QMC.ERR.<key>) and alert labels (QMC.ALERT.<key>). A tenant row overrides the global one; a text that is not seeded falls back to its key.
 */
final class QmcDictionary
{
    public const string GROUP = 'QMC';

    /** @var array<string, array<string, string>> */
    private array $loaded = [];

    public function __construct(private readonly TenantContext $tenantContext) {}

    public function language(?string $locale): string
    {
        $language = strtolower(substr((string) $locale, 0, 2));

        return in_array($language, TranslationSeeder::LOCALES, true) ? $language : 'en';
    }

    /**
     * @return array<string, string> key => text
     */
    public function texts(?string $locale): array
    {
        $tenantId = $this->tenantContext->getTenantId();
        $language = $this->language($locale);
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
     * @param  array<string, scalar|null>  $replace
     */
    public function text(?string $locale, string $key, array $replace = []): string
    {
        $text = $this->texts($locale)[$key] ?? $key;

        foreach ($replace as $name => $value) {
            $text = str_replace('{'.$name.'}', is_scalar($value) ? (string) $value : '', $text);
        }

        return $text;
    }

    /** The language of the current request / user. */
    public function requestLocale(): string
    {
        return request()->user()->locale ?? app()->getLocale();
    }

    /** API message of the module in the language of the request (QMC.MSG.<key>). */
    public function message(string $key): string
    {
        return $this->text($this->requestLocale(), 'QMC.MSG.'.$key);
    }

    /**
     * A 422 validation error on a field, with the text of QMC.ERR.<key>.
     *
     * @param  array<string, scalar|null>  $replace
     */
    public function invalid(string $field, string $key, array $replace = []): ValidationException
    {
        return ValidationException::withMessages([$field => [$this->text($this->requestLocale(), 'QMC.ERR.'.$key, $replace)]]);
    }
}
