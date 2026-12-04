<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Contracts;

use Carbon\CarbonImmutable;
use Modules\WorkshopTireShop\Domain\Enums\CountryCode;
use Modules\WorkshopTireShop\Domain\Enums\VehicleClass;
use Modules\WorkshopTireShop\Domain\ValueObjects\InvoiceLine;
use Modules\WorkshopTireShop\Domain\ValueObjects\TireLine;
use Modules\WorkshopTireShop\Domain\ValueObjects\TypeApproval;
use Modules\WorkshopTireShop\Domain\ValueObjects\VehicleFacts;

/**
 * Regulatory regime of a country (issue wording: IVehicleRegulatoryStrategy). The repository does not prefix interfaces, so the contract is named
 * VehicleRegulatoryStrategy: next periodic inspection (MFK in Switzerland, revisione MCTC in Italy), type approval parsing and the regulatory invoice lines
 * of the new tires sold (vRG in Switzerland, PFU contribution in Italy). Implementations are pure: same input and clock, same output.
 */
interface VehicleRegulatoryStrategy
{
    public function country(): CountryCode;

    /**
     * The first due date on or after today in the inspection chain of the vehicle; null when the first registration is unknown.
     */
    public function inspectionDue(VehicleFacts $facts): ?CarbonImmutable;

    /**
     * Dictionary key (workshopTireShop.rule.*) of the inspection rule that applies to the class, for the countdown indicator (CH 5-3-2, IT 4-2).
     */
    public function inspectionRuleLabelKey(VehicleClass $class = VehicleClass::PASSENGER): string;

    /**
     * Rule code (ch_mfk_5_3_2, it_revisione_4_2...) stored on the vehicle.
     */
    public function inspectionRuleCode(VehicleClass $class = VehicleClass::PASSENGER): string;

    public function parseTypeApproval(string $raw): TypeApproval;

    /**
     * Regulatory lines to append to the invoice for the new tires sold.
     *
     * @param  list<TireLine>  $tireLines
     * @return list<InvoiceLine>
     */
    public function invoiceLines(array $tireLines): array;
}
