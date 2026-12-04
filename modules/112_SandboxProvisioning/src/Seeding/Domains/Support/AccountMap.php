<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Seeding\Domains\Support;

use Modules\SandboxProvisioning\Seeding\DemoSeedContext;

/**
 * Account codes by business role in the two standard charts the demo companies use (Swiss KMU "ch_kmu_pme" and Italian OIC "it_general_ledger").
 */
final class AccountMap
{
    /**
     * @return array<string, string> role => account code
     */
    public static function for(DemoSeedContext $context): array
    {
        return $context->isSwiss() ? self::SWISS : self::ITALIAN;
    }

    public static function code(DemoSeedContext $context, string $role): string
    {
        return self::for($context)[$role];
    }

    /**
     * The code of a role in the chart of a country (CH or IT), for callers that work on a tenant whose blueprint is not that of its country.
     */
    public static function codeFor(string $country, string $role): string
    {
        return ($country === 'CH' ? self::SWISS : self::ITALIAN)[$role];
    }

    private const array SWISS = [
        'bank' => '1020',
        'bank_fx' => '1022',
        'cash' => '1000',
        'ar' => '1100',
        'ap' => '2000',
        'vat_in' => '1170',
        'vat_in_invest' => '1171',
        'vat_out' => '2200',
        'vat_settle' => '2201',
        'rev_goods' => '3200',
        'rev_production' => '3000',
        'rev_services' => '3400',
        'rev_other' => '3600',
        'purchases_materials' => '4000',
        'purchases_goods' => '4200',
        'purchases_services' => '4400',
        'rent' => '6000',
        'maintenance' => '6100',
        'transport' => '6200',
        'insurance' => '6300',
        'energy' => '6400',
        'admin' => '6500',
        'consulting' => '6500',
        'marketing' => '6600',
        'other_opex' => '6700',
        'salaries' => '5000',
        'social_costs' => '5700',
        'pension_costs' => '5720',
        'other_personnel' => '5800',
        'social_payable' => '2270',
        'pension_payable' => '2271',
        'withholding_payable' => '2279',
        'employees_payable' => '2300',
        'depreciation' => '6800',
        'accum_depreciation' => '1850',
        'interest_expense' => '6900',
        'bank_fees' => '6900',
        'fx_loss' => '6900',
        'fx_gain' => '6950',
        'machinery' => '1500',
        'furniture' => '1510',
        'it_equipment' => '1520',
        'inventory_goods' => '1200',
        'inventory_materials' => '1210',
        'wip' => '1230',
        'capital' => '2800',
        'reserves' => '2950',
        'retained' => '2979',
        'loan' => '2450',
        'tax_expense' => '8900',
        'tax_payable' => '2300',
        'intercompany_ar' => '1100',
        'intercompany_ap' => '2000',
        'participations' => '1400',
        'tfr_expense' => '5800',
        'tfr_fund' => '2600',
    ];

    private const array ITALIAN = [
        'bank' => '22.01',
        'bank_fx' => '22.01',
        'cash' => '22.02',
        'ar' => '21.01',
        'ap' => '32.01',
        'vat_in' => '21.05',
        'vat_in_invest' => '21.05',
        'vat_out' => '32.06',
        'vat_settle' => '32.05',
        'vat_credit' => '21.04',
        'rev_goods' => '40.01',
        'rev_production' => '40.01',
        'rev_services' => '40.02',
        'rev_other' => '40.04',
        'purchases_materials' => '50.02',
        'purchases_goods' => '50.01',
        'purchases_services' => '51.03',
        'rent' => '52.01',
        'maintenance' => '51.06',
        'transport' => '51.08',
        'insurance' => '51.05',
        'energy' => '51.01',
        'admin' => '51.02',
        'consulting' => '51.03',
        'marketing' => '51.04',
        'other_opex' => '55.01',
        'salaries' => '53.01',
        'social_costs' => '53.02',
        'pension_costs' => '53.02',
        'other_personnel' => '53.03',
        'social_payable' => '32.08',
        'pension_payable' => '32.08',
        'withholding_payable' => '32.07',
        'withholding_receivable' => '21.06',
        'employees_payable' => '32.09',
        'depreciation' => '54.02',
        'accum_depreciation' => '11.09',
        'interest_expense' => '56.01',
        'bank_fees' => '51.07',
        'fx_loss' => '56.01',
        'fx_gain' => '40.05',
        'machinery' => '11.02',
        'furniture' => '11.04',
        'it_equipment' => '11.05',
        'inventory_goods' => '20.03',
        'inventory_materials' => '20.02',
        'wip' => '20.04',
        'capital' => '30.01',
        'reserves' => '30.03',
        'retained' => '30.05',
        'loan' => '32.04',
        'tax_expense' => '57.01',
        'tax_payable' => '32.10',
        'intercompany_ar' => '21.01',
        'intercompany_ap' => '32.01',
        'participations' => '12.01',
        'tfr_expense' => '53.03',
        'tfr_fund' => '31.01',
    ];
}
