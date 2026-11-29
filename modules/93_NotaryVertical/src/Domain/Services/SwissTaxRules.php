<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Domain\Services;

use Modules\NotaryVertical\Domain\Exceptions\NotaryException;

/**
 * Cantonal costs of a Swiss real estate deed, in CHF cents (pure rules, parameters injected from config notary_vertical.switzerland.cantons):
 * land registry fee (per mille of the price), cantonal transfer duty, cantonal stamp emolument and the estimate of the real estate capital gains tax
 * (TUI / Grundstückgewinnsteuer: gain = price - acquisition price - value adding investments, taxed at the cantonal top rate reduced by the holding years).
 * The amounts are an estimate: the cantonal authorities decide the amounts due.
 */
final class SwissTaxRules
{
    /**
     * @param  array<string, array<string, float>>  $cantons
     */
    public function __construct(private readonly array $cantons) {}

    /**
     * @param  array{canton: string, price: float|int, acquisition_price?: float|int, investments?: float|int, holding_years?: int}  $input
     * @return array{canton: string, land_registry_fee_cents: int, transfer_duty_cents: int, stamp_emolument_cents: int, gain_cents: int, gain_tax_rate: float, gain_tax_cents: int, total_cents: int}
     *
     * @throws NotaryException canton_not_supported
     */
    public function liquidate(array $input): array
    {
        $canton = strtoupper($input['canton']);
        $rules = $this->cantons[$canton] ?? throw NotaryException::because('canton_not_supported', ['canton' => $canton]);
        $price = $this->cents($input['price']);
        $gain = max(0, $price - $this->cents($input['acquisition_price'] ?? 0) - $this->cents($input['investments'] ?? 0));

        // The gain is taxed only when an acquisition price is known: without it the estimate would tax the whole price.
        $known = ($input['acquisition_price'] ?? 0) > 0;
        $years = max(0, (int) ($input['holding_years'] ?? 0));
        $rate = $known ? round((float) $rules['gain_top_rate'] * max((float) $rules['gain_min_rate_share'], 1 - (float) $rules['gain_yearly_relief'] * $years / 100), 4) : 0.0;
        $gainTax = $known ? (int) round($gain * $rate / 100) : 0;
        $registry = (int) round($price * (float) $rules['land_registry_permille'] / 1000);
        $duty = (int) round($price * (float) $rules['transfer_duty_percent'] / 100);
        $stamp = $this->cents($rules['stamp_emolument']);

        return [
            'canton' => $canton,
            'land_registry_fee_cents' => $registry,
            'transfer_duty_cents' => $duty,
            'stamp_emolument_cents' => $stamp,
            'gain_cents' => $known ? $gain : 0,
            'gain_tax_rate' => $rate,
            'gain_tax_cents' => $gainTax,
            'total_cents' => $registry + $duty + $stamp + $gainTax,
        ];
    }

    /** Notary tariff of the canton: a percent of the price with a minimum. */
    public function notaryFeeCents(string $canton, float|int $price): int
    {
        $rules = $this->cantons[strtoupper($canton)] ?? throw NotaryException::because('canton_not_supported', ['canton' => $canton]);

        return max($this->cents($rules['notary_minimum']), (int) round($this->cents($price) * (float) $rules['notary_percent'] / 100));
    }

    private function cents(float|int|string $amount): int
    {
        return (int) round((float) $amount * 100);
    }
}
