<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Controllers\Enterprise;

use App\Exceptions\BusinessRuleException;
use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Modules\Inventory\Models\WarehouseBin;
use Modules\Wms\Enterprise\Models\WmsLoadUnit;
use Modules\Wms\Enterprise\Services\LoadUnitMetrics;
use Modules\Wms\Enterprise\Services\LoadUnitService;
use Modules\Wms\Http\Controllers\Concerns\InteractsWithWms;
use Modules\Wms\Http\Requests\Enterprise\LoadUnitContentRequest;
use Modules\Wms\Http\Requests\Enterprise\LoadUnitLinkRequest;
use Modules\Wms\Http\Requests\Enterprise\LoadUnitMoveRequest;
use Modules\Wms\Http\Requests\Enterprise\LoadUnitSealRequest;
use Modules\Wms\Http\Requests\Enterprise\LoadUnitSplitRequest;
use Modules\Wms\Http\Resources\Enterprise\LoadUnitResource;
use OpenApi\Attributes as OA;

/**
 * State-changing operations on a load unit: pack, unpack, nest, unnest, move, split, merge, seal.
 */
final class LoadUnitActionController extends Controller
{
    use InteractsWithWms;

    public function __construct(
        private readonly LoadUnitService $service,
        private readonly LoadUnitMetrics $metrics,
    ) {}

    #[OA\Post(path: '/api/v1/wms/load-units/{id}/pack', operationId: 'packWmsLoadUnit', description: 'Packs stock of the bin of the unit into it.', summary: 'Pack stock into a load unit', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Load unit'),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function pack(LoadUnitContentRequest $request, string $id): LoadUnitResource
    {
        $unit = $this->resolve('update', $id);
        $data = $request->validated();

        return $this->respond($this->service->pack($unit, $data['stock_item_id'], $data['lot_id'] ?? null, (string) $data['quantity']));
    }

    #[OA\Post(path: '/api/v1/wms/load-units/{id}/unpack', operationId: 'unpackWmsLoadUnit', description: 'Removes a quantity of stock from the unit; the stock stays in the bin.', summary: 'Unpack stock from a load unit', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Load unit'),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function unpack(LoadUnitContentRequest $request, string $id): LoadUnitResource
    {
        $unit = $this->resolve('update', $id);
        $data = $request->validated();

        return $this->respond($this->service->unpack($unit, $data['stock_item_id'], $data['lot_id'] ?? null, (string) $data['quantity']));
    }

    #[OA\Post(path: '/api/v1/wms/load-units/{id}/nest', operationId: 'nestWmsLoadUnit', description: 'Puts the unit inside a carrier unit (pallet, roll cage) of the same bin.', summary: 'Nest a load unit', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Load unit'),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function nest(LoadUnitLinkRequest $request, string $id): LoadUnitResource
    {
        $child = $this->resolve('update', $id);
        $parent = $this->resolve('update', (string) $request->validated('target_load_unit_id'));

        return $this->respond($this->service->nest($child, $parent));
    }

    #[OA\Post(path: '/api/v1/wms/load-units/{id}/unnest', operationId: 'unnestWmsLoadUnit', description: 'Takes the unit out of its carrier unit.', summary: 'Unnest a load unit', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Load unit'),
    ])]
    public function unnest(string $id): LoadUnitResource
    {
        return $this->respond($this->service->unnest($this->resolve('update', $id)));
    }

    #[OA\Post(path: '/api/v1/wms/load-units/{id}/move', operationId: 'moveWmsLoadUnit', description: 'Moves the unit with everything nested in it to a bin as one atomic operation: one ledger movement per content line.', summary: 'Move a load unit', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Load unit'),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function move(LoadUnitMoveRequest $request, string $id): LoadUnitResource
    {
        $unit = $this->resolve('update', $id);
        $data = $request->validated();
        $source = $unit->bin_id !== null ? WarehouseBin::query()->find($unit->bin_id) : null;

        if (isset($data['scanned_source_barcode']) && ($source === null || strcasecmp((string) $source->barcode, (string) $data['scanned_source_barcode']) !== 0)) {
            throw new BusinessRuleException(__('wms_enterprise.errors.scan_mismatch'));
        }

        $destination = WarehouseBin::query()->with('rack.aisle.zone')->findOrFail($data['destination_bin_id']);

        return $this->respond($this->service->move($unit, $destination, $request->user()?->id !== null ? (string) $request->user()->id : null));
    }

    #[OA\Post(path: '/api/v1/wms/load-units/{id}/split', operationId: 'splitWmsLoadUnit', description: 'Moves quantities off the unit into a new unit of the same bin.', summary: 'Split a load unit', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 201, description: 'New load unit'),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function split(LoadUnitSplitRequest $request, string $id): JsonResponse
    {
        $unit = $this->resolve('update', $id);
        $data = $request->validated();
        $new = $this->service->split($unit, $data['lines'], isset($data['container_type']) ? ['container_type' => $data['container_type']] : []);

        return $this->respond($new)->response()->setStatusCode(201);
    }

    #[OA\Post(path: '/api/v1/wms/load-units/{id}/merge', operationId: 'mergeWmsLoadUnit', description: 'Merges the unit into the target unit of the same bin; the source is consumed.', summary: 'Merge load units', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Target load unit'),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function merge(LoadUnitLinkRequest $request, string $id): LoadUnitResource
    {
        $source = $this->resolve('update', $id);
        $target = $this->resolve('update', (string) $request->validated('target_load_unit_id'));

        return $this->respond($this->service->merge($source, $target));
    }

    #[OA\Post(path: '/api/v1/wms/load-units/{id}/seal', operationId: 'sealWmsLoadUnit', description: 'Seals the unit, with an optional seal number.', summary: 'Seal a load unit', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Load unit'),
        new OA\Response(ref: '#/components/responses/WmsHubUnprocessable', response: 422),
    ])]
    public function seal(LoadUnitSealRequest $request, string $id): LoadUnitResource
    {
        return $this->respond($this->service->seal($this->resolve('update', $id), $request->validated('seal_number')));
    }

    #[OA\Post(path: '/api/v1/wms/load-units/{id}/reopen', operationId: 'reopenWmsLoadUnit', description: 'Breaks the seal of a sealed unit.', summary: 'Reopen a load unit', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Load unit'),
    ])]
    public function reopen(string $id): LoadUnitResource
    {
        return $this->respond($this->service->reopen($this->resolve('update', $id)));
    }

    #[OA\Post(path: '/api/v1/wms/load-units/{id}/damage', operationId: 'damageWmsLoadUnit', description: 'Declares the unit damaged.', summary: 'Mark a load unit damaged', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['WMS Enterprise'], parameters: [new OA\Parameter(ref: '#/components/parameters/WmsId')], responses: [
        new OA\Response(response: 200, description: 'Load unit'),
    ])]
    public function damage(LoadUnitSealRequest $request, string $id): LoadUnitResource
    {
        return $this->respond($this->service->markDamaged($this->resolve('update', $id), $request->validated('notes')));
    }

    private function resolve(string $ability, string $id): WmsLoadUnit
    {
        $unit = WmsLoadUnit::query()->findOrFail($id);
        $this->authorize($ability, $unit);

        return $unit;
    }

    private function respond(WmsLoadUnit $unit): LoadUnitResource
    {
        $unit->load(['bin:id,code,barcode', 'warehouse:id,code,name']);
        $unit->setAttribute('metrics', $this->metrics->rollup($unit));

        return new LoadUnitResource($unit);
    }
}
