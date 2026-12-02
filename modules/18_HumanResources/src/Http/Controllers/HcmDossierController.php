<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Modules\HumanResources\Actions\HcmDossierService;
use Modules\HumanResources\Models\BorderMunicipality;
use Modules\HumanResources\Models\Employee;
use Modules\HumanResources\Models\EmployeeDocumentDelivery;
use Modules\HumanResources\Models\EmployeeProfileChangeRequest;
use Modules\HumanResources\Models\EmployeeRemoteWorkLog;
use Modules\HumanResources\Models\EmploymentContract;
use Modules\HumanResources\Models\PayslipSplitBatch;
use Modules\HumanResources\Models\SwissWorkPermitProfile;
use Modules\HumanResources\Policies\EmployeeFieldMaskingPolicy;
use Modules\HumanResources\Services\PayslipPdfSplitterService;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * Mod 068 — Employee Master Data & Digital Dossier API Controller.
 */
final class HcmDossierController extends Controller
{
    public function __construct(
        private readonly HcmDossierService $dossierService,
        private readonly EmployeeFieldMaskingPolicy $maskingPolicy,
        private readonly PayslipPdfSplitterService $splitterService,
    ) {}

    public function index(Request $request): JsonResponse
    {
        $query = Employee::query()->with(['permitProfile', 'employmentContracts']);

        if ($request->filled('status')) {
            $query->where('status', (string) $request->string('status'));
        }
        if ($request->filled('legal_entity_id')) {
            $query->where('legal_entity_id', (string) $request->string('legal_entity_id'));
        }
        if ($request->filled('department_id')) {
            $query->where('department_id', (string) $request->string('department_id'));
        }
        if ($request->filled('search')) {
            $term = '%'.(string) $request->string('search').'%';
            $query->where(function ($q) use ($term): void {
                $q->where('first_name', 'like', $term)
                    ->orWhere('last_name', 'like', $term)
                    ->orWhere('employee_code', 'like', $term);
            });
        }

        $employees = $query->paginate((int) $request->integer('per_page', 25));
        $user = $request->user();

        return response()->json([
            'data' => $employees->getCollection()->map(fn (Employee $e): array => $this->maskingPolicy->serializeDossier($e, $user)),
            'meta' => [
                'current_page' => $employees->currentPage(),
                'last_page' => $employees->lastPage(),
                'total' => $employees->total(),
            ],
        ]);
    }

    public function store(Request $request): JsonResponse
    {
        $employee = $this->dossierService->createOrUpdateDossier($request->all(), null, $request->user());

        return response()->json(['data' => $this->maskingPolicy->serializeDossier($employee, $request->user())], 201);
    }

    public function show(Request $request, string $id): JsonResponse
    {
        $employee = Employee::query()->with(['permitProfile', 'employmentContracts'])->findOrFail($id);

        return response()->json(['data' => $this->maskingPolicy->serializeDossier($employee, $request->user())]);
    }

    public function update(Request $request, string $id): JsonResponse
    {
        $employee = Employee::query()->findOrFail($id);
        $updated = $this->dossierService->createOrUpdateDossier($request->all(), $employee, $request->user());

        return response()->json(['data' => $this->maskingPolicy->serializeDossier($updated, $request->user())]);
    }

    public function destroy(string $id): JsonResponse
    {
        $employee = Employee::query()->findOrFail($id);
        $employee->delete();

        return response()->json(['deleted' => true]);
    }

    public function history(string $id): JsonResponse
    {
        $employee = Employee::query()->findOrFail($id);

        return response()->json(['data' => $employee->dossierHistory()->get()]);
    }

    public function recordAmendment(Request $request, string $id): JsonResponse
    {
        $employee = Employee::query()->findOrFail($id);
        $contract = $this->dossierService->recordSalaryOrContractAmendment($employee, $request->all(), $request->user());

        return response()->json(['data' => $contract], 201);
    }

    public function showPermitProfile(string $id): JsonResponse
    {
        $employee = Employee::query()->findOrFail($id);

        return response()->json(['data' => $employee->permitProfile]);
    }

    public function upsertPermitProfile(Request $request, string $id): JsonResponse
    {
        $employee = Employee::query()->findOrFail($id);
        $data = $request->all();
        $firstDate = isset($data['first_cross_border_employment_date'])
            ? Carbon::parse((string) $data['first_cross_border_employment_date'])
            : null;

        if (! isset($data['cross_border_regime'])) {
            $data['cross_border_regime'] = $this->dossierService->evaluateCrossBorderRegime(
                $firstDate,
                (bool) $employee->is_within_20km_border_zone
            );
        }

        $profile = SwissWorkPermitProfile::query()->updateOrCreate(
            ['employee_id' => $employee->id],
            array_merge(['id' => (string) Str::uuid(), 'tenant_id' => $employee->tenant_id], $data)
        );

        return response()->json(['data' => $profile]);
    }

    public function storeRemoteWorkLog(Request $request, string $id): JsonResponse
    {
        $employee = Employee::query()->findOrFail($id);
        $fraction = (float) ($request->input('day_fraction', 1.0));
        $log = EmployeeRemoteWorkLog::query()->create([
            'id' => (string) Str::uuid(),
            'tenant_id' => $employee->tenant_id,
            'employee_id' => $employee->id,
            'work_date' => $request->input('work_date', now()->toDateString()),
            'day_fraction' => $fraction,
            'source' => $request->input('source', 'manual'),
            'notes' => $request->input('notes'),
        ]);

        if ($employee->permitProfile !== null) {
            $employee->permitProfile->increment('remote_work_days_used_ytd', $fraction);
        }

        return response()->json(['data' => $log], 201);
    }

    public function remoteWorkSummary(string $id): JsonResponse
    {
        $employee = Employee::query()->with('permitProfile')->findOrFail($id);
        $profile = $employee->permitProfile;

        return response()->json([
            'data' => [
                'days_used_ytd' => $profile?->remote_work_days_used_ytd ?? 0,
                'annual_baseline' => $profile?->annual_working_days_baseline ?? 220,
                'cap_percent' => $profile?->remote_work_days_cap_percent ?? 25.0,
                'percentage_ytd' => $profile?->teleworkPercentageYtd() ?? 0.0,
                'alert_level' => $profile?->teleworkAlertLevel() ?? 'ok',
                'logs' => $employee->remoteWorkLogs()->limit(50)->get(),
            ],
        ]);
    }

    public function splitAndPublishPayslips(Request $request): JsonResponse
    {
        $file = $request->file('file');
        if ($file === null) {
            return response()->json(['message' => 'PDF file is required'], 422);
        }

        $batch = $this->splitterService->splitAndPublish(
            $file->getRealPath(),
            $file->getClientOriginalName(),
            (string) ($request->user()?->tenant_id ?? $request->input('tenant_id', '')),
            $request->input('legal_entity_id'),
            (string) $request->input('document_type', 'Payslip_Cedolino'),
            (int) $request->input('period_year', now()->year),
            $request->filled('period_month') ? (int) $request->input('period_month') : null,
            $request->user(),
        );

        return response()->json(['data' => $batch], 201);
    }

    public function listBatches(): JsonResponse
    {
        return response()->json(['data' => PayslipSplitBatch::query()->orderByDesc('created_at')->paginate(20)]);
    }

    public function showBatch(string $id): JsonResponse
    {
        return response()->json(['data' => PayslipSplitBatch::query()->with('deliveries')->findOrFail($id)]);
    }

    public function assignUnmatchedPage(Request $request, string $id): JsonResponse
    {
        $batch = PayslipSplitBatch::query()->findOrFail($id);
        $employee = Employee::query()->findOrFail((string) $request->input('employee_id'));

        $delivery = EmployeeDocumentDelivery::query()->create([
            'id' => (string) Str::uuid(),
            'tenant_id' => $batch->tenant_id,
            'employee_id' => $employee->id,
            'batch_id' => $batch->id,
            'document_type' => $batch->document_type,
            'period_year' => $batch->period_year,
            'period_month' => $batch->period_month,
            'file_path' => (string) $request->input('file_path', 'hcm/vault/manual.pdf'),
            'file_hash_sha256' => hash('sha256', (string) Str::uuid()),
            'file_size_bytes' => 0,
            'matched_identifier_type' => 'manual',
            'published_at' => now(),
        ]);

        return response()->json(['data' => $delivery], 201);
    }

    public function employeeDocuments(string $id): JsonResponse
    {
        $employee = Employee::query()->findOrFail($id);

        return response()->json(['data' => $employee->documentDeliveries()->get()]);
    }

    public function viewDocument(Request $request, string $id): StreamedResponse
    {
        $delivery = EmployeeDocumentDelivery::query()->findOrFail($id);
        $this->dossierService->recordDocumentReceiptProof($delivery, 'viewed', $request->user(), $request->ip(), $request->userAgent());

        return Storage::disk('local')->response($delivery->file_path);
    }

    public function downloadDocument(Request $request, string $id): StreamedResponse
    {
        $delivery = EmployeeDocumentDelivery::query()->findOrFail($id);
        $this->dossierService->recordDocumentReceiptProof($delivery, 'downloaded', $request->user(), $request->ip(), $request->userAgent());

        return Storage::disk('local')->download($delivery->file_path);
    }

    public function documentDeliveryProof(string $id): JsonResponse
    {
        $delivery = EmployeeDocumentDelivery::query()->with('accessLogs')->findOrFail($id);

        return response()->json(['data' => $delivery]);
    }

    public function myDossier(Request $request): JsonResponse
    {
        $employee = Employee::query()->where('user_id', $request->user()?->id)->firstOrFail();

        return response()->json(['data' => $this->maskingPolicy->serializeDossier($employee, $request->user())]);
    }

    public function myDocuments(Request $request): JsonResponse
    {
        $employee = Employee::query()->where('user_id', $request->user()?->id)->firstOrFail();

        return response()->json(['data' => $employee->documentDeliveries()->get()]);
    }

    public function submitChangeRequest(Request $request): JsonResponse
    {
        $employee = Employee::query()->where('user_id', $request->user()?->id)->firstOrFail();
        $req = EmployeeProfileChangeRequest::query()->create([
            'id' => (string) Str::uuid(),
            'tenant_id' => $employee->tenant_id,
            'employee_id' => $employee->id,
            'requested_by_user_id' => $request->user()?->id,
            'field_group' => (string) $request->input('field_group', 'personal_details'),
            'proposed_payload_encrypted' => (array) $request->input('proposed_payload', []),
            'status' => 'pending',
        ]);

        return response()->json(['data' => $req], 201);
    }

    public function listChangeRequests(): JsonResponse
    {
        return response()->json(['data' => EmployeeProfileChangeRequest::query()->with('employee')->orderByDesc('created_at')->paginate(25)]);
    }

    public function reviewChangeRequest(Request $request, string $id): JsonResponse
    {
        $changeRequest = EmployeeProfileChangeRequest::query()->findOrFail($id);
        $status = (string) $request->input('status', 'approved');
        $changeRequest->update([
            'status' => $status,
            'reviewed_by_user_id' => $request->user()?->id,
            'reviewed_at' => now(),
            'rejection_reason' => $request->input('rejection_reason'),
        ]);

        if ($status === 'approved' && $changeRequest->employee !== null) {
            $this->dossierService->createOrUpdateDossier($changeRequest->proposed_payload_encrypted, $changeRequest->employee, $request->user());
        }

        return response()->json(['data' => $changeRequest->fresh()]);
    }

    public function complianceAlerts(): JsonResponse
    {
        $in90Days = now()->addDays(90);

        return response()->json([
            'data' => [
                'expiring_permits' => SwissWorkPermitProfile::query()->with('employee')->whereNotNull('permit_expiry_date')->whereDate('permit_expiry_date', '<=', $in90Days)->get(),
                'expiring_contracts' => EmploymentContract::query()->with('employee')->where('is_active', true)->whereNotNull('end_date')->whereDate('end_date', '<=', $in90Days)->get(),
                'telework_alerts' => SwissWorkPermitProfile::query()->with('employee')->where('permit_type', 'Permit_G_CrossBorder')->get()->filter(fn (SwissWorkPermitProfile $p): bool => $p->teleworkAlertLevel() !== 'ok')->values(),
                'pending_change_requests' => EmployeeProfileChangeRequest::query()->where('status', 'pending')->count(),
            ],
        ]);
    }

    public function borderMunicipalities(Request $request): JsonResponse
    {
        $query = BorderMunicipality::query()->orderBy('municipality_name');
        if ($request->filled('search')) {
            $term = '%'.(string) $request->string('search').'%';
            $query->where('municipality_name', 'like', $term)->orWhere('istat_code', 'like', $term);
        }

        return response()->json(['data' => $query->limit(50)->get()]);
    }
}
