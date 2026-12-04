<?php

declare(strict_types=1);

namespace Modules\Fleet\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\AnonymousResourceCollection;
use Illuminate\Http\Response;
use Illuminate\Validation\Rule;
use Illuminate\Validation\ValidationException;
use Modules\Fleet\Application\Commands\ImportFuelCardAndTelepassCsvCommand;
use Modules\Fleet\Application\Handlers\ImportFuelCardAndTelepassCsvHandler;
use Modules\Fleet\Exceptions\FleetCsvException;
use Modules\Fleet\Fiscal\Enums\ExpenseCategory;
use Modules\Fleet\Http\Controllers\Concerns\InteractsWithFleet;
use Modules\Fleet\Http\Requests\ExpenseRequest;
use Modules\Fleet\Http\Requests\ImportFuelCardCsvRequest;
use Modules\Fleet\Http\Requests\LinkExpenseInvoiceRequest;
use Modules\Fleet\Http\Resources\ExpenseResource;
use Modules\Fleet\Http\Resources\ImportBatchResource;
use Modules\Fleet\Models\FleetExpenseLog;
use Modules\Fleet\Models\FleetImportBatch;
use Modules\Fleet\Services\ExpenseService;
use OpenApi\Attributes as OA;

/**
 * The expense and fuel log of the vehicles and the import of fuel card and Telepass files.
 */
final class ExpenseController extends Controller
{
    use InteractsWithFleet;

    public function __construct(private readonly ExpenseService $expenses) {}

    #[OA\Get(path: '/api/v1/fleet/expenses', operationId: 'listFleetExpenses', description: 'Expenses of the vehicles, the latest first. Filters: vehicle_id, expense_category, source, from, to, linked (1 with a supplier invoice, 0 without).', summary: 'List vehicle expenses', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fleet'], responses: [
        new OA\Response(response: 200, description: 'Expenses', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/FleetUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/FleetForbidden', response: 403),
    ])]
    public function index(Request $request): AnonymousResourceCollection
    {
        $this->authorize('viewAny', FleetExpenseLog::class);
        $filters = $request->validate([
            'vehicle_id' => ['nullable', 'uuid'],
            'expense_category' => ['nullable', Rule::in(ExpenseCategory::values())],
            'source' => ['nullable', Rule::in([FleetExpenseLog::SourceManual, FleetExpenseLog::SourceCsv, FleetExpenseLog::SourceInvoice])],
            'from' => ['nullable', 'date_format:Y-m-d'],
            'to' => ['nullable', 'date_format:Y-m-d'],
            'linked' => ['nullable', 'boolean'],
        ]);

        return ExpenseResource::collection(
            FleetExpenseLog::query()
                ->with('vehicle:id,license_plate,make,model')
                ->where('tenant_id', $this->tenantId())
                ->when(isset($filters['vehicle_id']), static fn ($query) => $query->where('vehicle_id', $filters['vehicle_id']))
                ->when(isset($filters['expense_category']), static fn ($query) => $query->where('expense_category', $filters['expense_category']))
                ->when(isset($filters['source']), static fn ($query) => $query->where('source', $filters['source']))
                ->when(isset($filters['from']), static fn ($query) => $query->whereDate('transaction_date', '>=', $filters['from']))
                ->when(isset($filters['to']), static fn ($query) => $query->whereDate('transaction_date', '<=', $filters['to']))
                ->when(array_key_exists('linked', $filters) && $filters['linked'] !== null, static fn ($query) => $filters['linked'] ? $query->whereNotNull('vendor_invoice_id') : $query->whereNull('vendor_invoice_id'))
                ->orderByDesc('transaction_date')->orderByDesc('created_at')
                ->paginate($this->perPage()),
        );
    }

    #[OA\Post(path: '/api/v1/fleet/expenses', operationId: 'storeFleetExpense', description: 'Record an expense. The VAT and direct tax split follows the fiscal strategy of the vehicle; fuel and charging book their consumption in the carbon footprint.', summary: 'Create a vehicle expense', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')), tags: ['Fleet'], responses: [
        new OA\Response(response: 201, description: 'Expense created', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/FleetUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/FleetForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/FleetUnprocessable', response: 422),
    ])]
    public function store(ExpenseRequest $request): JsonResponse
    {
        $this->authorize('create', FleetExpenseLog::class);
        $expense = $this->expenses->create($this->tenantId(), $request->validated(), FleetExpenseLog::SourceManual, null, $request->user()?->id);

        return (new ExpenseResource($expense->load('vehicle:id,license_plate,make,model')))->response()->setStatusCode(Response::HTTP_CREATED);
    }

    #[OA\Get(path: '/api/v1/fleet/expenses/{id}', operationId: 'showFleetExpense', description: 'Return an expense.', summary: 'Show a vehicle expense', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fleet'], parameters: [new OA\Parameter(ref: '#/components/parameters/FleetId')], responses: [
        new OA\Response(response: 200, description: 'Expense', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/FleetUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/FleetForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/FleetNotFound', response: 404),
    ])]
    public function show(string $id): ExpenseResource
    {
        $expense = FleetExpenseLog::query()->with('vehicle:id,license_plate,make,model')->findOrFail($id);
        $this->authorize('view', $expense);

        return new ExpenseResource($expense);
    }

    #[OA\Put(path: '/api/v1/fleet/expenses/{id}', operationId: 'updateFleetExpense', description: 'Change an expense: the split and the carbon footprint booking are recalculated.', summary: 'Update a vehicle expense', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')), tags: ['Fleet'], parameters: [new OA\Parameter(ref: '#/components/parameters/FleetId')], responses: [
        new OA\Response(response: 200, description: 'Expense updated', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/FleetUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/FleetForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/FleetNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/FleetUnprocessable', response: 422),
    ])]
    public function update(ExpenseRequest $request, string $id): ExpenseResource
    {
        $expense = FleetExpenseLog::query()->findOrFail($id);
        $this->authorize('update', $expense);

        return new ExpenseResource($this->expenses->update($expense, $request->validated(), $request->user()?->id)->load('vehicle:id,license_plate,make,model'));
    }

    #[OA\Post(path: '/api/v1/fleet/expenses/{id}/link-invoice', operationId: 'linkFleetExpenseInvoice', description: 'Link the expense to a supplier invoice (Mod 015); with use_invoice_amounts the amounts become the totals of the invoice and the split is recalculated.', summary: 'Link an expense to a supplier invoice', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')), tags: ['Fleet'], parameters: [new OA\Parameter(ref: '#/components/parameters/FleetId')], responses: [
        new OA\Response(response: 200, description: 'Expense linked', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/FleetUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/FleetForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/FleetNotFound', response: 404),
        new OA\Response(ref: '#/components/responses/FleetUnprocessable', response: 422),
    ])]
    public function linkInvoice(LinkExpenseInvoiceRequest $request, string $id): ExpenseResource
    {
        $expense = FleetExpenseLog::query()->findOrFail($id);
        $this->authorize('update', $expense);

        return new ExpenseResource($this->expenses->linkInvoice($expense, (string) $request->validated('vendor_invoice_id'), (bool) $request->validated('use_invoice_amounts', false), $request->user()?->id)->load('vehicle:id,license_plate,make,model'));
    }

    #[OA\Delete(path: '/api/v1/fleet/expenses/{id}', operationId: 'deleteFleetExpense', description: 'Delete an expense (soft delete); its carbon footprint booking is withdrawn.', summary: 'Delete a vehicle expense', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fleet'], parameters: [new OA\Parameter(ref: '#/components/parameters/FleetId')], responses: [
        new OA\Response(response: 204, description: 'Expense deleted'),
        new OA\Response(ref: '#/components/responses/FleetUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/FleetForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/FleetNotFound', response: 404),
    ])]
    public function destroy(string $id): Response
    {
        $expense = FleetExpenseLog::query()->findOrFail($id);
        $this->authorize('delete', $expense);
        $this->expenses->delete($expense);

        return response()->noContent();
    }

    #[OA\Post(path: '/api/v1/fleet/expenses/import', operationId: 'importFleetExpensesCsv', description: 'Import a fuel card (Q8, Eni, IP, DKV, UTA) or Telepass CSV. A row is imported once (duplicates are counted); dry_run checks the file and returns the preview without writing.', summary: 'Import a fuel card or Telepass CSV', security: [['bearerAuth' => [], 'tenantHeader' => []]], requestBody: new OA\RequestBody(required: true, content: new OA\MediaType(mediaType: 'multipart/form-data', schema: new OA\Schema(type: 'object'))), tags: ['Fleet'], responses: [
        new OA\Response(response: 200, description: 'Import summary', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/FleetUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/FleetForbidden', response: 403),
        new OA\Response(ref: '#/components/responses/FleetUnprocessable', response: 422),
    ])]
    public function import(ImportFuelCardCsvRequest $request, ImportFuelCardAndTelepassCsvHandler $handler): JsonResponse
    {
        $this->authorize('create', FleetExpenseLog::class);
        $file = $request->file('file');
        $content = $file !== null ? (string) file_get_contents($file->getRealPath()) : (string) $request->validated('csv_content');

        try {
            $summary = $handler->handle(new ImportFuelCardAndTelepassCsvCommand(
                tenantId: $this->tenantId(),
                content: $content,
                filename: $file?->getClientOriginalName(),
                provider: (string) $request->validated('provider', 'auto'),
                columnMapping: array_filter((array) $request->validated('column_mapping', []), static fn ($value): bool => $value !== null && $value !== ''),
                dryRun: (bool) $request->validated('dry_run', false),
                defaultVatRate: $request->validated('default_vat_rate') !== null ? (string) $request->validated('default_vat_rate') : null,
                actorId: $request->user()?->id,
            ));
        } catch (FleetCsvException $exception) {
            throw ValidationException::withMessages(['file' => [$exception->getMessage()]]);
        }

        return response()->json(['data' => $summary]);
    }

    #[OA\Get(path: '/api/v1/fleet/import-batches', operationId: 'listFleetImportBatches', description: 'The fuel card and Telepass files that were imported, the latest first.', summary: 'List import batches', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['Fleet'], responses: [
        new OA\Response(response: 200, description: 'Batches', content: new OA\JsonContent(type: 'object')),
        new OA\Response(ref: '#/components/responses/FleetUnauthenticated', response: 401),
        new OA\Response(ref: '#/components/responses/FleetForbidden', response: 403),
    ])]
    public function batches(): AnonymousResourceCollection
    {
        $this->authorize('viewAny', FleetImportBatch::class);

        return ImportBatchResource::collection(FleetImportBatch::query()->where('tenant_id', $this->tenantId())->orderByDesc('created_at')->paginate($this->perPage()));
    }
}
