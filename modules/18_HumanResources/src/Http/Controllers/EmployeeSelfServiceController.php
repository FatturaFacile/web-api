<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Response;
use InvalidArgumentException;
use Modules\HumanResources\Contracts\LeaveAndTimeServiceInterface;
use Modules\HumanResources\DTOs\SubmitLeaveRequestDTO;
use Modules\HumanResources\Enums\WorkLocation;
use Modules\HumanResources\Exceptions\HumanResourcesException;
use Modules\HumanResources\Http\Requests\ReasonRequest;
use Modules\HumanResources\Http\Requests\StoreTimeEventRequest;
use Modules\HumanResources\Http\Requests\SubmitOwnLeaveRequest;
use Modules\HumanResources\Http\Resources\EmployeeDocumentResource;
use Modules\HumanResources\Http\Resources\LeaveBalanceResource;
use Modules\HumanResources\Http\Resources\LeaveRequestResource;
use Modules\HumanResources\Http\Resources\LeaveTypeSelfServiceResource;
use Modules\HumanResources\Http\Resources\TimeClockEventResource;
use Modules\HumanResources\Models\Certification;
use Modules\HumanResources\Models\Employee;
use Modules\HumanResources\Models\EmployeeDocument;
use Modules\HumanResources\Models\LeaveBalance;
use Modules\HumanResources\Models\LeaveRequest;
use Modules\HumanResources\Models\LeaveType;
use Modules\HumanResources\Models\TimeClockEvent;
use Modules\HumanResources\Models\TimeRecordingProfile;
use Modules\HumanResources\Models\TrainingRecord;
use Modules\HumanResources\Services\EmployeeDocumentService;
use Modules\HumanResources\Services\TimeRecordService;
use Modules\HumanResources\Services\TimeTracking\TimeEventType;
use Modules\HumanResources\Services\TimeTracking\TimeRecordSource;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpKernel\Exception\AccessDeniedHttpException;

/**
 * Employee self-service: every member of the company reaches only the records of the employee linked to their user,
 * without HR module access. Pay data stays in the payroll self-service (payslips and certificates).
 */
final class EmployeeSelfServiceController extends Controller
{
    public function __construct(
        private readonly LeaveAndTimeServiceInterface $leave,
        private readonly EmployeeDocumentService $documents,
        private readonly TenantContext $tenantContext,
        private readonly TimeRecordService $timeRecords,
    ) {}

    /**
     * The own employee record.
     */
    #[OA\Get(
        path: '/api/v1/hr/me',
        operationId: 'hrSelfServiceProfile',
        description: 'The employee record linked to the user in the active company (organisational data only).',
        summary: 'My employee record',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['HR Self-Service'],
        responses: [
            new OA\Response(response: 200, description: 'Employee record', content: new OA\JsonContent(ref: '#/components/schemas/HrSelfServiceProfileResponse')),
            new OA\Response(ref: '#/components/responses/HrUnauthenticated', response: 401),
            new OA\Response(ref: '#/components/responses/HrForbidden', response: 403),
        ]
    )]
    public function profile(Request $request): JsonResponse
    {
        $employee = $this->ownEmployee($request);

        return response()->json(['data' => [
            'id' => $employee->id,
            'employee_number' => $employee->employee_number,
            'full_name' => $employee->full_name,
            'work_email' => $employee->work_email,
            'department_id' => $employee->department_id,
            'position_id' => $employee->position_id,
            'manager_id' => $employee->manager_id,
            'employment_status' => $employee->employment_status,
            'employment_type' => $employee->employment_type,
            'hire_date' => $employee->hire_date?->format('Y-m-d'),
            'fte_ratio' => (string) $employee->fte_ratio,
        ]]);
    }

    /**
     * The absence types, for labelling the own balances and requests.
     */
    #[OA\Get(
        path: '/api/v1/hr/me/leave-types',
        operationId: 'hrSelfServiceLeaveTypes',
        description: 'Absence types of the active company (labels and flags, inactive ones included because old balances and requests can still reference them), for the employee self-service screens. Needs no HR module access, only an employee record linked to the user: 403 without one. The entitlement rules stay with GET /hr/leave-types, which needs HR access.',
        summary: 'Leave types for my screens',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['HR Self-Service'],
        responses: [
            new OA\Response(response: 200, description: 'Leave types ordered by code', content: new OA\JsonContent(ref: '#/components/schemas/HrSelfServiceLeaveTypeListResponse')),
            new OA\Response(ref: '#/components/responses/HrUnauthenticated', response: 401),
            new OA\Response(ref: '#/components/responses/HrForbidden', response: 403),
        ]
    )]
    public function leaveTypes(Request $request): JsonResponse
    {
        $this->ownEmployee($request);

        return response()->json(['data' => LeaveTypeSelfServiceResource::collection(LeaveType::query()->orderBy('code')->get())]);
    }

    /**
     * The own leave balances.
     */
    #[OA\Get(
        path: '/api/v1/hr/me/leave-balances',
        operationId: 'hrSelfServiceLeaveBalances',
        description: 'Leave balances of the own employee record.',
        summary: 'My leave balances',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['HR Self-Service'],
        parameters: [new OA\Parameter(ref: '#/components/parameters/HrYearFilter')],
        responses: [
            new OA\Response(response: 200, description: 'Balances; hours are JSON numbers (floats)', content: new OA\JsonContent(ref: '#/components/schemas/HrLeaveBalanceListResponse')),
            new OA\Response(ref: '#/components/responses/HrUnauthenticated', response: 401),
            new OA\Response(ref: '#/components/responses/HrForbidden', response: 403),
        ]
    )]
    public function leaveBalances(Request $request): JsonResponse
    {
        $employee = $this->ownEmployee($request);
        $balances = LeaveBalance::query()->where('employee_id', $employee->id)
            ->when($request->integer('year') > 0, static fn ($query) => $query->where('fiscal_year', $request->integer('year')))
            ->orderByDesc('fiscal_year')
            ->get();

        return response()->json(['data' => LeaveBalanceResource::collection($balances)]);
    }

    /**
     * The own leave requests.
     */
    #[OA\Get(
        path: '/api/v1/hr/me/leave-requests',
        operationId: 'hrSelfServiceLeaveRequests',
        description: 'Leave requests of the own employee record, newest first.',
        summary: 'My leave requests',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['HR Self-Service'],
        responses: [
            new OA\Response(response: 200, description: 'Requests; hours and days are JSON numbers (floats)', content: new OA\JsonContent(ref: '#/components/schemas/HrLeaveRequestListResponse')),
            new OA\Response(ref: '#/components/responses/HrUnauthenticated', response: 401),
            new OA\Response(ref: '#/components/responses/HrForbidden', response: 403),
        ]
    )]
    public function leaveRequests(Request $request): JsonResponse
    {
        $employee = $this->ownEmployee($request);

        return response()->json(['data' => LeaveRequestResource::collection(LeaveRequest::query()->where('employee_id', $employee->id)->orderByDesc('start_date')->get())]);
    }

    /**
     * Submit an own leave request.
     */
    #[OA\Post(
        path: '/api/v1/hr/me/leave-requests',
        operationId: 'hrSelfServiceSubmitLeave',
        description: 'Submit a leave request for the own employee record. It is approved through the HR_LEAVE_APPROVAL workflow when the company has one, by HR otherwise, immediately when the leave type needs no approval.',
        summary: 'Submit my leave request',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/HrOwnLeaveRequest')),
        tags: ['HR Self-Service'],
        responses: [
            new OA\Response(response: 201, description: 'Request submitted', content: new OA\JsonContent(ref: '#/components/schemas/HrLeaveRequestResponse')),
            new OA\Response(ref: '#/components/responses/HrUnauthenticated', response: 401),
            new OA\Response(ref: '#/components/responses/HrForbidden', response: 403),
            new OA\Response(ref: '#/components/responses/HrUnprocessable', response: 422),
        ]
    )]
    public function submitLeave(SubmitOwnLeaveRequest $request): JsonResponse
    {
        $employee = $this->ownEmployee($request);

        try {
            $leaveRequest = $this->leave->submitLeaveRequest(new SubmitLeaveRequestDTO(
                tenantId: (string) $this->tenantContext->getTenantId(),
                employeeId: (string) $employee->id,
                leaveTypeId: (string) $request->validated('leave_type_id'),
                startDate: (string) $request->validated('start_date'),
                endDate: (string) $request->validated('end_date'),
                totalHours: (float) $request->validated('total_hours'),
                reason: $request->validated('reason'),
                medicalCertificateRef: $request->validated('medical_certificate_ref'),
            ), (string) $request->user()?->getAuthIdentifier());
        } catch (InvalidArgumentException $exception) {
            throw new HumanResourcesException($exception->getMessage());
        }

        return response()->json(['data' => new LeaveRequestResource($leaveRequest)], 201);
    }

    /**
     * Withdraw an own leave request.
     */
    #[OA\Post(
        path: '/api/v1/hr/me/leave-requests/{id}/cancel',
        operationId: 'hrSelfServiceCancelLeave',
        description: 'Withdraw an own pending request, or an own approved request that has not started yet.',
        summary: 'Cancel my leave request',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/HrReasonRequest')),
        tags: ['HR Self-Service'],
        parameters: [new OA\Parameter(ref: '#/components/parameters/HrRecordId')],
        responses: [
            new OA\Response(response: 200, description: 'Request cancelled', content: new OA\JsonContent(ref: '#/components/schemas/HrLeaveRequestResponse')),
            new OA\Response(ref: '#/components/responses/HrUnauthenticated', response: 401),
            new OA\Response(ref: '#/components/responses/HrForbidden', response: 403),
            new OA\Response(ref: '#/components/responses/HrNotFound', response: 404),
            new OA\Response(ref: '#/components/responses/HrConflict', response: 409),
            new OA\Response(ref: '#/components/responses/HrUnprocessable', response: 422),
        ]
    )]
    public function cancelLeave(ReasonRequest $request, string $id): JsonResponse
    {
        $employee = $this->ownEmployee($request);
        $leaveRequest = LeaveRequest::query()->where('employee_id', $employee->id)->findOrFail($id);

        return response()->json(['data' => new LeaveRequestResource($this->leave->cancelLeaveRequest($leaveRequest, (string) $request->validated('reason'), (string) $request->user()?->getAuthIdentifier()))]);
    }

    /**
     * The own training records and certifications.
     */
    #[OA\Get(
        path: '/api/v1/hr/me/training',
        operationId: 'hrSelfServiceTraining',
        description: 'Own training records and certifications with their expiry dates.',
        summary: 'My training and certifications',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['HR Self-Service'],
        responses: [
            new OA\Response(response: 200, description: 'Training and certifications', content: new OA\JsonContent(ref: '#/components/schemas/HrSelfServiceTrainingResponse')),
            new OA\Response(ref: '#/components/responses/HrUnauthenticated', response: 401),
            new OA\Response(ref: '#/components/responses/HrForbidden', response: 403),
        ]
    )]
    public function training(Request $request): JsonResponse
    {
        $employee = $this->ownEmployee($request);

        return response()->json(['data' => [
            'training_records' => TrainingRecord::query()->where('employee_id', $employee->id)->with('course:id,course_code,title,category,validity_months')->orderByDesc('assigned_date')->get()
                ->map(static fn (TrainingRecord $record): array => [
                    'id' => $record->id,
                    'course_code' => $record->course?->course_code,
                    'course_title' => $record->course?->title,
                    'category' => $record->course?->category,
                    'status' => $record->status,
                    'assigned_date' => $record->assigned_date?->format('Y-m-d'),
                    'scheduled_date' => $record->scheduled_date?->format('Y-m-d'),
                    'completed_date' => $record->completed_date?->format('Y-m-d'),
                ])->values(),
            'certifications' => Certification::query()->where('employee_id', $employee->id)->orderBy('expiry_date')->get()
                ->map(static fn (Certification $certification): array => [
                    'id' => $certification->id,
                    'code' => $certification->code,
                    'name' => $certification->name,
                    'issue_date' => $certification->issue_date?->format('Y-m-d'),
                    'expiry_date' => $certification->expiry_date?->format('Y-m-d'),
                    'status' => $certification->status,
                ])->values(),
        ]]);
    }

    /**
     * The own documents HR made visible.
     */
    #[OA\Get(
        path: '/api/v1/hr/me/documents',
        operationId: 'hrSelfServiceDocuments',
        description: 'Documents of the own personnel file that HR made visible to the employee.',
        summary: 'My documents',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['HR Self-Service'],
        responses: [
            new OA\Response(response: 200, description: 'Documents', content: new OA\JsonContent(ref: '#/components/schemas/HrEmployeeDocumentListResponse')),
            new OA\Response(ref: '#/components/responses/HrUnauthenticated', response: 401),
            new OA\Response(ref: '#/components/responses/HrForbidden', response: 403),
        ]
    )]
    public function documents(Request $request): JsonResponse
    {
        $employee = $this->ownEmployee($request);

        return response()->json(['data' => EmployeeDocumentResource::collection(
            EmployeeDocument::query()->where('employee_id', $employee->id)->where('visible_to_employee', true)->orderByDesc('created_at')->get()
        )]);
    }

    /**
     * Download an own visible document.
     */
    #[OA\Get(
        path: '/api/v1/hr/me/documents/{id}/download',
        operationId: 'hrSelfServiceDownloadDocument',
        description: 'Download a document of the own personnel file that HR made visible.',
        summary: 'Download my document',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['HR Self-Service'],
        parameters: [new OA\Parameter(ref: '#/components/parameters/HrRecordId')],
        responses: [
            new OA\Response(response: 200, description: 'The file', content: new OA\MediaType(mediaType: 'application/octet-stream', schema: new OA\Schema(type: 'string', format: 'binary'))),
            new OA\Response(ref: '#/components/responses/HrUnauthenticated', response: 401),
            new OA\Response(ref: '#/components/responses/HrForbidden', response: 403),
            new OA\Response(ref: '#/components/responses/HrNotFound', response: 404),
        ]
    )]
    public function downloadDocument(Request $request, string $id): Response
    {
        $employee = $this->ownEmployee($request);
        $document = EmployeeDocument::query()->where('employee_id', $employee->id)->where('visible_to_employee', true)->findOrFail($id);

        return EmployeeDocumentController::fileResponse($this->documents, $document, $request->boolean('inline'));
    }

    /**
     * Clock the authenticated user in or out (self-service, no HR module access required).
     * Art. 4 L. 300/1970 & GDPR: GPS is stored only when the employee's profile has consent on file.
     */
    #[OA\Post(
        path: '/api/v1/hr/me/clock',
        operationId: 'hrSelfServiceClock',
        description: 'Clocks the authenticated user in or out. GPS is stored only when the time profile has geolocation consent on file (Art. 4 L. 300/1970).',
        summary: 'Clock in or out',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['HR Self-Service'],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object', required: ['event_type'], properties: [new OA\Property(property: 'event_type', type: 'string', enum: ['In', 'Out', 'BreakStart', 'BreakEnd']), new OA\Property(property: 'source', type: 'string', enum: ['badge', 'terminal', 'web', 'mobile', 'spreadsheet', 'paper', 'manual'], nullable: true, description: 'Defaults to web'), new OA\Property(property: 'note', type: 'string', maxLength: 1000, nullable: true), new OA\Property(property: 'gps_lat', type: 'number', minimum: -90, maximum: 90, nullable: true), new OA\Property(property: 'gps_lng', type: 'number', minimum: -180, maximum: 180, nullable: true), new OA\Property(property: 'gps_accuracy_meters', type: 'number', minimum: 0, nullable: true)])),
        responses: [
            new OA\Response(response: 201, description: 'Clock event recorded', content: new OA\JsonContent(type: 'object', properties: [new OA\Property(property: 'data', ref: '#/components/schemas/HumanResourcesTimeClockEventResource')])),
            new OA\Response(ref: '#/components/responses/HrUnauthenticated', response: 401),
            new OA\Response(ref: '#/components/responses/HrForbidden', response: 403),
            new OA\Response(ref: '#/components/responses/HrUnprocessable', response: 422),
        ]
    )]
    public function clock(StoreTimeEventRequest $request): JsonResponse
    {
        $this->ownEmployee($request);

        $user = $request->user();
        $eventType = TimeEventType::from((string) $request->validated('event_type'));
        $source = $request->validated('source');
        $source = $source === null ? TimeRecordSource::Web : TimeRecordSource::from((string) $source);
        $note = $request->validated('note');

        $gps = null;
        if ($request->filled('gps_lat') && $request->filled('gps_lng')) {
            $gps = ['lat' => (float) $request->validated('gps_lat'), 'lng' => (float) $request->validated('gps_lng')];
        }

        $location = $request->validated('work_location') === null ? null : WorkLocation::from((string) $request->validated('work_location'));
        $event = $this->timeRecords->clock($user, $eventType, $source, $note, $gps, $location, $request->validated('work_location_note'));

        return response()->json(['data' => new TimeClockEventResource($event)], 201);
    }

    /**
     * The own punch history (read-only, CJEU C-55/18 self-service access).
     */
    #[OA\Get(
        path: '/api/v1/hr/me/time/events',
        operationId: 'hrSelfServiceTimeEvents',
        description: 'The own clock events, oldest first (read-only self-service access, CJEU C-55/18).',
        summary: 'My punch history',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['HR Self-Service'],
        parameters: [new OA\Parameter(name: 'from', in: 'query', required: false, description: 'First local day (inclusive)', schema: new OA\Schema(type: 'string', format: 'date')), new OA\Parameter(name: 'to', in: 'query', required: false, description: 'Last local day (inclusive)', schema: new OA\Schema(type: 'string', format: 'date')), new OA\Parameter(name: 'per_page', in: 'query', required: false, description: 'Page size (default 50)', schema: new OA\Schema(type: 'integer', default: 50)), new OA\Parameter(name: 'page', in: 'query', required: false, description: 'Page number', schema: new OA\Schema(type: 'integer'))],
        responses: [
            new OA\Response(response: 200, description: 'Paginated clock events', content: new OA\JsonContent(type: 'object', properties: [new OA\Property(property: 'success', type: 'boolean'), new OA\Property(property: 'message', type: 'string'), new OA\Property(property: 'data', type: 'array', items: new OA\Items(ref: '#/components/schemas/HumanResourcesTimeClockEventResource')), new OA\Property(property: 'meta', type: 'object')])),
            new OA\Response(ref: '#/components/responses/HrUnauthenticated', response: 401),
            new OA\Response(ref: '#/components/responses/HrForbidden', response: 403),
        ]
    )]
    public function timeEvents(Request $request): JsonResponse
    {
        $this->ownEmployee($request);

        $userId = (string) $request->user()->getAuthIdentifier();

        $events = TimeClockEvent::query()
            ->where('user_id', $userId)
            ->betweenLocalDays($request->input('from'), $request->input('to'))
            ->orderBy('occurred_at')
            ->paginate($request->integer('per_page', 50));

        return response()->json(TimeClockEventResource::collection($events)->response()->getData(true));
    }

    /**
     * The own GPS/privacy consent settings for the clock UI (Art. 4 L. 300/1970 gate).
     */
    #[OA\Get(
        path: '/api/v1/hr/me/clock-settings',
        operationId: 'hrSelfServiceClockSettings',
        description: 'GPS and privacy-notice consent state used by the clock UI (Art. 4 L. 300/1970 gate).',
        summary: 'My clock privacy settings',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['HR Self-Service'],
        responses: [
            new OA\Response(response: 200, description: 'Clock settings', content: new OA\JsonContent(type: 'object', properties: [new OA\Property(property: 'data', type: 'object', properties: [new OA\Property(property: 'geolocation_enabled', type: 'boolean'), new OA\Property(property: 'privacy_notice_acknowledged', type: 'boolean')])])),
            new OA\Response(ref: '#/components/responses/HrUnauthenticated', response: 401),
            new OA\Response(ref: '#/components/responses/HrForbidden', response: 403),
        ]
    )]
    public function clockSettings(Request $request): JsonResponse
    {
        $this->ownEmployee($request);

        $userId = (string) $request->user()->getAuthIdentifier();
        $profile = TimeRecordingProfile::query()->where('user_id', $userId)->first();

        return response()->json(['data' => [
            'geolocation_enabled' => (bool) $profile?->geolocation_enabled,
            'privacy_notice_acknowledged' => $profile?->privacy_notice_acknowledged_at !== null,
        ]]);
    }

    /**
     * The employee record linked to the user in the active company; 403 when there is none.
     */
    private function ownEmployee(Request $request): Employee
    {
        $userId = $request->user()?->getAuthIdentifier();
        $employee = $userId === null ? null : Employee::query()->where('user_id', $userId)->first();

        if ($employee === null) {
            throw new AccessDeniedHttpException('No employee record is linked to your user in this company.');
        }

        return $employee;
    }
}
