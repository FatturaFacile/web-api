<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\GoodsReceiving\Http\Controllers\Concerns\InteractsWithGoodsReceiving;
use Modules\GoodsReceiving\Models\GoodsReceipt;
use Modules\GoodsReceiving\Services\GoodsReceivingLookupService;
use Modules\GoodsReceiving\Services\PurchaseOrderLookupService;
use OpenApi\Attributes as OA;

/**
 * Purchase order lookup (number, supplier, SKU, scanned barcode) and the small lookups of the receiving workbench.
 */
final class GoodsReceivingLookupController extends Controller
{
    use ApiResponse;
    use InteractsWithGoodsReceiving;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/goods-receipts/po-lookup', operationId: 'goodsReceivingPoLookup', summary: 'Open purchase orders by number, supplier, SKU or scanned PO / DDT barcode, with open quantities and tracking requirements', security: self::SECURITY, tags: ['Goods Receiving'], responses: [new OA\Response(response: 200, description: 'Open purchase orders')])]
    public function purchaseOrders(PurchaseOrderLookupService $service): JsonResponse
    {
        Gate::authorize('viewAny', GoodsReceipt::class);

        return $this->successResponse($service->lookup(
            request()->query('q') !== null ? (string) request()->query('q') : null,
            request()->query('barcode') !== null ? (string) request()->query('barcode') : null,
            request()->query('supplier_id') !== null ? (string) request()->query('supplier_id') : null,
        ), $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/goods-receipts/lookups/warehouses', operationId: 'goodsReceivingLookupWarehouses', summary: 'Active warehouses', security: self::SECURITY, tags: ['Goods Receiving'], responses: [new OA\Response(response: 200, description: 'Warehouses')])]
    public function warehouses(GoodsReceivingLookupService $service): JsonResponse
    {
        Gate::authorize('viewAny', GoodsReceipt::class);

        return $this->successResponse($service->warehouses(), $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/goods-receipts/lookups/locations', operationId: 'goodsReceivingLookupLocations', summary: 'Storage locations of a warehouse', security: self::SECURITY, tags: ['Goods Receiving'], responses: [new OA\Response(response: 200, description: 'Locations')])]
    public function locations(GoodsReceivingLookupService $service): JsonResponse
    {
        Gate::authorize('viewAny', GoodsReceipt::class);

        return $this->successResponse($service->locations((string) request()->query('warehouse_id')), $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/goods-receipts/lookups/suppliers', operationId: 'goodsReceivingLookupSuppliers', summary: 'Suppliers by name or code', security: self::SECURITY, tags: ['Goods Receiving'], responses: [new OA\Response(response: 200, description: 'Suppliers')])]
    public function suppliers(GoodsReceivingLookupService $service): JsonResponse
    {
        Gate::authorize('viewAny', GoodsReceipt::class);

        return $this->successResponse($service->suppliers(request()->query('q') !== null ? (string) request()->query('q') : null), $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/goods-receipts/lookups/items', operationId: 'goodsReceivingLookupItems', summary: 'Stock items by SKU, name or barcode', security: self::SECURITY, tags: ['Goods Receiving'], responses: [new OA\Response(response: 200, description: 'Items')])]
    public function items(GoodsReceivingLookupService $service): JsonResponse
    {
        Gate::authorize('viewAny', GoodsReceipt::class);

        return $this->successResponse($service->items(request()->query('q') !== null ? (string) request()->query('q') : null), $this->message('listed'));
    }
}
