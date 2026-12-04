<?php

declare(strict_types=1);

use Modules\ReturnableTransportItems\Domain\Enums\MovementType;
use Modules\ReturnableTransportItems\Domain\Enums\SanitationCycleType;
use Modules\ReturnableTransportItems\Domain\Enums\UnitStatus;
use Modules\ReturnableTransportItems\Domain\Exceptions\RtiRuleViolation;
use Modules\ReturnableTransportItems\Domain\Services\ContaminationPolicy;
use Modules\ReturnableTransportItems\Domain\Services\UnitLifecycle;

describe('unit state machine', function (): void {
    test('the normal cycle of a unit is allowed', function (): void {
        $lifecycle = new UnitLifecycle;

        expect($lifecycle->canTransition(UnitStatus::AvailableClean, UnitStatus::AtCustomer))->toBeTrue()
            ->and($lifecycle->canTransition(UnitStatus::AtCustomer, UnitStatus::ReturnedPendingSanitation))->toBeTrue()
            ->and($lifecycle->canTransition(UnitStatus::ReturnedPendingSanitation, UnitStatus::InSanitation))->toBeTrue()
            ->and($lifecycle->canTransition(UnitStatus::InSanitation, UnitStatus::AvailableClean))->toBeTrue()
            ->and($lifecycle->canTransition(UnitStatus::AtCustomer, UnitStatus::LostBilled))->toBeTrue();
    });

    test('a unit cannot skip the sanitation or leave a retired state', function (): void {
        $lifecycle = new UnitLifecycle;

        expect($lifecycle->canTransition(UnitStatus::ReturnedPendingSanitation, UnitStatus::AtCustomer))->toBeFalse()
            ->and($lifecycle->canTransition(UnitStatus::QuarantinedIncompatible, UnitStatus::AvailableClean))->toBeFalse()
            ->and($lifecycle->canTransition(UnitStatus::InspectionExpired, UnitStatus::AtSupplier))->toBeFalse()
            ->and($lifecycle->canTransition(UnitStatus::Scrapped, UnitStatus::AvailableClean))->toBeFalse()
            ->and($lifecycle->canTransition(UnitStatus::LostBilled, UnitStatus::AtCustomer))->toBeFalse();
    });

    test('a refused transition is a structured violation with the unit and the states', function (): void {
        try {
            (new UnitLifecycle)->assertCanTransition(UnitStatus::Scrapped, UnitStatus::AvailableClean, 'IBC-1');
            $this->fail('The transition should have been refused.');
        } catch (RtiRuleViolation $violation) {
            expect($violation->errorCode())->toBe('INVALID_UNIT_TRANSITION')->and($violation->httpStatus())->toBe(422)->and($violation->context())->toBe(['serial_number' => 'IBC-1', 'from' => 'scrapped', 'to' => 'available_clean']);
        }
    });

    test('every state has a list of next states and the status flags agree', function (): void {
        $lifecycle = new UnitLifecycle;

        foreach (UnitStatus::cases() as $status) {
            expect($lifecycle->nextStates($status))->toBeArray();
        }

        foreach ([UnitStatus::ReturnedPendingSanitation, UnitStatus::InSanitation, UnitStatus::QuarantinedIncompatible, UnitStatus::InspectionExpired, UnitStatus::Maintenance, UnitStatus::LostBilled, UnitStatus::Scrapped] as $blocked) {
            expect($blocked->blocksDispatch())->toBeTrue($blocked->value);
        }

        foreach ([UnitStatus::AvailableClean, UnitStatus::InUseInHouse, UnitStatus::AtCustomer, UnitStatus::AtSupplier] as $open) {
            expect($open->blocksDispatch())->toBeFalse($open->value);
        }

        expect(UnitStatus::AtCustomer->isOutside())->toBeTrue()->and(UnitStatus::AtSupplier->isOutside())->toBeTrue()->and(UnitStatus::AvailableClean->isOutside())->toBeFalse();
    });
});

describe('contamination policy', function (): void {
    test('a container without residue carries anything', function (): void {
        expect((new ContaminationPolicy)->incompatibility(null, [], 'ADR_3', ['milk']))->toBeNull();
    });

    test('a container with residue carries the same hazard class again', function (): void {
        $policy = new ContaminationPolicy;

        expect($policy->incompatibility('ADR_8', [], 'adr_8', []))->toBeNull()
            ->and($policy->incompatibility('ADR_8', [], 'ADR_3', []))->toBe(ContaminationPolicy::HAZARD_CLASS)
            ->and($policy->incompatibility('ADR_8', [], null, []))->toBe(ContaminationPolicy::HAZARD_CLASS);
    });

    test('a product must declare every allergen that the residue can carry over', function (): void {
        $policy = new ContaminationPolicy;

        expect($policy->incompatibility('FOOD', ['MILK', 'SOY'], 'FOOD', ['soy', 'milk', 'nuts']))->toBeNull()
            ->and($policy->incompatibility('FOOD', ['MILK', 'SOY'], 'FOOD', ['milk']))->toBe(ContaminationPolicy::ALLERGEN_RESIDUE)
            ->and($policy->incompatibility(null, ['EGG'], null, []))->toBe(ContaminationPolicy::ALLERGEN_RESIDUE);
    });

    test('a food product never follows a hazardous good', function (): void {
        $policy = new ContaminationPolicy;

        expect($policy->incompatibility('ADR_3', [], 'ADR_3', [], true))->toBe(ContaminationPolicy::FOOD_AFTER_NON_FOOD)
            ->and($policy->incompatibility('FOOD', [], 'FOOD', [], true))->toBeNull();
    });
});

describe('enumerations', function (): void {
    test('the movement types know their direction, the closing type and the counterparty', function (): void {
        expect(MovementType::OutboundToCustomer->isOutbound())->toBeTrue()
            ->and(MovementType::ReturnFromSupplier->isReturn())->toBeTrue()
            ->and(MovementType::InternalTransfer->isOutbound())->toBeFalse()
            ->and(MovementType::OutboundToSupplier->closingType())->toBe(MovementType::ReturnFromSupplier)
            ->and(MovementType::InternalTransfer->closingType())->toBeNull()
            ->and(MovementType::ReturnFromCustomer->counterpartyType()?->value)->toBe('customer');
    });

    test('inspections certify a validity period and washes do not', function (): void {
        expect(SanitationCycleType::AdrPeriodicInspection25y->inspectionValidityMonths())->toBe(30)
            ->and(SanitationCycleType::AdrPeriodicInspection5y->inspectionValidityMonths())->toBe(60)
            ->and(SanitationCycleType::StandardWash->inspectionValidityMonths())->toBeNull()
            ->and(SanitationCycleType::AllergenDecontamination->clearsResidue())->toBeTrue()
            ->and(SanitationCycleType::StandardWash->clearsResidue())->toBeFalse()
            ->and(SanitationCycleType::AdrPeriodicInspection5y->isInspection())->toBeTrue();
    });
});
