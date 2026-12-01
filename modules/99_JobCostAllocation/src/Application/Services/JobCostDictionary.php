<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Application\Services;

use App\Services\Tenancy\TenantContext;
use Database\Seeders\TranslationSeeder;
use Illuminate\Support\Facades\DB;

/**
 * Reads the texts of the job cost allocation module (translation group JOBCOST, seeded by JobCostAllocationTranslationsSeeder) in it / de / fr / en: API
 * messages and errors (JOBCOST.ERR / JOBCOST.MSG) and the labels of the report exports. The Italian text serves it-IT and it-CH, the French text fr-CH and
 * the German text de-CH. A tenant row overrides the global one.
 */
final class JobCostDictionary
{
    public const string GROUP = 'JOBCOST';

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
     * One text with its {placeholders} replaced; the key itself when the text is not seeded.
     *
     * @param  array<string, mixed>  $replace
     */
    public function text(?string $locale, string $key, array $replace = []): string
    {
        $text = $this->texts($locale)[$key] ?? $key;

        foreach ($replace as $name => $value) {
            $text = str_replace('{'.$name.'}', is_scalar($value) ? (string) $value : '', $text);
        }

        return $text;
    }

    /**
     * The texts of a section without the prefix: phrases('it', 'JOBCOST.EXPORT.') gives ['REVENUE' => '...'].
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
