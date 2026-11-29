<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Services;

use Modules\PoolWellness\Domain\Enums\AssetType;
use Modules\PoolWellness\Domain\Enums\BillingStatus;
use Modules\PoolWellness\Domain\Enums\CalculationMode;
use Modules\PoolWellness\Domain\Enums\CampaignType;
use Modules\PoolWellness\Domain\Enums\CirculationType;
use Modules\PoolWellness\Domain\Enums\ComplianceStatus;
use Modules\PoolWellness\Domain\Enums\ContractStatus;
use Modules\PoolWellness\Domain\Enums\ContractTier;
use Modules\PoolWellness\Domain\Enums\ContractType;
use Modules\PoolWellness\Domain\Enums\DisinfectionSystem;
use Modules\PoolWellness\Domain\Enums\DosingTarget;
use Modules\PoolWellness\Domain\Enums\FilterMedia;
use Modules\PoolWellness\Domain\Enums\InstallationType;
use Modules\PoolWellness\Domain\Enums\LiningType;
use Modules\PoolWellness\Domain\Enums\PhotoKind;
use Modules\PoolWellness\Domain\Enums\ReadingParameter;
use Modules\PoolWellness\Domain\Enums\ReadingSource;
use Modules\PoolWellness\Domain\Enums\RegisterEntryType;
use Modules\PoolWellness\Domain\Enums\SpaFeature;
use Modules\PoolWellness\Domain\Enums\StandardProfile;
use Modules\PoolWellness\Domain\Enums\VisitFrequency;
use Modules\PoolWellness\Domain\Enums\VisitStatus;
use Modules\PoolWellness\Domain\Enums\VisitType;
use Modules\PoolWellness\Domain\Enums\WaterBalanceState;

/**
 * Catalogues of the vertical (codes only: the labels come from the translation dictionary): enumerations, measured parameters with their units,
 * the limits of the normative profiles, the chemicals and the checklists of the visit types.
 */
final class PoolCatalog
{
    private const array PARAMETERS = [
        'ph' => ['unit' => '', 'decimals' => 2],
        'free_chlorine_mg_l' => ['unit' => 'mg/L', 'decimals' => 2],
        'total_chlorine_mg_l' => ['unit' => 'mg/L', 'decimals' => 2],
        'combined_chlorine_mg_l' => ['unit' => 'mg/L', 'decimals' => 2],
        'cyanuric_acid_mg_l' => ['unit' => 'mg/L', 'decimals' => 0],
        'total_alkalinity_tac_mg_l' => ['unit' => 'mg/L', 'decimals' => 0],
        'calcium_hardness_th_mg_l' => ['unit' => 'mg/L', 'decimals' => 0],
        'redox_potential_mv' => ['unit' => 'mV', 'decimals' => 0],
        'salinity_g_l' => ['unit' => 'g/L', 'decimals' => 1],
        'tds_mg_l' => ['unit' => 'mg/L', 'decimals' => 0],
        'water_temperature_celsius' => ['unit' => '°C', 'decimals' => 1],
        'ambient_temperature_celsius' => ['unit' => '°C', 'decimals' => 1],
    ];

    public function __construct(private readonly StandardCatalog $standards) {}

    /**
     * @return array<string, mixed>
     */
    public function catalogs(): array
    {
        return [
            'installation_types' => InstallationType::values(),
            'lining_types' => LiningType::values(),
            'circulation_types' => CirculationType::values(),
            'filter_media' => FilterMedia::values(),
            'disinfection_systems' => DisinfectionSystem::values(),
            'standard_profiles' => StandardProfile::values(),
            'spa_features' => SpaFeature::values(),
            'asset_types' => AssetType::values(),
            'contract_types' => ContractType::values(),
            'contract_tiers' => ContractTier::values(),
            'contract_statuses' => ContractStatus::values(),
            'visit_frequencies' => VisitFrequency::values(),
            'visit_types' => VisitType::values(),
            'visit_statuses' => VisitStatus::values(),
            'water_balance_states' => WaterBalanceState::values(),
            'compliance_statuses' => ComplianceStatus::values(),
            'reading_sources' => ReadingSource::values(),
            'register_entry_types' => RegisterEntryType::values(),
            'dosing_targets' => DosingTarget::values(),
            'calculation_modes' => CalculationMode::values(),
            'photo_kinds' => PhotoKind::values(),
            'billing_statuses' => BillingStatus::values(),
            'campaign_types' => CampaignType::values(),
            'parameters' => $this->parameters(),
            'standards' => $this->standards->all(),
            'chemicals' => $this->chemicals(),
            'checklists' => (array) config('pool_wellness.checklists'),
        ];
    }

    /**
     * @return list<array{key: string, unit: string, decimals: int}>
     */
    public function parameters(): array
    {
        $list = [];

        foreach (ReadingParameter::cases() as $parameter) {
            $list[] = ['key' => $parameter->value] + self::PARAMETERS[$parameter->value];
        }

        return $list;
    }

    /**
     * @return list<array{code: string, target: string, default_unit: string, concentration_percent: float}>
     */
    public function chemicals(): array
    {
        $chemicals = [];

        foreach ((array) config('pool_wellness.dosing_rules') as $rule) {
            $chemicals[$rule['chemical_code']] ??= [
                'code' => $rule['chemical_code'],
                'target' => $rule['target'],
                'default_unit' => $rule['unit'],
                'concentration_percent' => (float) $rule['concentration'],
            ];
        }

        return array_values($chemicals);
    }
}
