<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Gate;
use Modules\GroupConsolidation\Application\Commands\PostManualConsolidationJournalCommand;
use Modules\GroupConsolidation\Application\Commands\RecordGoodwillImpairmentCommand;
use Modules\GroupConsolidation\Application\Handlers\PostManualConsolidationJournalHandler;
use Modules\GroupConsolidation\Application\Handlers\RecordGoodwillImpairmentHandler;
use Modules\GroupConsolidation\Application\Queries\ConsolidationQueries;
use Modules\GroupConsolidation\Application\Queries\MatrixQueries;
use Modules\GroupConsolidation\Application\Services\ExportService;
use Modules\GroupConsolidation\Application\Services\PerimeterGuard;
use Modules\GroupConsolidation\Application\Services\StoredState;
use Modules\GroupConsolidation\Http\Controllers\Concerns\InteractsWithGroupConsolidation;
use Modules\GroupConsolidation\Http\Requests\MatrixCellRequest;
use Modules\GroupConsolidation\Http\Requests\PostJournalRequest;
use Modules\GroupConsolidation\Http\Requests\RecordImpairmentRequest;
use Modules\GroupConsolidation\Http\Resources\JournalResource;
use Modules\GroupConsolidation\Models\ConsEliminationJournal;
use OpenApi\Attributes as OA;

/**
 * Results of the consolidation: translation worksheets, journals, reconciliation, goodwill, the consolidation matrix with its audit trail, the financial
 * statements and the Excel / XBRL exports.
 */
final class ReportController extends Controller
{
    use ApiResponse;
    use InteractsWithGroupConsolidation;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/group-consolidation/perimeters/{id}/translation', operationId: 'groupConsolidationTranslation', summary: 'Current rate translation worksheets with the Cumulative Translation Adjustment', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Worksheets')])]
    public function translation(Request $request, string $id, PerimeterGuard $guard, ConsolidationQueries $queries): JsonResponse
    {
        Gate::authorize('view', $guard->find($id));

        return $this->successResponse($queries->translation($id, $request->boolean('lines')), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/group-consolidation/perimeters/{id}/journals', operationId: 'groupConsolidationJournalsIndex', summary: 'Consolidation journals of the perimeter', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Journals')])]
    public function journals(Request $request, string $id, PerimeterGuard $guard, StoredState $state): JsonResponse
    {
        $perimeter = $guard->find($id);
        Gate::authorize('view', $perimeter);

        return $this->successResponse(JournalResource::collection($state->journals($perimeter, $request->query('phase') !== null ? (string) $request->query('phase') : null)), $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/group-consolidation/journals/{journalId}', operationId: 'groupConsolidationJournalsShow', summary: 'A consolidation journal with its lines', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Journal')])]
    public function showJournal(Request $request, string $journalId): JsonResponse
    {
        $journal = ConsEliminationJournal::query()->with('lines')->whereKey($journalId)->first();

        abort_if($journal === null, 404);

        Gate::authorize('view', $journal);
        $request->attributes->set('cons_journal_detail', true);

        return $this->successResponse(new JournalResource($journal), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/group-consolidation/perimeters/{id}/journals', operationId: 'groupConsolidationJournalsStore', summary: 'Post a manual GAAP adjustment journal', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 201, description: 'Journal')])]
    public function storeJournal(PostJournalRequest $request, string $id, PerimeterGuard $guard, PostManualConsolidationJournalHandler $handler): JsonResponse
    {
        Gate::authorize('update', $guard->find($id));
        $request->attributes->set('cons_journal_detail', true);

        $journal = $handler->handle(new PostManualConsolidationJournalCommand(
            $id,
            (string) $request->validated('description'),
            $request->validated('rationale'),
            $request->validated('lines'),
            $this->userId(),
        ));

        return $this->createdResponse(new JournalResource($journal), $this->message('journal_saved'));
    }

    #[OA\Delete(path: '/api/v1/group-consolidation/journals/{journalId}', operationId: 'groupConsolidationJournalsDestroy', summary: 'Delete a manual consolidation journal', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroyJournal(string $journalId, PostManualConsolidationJournalHandler $handler): JsonResponse
    {
        $journal = ConsEliminationJournal::query()->whereKey($journalId)->first();

        abort_if($journal === null, 404);

        Gate::authorize('delete', $journal);
        $handler->delete($journalId, $this->userId());

        return $this->successResponse(null, $this->message('journal_deleted'));
    }

    #[OA\Get(path: '/api/v1/group-consolidation/perimeters/{id}/reconciliation', operationId: 'groupConsolidationReconciliation', summary: 'Intercompany reconciliation: reciprocal pairs, goods in transit and exchange rate differences', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Reconciliation')])]
    public function reconciliation(string $id, PerimeterGuard $guard, ConsolidationQueries $queries): JsonResponse
    {
        Gate::authorize('view', $guard->find($id));

        return $this->successResponse($queries->reconciliation($id), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/group-consolidation/perimeters/{id}/goodwill', operationId: 'groupConsolidationGoodwill', summary: 'Goodwill and badwill schedules', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Schedules')])]
    public function goodwill(string $id, PerimeterGuard $guard, ConsolidationQueries $queries): JsonResponse
    {
        Gate::authorize('view', $guard->find($id));

        return $this->successResponse($queries->goodwill($id), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/group-consolidation/perimeters/{id}/goodwill/{nodeId}/impairments', operationId: 'groupConsolidationGoodwillImpairment', summary: 'Record a goodwill write-down of an entity', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 201, description: 'Impairment')])]
    public function impairment(RecordImpairmentRequest $request, string $id, string $nodeId, PerimeterGuard $guard, RecordGoodwillImpairmentHandler $handler): JsonResponse
    {
        Gate::authorize('update', $guard->find($id));

        $row = $handler->handle(new RecordGoodwillImpairmentCommand(
            $id,
            $nodeId,
            (string) $request->validated('amount'),
            (string) $request->validated('reason'),
            $request->validated('fiscal_year') !== null ? (int) $request->validated('fiscal_year') : null,
            $this->userId(),
        ));

        return $this->createdResponse([
            'id' => (string) $row->id,
            'node_id' => (string) $row->node_id,
            'fiscal_year' => (int) $row->fiscal_year,
            'impairment' => (string) $row->impairment,
            'impairment_reason' => $row->impairment_reason,
        ], $this->message('impairment_saved'));
    }

    #[OA\Get(path: '/api/v1/group-consolidation/perimeters/{id}/matrix', operationId: 'groupConsolidationMatrix', summary: 'Consolidation matrix (Foglio di Lavoro): accounts by entity and elimination phase', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Matrix')])]
    public function matrix(string $id, PerimeterGuard $guard, MatrixQueries $queries): JsonResponse
    {
        Gate::authorize('view', $guard->find($id));

        return $this->successResponse($queries->matrix($id), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/group-consolidation/perimeters/{id}/matrix/cell', operationId: 'groupConsolidationMatrixCell', summary: 'Audit trail of a cell of the matrix', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Cell')])]
    public function cell(MatrixCellRequest $request, string $id, PerimeterGuard $guard, MatrixQueries $queries): JsonResponse
    {
        Gate::authorize('view', $guard->find($id));


        return $this->successResponse($queries->cell($id, (string) $request->validated('account_code'), (string) $request->validated('column')), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/group-consolidation/perimeters/{id}/statements', operationId: 'groupConsolidationStatements', summary: 'Consolidated balance sheet, income statement, cash flow and changes in equity', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Statements')])]
    public function statements(string $id, PerimeterGuard $guard, MatrixQueries $queries): JsonResponse
    {
        Gate::authorize('view', $guard->find($id));

        return $this->successResponse($queries->statements($id), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/group-consolidation/perimeters/{id}/export/xlsx', operationId: 'groupConsolidationExportXlsx', summary: 'Excel export of the worksheet, the statements and the journals', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'Workbook')])]
    public function exportXlsx(string $id, PerimeterGuard $guard, ExportService $export): Response
    {
        Gate::authorize('view', $guard->find($id));

        return $this->download($export->xlsx($id));
    }

    #[OA\Get(path: '/api/v1/group-consolidation/perimeters/{id}/export/xbrl', operationId: 'groupConsolidationExportXbrl', summary: 'XBRL instance of the consolidated balances and statements', security: self::SECURITY, tags: ['Group consolidation'], responses: [new OA\Response(response: 200, description: 'XBRL instance')])]
    public function exportXbrl(string $id, PerimeterGuard $guard, ExportService $export): Response
    {
        Gate::authorize('view', $guard->find($id));

        return $this->download($export->xbrl($id));
    }

    /**
     * @param  array{filename: string, content: string, mime: string}  $file
     */
    private function download(array $file): Response
    {
        return response($file['content'], 200, [
            'Content-Type' => $file['mime'],
            'Content-Disposition' => 'attachment; filename="'.$file['filename'].'"',
            'X-Content-Type-Options' => 'nosniff',
        ]);
    }
}
