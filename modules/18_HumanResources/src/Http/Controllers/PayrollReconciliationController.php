<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Models\User;
use App\Support\Http\RequestedPerPage;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Modules\HumanResources\Http\Requests\ExportPayrollReconciliationRequest;
use Modules\HumanResources\Http\Requests\LockPayrollReconciliationRequest;
use Modules\HumanResources\Http\Requests\PayrollReconciliationRequest;
use Modules\HumanResources\Http\Resources\PayrollReconciliationLockResource;
use Modules\HumanResources\Http\Resources\PayrollReconciliationResource;
use Modules\HumanResources\Services\Reconciliation\PayrollReconciliationService;
use Modules\HumanResources\Services\Reconciliation\ReconciliationExporter;
use OpenApi\Attributes as OA;

/**
 * The monthly payroll reconciliation (quadratura): anomalies and payable hours of a month, the lock that closes it and the
 * exports of the locked month. Access follows the other HR time closing endpoints: module access `hr`.
 */
final class PayrollReconciliationController extends Controller
{
    public function __construct(
        private readonly PayrollReconciliationService $reconciliation,
        private readonly ReconciliationExporter $exporter,
    ) {}

    /**
     * Check a month.
     */
    #[OA\Get(
        path: '/api/v1/hr/payroll-reconciliation/{year}/{month}',
        operationId: 'getHrPayrollReconciliation',
        description: 'Anomalies per employee (missing clock-out, scheduled days without a record, leave still pending, overtime above limits, rest and weekly limit violations of ArG and D.Lgs. 66/2003, overlapping leave) and the payable-hours breakdown per employee and in total (ordinary, overtime by tier, night, Sunday/holiday, paid and unpaid leave, sick, accident, FTE target). Anomalies are paginated and can be filtered by severity, code and employee.',
        summary: 'Payroll reconciliation of a month',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['HR Time & Attendance'],
        parameters: [
            new OA\Parameter(name: 'year', in: 'path', required: true, schema: new OA\Schema(type: 'integer')),
            new OA\Parameter(name: 'month', in: 'path', required: true, schema: new OA\Schema(type: 'integer', minimum: 1, maximum: 12)),
            new OA\Parameter(name: 'severity', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['blocking', 'warning'])),
            new OA\Parameter(name: 'code', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
            new OA\Parameter(name: 'employee_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
            new OA\Parameter(name: 'page', in: 'query', required: false, schema: new OA\Schema(type: 'integer')),
            new OA\Parameter(name: 'per_page', in: 'query', required: false, schema: new OA\Schema(type: 'integer')),
        ],
        responses: [
            new OA\Response(response: 200, description: 'Reconciliation', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
            new OA\Response(ref: '#/components/responses/HrUnauthenticated', response: 401),
            new OA\Response(ref: '#/components/responses/HrForbidden', response: 403),
            new OA\Response(ref: '#/components/responses/HrUnprocessable', response: 422),
        ]
    )]
    public function show(PayrollReconciliationRequest $request): PayrollReconciliationResource
    {
        $report = $this->reconciliation->check($request->year(), $request->month());
        $page = $report->anomalyPage(
            $request->validated('severity'),
            $request->validated('code'),
            $request->validated('employee_id'),
            (int) $request->validated('page', 1),
            RequestedPerPage::resolve(25),
        );

        return new PayrollReconciliationResource($report, $page);
    }

    /**
     * Reconcile and lock a month.
     */
    #[OA\Post(
        path: '/api/v1/hr/payroll-reconciliation/{year}/{month}/lock',
        operationId: 'lockHrPayrollReconciliation',
        description: 'Locks the month with the time period closing and stores the reconciliation snapshot. Refused (422) while blocking anomalies exist, unless acknowledge_blocking_anomalies is true and override_reason states why; the reason is kept in the snapshot and in the time audit history. A month that is already locked answers 409.',
        summary: 'Lock a payroll month',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        requestBody: new OA\RequestBody(required: false, content: new OA\JsonContent(properties: [
            new OA\Property(property: 'acknowledge_blocking_anomalies', type: 'boolean'),
            new OA\Property(property: 'override_reason', type: 'string', maxLength: 1000),
            new OA\Property(property: 'transfer_to_payroll', type: 'boolean'),
        ])),
        tags: ['HR Time & Attendance'],
        parameters: [
            new OA\Parameter(name: 'year', in: 'path', required: true, schema: new OA\Schema(type: 'integer')),
            new OA\Parameter(name: 'month', in: 'path', required: true, schema: new OA\Schema(type: 'integer', minimum: 1, maximum: 12)),
        ],
        responses: [
            new OA\Response(response: 201, description: 'Month locked', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
            new OA\Response(ref: '#/components/responses/HrUnauthenticated', response: 401),
            new OA\Response(ref: '#/components/responses/HrForbidden', response: 403),
            new OA\Response(ref: '#/components/responses/HrConflict', response: 409),
            new OA\Response(ref: '#/components/responses/HrUnprocessable', response: 422),
        ]
    )]
    public function lock(LockPayrollReconciliationRequest $request): JsonResponse
    {
        /** @var User $actor */
        $actor = $request->user();

        $snapshot = $this->reconciliation->lock(
            $actor,
            $request->year(),
            $request->month(),
            $request->validated('override_reason'),
            (bool) $request->validated('acknowledge_blocking_anomalies', false),
            (bool) $request->validated('transfer_to_payroll', false),
        );

        return (new PayrollReconciliationLockResource($snapshot))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    /**
     * Export a locked month.
     */
    #[OA\Get(
        path: '/api/v1/hr/payroll-reconciliation/{year}/{month}/export',
        operationId: 'exportHrPayrollReconciliation',
        description: 'The file of a locked month, built from the reconciliation snapshot: lul_csv (Libro Unico del Lavoro extract), lul_json, lul_xml (schema LulAttendance.xsd) or swissdec_elm (ELM-ready salary declaration structure for the attendance period; not validated against the official schema and not Swissdec certified). The LUL formats include the employees of Italian jurisdiction and the Swissdec format those of Swiss jurisdiction, unless jurisdiction=CH|IT|all says otherwise. A month that is not locked answers 409.',
        summary: 'Export a locked payroll month',
        security: [['bearerAuth' => [], 'tenantHeader' => []]],
        tags: ['HR Time & Attendance'],
        parameters: [
            new OA\Parameter(name: 'year', in: 'path', required: true, schema: new OA\Schema(type: 'integer')),
            new OA\Parameter(name: 'month', in: 'path', required: true, schema: new OA\Schema(type: 'integer', minimum: 1, maximum: 12)),
            new OA\Parameter(name: 'format', in: 'query', required: true, schema: new OA\Schema(type: 'string', enum: ['lul_csv', 'lul_json', 'lul_xml', 'swissdec_elm'])),
            new OA\Parameter(name: 'jurisdiction', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['CH', 'IT', 'all'])),
        ],
        responses: [
            new OA\Response(response: 200, description: 'The export file'),
            new OA\Response(ref: '#/components/responses/HrUnauthenticated', response: 401),
            new OA\Response(ref: '#/components/responses/HrForbidden', response: 403),
            new OA\Response(ref: '#/components/responses/HrConflict', response: 409),
            new OA\Response(ref: '#/components/responses/HrUnprocessable', response: 422),
        ]
    )]
    public function export(ExportPayrollReconciliationRequest $request): Response
    {
        $snapshot = $this->reconciliation->lockedSnapshot($request->year(), $request->month());
        $file = $this->exporter->export($snapshot, (string) $request->validated('format'), $request->validated('jurisdiction'));

        return response($file['content'], 200, [
            'Content-Type' => $file['mime'],
            'Content-Disposition' => 'attachment; filename="'.$file['filename'].'"',
            'X-Swissdec-Certified' => 'false',
        ]);
    }
}
