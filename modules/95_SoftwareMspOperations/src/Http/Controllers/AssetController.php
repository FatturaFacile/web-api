<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Gate;
use Modules\SoftwareMspOperations\Application\Services\AssetService;
use Modules\SoftwareMspOperations\Http\Controllers\Concerns\InteractsWithMsp;
use Modules\SoftwareMspOperations\Http\Requests\LinkAssetRequest;
use Modules\SoftwareMspOperations\Http\Requests\SaveAssetRequest;
use Modules\SoftwareMspOperations\Http\Requests\TransitionAssetRequest;
use Modules\SoftwareMspOperations\Http\Resources\AssetResource;
use Modules\SoftwareMspOperations\Models\CustomerItAsset;
use OpenApi\Attributes as OA;

/**
 * The customer CMDB: configuration items, their life cycle, the links to tickets and maintenance contracts, and the expiring warranties.
 */
final class AssetController extends Controller
{
    use ApiResponse;
    use InteractsWithMsp;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/msp/assets', operationId: 'mspAssetsIndex', summary: 'Customer IT assets', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Assets')])]
    public function index(AssetService $assets): JsonResponse
    {
        Gate::authorize('viewAny', CustomerItAsset::class);
        $page = $assets->search($this->filters(), $this->perPage());

        return $this->listed(AssetResource::collection($page->items())->resolve(), $this->pageMeta($page));
    }

    #[OA\Get(path: '/api/v1/msp/assets/expiring', operationId: 'mspAssetsExpiring', summary: 'Assets with an expiring warranty or maintenance', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Assets')])]
    public function expiring(Request $request, AssetService $assets): JsonResponse
    {
        Gate::authorize('viewAny', CustomerItAsset::class);
        $days = $request->query('days') !== null ? max(1, min(730, (int) $request->query('days'))) : null;

        return $this->listed(AssetResource::collection($assets->expiring($days))->resolve());
    }

    #[OA\Post(path: '/api/v1/msp/assets', operationId: 'mspAssetsStore', summary: 'Create an IT asset', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 201, description: 'Asset')])]
    public function store(SaveAssetRequest $request, AssetService $assets): JsonResponse
    {
        Gate::authorize('create', CustomerItAsset::class);

        return $this->createdResponse(new AssetResource($assets->create($request->validated(), $this->userId())), $this->message('asset_saved'));
    }

    #[OA\Get(path: '/api/v1/msp/assets/{id}', operationId: 'mspAssetsShow', summary: 'One IT asset with its tickets and contracts', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Asset')])]
    public function show(string $id, AssetService $assets): JsonResponse
    {
        Gate::authorize('viewAny', CustomerItAsset::class);

        return $this->successResponse($this->detail($assets, $assets->find($id)), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/msp/assets/{id}', operationId: 'mspAssetsUpdate', summary: 'Change an IT asset', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Asset')])]
    public function update(string $id, SaveAssetRequest $request, AssetService $assets): JsonResponse
    {
        Gate::authorize('update', $assets->find($id));

        return $this->successResponse(new AssetResource($assets->update($id, $request->validated(), $this->userId())), $this->message('asset_saved'));
    }

    #[OA\Delete(path: '/api/v1/msp/assets/{id}', operationId: 'mspAssetsDestroy', summary: 'Delete an IT asset', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, AssetService $assets): JsonResponse
    {
        Gate::authorize('delete', $assets->find($id));
        $assets->delete($id, $this->userId());

        return $this->successResponse(null, $this->message('asset_deleted'));
    }

    #[OA\Post(path: '/api/v1/msp/assets/{id}/transition', operationId: 'mspAssetsTransition', summary: 'Move an asset through its life cycle', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Asset')])]
    public function transition(string $id, TransitionAssetRequest $request, AssetService $assets): JsonResponse
    {
        Gate::authorize('update', $assets->find($id));

        return $this->successResponse(new AssetResource($assets->transition($id, (string) $request->validated('status'), $this->userId())), $this->message('asset_saved'));
    }

    #[OA\Post(path: '/api/v1/msp/assets/{id}/links', operationId: 'mspAssetsLink', summary: 'Link an asset to a ticket or a maintenance contract', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Asset')])]
    public function link(string $id, LinkAssetRequest $request, AssetService $assets): JsonResponse
    {
        Gate::authorize('update', $assets->find($id));
        $data = $request->validated();
        $assets->link($id, (string) $data['type'], (string) $data['id'], $this->userId());

        return $this->successResponse($this->detail($assets, $assets->find($id)), $this->message('asset_linked'));
    }

    #[OA\Delete(path: '/api/v1/msp/assets/{id}/links/{type}/{linkedId}', operationId: 'mspAssetsUnlink', summary: 'Remove a link of an asset', security: self::SECURITY, tags: ['MSP Operations'], responses: [new OA\Response(response: 200, description: 'Asset')])]
    public function unlink(string $id, string $type, string $linkedId, AssetService $assets): JsonResponse
    {
        Gate::authorize('update', $assets->find($id));
        $assets->unlink($id, $type, $linkedId);

        return $this->successResponse($this->detail($assets, $assets->find($id)), $this->message('asset_unlinked'));
    }

    /**
     * @return array<string, mixed>
     */
    private function detail(AssetService $assets, CustomerItAsset $asset): array
    {
        $links = $assets->linksOf($asset);

        return (new AssetResource($asset))->resolve() + [
            'tickets' => $links['tickets']->map(static fn ($ticket): array => ['id' => (string) $ticket->id, 'ticket_number' => $ticket->ticket_number, 'subject' => $ticket->getAttribute('subject'), 'status' => (string) $ticket->getAttribute('status')])->values()->all(),
            'contracts' => $links['contracts']->map(static fn ($contract): array => ['id' => (string) $contract->id, 'contract_number' => $contract->contract_number, 'name' => $contract->name])->values()->all(),
        ];
    }
}
