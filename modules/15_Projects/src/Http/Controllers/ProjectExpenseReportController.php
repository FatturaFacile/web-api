<?php

declare(strict_types=1);

namespace Modules\Projects\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\Facades\Storage;
use Modules\Projects\Commands\ApproveExpenseReportCommand;
use Modules\Projects\Commands\RejectExpenseReportCommand;
use Modules\Projects\Commands\SubmitExpenseReportCommand;
use Modules\Projects\Commands\UploadExpenseReceiptCommand;
use Modules\Projects\Commands\UpsertExpenseReportCommand;
use Modules\Projects\Http\Controllers\Concerns\PaginatesProjectRecords;
use Modules\Projects\Http\Requests\RejectionRequest;
use Modules\Projects\Http\Requests\UploadExpenseReceiptRequest;
use Modules\Projects\Http\Requests\UpsertExpenseReportRequest;
use Modules\Projects\Http\Resources\ProjectExpenseItemResource;
use Modules\Projects\Http\Resources\ProjectExpenseReportResource;
use Modules\Projects\Models\ProjectExpenseItem;
use Modules\Projects\Models\ProjectExpenseReport;
use Modules\Projects\Policies\ProjectPolicy;
use Modules\Projects\Services\Timesheets\ProjectExpenseReportService;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * Project expense reports (Mod 080): lines with receipts, submission and the approval by a manager.
 */
final class ProjectExpenseReportController extends Controller
{
    use PaginatesProjectRecords;

    public function __construct(private readonly ProjectExpenseReportService $reports, private readonly ProjectPolicy $projects) {}

    /**
     * Expense reports: the caller's own, or (managers) all of them.
     */
    #[OA\Get(path: '/api/v1/projects/expenses/reports', operationId: 'projectsExpenseReportsList', summary: 'List project expense reports', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        parameters: [
            new OA\Parameter(name: 'status', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['Draft', 'Submitted', 'Approved', 'Rejected', 'Paid'])),
            new OA\Parameter(name: 'mine', in: 'query', required: false, schema: new OA\Schema(type: 'boolean')),
            new OA\Parameter(ref: '#/components/parameters/ProjectsPerPage'),
            new OA\Parameter(ref: '#/components/parameters/ProjectsPage'),
        ],
        responses: [new OA\Response(response: 200, description: 'Expense reports')])]
    public function index(Request $request): JsonResponse
    {
        $user = $request->user();
        $mine = $request->boolean('mine') || ! $this->projects->isManager($user);

        $page = ProjectExpenseReport::query()
            ->with(['items', 'employee'])
            ->when($mine, fn ($query) => $query->where('employee_id', $user->id))
            ->when($request->query('status'), fn ($query, $status) => $query->where('status', $status))
            ->orderByDesc('period_end')
            ->paginate($this->perPage($request));

        return $this->paginated($page, ProjectExpenseReportResource::class);
    }

    #[OA\Post(path: '/api/v1/projects/expenses/reports', operationId: 'projectsExpenseReportsCreate', summary: 'Create a project expense report', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/ProjectsUpsertExpenseReportRequest')),
        responses: [new OA\Response(response: 201, description: 'Expense report created'), new OA\Response(response: 422, description: 'Validation error')])]
    public function store(UpsertExpenseReportRequest $request): JsonResponse
    {
        $report = $this->reports->upsert($this->command($request, null));

        return response()->json(['message' => 'Expense report saved', 'data' => new ProjectExpenseReportResource($this->loaded($report))], 201);
    }

    #[OA\Get(path: '/api/v1/projects/expenses/reports/{reportId}', operationId: 'projectsExpenseReportsShow', summary: 'Show a project expense report', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        parameters: [new OA\Parameter(name: 'reportId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'Expense report'), new OA\Response(response: 403, description: 'Not allowed'), new OA\Response(response: 404, description: 'Not found')])]
    public function show(string $reportId): JsonResponse
    {
        $report = ProjectExpenseReport::query()->findOrFail($reportId);
        Gate::authorize('view', $report);

        return response()->json(['data' => new ProjectExpenseReportResource($this->loaded($report))]);
    }

    #[OA\Put(path: '/api/v1/projects/expenses/reports/{reportId}', operationId: 'projectsExpenseReportsUpdate', summary: 'Update a project expense report', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        parameters: [new OA\Parameter(name: 'reportId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/ProjectsUpsertExpenseReportRequest')),
        responses: [new OA\Response(response: 200, description: 'Expense report updated'), new OA\Response(response: 403, description: 'Not allowed'), new OA\Response(response: 409, description: 'The report can no longer change')])]
    public function update(string $reportId, UpsertExpenseReportRequest $request): JsonResponse
    {
        $report = ProjectExpenseReport::query()->findOrFail($reportId);
        Gate::authorize('update', $report);

        return response()->json(['data' => new ProjectExpenseReportResource($this->loaded($this->reports->upsert($this->command($request, (string) $report->id))))]);
    }

    #[OA\Delete(path: '/api/v1/projects/expenses/reports/{reportId}', operationId: 'projectsExpenseReportsDelete', summary: 'Delete a draft project expense report', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        parameters: [new OA\Parameter(name: 'reportId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'Expense report deleted'), new OA\Response(response: 403, description: 'Not allowed'), new OA\Response(response: 409, description: 'Only drafts can be deleted')])]
    public function destroy(string $reportId): JsonResponse
    {
        $report = ProjectExpenseReport::query()->findOrFail($reportId);
        Gate::authorize('delete', $report);
        $this->reports->delete($report);

        return response()->json(['message' => 'Expense report deleted']);
    }

    #[OA\Post(path: '/api/v1/projects/expenses/reports/{reportId}/items/{itemId}/receipt', operationId: 'projectsExpenseReceiptUpload', summary: 'Upload the receipt of an expense line', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        parameters: [
            new OA\Parameter(name: 'reportId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
            new OA\Parameter(name: 'itemId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
        ],
        requestBody: new OA\RequestBody(required: true, content: new OA\MediaType(mediaType: 'multipart/form-data', schema: new OA\Schema(ref: '#/components/schemas/ProjectsUploadExpenseReceiptRequest'))),
        responses: [new OA\Response(response: 200, description: 'Expense line with the receipt'), new OA\Response(response: 403, description: 'Not allowed'), new OA\Response(response: 409, description: 'The report can no longer change')])]
    public function uploadReceipt(string $reportId, string $itemId, UploadExpenseReceiptRequest $request): JsonResponse
    {
        $report = ProjectExpenseReport::query()->findOrFail($reportId);
        Gate::authorize('update', $report);

        $item = $this->reports->uploadReceipt(new UploadExpenseReceiptCommand((string) $report->id, $itemId, $request->file('receipt'), (string) $request->user()?->getKey()));

        return response()->json(['data' => new ProjectExpenseItemResource($item)]);
    }

    #[OA\Get(path: '/api/v1/projects/expenses/reports/{reportId}/items/{itemId}/receipt', operationId: 'projectsExpenseReceiptDownload', summary: 'Download the receipt of an expense line', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        parameters: [
            new OA\Parameter(name: 'reportId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
            new OA\Parameter(name: 'itemId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
        ],
        responses: [new OA\Response(response: 200, description: 'The receipt file'), new OA\Response(response: 404, description: 'No receipt')])]
    public function downloadReceipt(string $reportId, string $itemId): StreamedResponse
    {
        $report = ProjectExpenseReport::query()->findOrFail($reportId);
        Gate::authorize('view', $report);
        $item = ProjectExpenseItem::query()->where('expense_report_id', $report->id)->whereKey($itemId)->firstOrFail();
        $receipt = $this->reports->receiptOf($item);

        abort_if($receipt === null, 404);

        return Storage::disk($receipt['disk'])->response($receipt['path'], $receipt['name']);
    }

    #[OA\Post(path: '/api/v1/projects/expenses/reports/{reportId}/submit', operationId: 'projectsExpenseReportsSubmit', summary: 'Submit a project expense report', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        parameters: [new OA\Parameter(name: 'reportId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'Expense report submitted'), new OA\Response(response: 403, description: 'Not allowed'), new OA\Response(response: 409, description: 'The report can no longer change'), new OA\Response(response: 422, description: 'No lines')])]
    public function submit(string $reportId, Request $request): JsonResponse
    {
        $report = ProjectExpenseReport::query()->findOrFail($reportId);
        Gate::authorize('update', $report);

        return response()->json(['data' => new ProjectExpenseReportResource($this->loaded($this->reports->submit(new SubmitExpenseReportCommand((string) $report->id, (string) $request->user()?->getKey()))))]);
    }

    #[OA\Post(path: '/api/v1/projects/expenses/reports/{reportId}/approve', operationId: 'projectsExpenseReportsApprove', summary: 'Approve a project expense report', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        parameters: [new OA\Parameter(name: 'reportId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'Expense report approved'), new OA\Response(response: 403, description: 'Not allowed'), new OA\Response(response: 409, description: 'The report is not submitted')])]
    public function approve(string $reportId, Request $request): JsonResponse
    {
        $report = ProjectExpenseReport::query()->findOrFail($reportId);
        Gate::authorize('approve', $report);

        return response()->json(['data' => new ProjectExpenseReportResource($this->loaded($this->reports->approve(new ApproveExpenseReportCommand((string) $report->id, (string) $request->user()?->getKey()))))]);
    }

    #[OA\Post(path: '/api/v1/projects/expenses/reports/{reportId}/reject', operationId: 'projectsExpenseReportsReject', summary: 'Reject a project expense report', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        parameters: [new OA\Parameter(name: 'reportId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(ref: '#/components/schemas/ProjectsRejectionRequest')),
        responses: [new OA\Response(response: 200, description: 'Expense report rejected'), new OA\Response(response: 403, description: 'Not allowed'), new OA\Response(response: 409, description: 'The report is not submitted')])]
    public function reject(string $reportId, RejectionRequest $request): JsonResponse
    {
        $report = ProjectExpenseReport::query()->findOrFail($reportId);
        Gate::authorize('reject', $report);

        return response()->json(['data' => new ProjectExpenseReportResource($this->loaded($this->reports->reject(new RejectExpenseReportCommand((string) $report->id, (string) $request->validated('reason'), (string) $request->user()?->getKey()))))]);
    }

    #[OA\Post(path: '/api/v1/projects/expenses/reports/{reportId}/mark-paid', operationId: 'projectsExpenseReportsMarkPaid', summary: 'Record the payment of a project expense report', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Projects'],
        parameters: [new OA\Parameter(name: 'reportId', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [new OA\Response(response: 200, description: 'Expense report paid'), new OA\Response(response: 403, description: 'Not allowed'), new OA\Response(response: 409, description: 'The report is not approved')])]
    public function markPaid(string $reportId): JsonResponse
    {
        $report = ProjectExpenseReport::query()->findOrFail($reportId);
        Gate::authorize('markPaid', $report);

        return response()->json(['data' => new ProjectExpenseReportResource($this->loaded($this->reports->markPaid($report)))]);
    }

    private function command(UpsertExpenseReportRequest $request, ?string $reportId): UpsertExpenseReportCommand
    {
        $data = $request->validated();
        $me = (string) $request->user()?->getKey();

        return new UpsertExpenseReportCommand($me, $reportId, $data['title'], $data['period_start'], $data['period_end'], $data['currency'], $data['items'], $me);
    }

    private function loaded(ProjectExpenseReport $report): ProjectExpenseReport
    {
        return $report->load(['items', 'employee']);
    }
}
