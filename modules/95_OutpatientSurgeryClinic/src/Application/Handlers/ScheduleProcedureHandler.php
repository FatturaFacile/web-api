<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Handlers;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Arr;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\OutpatientSurgeryClinic\Application\Commands\ScheduleProcedureCommand;
use Modules\OutpatientSurgeryClinic\Application\Services\AvailabilityChecker;
use Modules\OutpatientSurgeryClinic\Application\Services\BookingPlanner;
use Modules\OutpatientSurgeryClinic\Application\Services\ChecklistTemplates;
use Modules\OutpatientSurgeryClinic\Application\Services\TariffService;
use Modules\OutpatientSurgeryClinic\Domain\Enums\CareSetting;
use Modules\OutpatientSurgeryClinic\Domain\Enums\Jurisdiction;
use Modules\OutpatientSurgeryClinic\Domain\Enums\KitStatus;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ProcedureStatus;
use Modules\OutpatientSurgeryClinic\Domain\Exceptions\ClinicException;
use Modules\OutpatientSurgeryClinic\Models\SterileInstrumentKit;
use Modules\OutpatientSurgeryClinic\Models\SurgicalProcedure;

/**
 * Books a surgical procedure: the operating room, the recovery bed, the lead surgeon, the anaesthesiologist, the scrub nurse and the sterile kit are checked
 * and held together, the turnover and sanitisation intervals of the room are added to the timeline, and the three WHO checklists are opened.
 */
final class ScheduleProcedureHandler
{
    /** Fields copied from the request to the procedure. */
    private const array FIELDS = [
        'patient_name', 'patient_birth_date', 'patient_insurance_number', 'clinical_notes', 'customer_id', 'tariff_system', 'tariff_code', 'procedure_name',
        'room_rental_amount', 'materials_amount',
    ];

    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly BookingPlanner $planner,
        private readonly AvailabilityChecker $availability,
        private readonly ChecklistTemplates $templates,
        private readonly TariffService $tariffs,
    ) {}

    /**
     * @throws ClinicException room_type_mismatch, room_not_available, recovery_not_available, staff_role_mismatch, staff_not_available, kit_not_sterile, kit_not_available
     */
    public function handle(ScheduleProcedureCommand $command): SurgicalProcedure
    {
        $data = $command->data;
        $plan = $this->planner->plan($data);

        return DB::transaction(function () use ($command, $data, $plan): SurgicalProcedure {
            $this->availability->assertAvailable($plan['resources'], $plan['timeline']);

            $jurisdiction = Jurisdiction::tryFrom((string) ($data['jurisdiction'] ?? '')) ?? $this->defaultJurisdiction();
            $billable = isset($data['billable_amount']) ? (float) $data['billable_amount'] : ($this->tariffs->amount($data['tariff_system'] ?? null, $data['tariff_code'] ?? null) ?? 0.0);

            $procedure = new SurgicalProcedure(Arr::only($data, self::FIELDS) + [
                'tenant_id' => (string) $this->tenantContext->getTenantId(),
                'procedure_code' => $this->nextCode(),
                'patient_reference' => 'PT-'.Str::upper(Str::random(6)),
                'jurisdiction' => $jurisdiction->value,
                'care_setting' => (string) ($data['care_setting'] ?? CareSetting::AMBULATORY->value),
                'status' => ProcedureStatus::SCHEDULED->value,
                'billable_amount' => $billable,
                'currency' => (string) ($data['currency'] ?? config('outpatient_surgery_clinic.tariffs.currency.'.$jurisdiction->value, 'CHF')),
                'created_by' => $command->userId,
            ]);
            $this->planner->apply($procedure, $plan);
            $procedure->save();

            $this->templates->instantiate($procedure);

            if ($plan['resources']['sterile_instrument_kit_id'] !== null) {
                SterileInstrumentKit::query()->whereKey($plan['resources']['sterile_instrument_kit_id'])->where('status', KitStatus::STERILE->value)->update(['status' => KitStatus::RESERVED->value]);
            }

            return $procedure->refresh();
        });
    }

    private function defaultJurisdiction(): Jurisdiction
    {
        $country = Tenant::query()->whereKey($this->tenantContext->getTenantId())->value('country');

        return $country === 'IT' ? Jurisdiction::IT : Jurisdiction::CH;
    }

    private function nextCode(): string
    {
        do {
            $code = 'SRG-'.now()->format('Y').'-'.Str::upper(Str::random(5));
        } while (SurgicalProcedure::query()->withTrashed()->where('procedure_code', $code)->exists());

        return $code;
    }
}
