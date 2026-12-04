<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Services;

use App\Services\Tenancy\TenantContext;
use Database\Seeders\TranslationSeeder;
use Illuminate\Support\Facades\DB;

/**
 * Reads the texts of the workshopTireShop group of the translation store (it, en, de, fr): the global rows first, then the overrides of the company. The
 * dictionary endpoint serves them to the frontend, so no text lives outside the seeders.
 */
final class TireShopDictionary
{
    public const string GROUP = 'workshopTireShop';

    /** @var array<string, array<string, string>> texts loaded in this request, by company and language */
    private array $loaded = [];

    public function __construct(private readonly TenantContext $tenantContext)
    {
    }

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
        $language = $this->language($locale);
        $memo = (string) $tenantId.'|'.$language;

        if (isset($this->loaded[$memo])) {
            return $this->loaded[$memo];
        }

        $texts = [];

        $rows = DB::table('translations')
            ->where('locale', $language)
            ->where('group', self::GROUP)
            ->where(static fn ($inner) => $inner->whereNull('tenant_id')->orWhere('tenant_id', $tenantId))
            ->orderByRaw('CASE WHEN tenant_id IS NULL THEN 0 ELSE 1 END')
            ->get(['key', 'value']);

        foreach ($rows as $row) {
            $texts[(string) $row->key] = (string) $row->value;
        }

        return $this->loaded[$memo] = $texts;
    }
}
