<?php

declare(strict_types=1);

namespace Modules\HumanResources\Console\Commands;

use Illuminate\Console\Command;
use Modules\HumanResources\Models\EmploymentContract;
use Modules\HumanResources\Models\SwissWorkPermitProfile;

/**
 * Daily compliance scanner for expiring Swiss permits, fixed-term contracts,
 * probation end dates, telework thresholds (>=20% / >=25%), and weekly return confirmations.
 */
final class CheckPermitAndRemoteWorkThresholdsCommand extends Command
{
    protected $signature = 'hcm:check-permits-and-telework';

    protected $description = 'Scan expiring Swiss work permits, contracts, and cross-border telework thresholds';

    public function handle(): int
    {
        $today = now()->startOfDay();
        $in90Days = $today->copy()->addDays(90);

        $expiringPermits = SwissWorkPermitProfile::query()
            ->whereNotNull('permit_expiry_date')
            ->whereDate('permit_expiry_date', '<=', $in90Days)
            ->count();

        $missingWeeklyReturn = SwissWorkPermitProfile::query()
            ->where('permit_type', 'Permit_G_CrossBorder')
            ->where('weekly_return_confirmed', false)
            ->count();

        $teleworkAlerts = SwissWorkPermitProfile::query()
            ->where('permit_type', 'Permit_G_CrossBorder')
            ->get()
            ->filter(fn (SwissWorkPermitProfile $p): bool => $p->teleworkAlertLevel() !== 'ok')
            ->count();

        $expiringContracts = EmploymentContract::query()
            ->where('is_active', true)
            ->whereNotNull('end_date')
            ->whereDate('end_date', '<=', $in90Days)
            ->count();

        $this->info(sprintf(
            'HCM Compliance Scan: %d expiring permits, %d missing weekly returns, %d telework alerts, %d expiring contracts.',
            $expiringPermits,
            $missingWeeklyReturn,
            $teleworkAlerts,
            $expiringContracts
        ));

        return self::SUCCESS;
    }
}
