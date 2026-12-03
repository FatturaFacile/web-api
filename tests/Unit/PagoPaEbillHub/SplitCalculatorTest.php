<?php

declare(strict_types=1);

use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Modules\PagoPaEbillHub\Domain\Services\SplitCalculator;

const SPLIT_PRIMARY_IBAN = 'IT60X0542811101000000123456';
const SPLIT_TEFA_IBAN = 'IT02L1234512345123456789012';

it('sends the whole amount to the primary beneficiary without rules', function (): void {
    $transfers = (new SplitCalculator)->allocate(10000, [], SPLIT_PRIMARY_IBAN);

    expect($transfers)->toBe([['iban' => SPLIT_PRIMARY_IBAN, 'label' => '', 'kind' => 'primary', 'amount_cents' => 10000]]);
});

it('gives the secondary beneficiary its percentage rounded down and the rest to the primary', function (): void {
    $transfers = (new SplitCalculator)->allocate(10001, [['iban' => SPLIT_TEFA_IBAN, 'label' => 'TEFA', 'kind' => 'tefa', 'percentage' => 5]], SPLIT_PRIMARY_IBAN);

    expect($transfers)->toHaveCount(2)
        ->and($transfers[1]['amount_cents'])->toBe(500)
        ->and($transfers[1]['kind'])->toBe('tefa')
        ->and($transfers[0]['amount_cents'])->toBe(9501)
        ->and(array_sum(array_column($transfers, 'amount_cents')))->toBe(10001);
});

it('prefers a fixed amount over the percentage', function (): void {
    $transfers = (new SplitCalculator)->allocate(10000, [['iban' => SPLIT_TEFA_IBAN, 'kind' => 'secondary', 'amount_cents' => 1200, 'percentage' => 50]], SPLIT_PRIMARY_IBAN);

    expect($transfers[1]['amount_cents'])->toBe(1200)->and($transfers[0]['amount_cents'])->toBe(8800);
});

it('takes the primary iban of the rules when one is given', function (): void {
    $transfers = (new SplitCalculator)->allocate(5000, [['iban' => 'it60 x054 2811 1010 0000 0123 456', 'kind' => 'primary']], null);

    expect($transfers[0]['iban'])->toBe(SPLIT_PRIMARY_IBAN);
});

it('refuses a split that leaves nothing to the primary beneficiary', function (): void {
    expect(fn () => (new SplitCalculator)->allocate(1000, [['iban' => SPLIT_TEFA_IBAN, 'kind' => 'secondary', 'amount_cents' => 1000]], SPLIT_PRIMARY_IBAN))
        ->toThrow(HubException::class);
});

it('refuses a payment without any primary iban', function (): void {
    expect(fn () => (new SplitCalculator)->allocate(1000, [], null))->toThrow(HubException::class);
});

it('allows at most five transfers per payment', function (): void {
    $rules = array_map(static fn (int $n): array => ['iban' => SPLIT_TEFA_IBAN, 'kind' => 'secondary', 'amount_cents' => 10 * $n], range(1, 5));

    expect(fn () => (new SplitCalculator)->allocate(100000, $rules, SPLIT_PRIMARY_IBAN))->toThrow(HubException::class);
});

it('splits an amount in even installments, the first one taking the cents that do not divide', function (): void {
    expect((new SplitCalculator)->evenInstallments(10000, 3))->toBe([3334, 3333, 3333])
        ->and((new SplitCalculator)->evenInstallments(900, 1))->toBe([900])
        ->and(array_sum((new SplitCalculator)->evenInstallments(12345, 7)))->toBe(12345);
});
