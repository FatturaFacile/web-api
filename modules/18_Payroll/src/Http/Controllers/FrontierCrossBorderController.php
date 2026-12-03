<?php

declare(strict_types=1);

namespace Modules\Payroll\Http\Controllers;

use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response as HttpResponse;
use Illuminate\Support\Str;
use Modules\Payroll\Http\Requests\FrontierNoticeRequest;
use Modules\Payroll\Http\Requests\FrontierStatementRequest;
use Modules\Payroll\Http\Requests\FrontierYearRequest;
use Modules\Payroll\Http\Requests\SaveFrontierMunicipalityRequest;
use Modules\Payroll\Http\Requests\SaveFrontierProfileRequest;
use Modules\Payroll\Http\Requests\SaveFrontierWorkLogsRequest;
use Modules\Payroll\Http\Requests\SimulateArt165Request;
use Modules\Payroll\Http\Requests\ValidateTeleworkRequestRequest;
use Modules\Payroll\Http\Resources\FrontierMunicipalityResource;
use Modules\Payroll\Models\PayrollRun;
use Modules\Payroll\Models\Payslip;
use Modules\Payroll\Services\Frontier\FrontierProfileService;
use Modules\Payroll\Services\Frontier\FrontierTaxStatementService;
use Modules\Payroll\Services\Frontier\FrontierTeleworkService;
use Modules\Payroll\Services\Frontier\SalaryCertificateAndAttestationService;
use OpenApi\Attributes as OA;

/**
 * Cross-border (IT-CH) frontier workers: the fiscal profile and its eligibility check, the teleworking ledger and the 25 %
 * threshold, the payslip breakdown, the Art. 165 TUIR statement, and the salary certificate, attendance attestation and
 * municipal compensation documents.
 */
final class FrontierCrossBorderController extends PayrollController
{
    public function __construct(
        TenantContext $tenantContext,
        private readonly FrontierProfileService $profiles,
        private readonly FrontierTeleworkService $telework,
        private readonly FrontierTaxStatementService $statements,
        private readonly SalaryCertificateAndAttestationService $documents,
    ) {
        parent::__construct($tenantContext);
    }

    #[OA\Get(path: '/api/v1/employees/{employeeId}/frontier-profile', operationId: 'showFrontierProfile', description: 'Frontier fiscal profile of an employee with the automatic eligibility check: suggested and effective regime and the anomalies as codes.', summary: 'Frontier profile', security: [['bearerAuth' => []]], tags: ['Payroll'], parameters: [new OA\Parameter(ref: '#/components/parameters/PayrollEmployeeId')], responses: [
        new OA\Response(response: 200, description: 'Profile', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(ref: '#/components/responses/PayrollUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/PayrollForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/PayrollNotFound', response: 404),
    ])]
    public function showProfile(FrontierYearRequest $request, string $employeeId): JsonResponse
    {
        $this->authorize('viewAny', PayrollRun::class);

        return $this->ok($this->profiles->show($this->employee($employeeId), $request->year()));
    }

    #[OA\Put(path: '/api/v1/employees/{employeeId}/frontier-profile', operationId: 'saveFrontierProfile', description: 'Save the regime, the dates of the status, the municipality of residence in the 20 km zone, the daily return and the Swiss permit of a frontier worker.', summary: 'Save frontier profile', security: [['bearerAuth' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')), tags: ['Payroll'], parameters: [new OA\Parameter(ref: '#/components/parameters/PayrollEmployeeId')], responses: [
        new OA\Response(response: 200, description: 'Saved', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(ref: '#/components/responses/PayrollUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/PayrollForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/PayrollNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/PayrollUnprocessable', response: 422),
    ])]
    public function saveProfile(SaveFrontierProfileRequest $request, string $employeeId): JsonResponse
    {
        $this->authorize('create', PayrollRun::class);
        $data = $request->validated();
        $year = (int) ($data['year'] ?? now()->year);
        unset($data['year']);

        return $this->ok($this->profiles->update($this->employee($employeeId), $data, $year));
    }

    #[OA\Get(path: '/api/v1/frontier-workers/border-municipalities', operationId: 'listFrontierMunicipalities', description: 'Municipalities of the 20 km border zone: the generic list and the ones of the company.', summary: 'Border municipalities', security: [['bearerAuth' => []]], tags: ['Payroll'], responses: [
        new OA\Response(response: 200, description: 'Municipalities', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(ref: '#/components/responses/PayrollUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/PayrollForbidden', response: 403),
    ])]
    public function municipalities(FrontierYearRequest $request): JsonResponse
    {
        $this->authorize('viewAny', PayrollRun::class);

        return $this->ok(FrontierMunicipalityResource::collection($this->profiles->municipalities($request->validated('search')))->resolve());
    }

    #[OA\Post(path: '/api/v1/frontier-workers/border-municipalities', operationId: 'saveFrontierMunicipality', description: 'Add or update a municipality of the company in the border zone list.', summary: 'Save border municipality', security: [['bearerAuth' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')), tags: ['Payroll'], responses: [
        new OA\Response(response: 201, description: 'Saved', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(ref: '#/components/responses/PayrollUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/PayrollForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/PayrollUnprocessable', response: 422),
    ])]
    public function saveMunicipality(SaveFrontierMunicipalityRequest $request): JsonResponse
    {
        $this->authorize('create', PayrollRun::class);

        return $this->ok((new FrontierMunicipalityResource($this->profiles->saveMunicipality($request->validated())))->resolve(), 201);
    }

    #[OA\Get(path: '/api/v1/frontier-workers/telework-dashboard', operationId: 'frontierTeleworkDashboard', description: 'HR dashboard of the 25 % teleworking threshold: KPIs and, per frontier worker, remote days, remaining budget and level.', summary: 'Telework dashboard', security: [['bearerAuth' => []]], tags: ['Payroll'], responses: [
        new OA\Response(response: 200, description: 'Dashboard', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(ref: '#/components/responses/PayrollUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/PayrollForbidden', response: 403),
    ])]
    public function dashboard(FrontierYearRequest $request): JsonResponse
    {
        $this->authorize('viewAny', PayrollRun::class);

        return $this->ok($this->telework->dashboard($request->year()));
    }

    #[OA\Get(path: '/api/v1/frontier-workers/{employeeId}/telework-logs', operationId: 'listFrontierTeleworkLogs', description: 'Daily work locations of an employee in a year with the teleworking summary.', summary: 'Telework logs', security: [['bearerAuth' => []]], tags: ['Payroll'], parameters: [new OA\Parameter(ref: '#/components/parameters/PayrollEmployeeId')], responses: [
        new OA\Response(response: 200, description: 'Logs', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(ref: '#/components/responses/PayrollUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/PayrollForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/PayrollNotFound', response: 404),
    ])]
    public function logs(FrontierYearRequest $request, string $employeeId): JsonResponse
    {
        $this->authorize('viewAny', PayrollRun::class);

        return $this->ok($this->telework->logs($this->employee($employeeId), $request->year()));
    }

    #[OA\Put(path: '/api/v1/frontier-workers/{employeeId}/telework-logs', operationId: 'saveFrontierTeleworkLogs', description: 'Record the work location of one or more days; HR and the employee are alerted when the level rises.', summary: 'Save telework logs', security: [['bearerAuth' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')), tags: ['Payroll'], parameters: [new OA\Parameter(ref: '#/components/parameters/PayrollEmployeeId')], responses: [
        new OA\Response(response: 200, description: 'Saved', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(ref: '#/components/responses/PayrollUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/PayrollForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/PayrollNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/PayrollUnprocessable', response: 422),
    ])]
    public function saveLogs(SaveFrontierWorkLogsRequest $request, string $employeeId): JsonResponse
    {
        $this->authorize('create', PayrollRun::class);

        /** @var list<array{work_date: string, location: string, day_fraction?: float|string|null, note?: string|null}> $logs */
        $logs = $request->validated('logs');

        return $this->ok($this->telework->saveLogs($this->employee($employeeId), (int) $request->validated('year'), $logs, $this->actor($request)));
    }

    #[OA\Post(path: '/api/v1/frontier-workers/{employeeId}/telework-logs/import-attendance', operationId: 'importFrontierAttendance', description: 'Turn the clock-in records of the year without a logged location into days in the Swiss office.', summary: 'Import attendance', security: [['bearerAuth' => []]], tags: ['Payroll'], parameters: [new OA\Parameter(ref: '#/components/parameters/PayrollEmployeeId')], responses: [
        new OA\Response(response: 200, description: 'Imported', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(ref: '#/components/responses/PayrollUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/PayrollForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/PayrollNotFound', response: 404),
    ])]
    public function importAttendance(FrontierYearRequest $request, string $employeeId): JsonResponse
    {
        $this->authorize('create', PayrollRun::class);

        return $this->ok($this->telework->importAttendance($this->employee($employeeId), $request->year(), $this->actor($request)));
    }

    #[OA\Post(path: '/api/v1/frontier-workers/{employeeId}/telework-requests/validate', operationId: 'validateFrontierTeleworkRequest', description: 'Pre-approval check: the projected annual teleworking ratio if the requested days are granted.', summary: 'Validate telework request', security: [['bearerAuth' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')), tags: ['Payroll'], parameters: [new OA\Parameter(ref: '#/components/parameters/PayrollEmployeeId')], responses: [
        new OA\Response(response: 200, description: 'Outcome', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(ref: '#/components/responses/PayrollUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/PayrollForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/PayrollNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/PayrollUnprocessable', response: 422),
    ])]
    public function validateRequest(ValidateTeleworkRequestRequest $request, string $employeeId): JsonResponse
    {
        $this->authorize('viewAny', PayrollRun::class);

        return $this->ok($this->telework->validateRequest(
            $this->employee($employeeId),
            (string) $request->validated('start_date'),
            (string) $request->validated('end_date'),
            (bool) $request->validated('include_weekends', false),
        ));
    }

    #[OA\Post(path: '/api/v1/frontier-workers/{employeeId}/telework-notices', operationId: 'sendFrontierTeleworkNotice', description: 'HR notice: tells HR and the employee the teleworking level of the year.', summary: 'Send telework notice', security: [['bearerAuth' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')), tags: ['Payroll'], parameters: [new OA\Parameter(ref: '#/components/parameters/PayrollEmployeeId')], responses: [
        new OA\Response(response: 202, description: 'Sent', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(ref: '#/components/responses/PayrollUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/PayrollForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/PayrollNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/PayrollUnprocessable', response: 422),
    ])]
    public function sendNotice(FrontierNoticeRequest $request, string $employeeId): JsonResponse
    {
        $this->authorize('create', PayrollRun::class);

        return $this->ok($this->telework->sendNotice($this->employee($employeeId), (int) $request->validated('year'), $request->validated('message')), 202);
    }

    #[OA\Get(path: '/api/v1/frontier-workers/{employeeId}/payslips/{payslipId}/cross-border-breakdown', operationId: 'frontierPayslipBreakdown', description: 'Swiss gross, social deductions, theoretical 100 % withholding tax against the one withheld, net pay and the euro conversion of a payslip.', summary: 'Cross-border payslip breakdown', security: [['bearerAuth' => []]], tags: ['Payroll'], parameters: [new OA\Parameter(ref: '#/components/parameters/PayrollEmployeeId'), new OA\Parameter(name: 'payslipId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [
        new OA\Response(response: 200, description: 'Breakdown', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(ref: '#/components/responses/PayrollUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/PayrollForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/PayrollNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/PayrollUnprocessable', response: 422),
    ])]
    public function payslipBreakdown(FrontierStatementRequest $request, string $employeeId, string $payslipId): JsonResponse
    {
        $this->authorize('viewAny', PayrollRun::class);
        $employee = $this->employee($employeeId);
        $payslip = Payslip::query()->where('employee_id', $employee->id)->findOrFail($payslipId);

        return $this->ok($this->statements->payslipBreakdown($employee, $payslip, $request->exchangeRate()));
    }

    #[OA\Get(path: '/api/v1/frontier-workers/{employeeId}/tax-statement-art165', operationId: 'showFrontierArt165Statement', description: 'Annual Art. 165 TUIR statement of a new frontier worker from the closed runs: income, franchigia, IRPEF, Swiss tax paid and the foreign tax credit.', summary: 'Art. 165 statement', security: [['bearerAuth' => []]], tags: ['Payroll'], parameters: [new OA\Parameter(ref: '#/components/parameters/PayrollEmployeeId')], responses: [
        new OA\Response(response: 200, description: 'Statement', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(ref: '#/components/responses/PayrollUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/PayrollForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/PayrollNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/PayrollUnprocessable', response: 422),
    ])]
    public function statement(FrontierStatementRequest $request, string $employeeId): JsonResponse
    {
        $this->authorize('viewAny', PayrollRun::class);

        return $this->ok($this->statements->statement($this->employee($employeeId), $request->year(), $request->exchangeRate(), $request->otherIncome()));
    }

    #[OA\Post(path: '/api/v1/frontier-workers/{employeeId}/tax-statement-art165', operationId: 'freezeFrontierArt165Statement', description: 'Freeze the Art. 165 TUIR statement of the year with the exchange rate it was calculated with.', summary: 'Freeze Art. 165 statement', security: [['bearerAuth' => []]], requestBody: new OA\RequestBody(required: false, content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')), tags: ['Payroll'], parameters: [new OA\Parameter(ref: '#/components/parameters/PayrollEmployeeId')], responses: [
        new OA\Response(response: 201, description: 'Frozen', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(ref: '#/components/responses/PayrollUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/PayrollForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/PayrollNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/PayrollUnprocessable', response: 422),
    ])]
    public function freezeStatement(FrontierStatementRequest $request, string $employeeId): JsonResponse
    {
        $this->authorize('create', PayrollRun::class);

        return $this->ok($this->statements->freeze($this->employee($employeeId), $request->year(), $request->exchangeRate(), $request->otherIncome(), $this->actor($request)), 201);
    }

    #[OA\Get(path: '/api/v1/frontier-workers/{employeeId}/tax-statement-art165/pdf', operationId: 'downloadFrontierArt165Statement', description: 'PDF of the Art. 165 TUIR statement in the language of the user.', summary: 'Art. 165 statement PDF', security: [['bearerAuth' => []]], tags: ['Payroll'], parameters: [new OA\Parameter(ref: '#/components/parameters/PayrollEmployeeId')], responses: [
        new OA\Response(response: 200, description: 'PDF file', content: new OA\MediaType(mediaType: 'application/pdf', schema: new OA\Schema(type: 'string'))),
        new OA\Response(ref: '#/components/responses/PayrollUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/PayrollForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/PayrollNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/PayrollUnprocessable', response: 422),
    ])]
    public function statementPdf(FrontierStatementRequest $request, string $employeeId): HttpResponse
    {
        $this->authorize('export', PayrollRun::class);
        $year = $request->year();

        return $this->pdfResponse($this->documents->statementPdf($this->employee($employeeId), $year, $request->exchangeRate(), $request->otherIncome(), app()->getLocale()), "Art165_{$year}.pdf");
    }

    #[OA\Post(path: '/api/v1/frontier-workers/tax-simulations/art165', operationId: 'simulateFrontierArt165', description: 'Simulation of the Art. 165 TUIR credit from the figures given; nothing is read or saved.', summary: 'Simulate Art. 165 credit', security: [['bearerAuth' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')), tags: ['Payroll'], responses: [
        new OA\Response(response: 200, description: 'Simulation', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(ref: '#/components/responses/PayrollUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/PayrollForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/PayrollUnprocessable', response: 422),
    ])]
    public function simulate(SimulateArt165Request $request): JsonResponse
    {
        $this->authorize('simulate', PayrollRun::class);

        return $this->ok($this->statements->simulate(
            (int) $request->validated('year'),
            $request->amount('gross_income_chf'),
            $request->amount('social_contributions_chf'),
            $request->amount('swiss_tax_paid_chf'),
            $request->amount('exchange_rate', 6),
            $request->amount('other_income_eur'),
        ));
    }

    #[OA\Get(path: '/api/v1/frontier-workers/{employeeId}/salary-certificate', operationId: 'showFrontierSalaryCertificate', description: 'Data of the Swiss salary certificate with the box 15 annotations on the frontier regime, the teleworking days in Italy and the municipality of residence.', summary: 'Frontier salary certificate', security: [['bearerAuth' => []]], tags: ['Payroll'], parameters: [new OA\Parameter(ref: '#/components/parameters/PayrollEmployeeId')], responses: [
        new OA\Response(response: 200, description: 'Certificate data', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(ref: '#/components/responses/PayrollUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/PayrollForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/PayrollNotFound', response: 404),
    ])]
    public function certificate(FrontierYearRequest $request, string $employeeId): JsonResponse
    {
        $this->authorize('viewAny', PayrollRun::class);

        return $this->ok($this->documents->certificate($this->employee($employeeId), $request->year()));
    }

    #[OA\Get(path: '/api/v1/frontier-workers/{employeeId}/salary-certificate/pdf', operationId: 'downloadFrontierSalaryCertificate', description: 'PDF of the salary certificate with the box 15 annotations, in the language of the user.', summary: 'Frontier salary certificate PDF', security: [['bearerAuth' => []]], tags: ['Payroll'], parameters: [new OA\Parameter(ref: '#/components/parameters/PayrollEmployeeId')], responses: [
        new OA\Response(response: 200, description: 'PDF file', content: new OA\MediaType(mediaType: 'application/pdf', schema: new OA\Schema(type: 'string'))),
        new OA\Response(ref: '#/components/responses/PayrollUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/PayrollForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/PayrollNotFound', response: 404),
    ])]
    public function certificatePdf(FrontierYearRequest $request, string $employeeId): HttpResponse
    {
        $this->authorize('export', PayrollRun::class);
        $year = $request->year();

        return $this->pdfResponse($this->documents->certificatePdf($this->employee($employeeId), $year, app()->getLocale()), "Certificato_salario_{$year}.pdf");
    }

    #[OA\Get(path: '/api/v1/frontier-workers/{employeeId}/attendance-attestation', operationId: 'showFrontierAttendanceAttestation', description: 'Days in Switzerland, remote days in Italy and compliance with the daily return of a worker in a year.', summary: 'Attendance attestation', security: [['bearerAuth' => []]], tags: ['Payroll'], parameters: [new OA\Parameter(ref: '#/components/parameters/PayrollEmployeeId')], responses: [
        new OA\Response(response: 200, description: 'Attestation data', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(ref: '#/components/responses/PayrollUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/PayrollForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/PayrollNotFound', response: 404),
    ])]
    public function attestation(FrontierYearRequest $request, string $employeeId): JsonResponse
    {
        $this->authorize('viewAny', PayrollRun::class);

        return $this->ok($this->documents->attestation($this->employee($employeeId), $request->year()));
    }

    #[OA\Get(path: '/api/v1/frontier-workers/{employeeId}/attendance-attestation/pdf', operationId: 'downloadFrontierAttendanceAttestation', description: 'PDF of the attendance and border return attestation, in the language of the user.', summary: 'Attendance attestation PDF', security: [['bearerAuth' => []]], tags: ['Payroll'], parameters: [new OA\Parameter(ref: '#/components/parameters/PayrollEmployeeId')], responses: [
        new OA\Response(response: 200, description: 'PDF file', content: new OA\MediaType(mediaType: 'application/pdf', schema: new OA\Schema(type: 'string'))),
        new OA\Response(ref: '#/components/responses/PayrollUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/PayrollForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/PayrollNotFound', response: 404),
    ])]
    public function attestationPdf(FrontierYearRequest $request, string $employeeId): HttpResponse
    {
        $this->authorize('export', PayrollRun::class);
        $year = $request->year();

        return $this->pdfResponse($this->documents->attestationPdf($this->employee($employeeId), $year, app()->getLocale()), "Attestazione_presenza_{$year}.pdf");
    }

    #[OA\Get(path: '/api/v1/frontier-workers/municipal-compensation', operationId: 'frontierMunicipalCompensation', description: 'Data of the cantonal financial compensation: workers, days worked in Switzerland, gross pay and withholding tax by municipality of residence.', summary: 'Municipal compensation', security: [['bearerAuth' => []]], tags: ['Payroll'], responses: [
        new OA\Response(response: 200, description: 'Compensation data', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(ref: '#/components/responses/PayrollUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/PayrollForbidden', response: 403),
    ])]
    public function municipalCompensation(FrontierYearRequest $request): JsonResponse
    {
        $this->authorize('viewAny', PayrollRun::class);

        return $this->ok($this->documents->municipalCompensation($request->year(), (string) ($request->validated('regime') ?? 'old')));
    }

    #[OA\Get(path: '/api/v1/frontier-workers/municipal-compensation-export', operationId: 'exportFrontierMunicipalCompensation', description: 'CSV of the cantonal financial compensation data by municipality. The layout belongs to this application and is not an official file.', summary: 'Export municipal compensation', security: [['bearerAuth' => []]], tags: ['Payroll'], responses: [
        new OA\Response(response: 200, description: 'CSV file', content: new OA\MediaType(mediaType: 'text/csv', schema: new OA\Schema(type: 'string'))),
        new OA\Response(ref: '#/components/responses/PayrollUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/PayrollForbidden', response: 403),
    ])]
    public function municipalCompensationExport(FrontierYearRequest $request): HttpResponse
    {
        $this->authorize('export', PayrollRun::class);
        $file = $this->documents->municipalCompensationFile($request->year(), (string) ($request->validated('regime') ?? 'old'), app()->getLocale());

        return response($file->content, 200, [
            'Content-Type' => 'text/csv; charset=UTF-8',
            'Content-Disposition' => 'attachment; filename="'.Str::ascii($file->fileName).'"',
            'X-Filing-Summary' => rawurlencode($file->summary),
        ]);
    }

    /**
     * @param  array<string, mixed>|list<array<string, mixed>>  $data
     */
    private function ok(array $data, int $status = 200): JsonResponse
    {
        return response()->json(['success' => true, 'message' => '', 'data' => $data], $status);
    }
}
