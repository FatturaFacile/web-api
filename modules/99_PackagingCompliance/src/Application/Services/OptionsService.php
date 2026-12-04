<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Application\Services;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Modules\PackagingCompliance\Domain\Enums\BillingStatus;
use Modules\PackagingCompliance\Domain\Enums\ConaiStatus;
use Modules\PackagingCompliance\Domain\Enums\ContainerKind;
use Modules\PackagingCompliance\Domain\Enums\DeclarationForm;
use Modules\PackagingCompliance\Domain\Enums\DeclarationStatus;
use Modules\PackagingCompliance\Domain\Enums\DepositRegime;
use Modules\PackagingCompliance\Domain\Enums\DisplayMode;
use Modules\PackagingCompliance\Domain\Enums\MovementType;
use Modules\PackagingCompliance\Domain\Enums\PackagingLevel;
use Modules\PackagingCompliance\Domain\Enums\PackagingMaterial;
use Modules\PackagingCompliance\Domain\Enums\PartnerRole;
use Modules\PackagingCompliance\Domain\Enums\PeriodType;
use Modules\PackagingCompliance\Domain\Enums\TariffBasis;
use Modules\PackagingCompliance\Domain\Enums\TariffScheme;
use Modules\PackagingCompliance\Models\PackagingTariff;
use Modules\PackagingCompliance\Models\ReturnableContainerType;

/**
 * The option lists of the screens (enumeration values, the tariff codes in force, the container master). Labels are not sent: the frontend reads them from the
 * dictionary (PKG.V.<KIND>.<VALUE>, PKG.TARIFF.<CODE>).
 */
final class OptionsService
{
    public function __construct(private readonly ComplianceStrategyResolver $strategies, private readonly TenantContext $tenantContext) {}

    /**
     * @return array<string, mixed>
     */
    public function all(): array
    {
        $country = $this->strategies->countryOf();
        $today = CarbonImmutable::now()->toDateString();

        $codes = [];

        foreach ([TariffScheme::Swico, TariffScheme::Sens, TariffScheme::Inobat, TariffScheme::VetroSwiss] as $scheme) {
            $codes[$scheme->value] = PackagingTariff::query()
                ->where('scheme', $scheme->value)
                ->whereDate('valid_from', '<=', $today)
                ->where(static fn ($query) => $query->whereNull('valid_to')->orWhereDate('valid_to', '>=', $today))
                ->orderBy('tariff_code')
                ->pluck('tariff_code')
                ->unique()
                ->values()
                ->all();
        }

        return [
            'country' => $country,
            'currency' => strtoupper((string) ($this->tenantContext->getTenant()->default_currency ?? 'EUR')),
            'materials' => PackagingMaterial::values(),
            'levels' => PackagingLevel::values(),
            'schemes' => TariffScheme::values(),
            'tariff_bases' => TariffBasis::values(),
            'conai_statuses' => ConaiStatus::values(),
            'display_modes' => DisplayMode::values(),
            'container_kinds' => ContainerKind::values(),
            'partner_roles' => PartnerRole::values(),
            'movement_types' => MovementType::values(),
            'billing_statuses' => BillingStatus::values(),
            'deposit_regimes' => DepositRegime::values(),
            'period_types' => PeriodType::values(),
            'declaration_statuses' => DeclarationStatus::values(),
            'declaration_forms' => [
                'IT' => array_map(static fn (DeclarationForm $form): string => $form->value, DeclarationForm::forCountry('IT')),
                'CH' => array_map(static fn (DeclarationForm $form): string => $form->value, DeclarationForm::forCountry('CH')),
            ],
            'tariff_codes' => $codes,
            'containers' => ReturnableContainerType::query()->where('is_active', true)->orderBy('code')->get()->map(static fn (ReturnableContainerType $type): array => [
                'id' => (string) $type->id,
                'code' => $type->code,
                'name' => $type->name,
                'container_type' => $type->container_type,
                'deposit_unit_value' => (float) $type->deposit_unit_value,
                'currency' => $type->currency,
                'max_return_days' => $type->max_return_days,
            ])->all(),
        ];
    }
}
