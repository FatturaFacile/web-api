<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Queries;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Collection;
use Modules\OutpatientSurgeryClinic\Application\Services\ClinicalAuditTrail;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ChecklistPhase;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ClaimStatus;
use Modules\OutpatientSurgeryClinic\Domain\Enums\FeeRole;
use Modules\OutpatientSurgeryClinic\Domain\Enums\KitStatus;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ProcedureStatus;
use Modules\OutpatientSurgeryClinic\Domain\Enums\RoomType;
use Modules\OutpatientSurgeryClinic\Domain\Exceptions\ClinicException;
use Modules\OutpatientSurgeryClinic\Models\ClinicInsuranceClaim;
use Modules\OutpatientSurgeryClinic\Models\ClinicPayerConvention;
use Modules\OutpatientSurgeryClinic\Models\ClinicStaffMember;
use Modules\OutpatientSurgeryClinic\Models\ClinicTariffCode;
use Modules\OutpatientSurgeryClinic\Models\DoctorFeeSettlement;
use Modules\OutpatientSurgeryClinic\Models\DoctorFeeSplit;
use Modules\OutpatientSurgeryClinic\Models\OperatingRoom;
use Modules\OutpatientSurgeryClinic\Models\SterileInstrumentKit;
use Modules\OutpatientSurgeryClinic\Models\SurgicalDrugAdministration;
use Modules\OutpatientSurgeryClinic\Models\SurgicalProcedure;
use Modules\OutpatientSurgeryClinic\Models\WhoChecklistTemplateItem;

/**
 * Read side of the clinic (CQRS queries): the synoptic board of the operating block, the procedure lists and the detail with the clinical records, the
 * dashboard, the narcotics register, the fee overview and the doctor portal. Reads of clinical records are recorded on the audit ledger.
 */
final class ClinicQueries
{
    private const array LIST_RELATIONS = ['operatingRoom', 'recoveryRoom', 'leadSurgeon', 'assistantSurgeon', 'anesthesiologist', 'scrubNurse', 'kit'];

    public function __construct(private readonly ClinicalAuditTrail $audit) {}

    /**
     * Synoptic board: the active operating rooms and recovery beds with their blocks of the day (preparation, surgery, turnover, sanitisation, recovery).
     *
     * @return array{date: string, rooms: list<array<string, mixed>>}
     */
    public function board(?string $date = null, int $days = 1): array
    {
        $from = CarbonImmutable::parse($date ?? now()->toDateString())->startOfDay();
        $to = $from->addDays(max(1, min(14, $days)));

        $procedures = SurgicalProcedure::query()
            ->with(['leadSurgeon', 'anesthesiologist', 'scrubNurse', 'kit'])
            ->where('status', '!=', ProcedureStatus::CANCELLED->value)
            ->where(static function ($query) use ($from, $to): void {
                $query->where(static fn ($inner) => $inner->where('prep_start_at', '<', $to)->where('blocked_until_at', '>', $from))
                    ->orWhere(static fn ($inner) => $inner->where('recovery_start_at', '<', $to)->where('recovery_end_at', '>', $from));
            })
            ->orderBy('prep_start_at')->get();

        $rooms = [];

        foreach (OperatingRoom::query()->where('is_active', true)->orderBy('room_type')->orderBy('code')->get() as $room) {
            $blocks = [];

            foreach ($procedures as $procedure) {
                if ($room->room_type === RoomType::OPERATING_ROOM && $procedure->operating_room_id === $room->id) {
                    $surgeryEnd = $procedure->surgery_end_at;
                    $sanitizationStart = $surgeryEnd->copy()->addMinutes($procedure->turnover_minutes);
                    $blocks[] = $this->block($procedure, 'prep', $procedure->prep_start_at, $procedure->surgery_start_at);
                    $blocks[] = $this->block($procedure, 'surgery', $procedure->surgery_start_at, $surgeryEnd);
                    $blocks[] = $this->block($procedure, 'turnover', $surgeryEnd, $sanitizationStart);
                    $blocks[] = $this->block($procedure, 'sanitization', $sanitizationStart, $procedure->blocked_until_at);
                }

                if ($room->room_type === RoomType::RECOVERY_BED && $procedure->recovery_room_id === $room->id && $procedure->recovery_start_at !== null && $procedure->recovery_end_at !== null) {
                    $blocks[] = $this->block($procedure, 'recovery', $procedure->recovery_start_at, $procedure->recovery_end_at);
                }
            }

            $rooms[] = [
                'id' => (string) $room->id,
                'code' => $room->code,
                'name' => $room->name,
                'room_type' => $room->room_type->value,
                'blocks' => array_values(array_filter($blocks, static fn (array $block): bool => $block['start'] !== $block['end'])),
            ];
        }

        return ['date' => $from->toDateString(), 'rooms' => $rooms];
    }

    /**
     * @param  array<string, mixed>  $filters  status, from, to, operating_room_id, staff_member_id, q
     * @return LengthAwarePaginator<int, SurgicalProcedure>
     */
    public function procedures(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = SurgicalProcedure::query()->with(self::LIST_RELATIONS)->orderByDesc('surgery_start_at');

        if (! empty($filters['status'])) {
            $query->where('status', (string) $filters['status']);
        }

        if (! empty($filters['from'])) {
            $query->where('surgery_start_at', '>=', CarbonImmutable::parse((string) $filters['from'])->startOfDay());
        }

        if (! empty($filters['to'])) {
            $query->where('surgery_start_at', '<=', CarbonImmutable::parse((string) $filters['to'])->endOfDay());
        }

        if (! empty($filters['operating_room_id'])) {
            $query->where('operating_room_id', (string) $filters['operating_room_id']);
        }

        if (! empty($filters['staff_member_id'])) {
            $this->forStaff($query, (string) $filters['staff_member_id']);
        }

        if (! empty($filters['q'])) {
            $term = '%'.strtolower(trim((string) $filters['q'])).'%';
            // The patient name is encrypted: the list searches the code, the reference and the intervention only.
            $query->where(static fn ($inner) => $inner->whereRaw('LOWER(procedure_code) LIKE ?', [$term])->orWhereRaw('LOWER(patient_reference) LIKE ?', [$term])->orWhereRaw('LOWER(procedure_name) LIKE ?', [$term]));
        }

        return $query->paginate($perPage);
    }

    /**
     * @throws ClinicException procedure_not_found
     */
    public function procedure(string $id): SurgicalProcedure
    {
        $procedure = SurgicalProcedure::query()->with([...self::LIST_RELATIONS, 'checklists', 'implants', 'drugs.administeredBy', 'drugs.witness', 'claims', 'feeSplits.staffMember'])->find($id);

        if ($procedure === null) {
            throw ClinicException::because('procedure_not_found', [], 404);
        }

        $this->audit->viewed($procedure, ['view' => 'detail']);

        return $procedure;
    }

    /**
     * @return Collection<int, SurgicalDrugAdministration>
     */
    public function narcoticRegister(?string $from = null, ?string $to = null): Collection
    {
        $query = SurgicalDrugAdministration::query()->with(['administeredBy', 'witness'])->where('is_narcotic', true)->orderBy('register_number');

        if ($from !== null) {
            $query->where('administered_at', '>=', CarbonImmutable::parse($from)->startOfDay());
        }

        if ($to !== null) {
            $query->where('administered_at', '<=', CarbonImmutable::parse($to)->endOfDay());
        }

        $entries = $query->get();

        if ($entries->isNotEmpty()) {
            $this->audit->viewed($entries->first(), ['view' => 'narcotic_register', 'entries' => $entries->count()]);
        }

        return $entries;
    }

    /**
     * @param  array<string, mixed>  $filters  status, staff_member_id, role
     * @return LengthAwarePaginator<int, DoctorFeeSplit>
     */
    public function feeSplits(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = DoctorFeeSplit::query()->with(['staffMember', 'procedure'])->orderByDesc('created_at');

        foreach (['status', 'role'] as $field) {
            if (! empty($filters[$field])) {
                $query->where($field, (string) $filters[$field]);
            }
        }

        if (! empty($filters['staff_member_id'])) {
            $query->where('clinic_staff_member_id', (string) $filters['staff_member_id']);
        }

        return $query->paginate($perPage);
    }

    /**
     * Totals of the fee reconciliation by party: what is accrued, collected, paid out and payable now.
     *
     * @return list<array{role: string, staff_member_id: string|null, staff_member: string|null, accrued: float, collected: float, settled: float, liquidatable: float, pending_collection: float}>
     */
    public function feeOverview(): array
    {
        $rows = [];

        foreach (DoctorFeeSplit::query()->with('staffMember')->get() as $split) {
            $key = $split->role->value.'|'.$split->clinic_staff_member_id;
            $rows[$key] ??= [
                'role' => $split->role->value,
                'staff_member_id' => $split->clinic_staff_member_id,
                'staff_member' => $split->staffMember?->name,
                'accrued' => 0.0, 'collected' => 0.0, 'settled' => 0.0, 'liquidatable' => 0.0, 'pending_collection' => 0.0,
            ];
            $rows[$key]['accrued'] += (float) $split->accrued_amount;
            $rows[$key]['collected'] += (float) $split->collected_amount;
            $rows[$key]['settled'] += (float) $split->settled_amount;
            $rows[$key]['liquidatable'] += max(0.0, (float) $split->collected_amount - (float) $split->settled_amount);
            $rows[$key]['pending_collection'] += max(0.0, (float) $split->accrued_amount - (float) $split->collected_amount);
        }

        return array_values(array_map(static fn (array $row): array => array_map(static fn (mixed $value): mixed => is_float($value) ? round($value, 2) : $value, $row), $rows));
    }

    /**
     * @return Collection<int, DoctorFeeSettlement>
     */
    public function settlements(?string $staffMemberId = null): Collection
    {
        return DoctorFeeSettlement::query()->with(['items', 'staffMember'])->when($staffMemberId !== null, static fn ($query) => $query->where('clinic_staff_member_id', $staffMemberId))->orderByDesc('settled_on')->orderByDesc('created_at')->get();
    }

    /**
     * Doctor portal: the scheduled and past surgeries of the doctor, the accrued, collected, pending and settled fees and the statements.
     *
     * @return array{staff_member: array{id: string, name: string, role: string}, upcoming: Collection<int, SurgicalProcedure>, past: Collection<int, SurgicalProcedure>, fees: array<string, float>, splits: Collection<int, DoctorFeeSplit>, settlements: Collection<int, DoctorFeeSettlement>}
     */
    public function doctorPortal(ClinicStaffMember $member): array
    {
        $base = fn () => SurgicalProcedure::query()->with(self::LIST_RELATIONS)->tap(fn ($query) => $this->forStaff($query, (string) $member->id));
        $splits = DoctorFeeSplit::query()->with('procedure')->where('clinic_staff_member_id', $member->id)->orderByDesc('created_at')->get();

        $fees = ['accrued' => 0.0, 'collected' => 0.0, 'pending_collection' => 0.0, 'liquidatable' => 0.0, 'settled' => 0.0];

        foreach ($splits as $split) {
            $fees['accrued'] += (float) $split->accrued_amount;
            $fees['collected'] += (float) $split->collected_amount;
            $fees['pending_collection'] += max(0.0, (float) $split->accrued_amount - (float) $split->collected_amount);
            $fees['liquidatable'] += max(0.0, (float) $split->collected_amount - (float) $split->settled_amount);
            $fees['settled'] += (float) $split->settled_amount;
        }

        return [
            'staff_member' => ['id' => (string) $member->id, 'name' => $member->name, 'role' => $member->role->value],
            'upcoming' => $base()->where('status', '!=', ProcedureStatus::CANCELLED->value)->where('surgery_end_at', '>=', now())->orderBy('surgery_start_at')->get(),
            'past' => $base()->where('surgery_end_at', '<', now())->orderByDesc('surgery_start_at')->limit(50)->get(),
            'fees' => array_map(static fn (float $value): float => round($value, 2), $fees),
            'splits' => $splits,
            'settlements' => $this->settlements((string) $member->id),
        ];
    }

    /**
     * The staff member linked to the portal user.
     */
    public function staffOfUser(string $userId): ?ClinicStaffMember
    {
        return ClinicStaffMember::query()->where('user_id', $userId)->where('is_active', true)->first();
    }

    /**
     * @return array<string, mixed>
     */
    public function dashboard(?CarbonImmutable $today = null): array
    {
        $today ??= CarbonImmutable::today();

        $byStatus = SurgicalProcedure::query()->selectRaw('status, COUNT(*) AS total')->groupBy('status')->toBase()->pluck('total', 'status')->map(static fn ($count): int => (int) $count)->all();
        $todayProcedures = SurgicalProcedure::query()->where('status', '!=', ProcedureStatus::CANCELLED->value)->where('surgery_start_at', '>=', $today)->where('surgery_start_at', '<', $today->addDay())->count();

        return [
            'today_procedures' => $todayProcedures,
            'procedures_by_status' => $byStatus,
            'in_surgery' => (int) ($byStatus[ProcedureStatus::IN_SURGERY->value] ?? 0),
            'kits_to_sterilize' => SterileInstrumentKit::query()->whereIn('status', [KitStatus::CONTAMINATED->value, KitStatus::IN_STERILIZATION->value])->count(),
            'kits_expiring' => SterileInstrumentKit::query()->where('status', KitStatus::STERILE->value)->where('sterile_until', '<=', $today->addDays(14))->count(),
            'draft_claims' => ClinicInsuranceClaim::query()->where('status', ClaimStatus::DRAFT->value)->count(),
            'liquidatable_fees' => round((float) DoctorFeeSplit::query()->where('role', '!=', FeeRole::CLINIC->value)->get()->sum(static fn (DoctorFeeSplit $split): float => max(0.0, (float) $split->collected_amount - (float) $split->settled_amount)), 2),
            'narcotics_today' => SurgicalDrugAdministration::query()->where('is_narcotic', true)->where('administered_at', '>=', $today)->count(),
        ];
    }

    /**
     * Catalogues the clients need next to the texts: enumeration values, tariff codes, payer conventions and the WHO checklist items by phase.
     *
     * @return array<string, mixed>
     */
    public function catalogs(): array
    {
        $templates = [];

        foreach (ChecklistPhase::cases() as $phase) {
            $rows = WhoChecklistTemplateItem::query()->where('phase', $phase->value)->orderBy('sort_order')->get();
            $own = $rows->whereNotNull('tenant_id');
            $rows = $own->isNotEmpty() ? $own : $rows;
            $templates[$phase->value] = $rows->map(static fn (WhoChecklistTemplateItem $item): array => ['key' => $item->item_key, 'mandatory' => $item->is_mandatory])->values()->all();
        }

        return [
            'tariff_codes' => ClinicTariffCode::query()->orderBy('system')->orderBy('code')->get()->map(static fn (ClinicTariffCode $code): array => [
                'system' => $code->system, 'code' => $code->code, 'label_key' => $code->label_key, 'points' => (float) $code->points, 'fixed_amount' => $code->fixed_amount === null ? null : (float) $code->fixed_amount,
            ])->all(),
            'payer_conventions' => ClinicPayerConvention::query()->where('is_active', true)->orderBy('code')->get()->map(static fn (ClinicPayerConvention $convention): array => [
                'id' => (string) $convention->id, 'code' => $convention->code, 'name' => $convention->name, 'payer_type' => $convention->payer_type->value, 'jurisdiction' => $convention->jurisdiction->value,
                'coverage_percent' => (float) $convention->coverage_percent, 'deductible_amount' => (float) $convention->deductible_amount, 'copay_percent' => (float) $convention->copay_percent,
                'ceiling_amount' => $convention->ceiling_amount === null ? null : (float) $convention->ceiling_amount,
            ])->all(),
            'checklist_templates' => $templates,
            'tax_point_value' => (array) config('outpatient_surgery_clinic.tariffs.tax_point_value'),
            'swissdrg_base_rate' => (float) config('outpatient_surgery_clinic.tariffs.swissdrg_base_rate'),
        ];
    }

    /**
     * @param  Builder<SurgicalProcedure>  $query
     */
    private function forStaff($query, string $staffMemberId): void
    {
        $query->where(static function ($inner) use ($staffMemberId): void {
            $inner->where('lead_surgeon_id', $staffMemberId)->orWhere('assistant_surgeon_id', $staffMemberId)->orWhere('anesthesiologist_id', $staffMemberId)->orWhere('scrub_nurse_id', $staffMemberId);
        });
    }

    /**
     * @return array<string, mixed>
     */
    private function block(SurgicalProcedure $procedure, string $kind, \DateTimeInterface $start, \DateTimeInterface $end): array
    {
        return [
            'kind' => $kind,
            'procedure_id' => (string) $procedure->id,
            'procedure_code' => $procedure->procedure_code,
            'patient_reference' => $procedure->patient_reference,
            'procedure_name' => $procedure->procedure_name,
            'status' => $procedure->status->value,
            'lead_surgeon' => $procedure->leadSurgeon?->name,
            'anesthesiologist' => $procedure->anesthesiologist?->name,
            'scrub_nurse' => $procedure->scrubNurse?->name,
            'kit' => $procedure->kit?->code,
            'start' => CarbonImmutable::instance($start)->toIso8601String(),
            'end' => CarbonImmutable::instance($end)->toIso8601String(),
        ];
    }
}
