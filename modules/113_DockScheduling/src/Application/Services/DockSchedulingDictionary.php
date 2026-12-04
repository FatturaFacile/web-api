<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;

/**
 * Reads the texts of the dock scheduling module (translation group DOCK_SCHEDULING, seeded by DockSchedulingTranslationsSeeder): API errors and messages,
 * notifications, the certificate and, for the carrier portal and the gate kiosk, the labels of the public pages in it / de / fr / en / pl / ro. A tenant row
 * overrides the global one; a text missing in a language falls back to English.
 */
final class DockSchedulingDictionary
{
    public const string GROUP = 'DOCK_SCHEDULING';

    public const string FALLBACK = 'en';

    /** @var array<string, array<string, string>> */
    private array $loaded = [];

    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * Two letter language supported by the module (it, de, fr, en, pl, ro), English for anything else (it-CH, de-CH, ...) mapped to its language first.
     */
    public function language(?string $locale): string
    {
        $language = strtolower(substr((string) $locale, 0, 2));

        return in_array($language, (array) config('dock_scheduling.languages'), true) ? $language : self::FALLBACK;
    }

    /**
     * @return array<string, string> key => text, with the English text for what is not translated
     */
    public function texts(?string $locale): array
    {
        $language = $this->language($locale);
        $tenantId = $this->tenantContext->getTenantId();
        $memo = (string) $tenantId.'|'.$language;

        if (isset($this->loaded[$memo])) {
            return $this->loaded[$memo];
        }

        $texts = $language === self::FALLBACK ? [] : $this->load(self::FALLBACK, $tenantId);

        return $this->loaded[$memo] = array_replace($texts, $this->load($language, $tenantId));
    }

    /**
     * The texts of a public page: every key under DOCK_SCHEDULING.<SCOPE>. (PORTAL or KIOSK).
     *
     * @return array<string, string>
     */
    public function scope(?string $locale, string $scope): array
    {
        $prefix = self::GROUP.'.'.strtoupper($scope).'.';

        return array_filter($this->texts($locale), static fn (string $key): bool => str_starts_with($key, $prefix), ARRAY_FILTER_USE_KEY);
    }

    /**
     * One text with its {placeholders} replaced; the key itself when the text is not seeded.
     *
     * @param  array<string, mixed>  $replace
     */
    public function text(?string $locale, string $key, array $replace = []): string
    {
        $text = $this->texts($locale)[self::GROUP.'.'.$key] ?? $this->texts($locale)[$key] ?? $key;

        foreach ($replace as $name => $value) {
            $text = str_replace('{'.$name.'}', is_scalar($value) ? (string) $value : '', $text);
        }

        return $text;
    }

    /**
     * The text of an error code (DOCK_SCHEDULING.ERR.<code>); the kiosk may show it in the language of the driver.
     *
     * @param  array<string, mixed>  $context
     */
    public function error(?string $locale, string $code, array $context = [], string $fallback = ''): string
    {
        $key = self::GROUP.'.ERR.'.$code;
        $text = $this->text($locale, $key, $context);

        return $text === $key ? ($fallback !== '' ? $fallback : $code) : $text;
    }

    /**
     * @param  array<string, mixed>  $replace
     */
    public function message(?string $locale, string $code, array $replace = []): string
    {
        return $this->text($locale, self::GROUP.'.MSG.'.$code, $replace);
    }

    /**
     * @return array<string, string>
     */
    private function load(string $language, ?string $tenantId): array
    {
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

        return $texts;
    }
}
