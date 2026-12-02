<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Http\Controllers;

use Carbon\CarbonImmutable;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Routing\Controller;
use Illuminate\Support\Facades\Gate;
use Modules\PrivateSchoolManagement\Models\MeteredConsumption;
use Modules\PrivateSchoolManagement\Models\SchoolTuitionInstallment;
use Modules\PrivateSchoolManagement\Models\Student;
use Modules\PrivateSchoolManagement\Models\StudentEnrollmentContract;
use Modules\PrivateSchoolManagement\Models\StudentGuardian;
use Modules\PrivateSchoolManagement\Services\ArrearsLockService;
use Modules\PrivateSchoolManagement\Services\TuitionCalculationService;

class EnrollmentTuitionController extends Controller
{
    public function __construct(
        private readonly TuitionCalculationService $tuitionService,
        private readonly ArrearsLockService $arrearsService,
    ) {}

    public function indexContracts(Request $request): JsonResponse
    {
        Gate::authorize('viewAny', StudentEnrollmentContract::class);
        $tenantId = (string) $request->user()?->tenant_id;

        $contracts = StudentEnrollmentContract::query()
            ->where('tenant_id', $tenantId)
            ->with(['student.guardians', 'schoolClass', 'installments'])
            ->orderByDesc('created_at')
            ->get();

        return response()->json(['data' => $contracts]);
    }

    public function storeContract(Request $request): JsonResponse
    {
        Gate::authorize('create', StudentEnrollmentContract::class);
        $tenantId = (string) $request->user()?->tenant_id;

        $validated = $request->validate([
            'academic_year_id' => ['required', 'uuid'],
            'class_id' => ['required', 'uuid'],
            'contract_number' => ['required', 'string', 'max:48'],
            'school_level' => ['required', 'string', 'max:48'],
            'fiscal_regime' => ['required', 'string', 'in:IT,CH'],
            'annual_tuition_cents' => ['required', 'integer', 'min:0'],
            'sibling_discount_cents' => ['sometimes', 'integer', 'min:0'],
            'scholarship_cents' => ['sometimes', 'integer', 'min:0'],
            'boarding_package_cents' => ['sometimes', 'integer', 'min:0'],
            'optional_services_cents' => ['sometimes', 'integer', 'min:0'],
            'installment_count' => ['sometimes', 'integer', 'min:1', 'max:12'],
            'payment_rail' => ['sometimes', 'string', 'in:sepa_sdd,ch_lsv,ch_qr_bill,pagopa'],
            'first_due_date' => ['required', 'date'],
            'student' => ['required', 'array'],
            'student.student_code' => ['required', 'string', 'max:32'],
            'student.first_name' => ['required', 'string', 'max:100'],
            'student.last_name' => ['required', 'string', 'max:100'],
            'student.birth_date' => ['required', 'date'],
            'student.fiscal_code' => ['nullable', 'string', 'max:32'],
            'student.nationality' => ['sometimes', 'string', 'max:8'],
            'guardians' => ['sometimes', 'array'],
        ]);

        $student = Student::create([
            ...$validated['student'],
            'tenant_id' => $tenantId,
        ]);

        $guardians = [];
        foreach ($validated['guardians'] ?? [] as $gData) {
            $guardians[] = StudentGuardian::create([
                ...$gData,
                'tenant_id' => $tenantId,
                'student_id' => $student->id,
            ]);
        }

        $netTotal = $this->tuitionService->calculateNetAnnualTotalCents(
            (int) $validated['annual_tuition_cents'],
            (int) ($validated['sibling_discount_cents'] ?? 0),
            (int) ($validated['scholarship_cents'] ?? 0),
            (int) ($validated['boarding_package_cents'] ?? 0),
            (int) ($validated['optional_services_cents'] ?? 0),
        );

        $contract = StudentEnrollmentContract::create([
            'tenant_id' => $tenantId,
            'academic_year_id' => $validated['academic_year_id'],
            'student_id' => $student->id,
            'class_id' => $validated['class_id'],
            'contract_number' => $validated['contract_number'],
            'school_level' => $validated['school_level'],
            'status' => 'active',
            'annual_tuition_cents' => $validated['annual_tuition_cents'],
            'sibling_discount_cents' => $validated['sibling_discount_cents'] ?? 0,
            'scholarship_cents' => $validated['scholarship_cents'] ?? 0,
            'boarding_package_cents' => $validated['boarding_package_cents'] ?? 0,
            'optional_services_cents' => $validated['optional_services_cents'] ?? 0,
            'net_annual_total_cents' => $netTotal,
            'installment_count' => $validated['installment_count'] ?? 10,
            'fiscal_regime' => $validated['fiscal_regime'],
        ]);

        $this->tuitionService->generateInstallments(
            $contract,
            $guardians,
            CarbonImmutable::parse($validated['first_due_date']),
            $validated['payment_rail'] ?? 'sepa_sdd',
        );

        return response()->json(['data' => $contract->load(['student.guardians', 'installments'])], 201);
    }

    public function overrideArrearsLock(Request $request, StudentEnrollmentContract $contract): JsonResponse
    {
        Gate::authorize('overrideArrears', $contract);
        $validated = $request->validate(['reason' => ['required', 'string', 'max:500']]);

        $updated = $this->arrearsService->overrideLock($contract, (string) $request->user()?->id, $validated['reason']);

        return response()->json(['data' => $updated]);
    }

    public function indexInstallments(Request $request): JsonResponse
    {
        Gate::authorize('viewAny', SchoolTuitionInstallment::class);
        $tenantId = (string) $request->user()?->tenant_id;

        $installments = SchoolTuitionInstallment::query()
            ->where('tenant_id', $tenantId)
            ->when($request->query('status'), fn ($q, $status) => $q->where('status', $status))
            ->with(['contract.student', 'guardian'])
            ->orderBy('due_date')
            ->get();

        return response()->json(['data' => $installments]);
    }

    public function markInstallmentPaid(Request $request, SchoolTuitionInstallment $installment): JsonResponse
    {
        Gate::authorize('view', $installment);
        $validated = $request->validate([
            'paid_amount_cents' => ['required', 'integer', 'min:1'],
            'payment_reference' => ['nullable', 'string', 'max:120'],
            'paid_at' => ['sometimes', 'date'],
        ]);

        $installment->paid_amount_cents = (int) $validated['paid_amount_cents'];
        $installment->payment_reference = $validated['payment_reference'] ?? $installment->payment_reference;
        $installment->paid_at = isset($validated['paid_at'])
            ? CarbonImmutable::parse($validated['paid_at'])
            : CarbonImmutable::now();
        $installment->status = $installment->paid_amount_cents >= ($installment->amount_cents + $installment->stamp_duty_cents)
            ? 'paid'
            : 'partial';
        $installment->save();

        return response()->json(['data' => $installment]);
    }

    public function storeMeteredConsumption(Request $request): JsonResponse
    {
        Gate::authorize('create', StudentEnrollmentContract::class);
        $validated = $request->validate([
            'contract_id' => ['required', 'uuid'],
            'service_type' => ['required', 'string', 'max:48'],
            'consumption_date' => ['required', 'date'],
            'description' => ['required', 'string', 'max:200'],
            'quantity' => ['required', 'integer', 'min:1'],
            'unit_price_cents' => ['required', 'integer', 'min:0'],
        ]);

        $consumption = MeteredConsumption::create([
            ...$validated,
            'tenant_id' => (string) $request->user()?->tenant_id,
            'total_cents' => (int) $validated['quantity'] * (int) $validated['unit_price_cents'],
        ]);

        return response()->json(['data' => $consumption], 201);
    }
}
