<?php

declare(strict_types=1);

namespace Modules\Projects\Services\Timesheets;

use Illuminate\Validation\ValidationException;
use Modules\Projects\Contracts\EmployeeCostRateProviderInterface;
use Modules\Projects\Models\Project;
use Modules\Projects\Models\ProjectWbsNode;
use Modules\Projects\Services\ProjectRateResolver;
use Modules\Projects\Support\Money;

/**
 * Finds the two rates snapshotted on a timesheet entry when it is created or changed:
 *
 *  - the internal cost: the rate card of the project for the person when one exists, otherwise the HR cost profile
 *    (Mod 018 and Mod 068), otherwise the cost of the company rate cards or of the project resource;
 *  - the external billing rate: the rate cards of the project, WBS role and company (Mod 081); zero when the entry
 *    is not billable.
 *
 * An authorised caller may state either rate explicitly. When a needed rate cannot be found the entry is refused
 * rather than costed or billed at an invented rate.
 */
final readonly class TimesheetRateResolver
{
    public function __construct(
        private ProjectRateResolver $rateCards,
        private EmployeeCostRateProviderInterface $hrCosts,
    ) {}

    /**
     * @return array{cost_rate: string, charge_rate: string, role: string|null, source: string}
     *
     * @throws ValidationException when a rate is missing
     */
    public function resolve(Project $project, string $userId, ?string $wbsNodeId, string $workDate, bool $isBillable, ?string $overrideCost = null, ?string $overrideCharge = null): array
    {
        $role = $wbsNodeId !== null ? ProjectWbsNode::query()->whereKey($wbsNodeId)->value('required_role') : null;
        $card = $this->rateCards->resolve($project, $userId, is_string($role) ? $role : null, $workDate);

        $cost = $overrideCost;
        $source = 'override';

        if ($cost === null) {
            $hr = $card !== null && $card['source'] === 'project_user' ? null : $this->hrCosts->hourlyCost($userId, $workDate);
            $cost = $hr ?? $card['cost_rate'] ?? null;
            $source = $hr !== null ? 'hr_profile' : ($card['source'] ?? 'none');
        }

        if ($cost === null) {
            throw ValidationException::withMessages(['cost_rate' => __('projects_errors.timesheet.rate_missing')]);
        }

        $charge = $overrideCharge ?? ($isBillable ? ($card['bill_rate'] ?? null) : '0');

        if ($charge === null) {
            throw ValidationException::withMessages(['external_billing_rate' => __('projects_errors.timesheet.rate_missing')]);
        }

        return [
            'cost_rate' => Money::amount($cost),
            'charge_rate' => $isBillable ? Money::amount($charge) : '0.00',
            'role' => is_string($role) ? $role : null,
            'source' => $source,
        ];
    }
}
