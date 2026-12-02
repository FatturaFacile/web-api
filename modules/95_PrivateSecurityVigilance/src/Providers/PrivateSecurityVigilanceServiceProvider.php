<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\PrivateSecurityVigilance\Console\DetectMissedPatrolCheckpoints;
use Modules\PrivateSecurityVigilance\Console\ScanExpiringCredentialsCommand;
use Modules\PrivateSecurityVigilance\Models\AlarmIntervention;
use Modules\PrivateSecurityVigilance\Models\ContractInvoice;
use Modules\PrivateSecurityVigilance\Models\FirearmLicense;
use Modules\PrivateSecurityVigilance\Models\GuardShiftSchedule;
use Modules\PrivateSecurityVigilance\Models\NfcCheckpointScan;
use Modules\PrivateSecurityVigilance\Models\OperationalAlert;
use Modules\PrivateSecurityVigilance\Models\PatrolTour;
use Modules\PrivateSecurityVigilance\Models\PatrolTourCheckpoint;
use Modules\PrivateSecurityVigilance\Models\SecurityGuard;
use Modules\PrivateSecurityVigilance\Models\Site;
use Modules\PrivateSecurityVigilance\Models\VigilanceContract;
use Modules\PrivateSecurityVigilance\Policies\PrivateSecurityPolicy;

/**
 * Mod 282 — private security and vigilance: guards (GPG) with the regulatory credentials ledger and the hard assignment block, H24 shift planning with the
 * man-down alert, NFC / GPS patrol tours with the append-only scan log and the missed checkpoint detection, alarm intervention reports with the SLA
 * measurement, vigilance contracts with period billing, and the alert feed of the central operations room (Issue #528).
 */
final class PrivateSecurityVigilanceServiceProvider extends ServiceProvider
{
    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([
            Site::class, SecurityGuard::class, FirearmLicense::class, VigilanceContract::class, PatrolTour::class, PatrolTourCheckpoint::class, GuardShiftSchedule::class,
            NfcCheckpointScan::class, AlarmIntervention::class, OperationalAlert::class, ContractInvoice::class,
        ] as $model) {
            Gate::policy($model, PrivateSecurityPolicy::class);
        }

        if ($this->app->runningInConsole()) {
            $this->commands([ScanExpiringCredentialsCommand::class, DetectMissedPatrolCheckpoints::class]);
        }
    }
}
