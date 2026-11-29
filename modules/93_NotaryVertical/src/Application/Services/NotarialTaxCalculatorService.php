<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Application\Services;

use Modules\NotaryVertical\Domain\Enums\DeedCategory;
use Modules\NotaryVertical\Domain\Enums\Jurisdiction;
use Modules\NotaryVertical\Domain\Enums\PropertyScenario;
use Modules\NotaryVertical\Domain\Exceptions\NotaryException;
use Modules\NotaryVertical\Domain\Services\BillingBreakdown;
use Modules\NotaryVertical\Domain\Services\ItalianTaxRules;
use Modules\NotaryVertical\Domain\Services\NotarialFeeRules;
use Modules\NotaryVertical\Domain\Services\SwissTaxRules;
use Modules\NotaryVertical\Models\FeeBracket;

/**
 * Instant quote of a deed for Italy and the Swiss Latin cantons: the taxes advanced to the State (art. 15 D.P.R. 633/72, outside the VAT scope), the
 * repertory fee, the Tassa di Archivio, the Cassa Nazionale del Notariato contribution, the VAT on the professional part, the withholding tax and the
 * grand total. Pure computation on the input: nothing is stored. The reference parameters come from config notary_vertical and from the fee brackets
 * of the practice (the global schedule when the practice has none).
 */
final class NotarialTaxCalculatorService
{
    public function __construct(private readonly NotarialFeeRules $fees, private readonly BillingBreakdown $billing) {}

    /**
     * @param  array<string, mixed>  $input  jurisdiction, category, price and the scenario data (see QuoteRequest)
     * @return array<string, mixed>
     *
     * @throws NotaryException canton_required, canton_not_supported
     */
    public function quote(array $input): array
    {
        $jurisdiction = Jurisdiction::from((string) $input['jurisdiction']);
        $category = DeedCategory::from((string) $input['category']);

        return $jurisdiction === Jurisdiction::IT ? $this->italy($input, $category) : $this->switzerland($input, $category);
    }

    /**
     * Repertory fee, Tassa di Archivio and Cassa contribution of a deed (Italy), in cents.
     *
     * @return array{fee_cents: int, archive_tax_cents: int, cassa_cents: int}
     */
    public function repertoryFees(DeedCategory $category, float $value): array
    {
        $fee = $category->isValueless()
            ? (int) round((float) config('notary_vertical.fee_without_value.IT') * 100)
            : $this->fees->repertoryFeeCents($value, $this->brackets('IT'));

        return [
            'fee_cents' => $fee,
            'archive_tax_cents' => $this->fees->archiveTaxCents($fee, (float) config('notary_vertical.italy.archive_tax_rate')),
            'cassa_cents' => $this->fees->cassaCents($fee, (float) config('notary_vertical.italy.cassa_rate')),
        ];
    }

    /**
     * @param  array<string, mixed>  $input
     * @return array<string, mixed>
     */
    private function italy(array $input, DeedCategory $category): array
    {
        $config = (array) config('notary_vertical.italy');
        $rules = new ItalianTaxRules($config);
        $price = (float) ($input['price'] ?? 0);
        $mortgage = (float) ($input['mortgage_amount'] ?? 0);
        $scenario = $this->scenario($input, $category);

        $liquidation = $rules->liquidate([
            'scenario' => $scenario->value,
            'price' => $price,
            'prezzo_valore' => (bool) ($input['prezzo_valore'] ?? false),
            'cadastral_income' => (float) ($input['cadastral_income'] ?? 0),
            'cadastral_category' => (string) ($input['cadastral_category'] ?? 'A/2'),
            'appurtenances' => array_values((array) ($input['appurtenances'] ?? [])),
            'mortgage_amount' => $mortgage,
            'previous_home_tax_paid' => (float) ($input['previous_home_tax_paid'] ?? 0),
            'substitute_prima_casa' => $category === DeedCategory::MORTGAGE_DEED && ($input['scenario'] ?? null) === PropertyScenario::PRIMA_CASA->value,
        ]);

        // A deed without a proportional taxable base (mortgage, minutes, will, protest) pays no proportional registration tax.
        $feeValue = $category === DeedCategory::MORTGAGE_DEED ? $mortgage : $price;
        $fees = $this->repertoryFees($category, $feeValue);
        $anticipated = [
            ['code' => 'registration_tax', 'cents' => $liquidation['registration_tax_cents']],
            ['code' => 'mortgage_tax', 'cents' => $liquidation['mortgage_tax_cents']],
            ['code' => 'cadastral_tax', 'cents' => $liquidation['cadastral_tax_cents']],
            ['code' => 'stamp_duty', 'cents' => $liquidation['stamp_duty_cents']],
            ['code' => 'mortgage_fee', 'cents' => $liquidation['mortgage_fee_cents']],
            ['code' => 'substitute_tax', 'cents' => $liquidation['substitute_tax_cents']],
            ['code' => 'first_home_credit', 'cents' => -$liquidation['first_home_credit_cents']],
            ['code' => 'archive_tax', 'cents' => $fees['archive_tax_cents']],
        ];
        $anticipated = array_values(array_filter($anticipated, static fn (array $line): bool => $line['cents'] !== 0));
        $withholdingAgent = (bool) ($input['client_is_withholding_agent'] ?? false);
        $breakdown = $this->billing->compute($anticipated, $fees['fee_cents'], $fees['cassa_cents'], (float) $config['vat_rate'], $withholdingAgent, (float) $config['withholding_rate']);

        return $this->payload('IT', 'EUR', $category, $anticipated, $breakdown, [
            'scenario' => $scenario->value,
            'taxable_base' => $this->money($liquidation['taxable_base_cents']),
            'cadastral_value' => $this->money($liquidation['cadastral_value_cents']),
            'appurtenance_value' => $this->money($liquidation['appurtenance_value_cents']),
            'cadastral_multiplier' => $liquidation['cadastral_multiplier'],
            'prezzo_valore' => $liquidation['prezzo_valore'],
            'registration_tax_total_before_credit' => $this->money($liquidation['registration_tax_cents']),
            'tax_liquidation' => $liquidation,
            'repertory_fee' => $this->money($fees['fee_cents']),
            'archive_tax' => $this->money($fees['archive_tax_cents']),
            'cassa_contribution' => $this->money($fees['cassa_cents']),
        ]);
    }

    /**
     * @param  array<string, mixed>  $input
     * @return array<string, mixed>
     */
    private function switzerland(array $input, DeedCategory $category): array
    {
        $canton = strtoupper((string) ($input['canton'] ?? ''));

        if ($canton === '') {
            throw NotaryException::because('canton_required');
        }

        $config = (array) config('notary_vertical.switzerland');
        $rules = new SwissTaxRules((array) $config['cantons']);
        $price = (float) ($input['price'] ?? 0);
        $realEstate = $category->isRealEstate();
        $liquidation = $rules->liquidate([
            'canton' => $canton,
            'price' => $realEstate ? $price : 0,
            'acquisition_price' => $realEstate ? (float) ($input['acquisition_price'] ?? 0) : 0,
            'investments' => (float) ($input['investments'] ?? 0),
            'holding_years' => (int) ($input['holding_years'] ?? 0),
        ]);
        $fee = $category->isValueless() ? (int) round((float) config('notary_vertical.fee_without_value.CH') * 100) : $rules->notaryFeeCents($canton, $price);
        $anticipated = array_values(array_filter([
            ['code' => 'land_registry_fee', 'cents' => $liquidation['land_registry_fee_cents']],
            ['code' => 'transfer_duty', 'cents' => $liquidation['transfer_duty_cents']],
            ['code' => 'stamp_emolument', 'cents' => $liquidation['stamp_emolument_cents']],
            ['code' => 'real_estate_gain_tax', 'cents' => $liquidation['gain_tax_cents']],
        ], static fn (array $line): bool => $line['cents'] !== 0));
        $breakdown = $this->billing->compute($anticipated, $fee, 0, (float) $config['vat_rate'], false, 0.0);

        return $this->payload('CH', 'CHF', $category, $anticipated, $breakdown, [
            'canton' => $canton,
            'taxable_base' => $this->money((int) round($price * 100)),
            'gain' => $this->money($liquidation['gain_cents']),
            'gain_tax_rate' => $liquidation['gain_tax_rate'],
            'tax_liquidation' => $liquidation,
            'repertory_fee' => $this->money($fee),
            'archive_tax' => '0.00',
            'cassa_contribution' => '0.00',
        ]);
    }

    /**
     * @param  list<array{code: string, cents: int}>  $anticipated
     * @param  array<string, int|float>  $breakdown
     * @param  array<string, mixed>  $details
     * @return array<string, mixed>
     */
    private function payload(string $jurisdiction, string $currency, DeedCategory $category, array $anticipated, array $breakdown, array $details): array
    {
        return [
            'jurisdiction' => $jurisdiction,
            'currency' => $currency,
            'category' => $category->value,
            'anticipated' => array_map(fn (array $line): array => ['code' => $line['code'], 'amount' => $this->money($line['cents']), 'vat_nature' => 'N1'], $anticipated),
            'anticipated_total' => $this->money((int) $breakdown['anticipated_cents']),
            'professional' => [
                'fee' => $this->money((int) $breakdown['fee_cents']),
                'cassa' => $this->money((int) $breakdown['cassa_cents']),
                'taxable' => $this->money((int) $breakdown['taxable_cents']),
                'vat_rate' => number_format((float) $breakdown['vat_rate'], 2, '.', ''),
                'vat' => $this->money((int) $breakdown['vat_cents']),
            ],
            'withholding' => $this->money((int) $breakdown['withholding_cents']),
            'grand_total' => $this->money((int) $breakdown['gross_cents']),
            'payable_total' => $this->money((int) $breakdown['payable_cents']),
            'details' => $details,
            'cents' => [
                'anticipated' => $anticipated,
                'fee' => (int) $breakdown['fee_cents'],
                'cassa' => (int) $breakdown['cassa_cents'],
                'vat' => (int) $breakdown['vat_cents'],
                'withholding' => (int) $breakdown['withholding_cents'],
                'gross' => (int) $breakdown['gross_cents'],
                'payable' => (int) $breakdown['payable_cents'],
                'vat_rate' => (float) $breakdown['vat_rate'],
            ],
        ];
    }

    /**
     * @param  array<string, mixed>  $input
     *
     * @throws NotaryException scenario_required
     */
    private function scenario(array $input, DeedCategory $category): PropertyScenario
    {
        $given = $input['scenario'] ?? null;

        if ($category->isRealEstate()) {
            return PropertyScenario::tryFrom((string) $given) ?? throw NotaryException::because('scenario_required');
        }

        // Deeds that are not a real estate transfer pay a fixed registration tax; a mortgage deed carries the substitute tax on the amount lent.
        return match (true) {
            $category === DeedCategory::MORTGAGE_DEED || $category === DeedCategory::CORPORATE_INCORPORATION || $category === DeedCategory::SHARE_TRANSFER => PropertyScenario::FIXED_DEED,
            default => PropertyScenario::FIXED_DEED_LOW,
        };
    }

    /**
     * Brackets of the practice, else the global reference schedule.
     *
     * @return list<array{from: string, to: string|null, fixed: string, percent: string}>
     */
    private function brackets(string $jurisdiction): array
    {
        $rows = FeeBracket::query()->where('jurisdiction', $jurisdiction)->orderBy('from_value')->get();
        $own = $rows->whereNotNull('tenant_id');
        $chosen = $own->isNotEmpty() ? $own : $rows;

        return $chosen->map(static fn (FeeBracket $row): array => [
            'from' => (string) $row->from_value,
            'to' => $row->to_value === null ? null : (string) $row->to_value,
            'fixed' => (string) $row->fixed_fee,
            'percent' => (string) $row->percent,
        ])->values()->all();
    }

    private function money(int $cents): string
    {
        return ($cents < 0 ? '-' : '').intdiv(abs($cents), 100).'.'.str_pad((string) (abs($cents) % 100), 2, '0', STR_PAD_LEFT);
    }
}
