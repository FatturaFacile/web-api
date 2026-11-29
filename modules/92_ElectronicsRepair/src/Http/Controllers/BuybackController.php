<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Response;
use Illuminate\Support\Facades\Gate;
use Modules\ElectronicsRepair\Application\Handlers\BuybackHandler;
use Modules\ElectronicsRepair\Application\Queries\RepairQueries;
use Modules\ElectronicsRepair\Application\Services\DocumentRenderer;
use Modules\ElectronicsRepair\Http\Controllers\Concerns\InteractsWithRepair;
use Modules\ElectronicsRepair\Http\Requests\RecordBuybackRequest;
use Modules\ElectronicsRepair\Http\Resources\BuybackResource;
use Modules\ElectronicsRepair\Models\BuybackRecord;
use OpenApi\Attributes as OA;

/**
 * Buyback of used or broken devices: the private purchase deed (data and PDF) and the destination of the device.
 */
final class BuybackController extends Controller
{
    use ApiResponse;
    use InteractsWithRepair;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/erepair/buybacks', operationId: 'erepairBuybacksIndex', summary: 'Purchase deeds of used devices', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Buybacks')])]
    public function index(RepairQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', BuybackRecord::class);

        return $this->paged($queries->buybacks($this->filters(), $this->perPage()), BuybackResource::class);
    }

    #[OA\Post(path: '/api/v1/erepair/buybacks', operationId: 'erepairBuybacksStore', summary: 'Buy a used device: IMEI check, deed number, margin VAT regime and destination (refurbish or parts)', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 201, description: 'Purchase deed')])]
    public function store(RecordBuybackRequest $request, BuybackHandler $handler): JsonResponse
    {
        Gate::authorize('create', BuybackRecord::class);

        return $this->createdResponse(new BuybackResource($handler->record($request->validated(), $this->userId())), $this->message('buyback_recorded'));
    }

    #[OA\Get(path: '/api/v1/erepair/buybacks/{id}/deed', operationId: 'erepairBuybacksDeed', summary: 'Printable private purchase deed (PDF, or HTML with ?format=html)', security: self::SECURITY, tags: ['Electronics repair'], responses: [new OA\Response(response: 200, description: 'Deed')])]
    public function deed(Request $request, string $id, DocumentRenderer $renderer, TenantContext $tenants): Response
    {
        $record = BuybackRecord::query()->findOrFail($id);
        Gate::authorize('view', $record);
        $buyer = (string) ($tenants->getTenant()?->legal_name ?? $tenants->getTenant()?->name ?? '');
        $locale = app()->getLocale();

        if ($request->query('format') === 'html') {
            return response($renderer->deedHtml($record, $locale, $buyer), 200, ['Content-Type' => 'text/html; charset=utf-8']);
        }

        return response($renderer->deedPdf($record, $locale, $buyer), 200, ['Content-Type' => 'application/pdf', 'Content-Disposition' => 'inline; filename="'.$record->deed_number.'.pdf"']);
    }
}
