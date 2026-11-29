<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\Facades\Storage;
use Modules\StatisticalSurveys\Application\Handlers\RunHandler;
use Modules\StatisticalSurveys\Application\Queries\RunQueries;
use Modules\StatisticalSurveys\Http\Controllers\Concerns\InteractsWithSurveys;
use Modules\StatisticalSurveys\Http\Requests\OverrideFieldRequest;
use Modules\StatisticalSurveys\Http\Requests\SubmitReceiptRequest;
use Modules\StatisticalSurveys\Http\Resources\FieldResource;
use Modules\StatisticalSurveys\Http\Resources\RunResource;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * Declaration runs: the simulated questionnaire with the plausibility report, the analytical drill-down of a figure, the audited manual override, the
 * official file download and the submission receipt.
 */
final class RunController extends Controller
{
    use ApiResponse;
    use InteractsWithSurveys;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/statistical-surveys/runs/{runId}', operationId: 'statSurveyRunsShow', summary: 'Questionnaire by section with computed, official and overridden values and the plausibility report', security: self::SECURITY, tags: ['Statistical surveys'], responses: [new OA\Response(response: 200, description: 'Declaration run')])]
    public function show(string $runId, RunQueries $queries): JsonResponse
    {
        $run = $queries->run($runId);
        Gate::authorize('view', $run);

        return $this->successResponse(new RunResource($run), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/statistical-surveys/runs/{runId}/fields/{fieldId}/drilldown', operationId: 'statSurveyRunsFieldDrilldown', summary: 'Paginated source records (journal lines, payslips, assets, invoices, orders, vacancies, stays) behind a figure', security: self::SECURITY, tags: ['Statistical surveys'], responses: [new OA\Response(response: 200, description: 'Drill-down page')])]
    public function drilldown(string $runId, string $fieldId, RunQueries $queries, RunHandler $handler): JsonResponse
    {
        $run = $queries->run($runId);
        Gate::authorize('view', $run);
        $field = $handler->findField($run, $fieldId);
        $page = max(1, (int) request()->query('page', 1));
        $perPage = $this->perPage(25);
        $result = $queries->drilldown($run, $field, $page, $perPage);
        $total = $result['page']->total;

        return $this->successResponse([
            'field' => new FieldResource($field, $run->obligation->authority, $run->obligation->survey_code),
            'lineage_kind' => $result['lineage_kind'],
            'lineage_summary' => $result['lineage_summary'],
            'formula_key' => $result['formula_key'],
            'columns' => $result['page']->columns,
            'rows' => $result['page']->rows,
        ], $this->message('loaded'), 200, [
            'current_page' => $page, 'per_page' => $perPage, 'total' => $total, 'last_page' => max(1, (int) ceil($total / $perPage)),
        ]);
    }

    #[OA\Patch(path: '/api/v1/statistical-surveys/runs/{runId}/fields/{fieldId}', operationId: 'statSurveyRunsFieldOverride', summary: 'Audited manual override of a figure (reason mandatory); totals and plausibility checks are recalculated', security: self::SECURITY, tags: ['Statistical surveys'], responses: [new OA\Response(response: 200, description: 'Declaration run')])]
    public function override(OverrideFieldRequest $request, string $runId, string $fieldId, RunHandler $handler, RunQueries $queries): JsonResponse
    {
        Gate::authorize('update', $handler->findRun($runId));
        $value = $request->validated('manual_override_value');
        $handler->overrideField($runId, $fieldId, $value === null ? null : (float) $value, $request->validated('override_reason'), $this->userId());

        return $this->successResponse(new RunResource($queries->run($runId)), $this->message($value === null ? 'override_cleared' : 'field_overridden'));
    }

    #[OA\Get(path: '/api/v1/statistical-surveys/runs/{runId}/export', operationId: 'statSurveyRunsExport', summary: 'Download the official XML, CSV or XLSX file (blocked while an ERROR check fails)', security: self::SECURITY, tags: ['Statistical surveys'], responses: [new OA\Response(response: 200, description: 'Official file')])]
    public function export(string $runId, RunHandler $handler): StreamedResponse
    {
        Gate::authorize('update', $handler->findRun($runId));
        $file = $handler->export($runId);

        return Storage::disk($file['disk'])->download($file['path'], $file['name'], ['Content-Type' => $file['mime']]);
    }

    #[OA\Post(path: '/api/v1/statistical-surveys/runs/{runId}/submit-receipt', operationId: 'statSurveyRunsSubmitReceipt', summary: 'Record the submission and the official protocol receipt of UST/BFS eSurvey or ISTAT', security: self::SECURITY, tags: ['Statistical surveys'], responses: [new OA\Response(response: 200, description: 'Declaration run')])]
    public function submitReceipt(SubmitReceiptRequest $request, string $runId, RunHandler $handler, RunQueries $queries): JsonResponse
    {
        Gate::authorize('update', $handler->findRun($runId));
        $handler->submitReceipt($runId, [
            'protocol_receipt_number' => (string) $request->validated('protocol_receipt_number'),
            'submitted_at' => $request->validated('submitted_at'),
            'acknowledged' => $request->boolean('acknowledged', true),
        ], $request->file('receipt_file'));

        return $this->successResponse(new RunResource($queries->run($runId)), $this->message('receipt_saved'));
    }
}
