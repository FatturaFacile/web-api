<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Application\Services;

use App\Services\Tenancy\TenantContext;
use Database\Seeders\TranslationSeeder;
use Illuminate\Support\Facades\DB;
use Modules\CorporateInsurance\Domain\Enums\AdjustmentBasis;
use Modules\CorporateInsurance\Domain\Enums\AdjustmentStatus;
use Modules\CorporateInsurance\Domain\Enums\ClaimCostType;
use Modules\CorporateInsurance\Domain\Enums\ClaimDirection;
use Modules\CorporateInsurance\Domain\Enums\ClaimStatus;
use Modules\CorporateInsurance\Domain\Enums\CoveredAssetType;
use Modules\CorporateInsurance\Domain\Enums\DeferralStatus;
use Modules\CorporateInsurance\Domain\Enums\GeographicZone;
use Modules\CorporateInsurance\Domain\Enums\Jurisdiction;
use Modules\CorporateInsurance\Domain\Enums\PaymentFrequency;
use Modules\CorporateInsurance\Domain\Enums\PolicyCategory;
use Modules\CorporateInsurance\Domain\Enums\PolicyStatus;
use Modules\CorporateInsurance\Domain\Enums\RiskClass;

/**
 * Texts and catalogues of the module for GET /api/v1/corporate-insurance/dictionaries. The texts are the rows of the `corporate_insurance` group of the
 * translation store (it, en, de, fr; the global rows first, then the overrides of the company), seeded by CorporateInsuranceFrontendTranslations: no
 * label lives in the frontend. The catalogues list every enumeration value with its label, plus the fiscal presets and the alert thresholds.
 */
final class InsuranceDictionary
{
    public const string GROUP = 'corporate_insurance';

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

    /**
     * @return array<string, mixed>
     */
    public function catalogs(string $locale): array
    {
        $texts = $this->texts($locale);

        $options = static function (string $group, array $values) use ($texts): array {
            return array_map(static fn (string $value): array => ['value' => $value, 'label' => $texts[self::GROUP.'.enum.'.$group.'.'.$value] ?? $value], $values);
        };

        return [
            'policy_categories' => $options('policy_category', PolicyCategory::values()),
            'policy_statuses' => $options('policy_status', PolicyStatus::values()),
            'payment_frequencies' => $options('payment_frequency', PaymentFrequency::values()),
            'jurisdictions' => $options('jurisdiction', Jurisdiction::values()),
            'adjustment_bases' => $options('adjustment_basis', AdjustmentBasis::values()),
            'adjustment_statuses' => $options('adjustment_status', AdjustmentStatus::values()),
            'covered_asset_types' => $options('covered_asset_type', CoveredAssetType::values()),
            'deferral_statuses' => $options('deferral_status', DeferralStatus::values()),
            'claim_directions' => $options('claim_direction', ClaimDirection::values()),
            'claim_statuses' => $options('claim_status', ClaimStatus::values()),
            'claim_cost_types' => $options('claim_cost_type', ClaimCostType::values()),
            'geographic_zones' => $options('geographic_zone', GeographicZone::values()),
            'risk_classes' => $options('risk_class', RiskClass::values()),
            'attachment_kinds' => $options('attachment_kind', (array) config('corporate_insurance.claim_attachment_kinds')),
            'tax_presets' => [
                'rates' => config('corporate_insurance.tax_rates'),
                'kinds' => config('corporate_insurance.tax_kind'),
                'vat_exemptions' => config('corporate_insurance.vat_exemption'),
            ],
            'alert_thresholds' => config('corporate_insurance.alert_thresholds'),
            'default_notice_days' => config('corporate_insurance.default_notice_days'),
            'coverage_categories' => config('corporate_insurance.coverage_categories'),
            'currencies' => $options('currency', ['CHF', 'EUR']),
        ];
    }
}
