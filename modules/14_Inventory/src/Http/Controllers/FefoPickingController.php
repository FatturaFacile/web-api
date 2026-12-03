<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Controllers;

use App\Http\Controllers\Controller;
use Enterprise\OpenApi\Attributes\EnterpriseEndpoint;
use Illuminate\Http\JsonResponse;
use Modules\Inventory\Http\Requests\AllocateFefoRequest;
use Modules\Inventory\Http\Requests\ConfirmFefoPickLineRequest;
use Modules\Inventory\Models\StockPickLine;
use Modules\Inventory\Services\FefoAllocationService;
use Modules\Inventory\Services\PickShelfLifeService;
use OpenApi\Attributes as OA;

#[OA\Tag(name: 'Warehouse FEFO Picking', description: 'FEFO / FIFO lot allocation honouring customer shelf-life rules, and pick confirmation with manager override (Mod 054)')]
final class FefoPickingController extends Controller
{
    #[OA\Post(
        path: '/api/v1/warehouse/picking/allocate-fefo',
        summary: 'Allocate lots in FEFO / FIFO order',
        description: 'For a sales order, a pick list or a list of items, chooses the lots and bins that serve each quantity: oldest compliant expiry first (FEFO) or oldest receipt first (FIFO), skipping blocked, quarantined and expired stock and lots below the customer\'s minimum residual shelf life. `mode=simulate` only reports the plan; `mode=execute` holds the stock and writes the pick list. A shortfall says whether stock exists that fails the shelf-life agreement.',
        tags: ['Warehouse FEFO Picking'],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(
            required: ['warehouse_id'],
            properties: [
                new OA\Property(property: 'warehouse_id', type: 'string', format: 'uuid'),
                new OA\Property(property: 'mode', type: 'string', enum: ['simulate', 'execute'], default: 'simulate'),
                new OA\Property(property: 'sales_order_id', type: 'string', format: 'uuid'),
                new OA\Property(property: 'pick_list_id', type: 'string', format: 'uuid'),
                new OA\Property(property: 'items', type: 'array', items: new OA\Items(properties: [
                    new OA\Property(property: 'stock_item_id', type: 'string', format: 'uuid'),
                    new OA\Property(property: 'quantity', type: 'number'),
                ])),
                new OA\Property(property: 'customer_id', type: 'string', format: 'uuid'),
                new OA\Property(property: 'sales_channel', type: 'string', enum: ['GDO', 'PHARMA', 'HORECA', 'B2B', 'RETAIL']),
                new OA\Property(property: 'reference_date', type: 'string', format: 'date'),
            ]
        )),
        responses: [
            new OA\Response(response: 200, description: 'Allocation plan, with the pick list id when executed', content: new OA\JsonContent(type: 'object')),
            new OA\Response(response: 401, description: 'Unauthenticated'),
            new OA\Response(response: 422, description: 'Validation error or nothing can be picked'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Allocate lots in FEFO / FIFO order', tags: ['Warehouse'])]
    public function allocate(AllocateFefoRequest $request, FefoAllocationService $allocation): JsonResponse
    {
        return response()->json($allocation->allocate($request->validated()));
    }

    #[OA\Post(
        path: '/api/v1/warehouse/picking/{pickList}/lines/{line}/confirm',
        summary: 'Confirm a pick with the FEFO / shelf-life check',
        description: 'Confirms the pick when its lot respects the FEFO sequence and the customer\'s minimum residual shelf life. Otherwise answers 422 (hard block) or 409 (confirmation required) with the violations, the lot picked and the lot recommended. Send `override` with a reason code, notes and a manager\'s authorization (the caller if they are a manager, else `authorizer_id` and `authorizer_password`) to pick anyway; the exception is written to the immutable override log.',
        tags: ['Warehouse FEFO Picking'],
        parameters: [
            new OA\Parameter(name: 'pickList', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
            new OA\Parameter(name: 'line', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')),
        ],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(
            required: ['quantity'],
            properties: [
                new OA\Property(property: 'quantity', type: 'number'),
                new OA\Property(property: 'destination_bin_id', type: 'string', format: 'uuid'),
                new OA\Property(property: 'sales_channel', type: 'string', enum: ['GDO', 'PHARMA', 'HORECA', 'B2B', 'RETAIL']),
                new OA\Property(property: 'override', type: 'object', properties: [
                    new OA\Property(property: 'reason_code', type: 'string', enum: ['customer_agreement', 'damaged_packaging', 'accessibility', 'sample_request', 'manager_exception']),
                    new OA\Property(property: 'justification_notes', type: 'string'),
                    new OA\Property(property: 'authorizer_id', type: 'string', format: 'uuid'),
                    new OA\Property(property: 'authorizer_password', type: 'string'),
                ]),
            ]
        )),
        responses: [
            new OA\Response(response: 200, description: 'Pick line confirmed', content: new OA\JsonContent(type: 'object')),
            new OA\Response(response: 403, description: 'The override was not authorized by a manager'),
            new OA\Response(response: 404, description: 'Pick line not found'),
            new OA\Response(response: 409, description: 'The pick breaks a rule and needs a confirmed override (warn with override)'),
            new OA\Response(response: 422, description: 'The pick breaks a rule and is blocked (hard block) or the line cannot be closed'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Confirm a pick with the FEFO / shelf-life check', tags: ['Warehouse'])]
    public function confirmLine(string $pickList, string $line, ConfirmFefoPickLineRequest $request, PickShelfLifeService $picking): JsonResponse
    {
        $pickLine = StockPickLine::query()->where('stock_pick_list_id', $pickList)->findOrFail($line);

        $confirmed = $picking->confirm(
            $pickLine,
            (string) $request->input('quantity'),
            $request->user(),
            $request->input('destination_bin_id'),
            $request->input('override'),
            $request->input('sales_channel'),
            $request->ip(),
        );

        return response()->json($confirmed->fresh());
    }
}
