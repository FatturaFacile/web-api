<?php

declare(strict_types=1);

use Modules\ScrapMetalTrading\Domain\Services\AmlCashLimitGuard;
use Modules\ScrapMetalTrading\Domain\Services\ReverseChargeInvoiceMapper;
use Modules\ScrapMetalTrading\Domain\Services\ScrapPricingCalculator;
use Modules\ScrapMetalTrading\Domain\ValueObjects\LmePriceQuote;
use Modules\ScrapMetalTrading\Domain\ValueObjects\WeightMeasurement;
use Modules\ScrapMetalTrading\Models\WeighbridgeTicket;

it('calculates net and payable weight with sterro and yield deductions', function (): void {
    $measurement = new WeightMeasurement(
        grossKg: 25000.0,
        tareKg: 10000.0,
        impurityDeductionPct: 10.0,
        yieldPct: 80.0,
    );

    expect($measurement->netKg)->toBe(15000.0);
    expect($measurement->payableNetKg)->toBe(10800.0);
});

it('calculates LME spot price per kg in EUR and CHF', function (): void {
    $quote = new LmePriceQuote('CU', 9150.0, 1.085, 0.942, '2026-12-01');
    $calculator = new ScrapPricingCalculator();

    $result = $calculator->calculateItem(
        grossItemKg: 1000.0,
        impurityDeductionPct: 5.0,
        yieldPct: 100.0,
        pricingSource: 'LME_SPOT',
        currency: 'EUR',
        lmeQuote: $quote,
    );

    expect($result['payable_kg'])->toBe(950.0);
    expect($result['unit_price_per_kg'])->toBeGreaterThan(8.0);
    expect($result['line_total'])->toBeGreaterThan(7600.0);
});

it('blocks cash payments exceeding statutory AML threshold', function (): void {
    $guard = new AmlCashLimitGuard();

    expect(fn () => $guard->assertCompliant('CASH', 6000.0, 'EUR'))
        ->toThrow(DomainException::class);

    expect(fn () => $guard->assertCompliant('BANK_TRANSFER', 25000.0, 'EUR'))
        ->not->toThrow(DomainException::class);
});

it('maps a weighbridge ticket to Reverse Charge Art 74 N6.1 invoice payload', function (): void {
    $ticket = new WeighbridgeTicket([
        'id' => '00000000-0000-0000-0000-000000000010',
        'tenant_id' => '00000000-0000-0000-0000-000000000001',
        'ticket_number' => 'WB-20261201-ABCDE',
        'direction' => 'INBOUND',
        'currency' => 'EUR',
        'total_amount' => 8433.0,
    ]);
    $ticket->setRelation('items', collect());

    $mapper = new ReverseChargeInvoiceMapper();
    $payload = $mapper->mapToInvoicePayload($ticket);

    expect($payload['vat_nature'])->toBe('N6.1');
    expect($payload['total_vat'])->toBe(0.0);
    expect($payload['document_type'])->toBe('TD16_SELF_INVOICE');
});
