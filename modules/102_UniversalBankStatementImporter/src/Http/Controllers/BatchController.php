<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\UniversalBankStatementImporter\Application\Queries\ImportQueries;
use Modules\UniversalBankStatementImporter\Http\Controllers\Concerns\InteractsWithBankImport;
use Modules\UniversalBankStatementImporter\Http\Resources\BatchResource;
use Modules\UniversalBankStatementImporter\Http\Resources\ImportedLineResource;
use Modules\UniversalBankStatementImporter\Models\BankStatementImportBatch;
use OpenApi\Attributes as OA;

/**
 * Audit trail of the committed files and their lines.
 */
final class BatchController extends Controller
{
    use ApiResponse;
    use InteractsWithBankImport;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/treasury/bank-import-batches', operationId: 'bankImportBatchesIndex', summary: 'Past imports (filter by account, status, format, period)', security: self::SECURITY, tags: ['Bank Statement Import'], responses: [new OA\Response(response: 200, description: 'Batches')])]
    public function index(Request $request, ImportQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', BankStatementImportBatch::class);

        return $this->paged($queries->batches($request->query(), $this->perPage()), BatchResource::class);
    }

    #[OA\Get(path: '/api/v1/treasury/bank-import-batches/{id}', operationId: 'bankImportBatchesShow', summary: 'One past import with its balance verdict and counters', security: self::SECURITY, tags: ['Bank Statement Import'], responses: [new OA\Response(response: 200, description: 'Batch')])]
    public function show(string $id, ImportQueries $queries): JsonResponse
    {
        $batch = $queries->batch($id);
        Gate::authorize('view', $batch);

        return $this->successResponse(new BatchResource($batch), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/treasury/bank-import-batches/{id}/lines', operationId: 'bankImportBatchesLines', summary: 'Imported lines of a batch (filter by reconciliation status or posting mode)', security: self::SECURITY, tags: ['Bank Statement Import'], responses: [new OA\Response(response: 200, description: 'Lines')])]
    public function lines(Request $request, string $id, ImportQueries $queries): JsonResponse
    {
        $batch = $queries->batch($id);
        Gate::authorize('view', $batch);

        return $this->paged($queries->batchLines((string) $batch->id, $request->query(), $this->perPage(50)), ImportedLineResource::class);
    }
}
