<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\EquineVertical\Application\Commands\GenerateSyndicateSplitInvoicesForHorseCommand;
use Modules\EquineVertical\Application\Handlers\BillingHandler;
use Modules\EquineVertical\Application\Queries\BillingQueries;
use Modules\EquineVertical\Http\Controllers\Concerns\InteractsWithEquine;
use Modules\EquineVertical\Http\Requests\ExpenseRequest;
use Modules\EquineVertical\Http\Requests\GenerateInvoicesRequest;
use Modules\EquineVertical\Http\Requests\SyndicatePreviewRequest;
use Modules\EquineVertical\Http\Resources\ExpenseResource;
use Modules\EquineVertical\Models\BillableExpense;
use Modules\EquineVertical\Models\InvoiceBatch;
use OpenApi\Attributes as OA;

/**
 * Syndicate split billing: manual expenses, the preview of the pro rata split and the generation of one invoice per co-owner.
 */
final class BillingController extends Controller
{
    use ApiResponse;
    use InteractsWithEquine;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/equine/syndicate/preview', operationId: 'equineSyndicatePreview', summary: 'Unbilled expenses of a horse in a period split between the co-owners', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 200, description: 'Preview')])]
    public function preview(SyndicatePreviewRequest $request, BillingQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', BillableExpense::class);
        $data = $request->validated();

        return $this->successResponse($queries->preview($data['dossier_id'], $data['from'], $data['to']), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/equine/syndicate/expenses', operationId: 'equineSyndicateExpensesStore', summary: 'Add a manual unbilled expense of a horse (for example the box boarding)', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 201, description: 'Expense')])]
    public function addExpense(ExpenseRequest $request, BillingHandler $handler): JsonResponse
    {
        Gate::authorize('create', BillableExpense::class);

        return $this->createdResponse(new ExpenseResource($handler->addExpense($request->validated())), $this->message('expense_saved'));
    }

    #[OA\Post(path: '/api/v1/equine/syndicate/invoices', operationId: 'equineSyndicateInvoicesStore', summary: 'Generate one pro rata invoice per co-owner (FatturaPA, QR-bill, Sistema TS flag)', security: self::SECURITY, tags: ['Equine'], responses: [new OA\Response(response: 201, description: 'Invoices')])]
    public function generate(GenerateInvoicesRequest $request, BillingHandler $handler): JsonResponse
    {
        Gate::authorize('create', InvoiceBatch::class);
        $data = $request->validated();

        return $this->createdResponse($handler->generate(new GenerateSyndicateSplitInvoicesForHorseCommand($data['dossier_id'], $data['from'], $data['to'], $this->userId())), $this->message('invoices_generated'));
    }
}
