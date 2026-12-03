<?php

declare(strict_types=1);

namespace Modules\Inventory\Http\Controllers;

use App\Http\Controllers\Controller;
use Enterprise\OpenApi\Attributes\EnterpriseEndpoint;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\Inventory\Http\Requests\StoreCustomerShelfLifeRuleRequest;
use Modules\Inventory\Http\Resources\CustomerShelfLifeRuleResource;
use Modules\Inventory\Models\CustomerShelfLifeRule;
use OpenApi\Attributes as OA;

#[OA\Tag(name: 'Sales Shelf-Life Rules', description: 'Minimum residual shelf life agreed with customers and sales channels (Mod 054)')]
final class CustomerShelfLifeRuleController extends Controller
{
    private const array RELATIONS = ['customer', 'item', 'category'];

    #[OA\Get(
        path: '/api/v1/sales/shelf-life-rules',
        summary: 'List shelf-life rules',
        description: 'Customer and sales-channel minimum residual shelf-life agreements, most specific first.',
        tags: ['Sales Shelf-Life Rules'],
        parameters: [
            new OA\Parameter(name: 'customer_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
            new OA\Parameter(name: 'sales_channel', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['GDO', 'PHARMA', 'HORECA', 'B2B', 'RETAIL'])),
            new OA\Parameter(name: 'stock_item_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
            new OA\Parameter(name: 'is_active', in: 'query', required: false, schema: new OA\Schema(type: 'boolean')),
            new OA\Parameter(name: 'page', in: 'query', required: false, schema: new OA\Schema(type: 'integer', default: 1)),
            new OA\Parameter(name: 'per_page', in: 'query', required: false, schema: new OA\Schema(type: 'integer', default: 25)),
        ],
        responses: [
            new OA\Response(response: 200, description: 'Paginated rules', content: new OA\JsonContent(properties: [
                new OA\Property(property: 'data', type: 'array', items: new OA\Items(type: 'object')),
                new OA\Property(property: 'meta', type: 'object'),
            ])),
            new OA\Response(response: 401, description: 'Unauthenticated'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'List shelf-life rules', tags: ['Sales'])]
    public function index(Request $request): JsonResponse
    {
        $query = CustomerShelfLifeRule::query()->with(self::RELATIONS)->orderByDesc('priority')->orderBy('created_at');

        foreach (['customer_id', 'sales_channel', 'stock_item_id'] as $filter) {
            if ($request->filled($filter)) {
                $query->where($filter, $request->query($filter));
            }
        }

        if ($request->filled('is_active')) {
            $query->where('is_active', $request->boolean('is_active'));
        }

        $page = $query->paginate(min(200, max(1, (int) $request->query('per_page', 25))));

        return response()->json([
            'data' => CustomerShelfLifeRuleResource::collection($page->getCollection())->resolve(),
            'meta' => [
                'current_page' => $page->currentPage(),
                'last_page' => $page->lastPage(),
                'per_page' => $page->perPage(),
                'total' => $page->total(),
            ],
        ]);
    }

    #[OA\Post(
        path: '/api/v1/sales/shelf-life-rules',
        summary: 'Create a shelf-life rule',
        description: 'Scope it to a customer or to a sales channel (optionally narrowed to an item or an item category) and set the minimum residual days and / or percent. Precedence when several rules match: customer + item, customer + category, customer, channel + item, channel + category, channel, then the item defaults.',
        tags: ['Sales Shelf-Life Rules'],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(
            required: ['enforcement_mode', 'reference_date_type'],
            properties: [
                new OA\Property(property: 'customer_id', type: 'string', format: 'uuid'),
                new OA\Property(property: 'sales_channel', type: 'string', enum: ['GDO', 'PHARMA', 'HORECA', 'B2B', 'RETAIL']),
                new OA\Property(property: 'stock_item_id', type: 'string', format: 'uuid'),
                new OA\Property(property: 'stock_item_category_id', type: 'string', format: 'uuid'),
                new OA\Property(property: 'min_residual_days', type: 'integer', example: 60),
                new OA\Property(property: 'min_residual_percent', type: 'number', example: 70),
                new OA\Property(property: 'enforcement_mode', type: 'string', enum: ['hard_block', 'warn_with_override']),
                new OA\Property(property: 'reference_date_type', type: 'string', enum: ['order_date', 'shipment_date', 'delivery_date']),
                new OA\Property(property: 'priority', type: 'integer'),
                new OA\Property(property: 'is_active', type: 'boolean'),
                new OA\Property(property: 'notes', type: 'string'),
            ]
        )),
        responses: [
            new OA\Response(response: 201, description: 'Rule created', content: new OA\JsonContent(type: 'object')),
            new OA\Response(response: 403, description: 'Forbidden'),
            new OA\Response(response: 422, description: 'Validation error'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Create a shelf-life rule', tags: ['Sales'])]
    public function store(StoreCustomerShelfLifeRuleRequest $request): JsonResponse
    {
        $rule = CustomerShelfLifeRule::create($request->validated() + [
            'is_active' => true,
        ]);

        return response()->json(new CustomerShelfLifeRuleResource($rule->load(self::RELATIONS)), 201);
    }

    #[OA\Get(
        path: '/api/v1/sales/shelf-life-rules/{id}',
        summary: 'Show a shelf-life rule',
        tags: ['Sales Shelf-Life Rules'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [
            new OA\Response(response: 200, description: 'The rule', content: new OA\JsonContent(type: 'object')),
            new OA\Response(response: 404, description: 'Rule not found'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Show a shelf-life rule', tags: ['Sales'])]
    public function show(string $id): JsonResponse
    {
        return response()->json(new CustomerShelfLifeRuleResource(CustomerShelfLifeRule::query()->with(self::RELATIONS)->findOrFail($id)));
    }

    #[OA\Put(
        path: '/api/v1/sales/shelf-life-rules/{id}',
        summary: 'Update a shelf-life rule',
        tags: ['Sales Shelf-Life Rules'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(type: 'object')),
        responses: [
            new OA\Response(response: 200, description: 'Rule updated', content: new OA\JsonContent(type: 'object')),
            new OA\Response(response: 403, description: 'Forbidden'),
            new OA\Response(response: 404, description: 'Rule not found'),
            new OA\Response(response: 422, description: 'Validation error'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Update a shelf-life rule', tags: ['Sales'])]
    public function update(string $id, StoreCustomerShelfLifeRuleRequest $request): JsonResponse
    {
        $rule = CustomerShelfLifeRule::query()->findOrFail($id);
        $rule->update($request->validated());

        return response()->json(new CustomerShelfLifeRuleResource($rule->refresh()->load(self::RELATIONS)));
    }

    #[OA\Delete(
        path: '/api/v1/sales/shelf-life-rules/{id}',
        summary: 'Delete a shelf-life rule',
        tags: ['Sales Shelf-Life Rules'],
        parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))],
        responses: [
            new OA\Response(response: 204, description: 'Rule deleted'),
            new OA\Response(response: 403, description: 'Forbidden'),
            new OA\Response(response: 404, description: 'Rule not found'),
        ]
    )]
    #[EnterpriseEndpoint(summary: 'Delete a shelf-life rule', tags: ['Sales'])]
    public function destroy(string $id): JsonResponse
    {
        Gate::authorize('inventory.manage');
        CustomerShelfLifeRule::query()->findOrFail($id)->delete();

        return response()->json(null, 204);
    }
}
