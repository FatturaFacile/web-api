<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Application\Services;

use App\Services\Tenancy\TenantContext;
use Database\Seeders\TranslationSeeder;
use Illuminate\Support\Facades\DB;

/**
 * Reads the texts of the dangerous goods module (translation group ADR, seeded by AdrReachSdsTranslationsSeeder) in it / de / fr / en: API messages and
 * errors, printed documents (ADR strings, written instructions, ledger export), e-mails and the hazard phrases. A tenant row overrides the global one.
 */
final class AdrDictionary
{
    public const string GROUP = 'ADR';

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
    public function texts(?string $locale, ?string $keyPrefix = null): array
    {
        $tenantId = $this->tenantContext->getTenantId();
        $language = $this->language($locale);
        $memo = (string) $tenantId.'|'.$language;

        if ($keyPrefix === null && isset($this->loaded[$memo])) {
            return $this->loaded[$memo];
        }

        $query = DB::table('translations')
            ->where('locale', $language)
            ->where('group', self::GROUP)
            ->where(static fn ($inner) => $inner->whereNull('tenant_id')->orWhere('tenant_id', $tenantId))
            ->orderByRaw('CASE WHEN tenant_id IS NULL THEN 0 ELSE 1 END');

        if ($keyPrefix !== null) {
            $query->where('key', 'like', $keyPrefix.'%');
        }

        $texts = [];

        foreach ($query->get(['key', 'value']) as $row) {
            $texts[(string) $row->key] = (string) $row->value;
        }

        if ($keyPrefix === null) {
            $this->loaded[$memo] = $texts;
        }

        return $texts;
    }

    /** One text with its {placeholders} replaced; the key itself when the text is not seeded. */
    public function text(?string $locale, string $key, array $replace = []): string
    {
        $text = $this->texts($locale)[$key] ?? $key;

        foreach ($replace as $name => $value) {
            $text = str_replace('{'.$name.'}', is_scalar($value) ? (string) $value : '', $text);
        }

        return $text;
    }

    /**
     * The texts of a section without the prefix: phrases('it', 'ADR.PRINT.') gives ['EXEMPTION_1136' => '...'].
     *
     * @return array<string, string>
     */
    public function phrases(?string $locale, string $prefix): array
    {
        $result = [];

        foreach ($this->texts($locale) as $key => $text) {
            if (str_starts_with($key, $prefix)) {
                $result[substr($key, strlen($prefix))] = $text;
            }
        }

        return $result;
    }
}
