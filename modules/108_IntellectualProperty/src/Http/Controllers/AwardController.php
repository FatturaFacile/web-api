<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\IntellectualProperty\Application\Commands\CalculateInventorAwardCommand;
use Modules\IntellectualProperty\Application\Handlers\CalculateInventorAwardHandler;
use Modules\IntellectualProperty\Application\Services\InventorAwardService;
use Modules\IntellectualProperty\Application\Services\PortfolioService;
use Modules\IntellectualProperty\Http\Controllers\Concerns\InteractsWithIp;
use Modules\IntellectualProperty\Http\Requests\ActionRequest;
use Modules\IntellectualProperty\Http\Requests\AwardRequest;
use Modules\IntellectualProperty\Http\Requests\PayRequest;
use Modules\IntellectualProperty\Http\Resources\AwardResource;
use Modules\IntellectualProperty\Models\IpFamily;
use OpenApi\Attributes as OA;

/**
 * Employee inventors and their fair compensation (equo premio): Art. 64 CPI and Art. 332 CO.
 */
final class AwardController extends Controller
{
    use ApiResponse;
    use InteractsWithIp;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Post(path: '/api/v1/ip/awards/preview', operationId: 'ipAwardsPreview', summary: 'Calculate the fair award of an inventor without saving it', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Award calculation')])]
    public function preview(AwardRequest $request, CalculateInventorAwardHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', IpFamily::class);

        return $this->successResponse($handler->handle(new CalculateInventorAwardCommand(null, $request->validated(), false, $this->userId())), $this->message('award_calculated'));
    }

    #[OA\Get(path: '/api/v1/ip/families/{id}/awards', operationId: 'ipAwardsIndex', summary: 'Inventor awards of a family', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Awards')])]
    public function index(string $id, PortfolioService $portfolio, InventorAwardService $service): JsonResponse
    {
        Gate::authorize('view', $portfolio->family($id));

        return $this->successResponse(AwardResource::collection($service->forFamily($id)), $this->message('listed'));
    }

    #[OA\Post(path: '/api/v1/ip/families/{id}/awards', operationId: 'ipAwardsStore', summary: 'Calculate and save the award of an inventor of a family', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 201, description: 'Award')])]
    public function store(AwardRequest $request, string $id, PortfolioService $portfolio, CalculateInventorAwardHandler $handler): JsonResponse
    {
        Gate::authorize('update', $portfolio->family($id));
        $award = $handler->handle(new CalculateInventorAwardCommand($id, $request->validated(), true, $this->userId()));

        return $this->createdResponse(new AwardResource($award), $this->message('award_saved'));
    }

    #[OA\Put(path: '/api/v1/ip/awards/{id}', operationId: 'ipAwardsUpdate', summary: 'Change an award (calculated again)', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Award')])]
    public function update(AwardRequest $request, string $id, InventorAwardService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new AwardResource($service->update($id, $request->validated())), $this->message('award_saved'));
    }

    #[OA\Post(path: '/api/v1/ip/awards/{id}/approve', operationId: 'ipAwardsApprove', summary: 'Approve a calculated award', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Award')])]
    public function approve(ActionRequest $request, string $id, InventorAwardService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new AwardResource($service->approve($id)), $this->message('award_approved'));
    }

    #[OA\Post(path: '/api/v1/ip/awards/{id}/pay', operationId: 'ipAwardsPay', summary: 'Record the payment of an approved award', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Award')])]
    public function pay(PayRequest $request, string $id, InventorAwardService $service): JsonResponse
    {
        Gate::authorize('update', $service->find($id));

        return $this->successResponse(new AwardResource($service->pay($id, (string) $request->validated('paid_date'))), $this->message('award_paid'));
    }

    #[OA\Delete(path: '/api/v1/ip/awards/{id}', operationId: 'ipAwardsDestroy', summary: 'Delete an unpaid award', security: self::SECURITY, tags: ['Intellectual property'], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, InventorAwardService $service): JsonResponse
    {
        Gate::authorize('delete', $service->find($id));
        $service->delete($id);

        return $this->successResponse(null, $this->message('award_deleted'));
    }
}
