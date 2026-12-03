<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\IntellectualProperty\Application\Commands\CalculateQuarterlyRoyaltyStatementAndShortfallCommand;
use Modules\IntellectualProperty\Application\Handlers\CalculateQuarterlyRoyaltyStatementAndShortfallHandler;
use Modules\IntellectualProperty\Application\Services\RoyaltyStatementService;
use Modules\IntellectualProperty\Http\Controllers\Concerns\InteractsWithIp;
use Modules\IntellectualProperty\Http\Requests\ActionRequest;
use Modules\IntellectualProperty\Http\Requests\StatementRequest;
use Modules\IntellectualProperty\Http\Resources\StatementResource;
use Modules\IntellectualProperty\Models\IpRoyaltyStatement;
use OpenApi\Attributes as OA;

/**
 * Royalty statements: simulator, draft generation, confirmation (advance recoupment, invoice) and the settlement lifecycle.
 */
final class StatementController extends Controller
{
    use ApiResponse;
    use InteractsWithIp;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    private const array OVERRIDES = ['gross_sales_amount', 'returns', 'unconditional_discounts', 'freight', 'units_sold'];

    #[OA\Post(path: '/api/v1/ip/statements/preview', operationId: 'ipStatementsPreview', summary: 'Simulate the royalty statement of an agreement and a period (nothing is saved)', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Simulation')])]
    public function preview(StatementRequest $request, CalculateQuarterlyRoyaltyStatementAndShortfallHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', IpRoyaltyStatement::class);
        $calculation = $handler->handle($this->command($request, false));
        $calculation = is_array($calculation) ? $calculation : [];

        return $this->successResponse([
            'period' => $calculation['period'] ?? null,
            'statement' => isset($calculation['result']) ? $calculation['result']->toArray() : null,
            'source_data' => $calculation['source_data'] ?? null,
        ], $this->message('statement_simulated'));
    }

    #[OA\Post(path: '/api/v1/ip/statements', operationId: 'ipStatementsStore', summary: 'Generate the draft royalty statement of an agreement and a period', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 201, description: 'Statement')])]
    public function store(StatementRequest $request, CalculateQuarterlyRoyaltyStatementAndShortfallHandler $handler): JsonResponse
    {
        Gate::authorize('create', IpRoyaltyStatement::class);

        return $this->createdResponse(new StatementResource($handler->handle($this->command($request, true))), $this->message('statement_saved'));
    }

    #[OA\Get(path: '/api/v1/ip/statements', operationId: 'ipStatementsIndex', summary: 'Royalty statements with filters and paging', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Statements')])]
    public function index(RoyaltyStatementService $service): JsonResponse
    {
        Gate::authorize('viewAny', IpRoyaltyStatement::class);

        return $this->paged($service->list($this->filters(), $this->perPage()), StatementResource::class);
    }

    #[OA\Get(path: '/api/v1/ip/statements/{id}', operationId: 'ipStatementsShow', summary: 'A royalty statement', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Statement')])]
    public function show(string $id, RoyaltyStatementService $service): JsonResponse
    {
        $statement = $service->find($id);
        Gate::authorize('view', $statement);

        return $this->successResponse(new StatementResource($statement), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/ip/statements/{id}/confirm', operationId: 'ipStatementsConfirm', summary: 'Confirm a draft statement: recoup the advance and generate the invoice', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Statement')])]
    public function confirm(ActionRequest $request, string $id, RoyaltyStatementService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new StatementResource($service->confirm($id, $this->userId())), $this->message('statement_confirmed'));
    }

    #[OA\Post(path: '/api/v1/ip/statements/{id}/dispute', operationId: 'ipStatementsDispute', summary: 'Mark a statement as disputed', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Statement')])]
    public function dispute(ActionRequest $request, string $id, RoyaltyStatementService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new StatementResource($service->dispute($id)), $this->message('statement_disputed'));
    }

    #[OA\Post(path: '/api/v1/ip/statements/{id}/settle', operationId: 'ipStatementsSettle', summary: 'Mark a statement as settled', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Statement')])]
    public function settle(ActionRequest $request, string $id, RoyaltyStatementService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new StatementResource($service->settle($id)), $this->message('statement_settled'));
    }

    #[OA\Delete(path: '/api/v1/ip/statements/{id}', operationId: 'ipStatementsDestroy', summary: 'Delete a draft statement', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, RoyaltyStatementService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('statement_deleted'));
    }

    private function command(StatementRequest $request, bool $persist): CalculateQuarterlyRoyaltyStatementAndShortfallCommand
    {
        return new CalculateQuarterlyRoyaltyStatementAndShortfallCommand(
            (string) $request->validated('agreement_id'),
            (string) $request->validated('period_start'),
            (string) $request->validated('period_end'),
            $request->safe()->only(self::OVERRIDES),
            $persist,
            $this->userId(),
        );
    }
}
