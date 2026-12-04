<?php

declare(strict_types=1);

use Modules\PosTerminal\Domain\Enums\CashMovementType;
use Modules\PosTerminal\Domain\Enums\DocumentType;
use Modules\PosTerminal\Domain\Enums\Jurisdiction;
use Modules\PosTerminal\Domain\Enums\SessionStatus;
use Modules\PosTerminal\Domain\Enums\TenderType;
use Modules\PosTerminal\Domain\Exceptions\PosException;
use Modules\PosTerminal\Domain\Services\OrderTotalsCalculator;
use Modules\PosTerminal\Domain\Services\PosMoney;
use Modules\PosTerminal\Domain\Services\TenderSettlement;

it('rounds amounts to the nearest 0.05 away from zero', function (string $in, string $out): void {
    expect(PosMoney::roundToFiveCentimes($in))->toBe($out);
})->with([['10.02', '10.00'], ['10.03', '10.05'], ['10.025', '10.05'], ['10.07', '10.05'], ['10.08', '10.10'], ['0.00', '0.00']]);

it('computes line and order totals with discount and VAT per line', function (): void {
    $result = (new OrderTotalsCalculator)->calculate([
        ['quantity' => '2', 'unit_price_net' => '10.00', 'discount_percent' => '10', 'vat_rate' => '22'],
        ['quantity' => '1', 'unit_price_net' => '5.00', 'discount_percent' => '0', 'vat_rate' => '4'],
    ]);

    expect($result['lines'][0])->toBe(['net_amount' => '18.00', 'vat_amount' => '3.96', 'line_total_gross' => '21.96'])
        ->and($result['subtotal_net'])->toBe('23.00')
        ->and($result['total_vat'])->toBe('4.16')
        ->and($result['total_gross'])->toBe('27.16')
        ->and($result['vat_breakdown'])->toHaveCount(2)
        ->and($result['vat_breakdown'][0]['rate'])->toBe('4.00');
});

it('gives change on cash and applies no rounding in Italy', function (): void {
    $settled = (new TenderSettlement)->settle('27.16', false, [
        ['tender_type' => TenderType::CASH, 'amount' => '30.00', 'cash_tendered' => '30.00'],
    ]);

    expect($settled['cash_rounding_adjustment'])->toBe('0.00')
        ->and($settled['change_given'])->toBe('2.84')
        ->and($settled['lines'][0]['amount'])->toBe('27.16')
        ->and($settled['lines'][0]['change_given'])->toBe('2.84');
});

it('rounds only the cash part to 0.05 in Switzerland', function (): void {
    $settled = (new TenderSettlement)->settle('27.18', true, [
        ['tender_type' => TenderType::CARD_EFT, 'amount' => '10.00'],
        ['tender_type' => TenderType::CASH, 'amount' => '20.00', 'cash_tendered' => '20.00'],
    ]);

    // 17.18 due in cash rounds to 17.20.
    expect($settled['cash_rounding_adjustment'])->toBe('0.02')
        ->and($settled['payable_total'])->toBe('27.20')
        ->and($settled['change_given'])->toBe('2.80');

    $paid = array_sum(array_map(static fn (array $line): float => (float) $line['amount'], $settled['lines']));
    expect(round($paid, 2))->toBe(27.20);
});

it('refuses short and excess payments', function (): void {
    $settlement = new TenderSettlement;

    expect(fn () => $settlement->settle('20.00', false, [['tender_type' => TenderType::CASH, 'amount' => '10.00']]))->toThrow(PosException::class)
        ->and(fn () => $settlement->settle('20.00', false, [['tender_type' => TenderType::CARD_EFT, 'amount' => '25.00']]))->toThrow(PosException::class)
        ->and(fn () => $settlement->settle('20.00', false, [
            ['tender_type' => TenderType::CARD_EFT, 'amount' => '20.00'],
            ['tender_type' => TenderType::CASH, 'amount' => '5.00'],
        ]))->toThrow(PosException::class);
});

it('takes the change off the last cash line of a split payment', function (): void {
    $settled = (new TenderSettlement)->settle('15.00', false, [
        ['tender_type' => TenderType::TWINT, 'amount' => '5.00'],
        ['tender_type' => TenderType::CASH, 'amount' => '20.00', 'cash_tendered' => '20.00'],
    ]);

    expect($settled['change_given'])->toBe('10.00')
        ->and($settled['lines'])->toHaveCount(2)
        ->and($settled['lines'][1]['amount'])->toBe('10.00');
});

it('exposes the enum rules the till relies on', function (): void {
    expect(DocumentType::FATTURA_PA->isInvoice())->toBeTrue()
        ->and(DocumentType::DOCUMENTO_COMMERCIALE->isInvoice())->toBeFalse()
        ->and(DocumentType::SWISS_QR_BILL->jurisdiction())->toBe(Jurisdiction::CH)
        ->and(DocumentType::RECEIPT->needsCustomer())->toBeFalse()
        ->and(CashMovementType::SAFE_DROP->sign())->toBe(-1)
        ->and(CashMovementType::CASH_IN->sign())->toBe(1)
        ->and(SessionStatus::CLOSING_CONTROL->holdsTerminal())->toBeTrue()
        ->and(SessionStatus::CLOSED->isFinal())->toBeTrue()
        ->and(TenderType::values())->toContain('twint', 'gift_card', 'loyalty_points');
});
