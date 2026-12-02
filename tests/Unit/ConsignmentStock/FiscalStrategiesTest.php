<?php

declare(strict_types=1);

use Modules\ConsignmentStock\Domain\Enums\Direction;
use Modules\ConsignmentStock\Domain\Enums\FiscalJurisdiction;
use Modules\ConsignmentStock\Domain\Enums\IntrastatSection;
use Modules\ConsignmentStock\Domain\Enums\RegisterMovementType;
use Modules\ConsignmentStock\Domain\Fiscal\ChKonsignationslagerZollMwStStrategy;
use Modules\ConsignmentStock\Domain\Fiscal\FiscalStrategyResolver;
use Modules\ConsignmentStock\Domain\Fiscal\ItArt6Dpr633CallOffStockArt41BisStrategy;
use Modules\ConsignmentStock\Domain\Services\EuMembership;

test('the resolver picks the strategy of the jurisdiction and proposes it from the country of the company', function (): void {
    $resolver = FiscalStrategyResolver::default();

    expect($resolver->for(FiscalJurisdiction::ItEu))->toBeInstanceOf(ItArt6Dpr633CallOffStockArt41BisStrategy::class)
        ->and($resolver->for(FiscalJurisdiction::Ch))->toBeInstanceOf(ChKonsignationslagerZollMwStStrategy::class)
        ->and($resolver->jurisdictionFor('CH'))->toBe(FiscalJurisdiction::Ch)
        ->and($resolver->jurisdictionFor('ch'))->toBe(FiscalJurisdiction::Ch)
        ->and($resolver->jurisdictionFor('IT'))->toBe(FiscalJurisdiction::ItEu)
        ->and($resolver->jurisdictionFor('DE'))->toBe(FiscalJurisdiction::ItEu)
        ->and($resolver->jurisdictionFor(null))->toBe(FiscalJurisdiction::ItEu);
});

test('Italy and the EU suspend the VAT for at most 365 days from the delivery (Art. 6 DPR 633/72, Art. 41-bis DL 331/93)', function (): void {
    $strategy = new ItArt6Dpr633CallOffStockArt41BisStrategy;
    $delivery = new DateTimeImmutable('2027-03-01 14:00:00');

    expect($strategy->deadline($delivery, 365)->format('Y-m-d'))->toBe('2028-02-29')
        ->and($strategy->deadline($delivery, 1000)->format('Y-m-d'))->toBe('2028-02-29')
        ->and($strategy->deadline($delivery, 90)->format('Y-m-d'))->toBe('2027-05-30')
        ->and($strategy->expiryInvoiceIsMandatory())->toBeTrue()
        ->and($strategy->keepsStatutoryRegister())->toBeTrue();
});

test('the INTRASTAT sections 1-sexies and 2-quinquies apply to cross-border EU movements only', function (): void {
    $strategy = new ItArt6Dpr633CallOffStockArt41BisStrategy;

    expect($strategy->intrastatSection(Direction::OutboundAtCustomer, RegisterMovementType::Dispatch, true))->toBe(IntrastatSection::Intra1Sexies)
        ->and($strategy->intrastatSection(Direction::InboundFromSupplier, RegisterMovementType::Dispatch, true))->toBe(IntrastatSection::Intra2Quinquies)
        ->and($strategy->intrastatSection(Direction::OutboundAtCustomer, RegisterMovementType::Dispatch, false))->toBeNull();
});

test('Switzerland follows the contractual term, has no INTRASTAT and does not make the expiry invoice mandatory', function (): void {
    $strategy = new ChKonsignationslagerZollMwStStrategy;

    expect($strategy->deadline(new DateTimeImmutable('2027-03-01'), 730)->format('Y-m-d'))->toBe('2029-02-28')
        ->and($strategy->expiryInvoiceIsMandatory())->toBeFalse()
        ->and($strategy->intrastatSection(Direction::OutboundAtCustomer, RegisterMovementType::Dispatch, true))->toBeNull();
});

test('own goods at third parties stay on the balance sheet and supplier goods are insurance only in both jurisdictions', function (): void {
    foreach ([new ItArt6Dpr633CallOffStockArt41BisStrategy, new ChKonsignationslagerZollMwStStrategy] as $strategy) {
        expect($strategy->valuationTreatment(Direction::OutboundAtCustomer))->toBe('balance_sheet')
            ->and($strategy->valuationTreatment(Direction::InboundFromSupplier))->toBe('insurance_only');
    }
});

test('every movement has a legal annotation key per jurisdiction', function (): void {
    foreach ([new ItArt6Dpr633CallOffStockArt41BisStrategy, new ChKonsignationslagerZollMwStStrategy] as $strategy) {
        foreach (Direction::cases() as $direction) {
            foreach (RegisterMovementType::cases() as $movement) {
                expect($strategy->registerNoteKey($direction, $movement))->toStartWith($strategy->jurisdiction() === FiscalJurisdiction::Ch ? 'CH.' : 'IT_EU.');
            }
        }
    }
});

test('the EU membership decides what is cross-border', function (): void {
    $eu = new EuMembership;

    expect($eu->isCrossBorder('IT', 'DE'))->toBeTrue()
        ->and($eu->isCrossBorder('IT', 'IT'))->toBeFalse()
        ->and($eu->isCrossBorder('IT', 'CH'))->toBeFalse()
        ->and($eu->isCrossBorder('CH', 'DE'))->toBeFalse();
});
