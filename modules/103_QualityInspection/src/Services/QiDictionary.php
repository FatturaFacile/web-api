<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Services;

use App\Services\Tenancy\TenantContext;
use Database\Seeders\TranslationSeeder;
use Illuminate\Support\Facades\DB;

/**
 * The texts of the module (group QI, seeded in the four languages) for the PDFs the API renders itself. The Italian texts serve it-CH and
 * it-IT, the German de-CH and the French fr-CH; a text the company overrides wins over the global one.
 */
final class QiDictionary
{
    public const string Group = 'QI';

    /** @var array<string, array<string, string>> */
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
     * @return array<string, string> key => text, for the keys that start with the prefix
     */
    public function texts(string $locale, string $keyPrefix = 'QI.'): array
    {
        $language = $this->language($locale);
        $tenantId = $this->tenantContext->getTenantId();
        $memo = (string) $tenantId.'|'.$language.'|'.$keyPrefix;

        if (isset($this->loaded[$memo])) {
            return $this->loaded[$memo];
        }

        $rows = DB::table('translations')
            ->where('locale', $language)
            ->where('group', self::Group)
            ->where('key', 'like', $keyPrefix.'%')
            ->where(static fn ($inner) => $inner->whereNull('tenant_id')->orWhere('tenant_id', $tenantId))
            ->orderByRaw('CASE WHEN tenant_id IS NULL THEN 0 ELSE 1 END')
            ->get(['key', 'value']);

        $texts = [];

        foreach ($rows as $row) {
            $texts[(string) $row->key] = (string) $row->value;
        }

        return $this->loaded[$memo] = $texts;
    }
}
