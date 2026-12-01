<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Services;

use App\Services\Tenancy\TenantContext;
use Database\Seeders\TranslationSeeder;
use Illuminate\Support\Facades\DB;
use Modules\InternationalTaxEngine\Domain\Enums\AllocationMethod;
use Modules\InternationalTaxEngine\Domain\Enums\BuyerType;
use Modules\InternationalTaxEngine\Domain\Enums\OssRegimeType;
use Modules\InternationalTaxEngine\Domain\Enums\ProductTaxGroup;
use Modules\InternationalTaxEngine\Domain\Enums\RateResolution;
use Modules\InternationalTaxEngine\Domain\Enums\ReturnStatus;
use Modules\InternationalTaxEngine\Domain\Enums\TaxCategory;
use Modules\InternationalTaxEngine\Domain\Enums\TaxRegime;
use Modules\InternationalTaxEngine\Domain\Services\EuCountries;

/**
 * Reads the texts of the TAXENG group of the translation store (it, en, de, fr): the global rows first, then the overrides of the company. The dictionary
 * endpoint serves them to the frontend together with the catalogues of codes, and the API messages (warnings, notes, errors) use the same rows, so no
 * text lives outside the seeders.
 */
final class TaxEngineDictionary
{
    public const string GROUP = 'TAXENG';

    /** Natura subcodes of the FatturaPA the engine can resolve. */
    public const array NATURA_CODES = [
        'N1', 'N2.1', 'N2.2', 'N3.1', 'N3.2', 'N3.3', 'N3.4', 'N3.5', 'N3.6', 'N4', 'N5', 'N6.1', 'N6.2', 'N6.3', 'N6.4', 'N6.5', 'N6.6', 'N6.7', 'N6.8', 'N6.9', 'N7',
    ];

    /** AFC / ESTV form ciphers of the Swiss VAT return the engine can resolve. */
    public const array ESTV_CODES = ['200', '220', '221', '230', '301', '302', '303', '311', '312', '313', '341', '342', '343'];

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
    public function texts(string $locale): array
    {
        $tenantId = $this->tenantContext->getTenantId();
        $language = $this->language($locale);
        $memo = (string) $tenantId.'|'.$language;

        if (isset($this->loaded[$memo])) {
            return $this->loaded[$memo];
        }

        $query = DB::table('translations')
            ->where('locale', $language)
            ->where('group', self::GROUP)
            ->where(static fn ($inner) => $inner->whereNull('tenant_id')->orWhere('tenant_id', $tenantId))
            ->orderByRaw('CASE WHEN tenant_id IS NULL THEN 0 ELSE 1 END');

        $texts = [];

        foreach ($query->get(['key', 'value']) as $row) {
            $texts[(string) $row->key] = (string) $row->value;
        }

        return $this->loaded[$memo] = $texts;
    }

    /**
     * One text with its placeholders replaced; the key itself when the text is missing.
     *
     * @param  array<string, scalar|null>  $replace
     */
    public function text(string $key, string $locale, array $replace = []): string
    {
        $text = $this->texts($locale)[$key] ?? $key;

        foreach ($replace as $name => $value) {
            $text = str_replace('{'.$name.'}', (string) $value, $text);
        }

        return $text;
    }

    /**
     * The catalogues of the module: every enumeration with its translated label, the countries, the Natura and ESTV ciphers.
     *
     * @return array<string, list<array{value: string, label: string}>>
     */
    public function catalogs(string $locale): array
    {
        $texts = $this->texts($locale);
        $label = static fn (string $key, string $fallback): string => $texts[$key] ?? $fallback;
        $enum = static fn (string $family, array $values): array => array_map(
            static fn (string $value): array => ['value' => $value, 'label' => $label('TAXENG.V.'.$family.'.'.$value, $value)],
            $values,
        );

        return [
            'tax_categories' => $enum('tax_category', TaxCategory::values()),
            'buyer_types' => $enum('buyer_type', BuyerType::values()),
            'product_groups' => $enum('product_group', ProductTaxGroup::values()),
            'regimes' => $enum('regime', TaxRegime::values()),
            'oss_regime_types' => $enum('oss_regime', OssRegimeType::values()),
            'return_statuses' => $enum('return_status', ReturnStatus::values()),
            'allocation_methods' => $enum('allocation_method', AllocationMethod::values()),
            'rate_resolutions' => $enum('rate_resolution', RateResolution::values()),
            'countries' => array_map(
                static fn (string $country): array => ['value' => $country, 'label' => $label('TAXENG.COUNTRY.'.$country, $country)],
                ['CH', ...EuCountries::MEMBERS, 'GB', 'US', 'NO'],
            ),
            'natura_codes' => array_map(static fn (string $code): array => ['value' => $code, 'label' => $label('TAXENG.NATURA.'.$code, $code)], self::NATURA_CODES),
            'estv_codes' => array_map(static fn (string $code): array => ['value' => $code, 'label' => $label('TAXENG.ESTV.'.$code, $code)], self::ESTV_CODES),
            'scopes' => $enum('scope', ['*', 'CH', 'IT', 'EU', 'NON_EU']),
        ];
    }
}
