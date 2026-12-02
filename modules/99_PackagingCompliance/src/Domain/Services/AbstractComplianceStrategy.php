<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\Services;

use Modules\PackagingCompliance\Domain\Contracts\IEnvironmentalPackagingComplianceStrategy;
use Modules\PackagingCompliance\Domain\Enums\ConaiStatus;
use Modules\PackagingCompliance\Domain\Enums\DisplayMode;
use Modules\PackagingCompliance\Domain\Support\Dec;
use Modules\PackagingCompliance\Domain\ValueObjects\ComplianceContext;
use Modules\PackagingCompliance\Domain\ValueObjects\ContributionLine;
use Modules\PackagingCompliance\Domain\ValueObjects\TariffRate;

/**
 * Shared arithmetic of the country strategies: the exemption of a contribution (plafond of the habitual exporter, export, exempt customer) and the display mode.
 */
abstract class AbstractComplianceStrategy implements IEnvironmentalPackagingComplianceStrategy
{
    public function __construct(protected readonly string $standardVatRate) {}

    public function taxableSaleVatRate(): string
    {
        return $this->standardVatRate;
    }

    /** True when the goods leave the fiscal country of the strategy: their packaging is not charged. */
    protected function isExport(ComplianceContext $context): bool
    {
        $country = strtoupper($context->customerCountry);

        return $country !== '' && $country !== $this->country();
    }

    /** Percentage of the contribution that is exempt for this customer. */
    protected function exemptionPercentage(ComplianceContext $context): string
    {
        if ($this->isExport($context) || $context->customer->status === ConaiStatus::Exempt) {
            return '100';
        }

        return Dec::min($context->customer->plafondOn($context->date), '100');
    }

    /**
     * Builds the contribution line of an aggregated weight / unit count at its tariff.
     */
    protected function line(
        ComplianceContext $context,
        TariffRate $tariff,
        ?string $material,
        string $taxRate,
        string $weightKg,
        string $units,
        string $amount,
    ): ContributionLine {
        $percentage = $this->exemptionPercentage($context);
        $gross = Dec::round($amount, 2);
        $exempt = Dec::round(Dec::percent($gross, $percentage), 2);

        return new ContributionLine(
            scheme: $tariff->scheme,
            tariffCode: $tariff->code,
            material: $material,
            taxRate: $taxRate,
            weightKg: Dec::round($weightKg, 6),
            units: Dec::round($units, 4),
            ratePerKg: $tariff->weightRate() === '0' ? null : $tariff->weightRate(),
            ratePerUnit: $tariff->ratePerUnit,
            grossAmount: $gross,
            exemptAmount: $exempt,
            netAmount: Dec::round(Dec::sub($gross, $exempt), 2),
            exemptWeightKg: Dec::round(Dec::percent($weightKg, $percentage), 6),
            exemptionPercentage: Dec::round($percentage, 2),
            currency: $tariff->currency,
            tariffId: $tariff->id,
            isExport: $this->isExport($context),
        );
    }

    protected function displayMode(ComplianceContext $context, DisplayMode $statusDefault): DisplayMode
    {
        return $context->customer->displayMode ?? $context->defaultDisplayMode ?? $statusDefault;
    }
}
