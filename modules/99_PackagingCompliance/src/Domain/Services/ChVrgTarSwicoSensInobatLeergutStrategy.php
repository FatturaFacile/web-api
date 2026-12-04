<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\Services;

use Modules\PackagingCompliance\Domain\Enums\ConaiStatus;
use Modules\PackagingCompliance\Domain\Enums\DeclarationForm;
use Modules\PackagingCompliance\Domain\Enums\DepositRegime;
use Modules\PackagingCompliance\Domain\Enums\DisplayMode;
use Modules\PackagingCompliance\Domain\Enums\TariffBasis;
use Modules\PackagingCompliance\Domain\Enums\TariffScheme;
use Modules\PackagingCompliance\Domain\Exceptions\MissingTariffException;
use Modules\PackagingCompliance\Domain\Support\Dec;
use Modules\PackagingCompliance\Domain\ValueObjects\ComplianceContext;
use Modules\PackagingCompliance\Domain\ValueObjects\ComplianceResult;
use Modules\PackagingCompliance\Domain\ValueObjects\ContributionLine;
use Modules\PackagingCompliance\Domain\ValueObjects\LegalNotice;
use Modules\PackagingCompliance\Domain\ValueObjects\TariffRate;

/**
 * Switzerland: the advance recycling fee (vorgezogene Recyclinggebühr vRG / tassa di riciclaggio anticipata TAR) of SWICO (IT, telecom, consumer electronics,
 * office), SENS (household appliances, lighting, HVAC, photovoltaic), INOBAT (batteries, by weight) and VetroSwiss / PRS (glass and PET beverage containers),
 * in CHF, and the returnable container deposits (Gebinde, Depotgebühren, Leergut) outside the consideration under art. 18 LIVA / Info IVA 04 AFC until the
 * container is billed as not returned. The fee is part of the consideration: it follows the VAT rate of the goods.
 */
final class ChVrgTarSwicoSensInobatLeergutStrategy extends AbstractComplianceStrategy
{
    public function __construct(string $standardVatRate = '8.1')
    {
        parent::__construct($standardVatRate);
    }

    public function country(): string
    {
        return 'CH';
    }

    public function depositRegime(): DepositRegime
    {
        return DepositRegime::ChArt18LivaInfo04;
    }

    public function depositNoticeCode(): string
    {
        return 'DEPOSIT_CH_ART18_LIVA';
    }

    /**
     * @return list<DeclarationForm>
     */
    public function declarationForms(): array
    {
        return DeclarationForm::forCountry('CH');
    }

    public function compute(ComplianceContext $context): ComplianceResult
    {
        /** @var array<string, array{tariff: TariffRate, tax_rate: string, units: string, weight: string}> $groups */
        $groups = [];

        foreach ($context->lines as $line) {
            $seen = [];

            foreach ($line->profile->ordered() as $spec) {
                $codes = [
                    [$spec->swicoSensCode, [TariffScheme::Swico, TariffScheme::Sens]],
                    [$spec->inobatCategory, [TariffScheme::Inobat]],
                    [$spec->vetroSwissCode, [TariffScheme::VetroSwiss]],
                ];

                foreach ($codes as [$code, $schemes]) {
                    if ($code === null || $code === '' || isset($seen[$code])) {
                        continue;
                    }

                    $seen[$code] = true;
                    $tariff = $context->tariffs->findAny($schemes, $code);

                    if ($tariff === null) {
                        throw new MissingTariffException($schemes[0]->value, $code, $context->date);
                    }

                    $units = Dec::mul($line->quantity, (string) ($spec->unitsSubjectToVrg ?? 1));
                    $weight = $spec->batteryWeightKg === null ? '0' : Dec::mul($units, $spec->batteryWeightKg);
                    $key = $tariff->scheme->value.'|'.$code.'|'.$line->taxRate;

                    $groups[$key] ??= ['tariff' => $tariff, 'tax_rate' => $line->taxRate, 'units' => '0', 'weight' => '0'];
                    $groups[$key]['units'] = Dec::add($groups[$key]['units'], $units);
                    $groups[$key]['weight'] = Dec::add($groups[$key]['weight'], $weight);
                }
            }
        }

        ksort($groups);
        $contributions = [];

        foreach ($groups as $group) {
            $tariff = $group['tariff'];
            $amount = $tariff->basis === TariffBasis::Weight
                ? Dec::mul($group['weight'], $tariff->weightRate())
                : Dec::mul($group['units'], $tariff->unitRate());

            $contributions[] = $this->line($context, $tariff, null, $group['tax_rate'], $group['weight'], $group['units'], $amount);
        }

        $display = $this->displayMode($context, DisplayMode::Itemized);

        return new ComplianceResult('CH', $display, $contributions, $this->notices($context, $display, $contributions));
    }

    /**
     * @param  list<ContributionLine>  $contributions
     * @return list<LegalNotice>
     */
    private function notices(ComplianceContext $context, DisplayMode $display, array $contributions): array
    {
        if ($contributions === []) {
            return [];
        }

        if ($this->isExport($context)) {
            return [new LegalNotice('VRG_EXPORT_EXEMPT')];
        }

        if ($context->customer->status === ConaiStatus::Exempt) {
            return [new LegalNotice('VRG_EXEMPT')];
        }

        return $display === DisplayMode::Legend ? [new LegalNotice('VRG_INCLUDED')] : [];
    }
}
