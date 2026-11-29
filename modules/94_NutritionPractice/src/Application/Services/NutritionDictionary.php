<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Application\Services;

use App\Services\Tenancy\TenantContext;
use Database\Seeders\Translations\NutritionFoodData;
use Database\Seeders\TranslationSeeder;
use Illuminate\Support\Facades\DB;

/**
 * Reads the texts of the NUTRITION group of the translation store (it, en, de, fr): the global rows first, then the overrides of the company. The
 * dictionary endpoint serves them to the frontend and the report generator uses the same rows, so no text lives outside the seeders.
 */
final class NutritionDictionary
{
    public const string GROUP = 'NUTRITION';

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
    public function texts(string $locale, ?string $keyPrefix = null): array
    {
        $tenantId = $this->tenantContext->getTenantId();
        $memo = (string) $tenantId.'|'.$this->language($locale);

        if ($keyPrefix === null && isset($this->loaded[$memo])) {
            return $this->loaded[$memo];
        }

        $query = DB::table('translations')
            ->where('locale', $this->language($locale))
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

    /**
     * The label of a reference food in the language: the NUTRITION.FOOD.<slug> text, or the canonical name when the food has no translation (own foods).
     */
    public function foodLabel(string $name, string $locale): string
    {
        return $this->texts($locale)['NUTRITION.FOOD.'.NutritionFoodData::slug($name)] ?? $name;
    }
}
