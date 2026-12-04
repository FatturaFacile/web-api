<?php

declare(strict_types=1);

namespace Modules\Fleet\Fiscal\Data;

use Carbon\CarbonInterface;
use Modules\Fleet\Fiscal\Enums\AcquisitionType;
use Modules\Fleet\Fiscal\Enums\FiscalJurisdiction;
use Modules\Fleet\Fiscal\Enums\PowertrainType;
use Modules\Fleet\Fiscal\Enums\UsageClassification;

/**
 * The fiscal facts of a vehicle at a point in time, detached from the database so the strategies are pure functions.
 */
final readonly class FleetFiscalProfile
{
    public function __construct(
        public FiscalJurisdiction $jurisdiction,
        public PowertrainType $powertrain,
        public AcquisitionType $acquisition,
        public UsageClassification $usage,
        public ?int $co2GramsPerKm,
        public ?string $aciTariffPerKm,
        public ?string $priceGross,
        public ?string $priceNetVat,
        public ?CarbonInterface $assignmentDate,
        public ?CarbonInterface $registrationDate,
        public string $currency = 'EUR',
    ) {}
}
