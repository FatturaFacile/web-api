<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Domain\Enums;

use Modules\BillsPortfolio\Domain\Enums\Concerns\HasValues;

/**
 * The ledger accounts the portfolio postings use besides the receivables and payables control accounts of the General Ledger. The default code, name,
 * type and normal balance seed the account defaults table; a company can point a role to another code. The memo accounts (risks) always balance each other.
 */
enum PortfolioAccountRole: string
{
    use HasValues;

    case BILLS_IN_PORTFOLIO = 'bills_in_portfolio';
    case CHECKS_ON_HAND = 'checks_on_hand';
    case BILLS_SBF = 'bills_sbf';
    case BILLS_AFTER_COLLECTION = 'bills_after_collection';
    case CHECKS_DEPOSITED = 'checks_deposited';
    case PAYABLE_BILLS = 'payable_bills';
    case SBF_ADVANCES = 'sbf_advances';
    case DISCOUNT_INTEREST = 'discount_interest';
    case BANK_FEES = 'bank_fees';
    case DEFERRAL_COST = 'deferral_cost';
    case DEFERRAL_INCOME = 'deferral_income';
    case DEFAULT_INTEREST_INCOME = 'default_interest_income';
    case RISK_DISCOUNTED = 'risk_discounted';
    case RISK_DISCOUNTED_COUNTER = 'risk_discounted_counter';
    case RISK_ENDORSED = 'risk_endorsed';
    case RISK_ENDORSED_COUNTER = 'risk_endorsed_counter';

    /**
     * @return array{code: string, name: string, type: string, balance: string}
     */
    public function defaults(): array
    {
        return match ($this) {
            self::BILLS_IN_PORTFOLIO => ['code' => '1300', 'name' => 'Cambiali attive in portafoglio', 'type' => 'asset', 'balance' => 'debit'],
            self::CHECKS_ON_HAND => ['code' => '1310', 'name' => 'Assegni in cassa', 'type' => 'asset', 'balance' => 'debit'],
            self::BILLS_SBF => ['code' => '1330', 'name' => 'Effetti presentati SBF', 'type' => 'asset', 'balance' => 'debit'],
            self::BILLS_AFTER_COLLECTION => ['code' => '1340', 'name' => 'Effetti presentati al dopo incasso', 'type' => 'asset', 'balance' => 'debit'],
            self::CHECKS_DEPOSITED => ['code' => '1350', 'name' => 'Assegni c/versamento SBF', 'type' => 'asset', 'balance' => 'debit'],
            self::PAYABLE_BILLS => ['code' => '2300', 'name' => 'Cambiali passive', 'type' => 'liability', 'balance' => 'credit'],
            self::SBF_ADVANCES => ['code' => '2270', 'name' => 'Banca c/ anticipi effetti', 'type' => 'liability', 'balance' => 'credit'],
            self::DISCOUNT_INTEREST => ['code' => '6560', 'name' => 'Interessi passivi bancari su sconto effetti', 'type' => 'expense', 'balance' => 'debit'],
            self::BANK_FEES => ['code' => '6565', 'name' => 'Commissioni bancarie su effetti', 'type' => 'expense', 'balance' => 'debit'],
            self::DEFERRAL_COST => ['code' => '6580', 'name' => 'Interessi passivi di dilazione', 'type' => 'expense', 'balance' => 'debit'],
            self::DEFERRAL_INCOME => ['code' => '4430', 'name' => 'Interessi attivi di dilazione', 'type' => 'revenue', 'balance' => 'credit'],
            self::DEFAULT_INTEREST_INCOME => ['code' => '4440', 'name' => 'Interessi di mora attivi', 'type' => 'revenue', 'balance' => 'credit'],
            self::RISK_DISCOUNTED => ['code' => '1910', 'name' => 'Rischi per effetti scontati e SBF', 'type' => 'asset', 'balance' => 'debit'],
            self::RISK_DISCOUNTED_COUNTER => ['code' => '2910', 'name' => 'Effetti scontati e SBF c/rischi', 'type' => 'liability', 'balance' => 'credit'],
            self::RISK_ENDORSED => ['code' => '1920', 'name' => 'Rischi per effetti girati', 'type' => 'asset', 'balance' => 'debit'],
            self::RISK_ENDORSED_COUNTER => ['code' => '2920', 'name' => 'Effetti girati c/rischi', 'type' => 'liability', 'balance' => 'credit'],
        };
    }
}
