<?php

declare(strict_types=1);

use Modules\Associations\Enums\DonationChannel;
use Modules\Associations\Enums\NonProfitJurisdiction;
use Modules\Associations\Models\Donation;
use Modules\Associations\Support\DonationTaxRule;

test('cash is never deductible in Italy but is recorded with the reason of art. 83', function (): void {
    $result = DonationTaxRule::evaluate(NonProfitJurisdiction::Italy, DonationChannel::Cash, Donation::Money);

    expect($result)->toBe(['deductible' => false, 'reason' => DonationTaxRule::CashNotTraceable]);
});

test('every traceable channel is deductible in Italy', function (DonationChannel $channel): void {
    expect(DonationTaxRule::evaluate(NonProfitJurisdiction::Italy, $channel, Donation::Money))->toBe(['deductible' => true, 'reason' => null]);
})->with([
    DonationChannel::BankTransfer,
    DonationChannel::QrBill,
    DonationChannel::Twint,
    DonationChannel::Card,
    DonationChannel::SepaSdd,
]);

test('cash is deductible in Switzerland', function (): void {
    expect(DonationTaxRule::evaluate(NonProfitJurisdiction::Switzerland, DonationChannel::Cash, Donation::Money))->toBe(['deductible' => true, 'reason' => null]);
});

test('a gift in kind is deductible in Italy and not in Switzerland', function (): void {
    expect(DonationTaxRule::evaluate(NonProfitJurisdiction::Italy, null, Donation::InKind)['deductible'])->toBeTrue()
        ->and(DonationTaxRule::evaluate(NonProfitJurisdiction::Switzerland, null, Donation::InKind))->toBe(['deductible' => false, 'reason' => DonationTaxRule::InKindNotDeductibleInSwitzerland]);
});

test('the legacy payment method follows the channel', function (): void {
    expect(DonationTaxRule::paymentMethod(DonationChannel::Cash))->toBe('cash')
        ->and(DonationTaxRule::paymentMethod(DonationChannel::Twint))->toBe('bank')
        ->and(DonationTaxRule::paymentMethod(null))->toBeNull();
});
