<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Services;

use App\Services\Tenancy\TenantContext;
use Database\Seeders\TranslationSeeder;
use Illuminate\Support\Facades\DB;

/**
 * The texts of the POOL group of the translation store in the language of the request (global rows, then the overrides of the company): the
 * dictionary served to the frontend and the labels of the server-rendered visit report and CSV export. The vertical keeps no text in code.
 */
final class PoolTexts
{
    /** @var array<string, array<string, string>> */
    private array $cache = [];

    public function __construct(private readonly TenantContext $tenantContext) {}

    public function locale(): string
    {
        $locale = strtolower(substr((string) app()->getLocale(), 0, 2));

        return in_array($locale, TranslationSeeder::LOCALES, true) ? $locale : 'en';
    }

    /**
     * @return array<string, string>
     */
    public function all(): array
    {
        $locale = $this->locale();
        $tenantId = $this->tenantContext->getTenantId();

        return $this->cache[$locale.'|'.$tenantId] ??= $this->load($locale, $tenantId);
    }

    /**
     * @param  array<string, scalar|null>  $params  values of the {name} placeholders
     */
    public function t(string $key, array $params = []): string
    {
        $text = $this->all()[$key] ?? $key;

        foreach ($params as $name => $value) {
            $text = str_replace('{'.$name.'}', (string) $value, $text);
        }

        return $text;
    }

    /**
     * @return array<string, string>
     */
    private function load(string $locale, ?string $tenantId): array
    {
        $rows = DB::table('translations')
            ->where('locale', $locale)
            ->where('group', 'POOL')
            ->where(static fn ($query) => $query->whereNull('tenant_id')->orWhere('tenant_id', $tenantId))
            ->orderByRaw('CASE WHEN tenant_id IS NULL THEN 0 ELSE 1 END')
            ->get(['key', 'value']);
        $texts = [];

        foreach ($rows as $row) {
            $texts[(string) $row->key] = (string) $row->value;
        }

        return $texts;
    }
}
