<?php

declare(strict_types=1);

use Modules\PublicAdministration\Domain\Services\SplitPaymentPolicy;

it('applies the split payment to a taxable sale to a public administration', function (): void {
    expect((new SplitPaymentPolicy)->decide(true, false, true, false))->toBe(['applies' => true, 'reason' => null])
        ->and((new SplitPaymentPolicy)->decide(true, false, true, false, true))->toBe(['applies' => true, 'reason' => null]);
});

it('names the reason the split payment does not apply', function (array $arguments, string $reason): void {
    expect((new SplitPaymentPolicy)->decide(...$arguments))->toBe(['applies' => false, 'reason' => $reason]);
})->with([
    'a private customer' => [[false, false, true, false], SplitPaymentPolicy::NOT_PUBLIC_ADMINISTRATION],
    'reverse charge' => [[true, true, true, false], SplitPaymentPolicy::REVERSE_CHARGE],
    'no VAT' => [[true, false, false, false], SplitPaymentPolicy::NO_VAT],
    'withholding tax' => [[true, false, true, true], SplitPaymentPolicy::WITHHOLDING],
    'office excluded on IPA' => [[true, false, true, false, false], SplitPaymentPolicy::REGISTRY_EXCLUDED],
]);

it('decides the reasons in a fixed order of precedence', function (): void {
    $policy = new SplitPaymentPolicy;

    expect($policy->decide(false, true, false, true, false)['reason'])->toBe(SplitPaymentPolicy::NOT_PUBLIC_ADMINISTRATION)
        ->and($policy->decide(true, true, false, true, false)['reason'])->toBe(SplitPaymentPolicy::REVERSE_CHARGE)
        ->and($policy->decide(true, false, false, true, false)['reason'])->toBe(SplitPaymentPolicy::NO_VAT)
        ->and($policy->decide(true, false, true, true, false)['reason'])->toBe(SplitPaymentPolicy::WITHHOLDING);
});

it('leaves the registry flag out of the decision when the registry does not state it', function (): void {
    expect((new SplitPaymentPolicy)->decide(true, false, true, false, null)['applies'])->toBeTrue();
});

it('pays the buyer the total less the split payment VAT and the withholding tax', function (string $gross, string $vat, string $withholding, bool $split, string $expected): void {
    expect((new SplitPaymentPolicy)->netPayable($gross, $vat, $withholding, $split))->toBe($expected);
})->with([
    'split, no withholding' => ['122.00', '22.00', '0.00', true, '100.00'],
    'no split, no withholding' => ['122.00', '22.00', '0.00', false, '122.00'],
    'split and withholding' => ['122.00', '22.00', '20.00', true, '80.00'],
    'withholding without split' => ['122.00', '22.00', '20.00', false, '102.00'],
    'rounded to cents' => ['100.005', '0.00', '0.00', false, '100.01'],
]);
