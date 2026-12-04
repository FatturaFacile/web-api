<?php

declare(strict_types=1);

use App\Domain\Procurement\Rfq\Services\BidScoringDomainService;
use App\Domain\Procurement\Rfq\Services\BidTotalCostCalculator;
use App\Domain\Procurement\Rfq\ValueObjects\BidHeaderInput;
use App\Domain\Procurement\Rfq\ValueObjects\BidLineInput;
use App\Domain\Procurement\Rfq\ValueObjects\EvaluationWeights;
use Modules\Procurement\Exceptions\ProcurementRuleViolation;

function tcoCalc(array $overrides = []): array
{
    $args = array_merge([
        'netAmount' => '1000',
        'shippingCost' => '100',
        'customsDutyPercent' => '5',
        'insuranceCost' => '50',
        'otherLandedCharges' => '25',
        'paymentTermsDays' => 30,
        'annualCostOfCapitalPercent' => '8',
        'referencePaymentTermsDays' => 30,
    ], $overrides);

    return (new BidTotalCostCalculator)->calculate(...$args)->toArray();
}

test('landed cost adds shipping, insurance, duty on the customs value and other charges', function (): void {
    $result = tcoCalc();

    // Customs value 1150 (net + shipping + insurance), duty 5% = 57.50, landed 1232.50.
    expect($result['customs_duty'])->toBe('57.5000')
        ->and($result['landed_cost'])->toBe('1232.5000')
        ->and($result['financing_cost'])->toBe('0.0000')
        ->and($result['total_cost_of_ownership'])->toBe('1232.5000');
});

test('payment terms are priced against the reference term with the cost of capital', function (): void {
    $immediate = tcoCalc(['paymentTermsDays' => 0]);
    $extended = tcoCalc(['paymentTermsDays' => 60]);

    // 1232.5 * 8% * 30 / 365 = 8.1041
    expect($immediate['financing_cost'])->toBe('8.1041')
        ->and($immediate['total_cost_of_ownership'])->toBe('1240.6041')
        ->and($extended['financing_cost'])->toBe('-8.1041')
        ->and($extended['total_cost_of_ownership'])->toBe('1224.3959');
});

test('a zero cost of capital or no add-ons collapse to the plain net plus shipping', function (): void {
    $result = tcoCalc([
        'customsDutyPercent' => '0',
        'insuranceCost' => '0',
        'otherLandedCharges' => '0',
        'annualCostOfCapitalPercent' => '0',
        'paymentTermsDays' => 0,
    ]);

    expect($result['landed_cost'])->toBe('1100.0000')->and($result['total_cost_of_ownership'])->toBe('1100.0000');
});

test('evaluation weights accept an optional payment terms weight and still sum to 100', function (): void {
    $four = EvaluationWeights::fromArray(['price_weight' => 50, 'lead_time_weight' => 20, 'supplier_rating_weight' => 10, 'payment_terms_weight' => 20]);

    expect($four->paymentTermsWeight)->toBe(20)
        ->and($four->toArray()['payment_terms_weight'])->toBe(20)
        ->and(EvaluationWeights::default()->paymentTermsWeight)->toBe(0)
        ->and(EvaluationWeights::fromArray(['price_weight' => 70, 'lead_time_weight' => 20, 'supplier_rating_weight' => 10])->paymentTermsWeight)->toBe(0);

    expect(fn () => new EvaluationWeights(60, 25, 15, 10))->toThrow(ProcurementRuleViolation::class)
        ->and(fn () => new EvaluationWeights(60, 25, 15, 101))->toThrow(ProcurementRuleViolation::class);
});

test('scoring ranks bids on total cost of ownership and rewards longer payment terms', function (): void {
    $service = new BidScoringDomainService;
    $line = static fn (string $price): array => [new BidLineInput(bidLineId: 'l-'.$price, rfqLineId: 'r1', isNoBid: false, quotedQuantity: '10', unitPrice: $price, discountPercent: '0', leadTimeDays: 5)];

    $bid = static fn (string $id, string $price, array $extra): BidHeaderInput => new BidHeaderInput(...array_merge([
        'bidId' => $id,
        'supplierId' => 's-'.$id,
        'currencyCode' => 'EUR',
        'exchangeRateToRfq' => '1',
        'shippingCost' => '0',
        'supplierRatingScore' => 80.0,
        'lines' => $line($price),
    ], $extra));

    // "cheap" ticket price but 20% duty; "dear" has the higher price but no duty.
    $cheap = $bid('cheap', '90', ['customsDutyPercent' => '20', 'paymentTermsDays' => 30, 'costOfCapitalAnnualPercent' => '8', 'referencePaymentTermsDays' => 30]);
    $dear = $bid('dear', '100', ['paymentTermsDays' => 90, 'costOfCapitalAnnualPercent' => '8', 'referencePaymentTermsDays' => 30]);

    $result = $service->score(['r1'], [$cheap, $dear], new EvaluationWeights(100, 0, 0));

    expect($result->bidsById['cheap']->totalLandedCost)->toBe('1080.0000')
        ->and($result->lowestTotalCostBidId)->toBe('dear')
        ->and($result->highestScoreBidId)->toBe('dear')
        ->and($result->bidsById['dear']->normalizedTotalCostOfOwnership)->toBe('986.8493');

    $paymentOnly = $service->score(['r1'], [$cheap, $dear], new EvaluationWeights(0, 0, 0, 100));

    expect($paymentOnly->bidsById['dear']->paymentTermsScore)->toBe('100.00')
        ->and($paymentOnly->bidsById['cheap']->paymentTermsScore)->toBe('33.33')
        ->and($paymentOnly->highestScoreBidId)->toBe('dear');
});
