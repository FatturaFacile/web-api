<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Resources\InvoiceResource;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PublicAdministration\Application\Queries\NsoOrderQueries;
use Modules\PublicAdministration\Application\Services\NsoInvoiceGenerator;
use Modules\PublicAdministration\Application\Services\NsoOrderIngestionService;
use Modules\PublicAdministration\Application\Services\NsoOrderResolver;
use Modules\PublicAdministration\Application\Services\NsoOrderResponder;
use Modules\PublicAdministration\Domain\Enums\NsoCycle;
use Modules\PublicAdministration\Domain\Enums\NsoResponseAction;
use Modules\PublicAdministration\Http\Controllers\Concerns\InteractsWithPublicAdministration;
use Modules\PublicAdministration\Http\Requests\ImportNsoOrderRequest;
use Modules\PublicAdministration\Http\Requests\ResolveNsoOrderRequest;
use Modules\PublicAdministration\Http\Requests\RespondNsoOrderRequest;
use Modules\PublicAdministration\Http\Resources\NsoOrderResource;
use Modules\PublicAdministration\Models\NsoOrder;
use OpenApi\Attributes as OA;

/**
 * The NSO orders of the healthcare entities of the SSN: the list and detail, the manual import of a UBL document, the resolution of the customer and products
 * the automatic match could not decide, the answers of the supplier (accept, reject, change, cancel) and the generation of the PA invoice from the accepted order.
 */
final class NsoOrderController extends Controller
{
    use ApiResponse;
    use InteractsWithPublicAdministration;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/public-administration/nso/orders', operationId: 'publicAdministrationNsoOrdersIndex', summary: 'List the NSO orders', security: self::SECURITY, tags: ['Public administration'], parameters: [new OA\Parameter(name: 'status', in: 'query', required: false, schema: new OA\Schema(type: 'string')), new OA\Parameter(name: 'match_status', in: 'query', required: false, schema: new OA\Schema(type: 'string')), new OA\Parameter(name: 'q', in: 'query', required: false, schema: new OA\Schema(type: 'string'))], responses: [new OA\Response(response: 200, description: 'Paged orders')])]
    public function index(NsoOrderQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', NsoOrder::class);

        return $this->paged($queries->orders(request()->query(), $this->perPage()), NsoOrderResource::class);
    }

    #[OA\Get(path: '/api/v1/public-administration/nso/orders/{order}', operationId: 'publicAdministrationNsoOrdersShow', summary: 'An NSO order with its lines and history', security: self::SECURITY, tags: ['Public administration'], parameters: [new OA\Parameter(name: 'order', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Order'), new OA\Response(response: 404, description: 'Not found')])]
    public function show(string $order): JsonResponse
    {
        $model = NsoOrder::query()->with(['lines', 'events'])->findOrFail($order);
        Gate::authorize('view', $model);

        return $this->successResponse(new NsoOrderResource($model), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/public-administration/nso/orders/import', operationId: 'publicAdministrationNsoOrdersImport', summary: 'Import a UBL document of the NSO (Order, OrderChange, OrderCancellation, OrderResponse) from its XML', security: self::SECURITY, tags: ['Public administration'], requestBody: new OA\RequestBody(required: true, content: [new OA\MediaType(mediaType: 'application/json', schema: new OA\Schema(properties: [new OA\Property(property: 'xml', type: 'string'), new OA\Property(property: 'cycle', type: 'string', enum: ['simple', 'complete', 'pre_agreed'], nullable: true)])), new OA\MediaType(mediaType: 'multipart/form-data', schema: new OA\Schema(properties: [new OA\Property(property: 'file', type: 'string', format: 'binary')]))]), responses: [new OA\Response(response: 201, description: 'The order, matched and with its sales order when the customer is known'), new OA\Response(response: 422, description: 'Document not readable or against the rules of the cycle')])]
    public function import(ImportNsoOrderRequest $request, NsoOrderIngestionService $ingestion): JsonResponse
    {
        Gate::authorize('create', NsoOrder::class);

        $cycle = $request->validated('cycle') !== null ? NsoCycle::from((string) $request->validated('cycle')) : null;
        $order = $this->guarded(fn (): NsoOrder => $ingestion->ingest($request->xml(), 'manual_import', $cycle, $this->userId()));

        return $this->successResponse(new NsoOrderResource($order->load(['lines', 'events'])), $this->message('nso_imported'), 201);
    }

    #[OA\Post(path: '/api/v1/public-administration/nso/orders/{order}/resolve', operationId: 'publicAdministrationNsoOrdersResolve', summary: 'Choose the customer and the products an NSO order could not be matched to', security: self::SECURITY, tags: ['Public administration'], parameters: [new OA\Parameter(name: 'order', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The order, matched again'), new OA\Response(response: 422, description: 'Unknown customer, line or product')])]
    public function resolve(string $order, ResolveNsoOrderRequest $request, NsoOrderResolver $resolver): JsonResponse
    {
        $model = NsoOrder::query()->findOrFail($order);
        Gate::authorize('update', $model);

        $resolved = $this->guarded(fn (): NsoOrder => $resolver->resolve($model, $request->validated('contact_id'), (array) $request->validated('lines', []), $this->userId()));

        return $this->successResponse(new NsoOrderResource($resolved->load('events')), $this->message('nso_resolved'));
    }

    #[OA\Post(path: '/api/v1/public-administration/nso/orders/{order}/respond', operationId: 'publicAdministrationNsoOrdersRespond', summary: 'Answer an NSO order: accept, reject, change or cancel', security: self::SECURITY, tags: ['Public administration'], parameters: [new OA\Parameter(name: 'order', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The order with its new status'), new OA\Response(response: 422, description: 'Answer not allowed from the status of the order')])]
    public function respond(string $order, RespondNsoOrderRequest $request, NsoOrderResponder $responder): JsonResponse
    {
        $model = NsoOrder::query()->findOrFail($order);
        Gate::authorize('update', $model);

        $lines = array_map(static fn (array $line): array => [
            'line_id' => (string) $line['line_id'],
            'quantity' => (string) $line['quantity'],
            'unit_price' => (string) $line['unit_price'],
        ], (array) $request->validated('lines', []));

        $answered = $this->guarded(fn (): NsoOrder => $responder->respond($model, NsoResponseAction::from((string) $request->validated('action')), $request->validated('note'), $lines, $this->userId()));

        return $this->successResponse(new NsoOrderResource($answered->load('events')), $this->message('nso_responded'));
    }

    #[OA\Post(path: '/api/v1/public-administration/nso/orders/{order}/invoice', operationId: 'publicAdministrationNsoOrdersInvoice', summary: 'Generate the PA invoice of an accepted NSO order', security: self::SECURITY, tags: ['Public administration'], parameters: [new OA\Parameter(name: 'order', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 201, description: 'The invoice, linked to the NSO order'), new OA\Response(response: 422, description: 'Order not accepted, without sales order or already invoiced')])]
    public function invoice(string $order, NsoInvoiceGenerator $generator): JsonResponse
    {
        $model = NsoOrder::query()->findOrFail($order);
        Gate::authorize('update', $model);

        $invoice = $this->guarded(fn () => $generator->generate($model, $this->userId()));

        return $this->successResponse([
            'invoice' => new InvoiceResource($invoice->load('items')),
            'order' => new NsoOrderResource($model->refresh()),
        ], $this->message('nso_invoiced'), 201);
    }
}
