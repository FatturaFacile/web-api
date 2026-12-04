<?php

declare(strict_types=1);

use Modules\RmaEngine\Domain\Enums\FinancialResolution;
use Modules\RmaEngine\Domain\Enums\FiscalCountry;
use Modules\RmaEngine\Domain\Enums\InspectionDisposition;
use Modules\RmaEngine\Domain\Enums\ReturnReasonCode;
use Modules\RmaEngine\Domain\Enums\RmaStatus;

test('the lifecycle moves strictly forward', function (RmaStatus $from, RmaStatus $to, bool $allowed): void {
    expect($from->canMoveTo($to))->toBe($allowed);
})->with([
    'request approved' => [RmaStatus::Requested, RmaStatus::Approved, true],
    'request rejected' => [RmaStatus::Requested, RmaStatus::Rejected, true],
    'approved in transit' => [RmaStatus::Approved, RmaStatus::InTransit, true],
    'approved received at the counter' => [RmaStatus::Approved, RmaStatus::Received, true],
    'in transit received' => [RmaStatus::InTransit, RmaStatus::Received, true],
    'received inspected' => [RmaStatus::Received, RmaStatus::Inspected, true],
    'inspected settled' => [RmaStatus::Inspected, RmaStatus::Settled, true],
    'request cannot skip to received' => [RmaStatus::Requested, RmaStatus::Received, false],
    'received cannot settle before inspection' => [RmaStatus::Received, RmaStatus::Settled, false],
    'settled cannot reopen' => [RmaStatus::Settled, RmaStatus::Requested, false],
    'rejected cannot be approved' => [RmaStatus::Rejected, RmaStatus::Approved, false],
    'inspected cannot go back' => [RmaStatus::Inspected, RmaStatus::Received, false],
]);

test('only settled and rejected are terminal', function (): void {
    $terminal = array_filter(RmaStatus::cases(), static fn (RmaStatus $status): bool => $status->isTerminal());

    expect(array_map(static fn (RmaStatus $status): string => $status->value, array_values($terminal)))->toBe(['settled', 'rejected']);
});

test('the seller is at fault for everything but customer remorse', function (): void {
    expect(ReturnReasonCode::CustomerRemorse->isCommercial())->toBeTrue()
        ->and(ReturnReasonCode::Defective->isSellerFault())->toBeTrue()
        ->and(ReturnReasonCode::WrongItemSent->isSellerFault())->toBeTrue()
        ->and(ReturnReasonCode::DamagedInTransit->isSellerFault())->toBeTrue()
        ->and(ReturnReasonCode::WarrantyClaim->isSellerFault())->toBeTrue();
});

test('only the money back resolutions reverse revenue', function (): void {
    expect(FinancialResolution::CreditNoteRefund->reversesRevenue())->toBeTrue()
        ->and(FinancialResolution::StoreCreditGiftCard->reversesRevenue())->toBeTrue()
        ->and(FinancialResolution::ReplacementShipment->reversesRevenue())->toBeFalse()
        ->and(FinancialResolution::RejectNoRefund->reversesRevenue())->toBeFalse();
});

test('scrapped goods never enter stock', function (): void {
    expect(InspectionDisposition::ScrapWriteOff->entersStock())->toBeFalse()
        ->and(InspectionDisposition::RestockSellable->entersStock())->toBeTrue()
        ->and(InspectionDisposition::QuarantineRepair->entersStock())->toBeTrue()
        ->and(InspectionDisposition::ReturnToSupplier->entersStock())->toBeTrue();
});

test('the fiscal country follows the jurisdiction of the invoice and defaults to Italy', function (): void {
    expect(FiscalCountry::fromJurisdiction('CH'))->toBe(FiscalCountry::CH)
        ->and(FiscalCountry::fromJurisdiction('ch'))->toBe(FiscalCountry::CH)
        ->and(FiscalCountry::fromJurisdiction('IT'))->toBe(FiscalCountry::IT)
        ->and(FiscalCountry::fromJurisdiction(null))->toBe(FiscalCountry::IT);
});

test('every enum value is a distinct snake case string', function (): void {
    foreach ([RmaStatus::values(), ReturnReasonCode::values(), InspectionDisposition::values()] as $values) {
        expect($values)->toBe(array_values(array_unique($values)));

        foreach ($values as $value) {
            expect($value)->toMatch('/^[a-z_]+$/');
        }
    }
});
