<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\CollectionRemittances\Application\Commands\ProcessUnpaidRiBaOrSddReturnHandler;
use Modules\CollectionRemittances\Application\Queries\GetUnpaidReturnsDashboardQuery;
use Modules\CollectionRemittances\Application\Services\PenaltyNoteService;
use Modules\CollectionRemittances\Http\Controllers\Concerns\InteractsWithCollections;
use Modules\CollectionRemittances\Http\Requests\ProcessUnpaidReturnRequest;
use Modules\CollectionRemittances\Http\Resources\UnpaidReturnResource;
use Modules\CollectionRemittances\Models\PenaltyDebitNote;
use Modules\CollectionRemittances\Models\UnpaidReturnAndRecall;
use OpenApi\Attributes as OA;

/**
 * Unpaid returns (Ri.Ba. unpaids, SEPA R-transactions, LSV+ rejections): the dashboard, the processing of bank files or manual entries with the preview
 * of the matches, and the expense recovery debit notes.
 */
final class UnpaidController extends Controller
{
    use ApiResponse;
    use InteractsWithCollections;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/collection-remittances/unpaids/dashboard', operationId: 'collectionUnpaidsDashboard', summary: 'Unpaid KPIs, reason breakdown and the returns', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 200, description: 'Dashboard')])]
    public function dashboard(Request $request, GetUnpaidReturnsDashboardQuery $query): JsonResponse
    {
        Gate::authorize('viewAny', UnpaidReturnAndRecall::class);
        $result = $query($request->query(), $this->perPage());

        return $this->successResponse([
            'kpis' => $result['kpis'],
            'reasons' => $result['reasons'],
            'returns' => UnpaidReturnResource::collection($result['page']->items()),
        ], $this->message('loaded'), 200, [
            'current_page' => $result['page']->currentPage(), 'per_page' => $result['page']->perPage(), 'total' => $result['page']->total(), 'last_page' => $result['page']->lastPage(),
        ]);
    }

    #[OA\Post(path: '/api/v1/collection-remittances/unpaids/process', operationId: 'collectionUnpaidsProcess', summary: 'Process a bank return file or manual unpaids (preview lists the matches only)', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 200, description: 'Matches and processed returns')])]
    public function process(ProcessUnpaidReturnRequest $request, ProcessUnpaidRiBaOrSddReturnHandler $handler): JsonResponse
    {
        Gate::authorize('create', UnpaidReturnAndRecall::class);
        $result = $handler->handle($request->toCommand($this->userId()));

        return $this->successResponse([
            'preview' => $result['preview'],
            'matched' => $result['matched'],
            'unmatched' => $result['unmatched'],
            'processed' => UnpaidReturnResource::collection($result['processed']),
        ], $this->message($result['preview'] ? 'returns_previewed' : 'returns_processed'));
    }

    #[OA\Post(path: '/api/v1/collection-remittances/penalty-notes/{id}/issue', operationId: 'collectionPenaltyNotesIssue', summary: 'Issue the expense recovery debit note', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 200, description: 'Debit note')])]
    public function issueNote(string $id, PenaltyNoteService $notes): JsonResponse
    {
        Gate::authorize('update', $notes->find($id));

        return $this->successResponse($this->note($notes->issue($id, $this->userId())), $this->message('penalty_note_issued'));
    }

    #[OA\Post(path: '/api/v1/collection-remittances/penalty-notes/{id}/mark-paid', operationId: 'collectionPenaltyNotesMarkPaid', summary: 'Mark the debit note as recovered', security: self::SECURITY, tags: ['Collection remittances'], responses: [new OA\Response(response: 200, description: 'Debit note')])]
    public function payNote(string $id, PenaltyNoteService $notes): JsonResponse
    {
        Gate::authorize('update', $notes->find($id));

        return $this->successResponse($this->note($notes->markPaid($id, $this->userId())), $this->message('penalty_note_paid'));
    }

    /**
     * @return array<string, mixed>
     */
    private function note(PenaltyDebitNote $note): array
    {
        return ['id' => $note->id, 'note_number' => $note->note_number, 'status' => $note->status, 'amount' => (string) $note->amount, 'issue_date' => $note->issue_date->toDateString()];
    }
}
