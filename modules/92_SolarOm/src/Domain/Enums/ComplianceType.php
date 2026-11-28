<?php

declare(strict_types=1);

namespace Modules\SolarOm\Domain\Enums;

enum ComplianceType: string
{
    case SpiRelayTest5yearsCei016021 = 'spi_relay_test_5years_cei016_021';
    case AnnualCustomsDeclarationAdm = 'annual_customs_declaration_adm';
    case CustomsLicenseFeeAdm = 'customs_license_fee_adm';
    case CustomsFiscalMeterCalibration3yearsAdm = 'customs_fiscal_meter_calibration_3years_adm';
    case GseFuelMixAndIncentiveCompliance = 'gse_fuel_mix_and_incentive_compliance';
    case ChOibtEstiPeriodicInspection = 'ch_oibt_esti_periodic_inspection';
    case ChPronovoRicRuCompliance = 'ch_pronovo_ric_ru_compliance';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
