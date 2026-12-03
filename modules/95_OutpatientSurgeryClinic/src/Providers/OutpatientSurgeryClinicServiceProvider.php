<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\OutpatientSurgeryClinic\Application\Services\ClinicDictionary;
use Modules\OutpatientSurgeryClinic\Console\ReconcileDoctorFeesCommand;
use Modules\OutpatientSurgeryClinic\Models\ClinicBillingProfile;
use Modules\OutpatientSurgeryClinic\Models\ClinicInsuranceClaim;
use Modules\OutpatientSurgeryClinic\Models\ClinicPayerConvention;
use Modules\OutpatientSurgeryClinic\Models\ClinicStaffMember;
use Modules\OutpatientSurgeryClinic\Models\ClinicTariffCode;
use Modules\OutpatientSurgeryClinic\Models\DoctorFeeSettlement;
use Modules\OutpatientSurgeryClinic\Models\DoctorFeeSplit;
use Modules\OutpatientSurgeryClinic\Models\FeeSplitRule;
use Modules\OutpatientSurgeryClinic\Models\ImplantableProsthesisLog;
use Modules\OutpatientSurgeryClinic\Models\ImplantStockLot;
use Modules\OutpatientSurgeryClinic\Models\KitSterilizationCycle;
use Modules\OutpatientSurgeryClinic\Models\OperatingRoom;
use Modules\OutpatientSurgeryClinic\Models\SterileInstrumentKit;
use Modules\OutpatientSurgeryClinic\Models\SurgicalDrugAdministration;
use Modules\OutpatientSurgeryClinic\Models\SurgicalProcedure;
use Modules\OutpatientSurgeryClinic\Models\WhoSafetyChecklist;
use Modules\OutpatientSurgeryClinic\Policies\SurgeryClinicPolicy;

/**
 * Mod 309 — outpatient surgery clinics, day-surgery centres and private clinics (Switzerland and Italy): integrated operating room booking, WHO Surgical
 * Safety Checklist with the gated state machine, UDI traceability of implants with stock deduction, narcotics register, multi-payer billing with the
 * MediData / Sistema TS / SDO-ASA flows, and the medical team fee splitting tied to the cash received (Issue #555).
 */
final class OutpatientSurgeryClinicServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        // One dictionary per request.
        $this->app->singleton(ClinicDictionary::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([
            OperatingRoom::class, ClinicStaffMember::class, SterileInstrumentKit::class, KitSterilizationCycle::class, SurgicalProcedure::class, WhoSafetyChecklist::class,
            ImplantStockLot::class, ImplantableProsthesisLog::class, SurgicalDrugAdministration::class, ClinicTariffCode::class, ClinicPayerConvention::class,
            ClinicBillingProfile::class, ClinicInsuranceClaim::class, FeeSplitRule::class, DoctorFeeSplit::class, DoctorFeeSettlement::class,
        ] as $model) {
            Gate::policy($model, SurgeryClinicPolicy::class);
        }

        if ($this->app->runningInConsole()) {
            $this->commands([ReconcileDoctorFeesCommand::class]);
        }
    }
}
