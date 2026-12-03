<?php

declare(strict_types=1);

namespace Modules\Projects\Contracts;

use Modules\Projects\Enums\ProjectWipMethod;
use Modules\Projects\Enums\WipAccountingStandard;

interface IProjectWipAccountingStrategy
{
    public function supportsCountry(string $countryCode): bool;

    /**
     * @param  array{
     *     project_id: string,
     *     wip_method: ProjectWipMethod,
     *     contracted_revenue: float,
     *     actual_cost: float,
     *     eac: float,
     *     billed_to_date: float,
     *     is_ultra_annual: bool,
     *     as_of_date: string,
     * }  $input
     * @return array{
     *     standard_applied: WipAccountingStandard,
     *     poc_pct: float,
     *     recognized_revenue: float,
     *     accrued_wip_asset_amount: float,
     *     deferred_revenue_liability_amount: float,
     *     onerous_contract_loss_provision_amount: float,
     *     journal_lines: array<int, array{account_code: string, account_name: string, debit: float, credit: float, description: string}>,
     *     tax_schedule_payload: array<string, mixed>,
     * }
     */
    public function calculate(array $input): array;
}
