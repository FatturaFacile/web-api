<?php

declare(strict_types=1);

/*
|--------------------------------------------------------------------------
| Debt, leasing and bank guarantees (Mod 147)
|--------------------------------------------------------------------------
|
| Default ledger accounts of the postings: a contract or guarantee that names an account of its own uses that one,
| otherwise the code below is created in the chart of accounts of the tenant on first use.
*/
return [
    'accounts' => [
        'loan_debt' => ['code' => '2310', 'name' => 'Bank loans and mortgages (Debiti verso banche per finanziamenti)', 'type' => 'liability', 'normal_balance' => 'credit'],
        'interest_expense' => ['code' => '6800', 'name' => 'Interest on loans and mortgages', 'type' => 'expense', 'normal_balance' => 'debit'],
        'fees_expense' => ['code' => '6840', 'name' => 'Loan fees and early repayment penalties', 'type' => 'expense', 'normal_balance' => 'debit'],
        'lease_liability' => ['code' => '2470', 'name' => 'Lease liabilities (IFRS 16 / FER 13)', 'type' => 'liability', 'normal_balance' => 'credit'],
        'lease_interest_expense' => ['code' => '6850', 'name' => 'Interest on lease liabilities', 'type' => 'expense', 'normal_balance' => 'debit'],
        'lease_cost' => ['code' => '6320', 'name' => 'Lease rentals (Canoni di leasing)', 'type' => 'expense', 'normal_balance' => 'debit'],
        'prepaid_maxicanone' => ['code' => '1850', 'name' => 'Prepaid maxicanone (Risconti attivi su maxicanone)', 'type' => 'asset', 'normal_balance' => 'debit'],
        'asset_acquisition' => ['code' => '1610', 'name' => 'Leased assets redeemed (Beni riscattati)', 'type' => 'asset', 'normal_balance' => 'debit'],
        'bank' => ['code' => '1100', 'name' => 'Bank', 'type' => 'asset', 'normal_balance' => 'debit'],
        'guarantee_commission' => ['code' => '6830', 'name' => 'Guarantee commissions (Commissioni su fideiussioni)', 'type' => 'expense', 'normal_balance' => 'debit'],
    ],

    'guarantees' => [
        /* Days before the expiry from which the guarantee is "expiring soon" and the alert is raised. */
        'expiring_soon_days' => 30,
        /* Days before the renewal notice deadline at which the alert starts. */
        'renewal_notice_lead_days' => 15,
        /* Facility utilization (percent of the ceiling) that raises a warning. */
        'facility_warning_percent' => 90,
    ],
];
