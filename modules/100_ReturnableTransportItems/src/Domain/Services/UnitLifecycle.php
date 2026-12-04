<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Domain\Services;

use Modules\ReturnableTransportItems\Domain\Enums\UnitStatus;
use Modules\ReturnableTransportItems\Domain\Exceptions\RtiRuleViolation;

/**
 * State machine of a serialized unit. A transition that is not listed is refused (RTI.ERR.INVALID_UNIT_TRANSITION); a scrapped unit never leaves its state.
 */
final class UnitLifecycle
{
    /**
     * @var array<string, list<UnitStatus>>
     */
    private const array ALLOWED = [
        'available_clean' => [UnitStatus::InUseInHouse, UnitStatus::AtCustomer, UnitStatus::AtSupplier, UnitStatus::Maintenance, UnitStatus::InspectionExpired, UnitStatus::ReturnedPendingSanitation, UnitStatus::Scrapped],
        'in_use_in_house' => [UnitStatus::AvailableClean, UnitStatus::ReturnedPendingSanitation, UnitStatus::AtCustomer, UnitStatus::AtSupplier, UnitStatus::Maintenance, UnitStatus::Scrapped],
        'at_customer' => [UnitStatus::ReturnedPendingSanitation, UnitStatus::AvailableClean, UnitStatus::LostBilled, UnitStatus::QuarantinedIncompatible, UnitStatus::InspectionExpired, UnitStatus::AtCustomer, UnitStatus::AtSupplier],
        'at_supplier' => [UnitStatus::ReturnedPendingSanitation, UnitStatus::AvailableClean, UnitStatus::LostBilled, UnitStatus::QuarantinedIncompatible, UnitStatus::InspectionExpired, UnitStatus::AtCustomer, UnitStatus::AtSupplier],
        'returned_pending_sanitation' => [UnitStatus::InSanitation, UnitStatus::AvailableClean, UnitStatus::QuarantinedIncompatible, UnitStatus::InspectionExpired, UnitStatus::Maintenance, UnitStatus::Scrapped],
        'in_sanitation' => [UnitStatus::AvailableClean, UnitStatus::QuarantinedIncompatible, UnitStatus::ReturnedPendingSanitation, UnitStatus::InspectionExpired, UnitStatus::Scrapped],
        'quarantined_incompatible' => [UnitStatus::InSanitation, UnitStatus::ReturnedPendingSanitation, UnitStatus::Maintenance, UnitStatus::Scrapped],
        'inspection_expired' => [UnitStatus::InSanitation, UnitStatus::AvailableClean, UnitStatus::Maintenance, UnitStatus::Scrapped],
        'maintenance' => [UnitStatus::AvailableClean, UnitStatus::ReturnedPendingSanitation, UnitStatus::InspectionExpired, UnitStatus::Scrapped],
        'lost_billed' => [UnitStatus::ReturnedPendingSanitation, UnitStatus::Scrapped],
        'scrapped' => [],
    ];

    public function canTransition(UnitStatus $from, UnitStatus $to): bool
    {
        return $from === $to || in_array($to, self::ALLOWED[$from->value], true);
    }

    public function assertCanTransition(UnitStatus $from, UnitStatus $to, string $serialNumber = ''): void
    {
        if (! $this->canTransition($from, $to)) {
            throw RtiRuleViolation::because('INVALID_UNIT_TRANSITION', ['serial_number' => $serialNumber, 'from' => $from->value, 'to' => $to->value]);
        }
    }

    /**
     * @return list<UnitStatus>
     */
    public function nextStates(UnitStatus $from): array
    {
        return self::ALLOWED[$from->value];
    }
}
