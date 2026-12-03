<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Domain\Data;

use Modules\StrategicFinancialPlanning\Domain\Services\Money;

/**
 * Opening balance sheet (all amounts in cents) and the last-twelve-month run rate the drivers default from. The equity is always
 * rebalanced so that the opening sheet balances to the cent (the difference goes to retained earnings).
 */
final readonly class OpeningBalance
{
    /** @var list<string> */
    public const array BALANCE_KEYS = [
        'cash', 'receivables', 'inventory', 'vat_credit', 'fixed_assets_net', 'overdraft', 'payables', 'vat_payable', 'tax_payable', 'provision',
        'term_debt', 'share_capital', 'legal_reserves', 'retained_earnings', 'current_result',
    ];

    /** @var list<string> */
    public const array RUN_RATE_KEYS = ['ltm_revenue', 'ltm_cogs', 'ltm_personnel', 'ltm_opex', 'overdue_fiscal_social_debt', 'credit_line_limit', 'legal_minimum_capital', 'nol_opening'];

    /**
     * @param  array<string, int>  $values  cents per key of BALANCE_KEYS and RUN_RATE_KEYS
     */
    private function __construct(public array $values) {}

    /**
     * @param  array<string, mixed>  $amounts  decimal amounts
     */
    public static function fromAmounts(array $amounts): self
    {
        $values = [];

        foreach ([...self::BALANCE_KEYS, ...self::RUN_RATE_KEYS] as $key) {
            $values[$key] = Money::cents($amounts[$key] ?? 0);
        }

        $assets = $values['cash'] + $values['receivables'] + $values['inventory'] + $values['vat_credit'] + $values['fixed_assets_net'];
        $liabilities = $values['overdraft'] + $values['payables'] + $values['vat_payable'] + $values['tax_payable'] + $values['provision'] + $values['term_debt'];
        $values['retained_earnings'] = $assets - $liabilities - $values['share_capital'] - $values['legal_reserves'] - $values['current_result'];

        return new self($values);
    }

    public function get(string $key): int
    {
        return $this->values[$key] ?? 0;
    }

    public function equity(): int
    {
        return $this->values['share_capital'] + $this->values['legal_reserves'] + $this->values['retained_earnings'] + $this->values['current_result'];
    }

    /**
     * @return array<string, float>
     */
    public function toAmounts(): array
    {
        return array_map(Money::decimal(...), $this->values);
    }
}
