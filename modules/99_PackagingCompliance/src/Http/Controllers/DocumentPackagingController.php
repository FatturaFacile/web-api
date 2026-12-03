<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PackagingCompliance\Application\Commands\AppendEnvironmentalContributionsToInvoiceCommand;
use Modules\PackagingCompliance\Application\Commands\AppendEnvironmentalContributionsToInvoiceHandler;
use Modules\PackagingCompliance\Application\Services\DocumentPackagingService;
use Modules\PackagingCompliance\Http\Controllers\Concerns\InteractsWithPackaging;
use Modules\PackagingCompliance\Http\Resources\LedgerEntryResource;
use Modules\PackagingCompliance\Models\EnvironmentalContributionEntry;
use OpenApi\Attributes as OA;

/**
 * The packaging side of a delivery note and of a sales invoice.
 */
final class DocumentPackagingController extends Controller
{
    use ApiResponse;
    use InteractsWithPackaging;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/ddt/{id}/packaging', operationId: 'packagingDeliveryNoteShow', summary: 'Contributions its goods would carry and the returnable containers of a delivery note', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 200, description: 'Packaging of the delivery note')])]
    public function deliveryNote(string $id, DocumentPackagingService $service): JsonResponse
    {
        Gate::authorize('viewAny', EnvironmentalContributionEntry::class);
        $summary = $service->deliveryNote($id);

        return $this->successResponse([
            'document_id' => $id,
            'document_type' => 'delivery_note',
            'country' => $summary['country'],
            'contributions' => $summary['contributions'],
            'display_mode' => $summary['display_mode'],
            'notices' => $summary['notices'],
            'returnables' => LedgerEntryResource::collection($summary['returnables']),
        ], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/ddt/{id}/packaging/suggestions', operationId: 'packagingDeliveryNoteSuggestions', summary: 'Returnable containers the packaging specifications of the goods call for', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 200, description: 'Suggestions')])]
    public function suggestions(string $id, DocumentPackagingService $service): JsonResponse
    {
        Gate::authorize('viewAny', EnvironmentalContributionEntry::class);

        return $this->successResponse(['containers' => $service->suggestions($id)], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/invoices/{id}/packaging', operationId: 'packagingInvoiceShow', summary: 'Booked contributions, deposit lines and legal notices of a sales invoice', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 200, description: 'Packaging of the invoice')])]
    public function invoice(string $id, DocumentPackagingService $service): JsonResponse
    {
        Gate::authorize('viewAny', EnvironmentalContributionEntry::class);

        return $this->successResponse($service->invoice($id), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/invoices/{id}/packaging/recalculate', operationId: 'packagingInvoiceRecalculate', summary: 'Recalculate the environmental and packaging lines of a draft sales invoice', security: self::SECURITY, tags: ['Packaging compliance'], responses: [new OA\Response(response: 200, description: 'Packaging of the invoice')])]
    public function recalculate(string $id, AppendEnvironmentalContributionsToInvoiceHandler $handler, DocumentPackagingService $service): JsonResponse
    {
        Gate::authorize('create', EnvironmentalContributionEntry::class);
        $handler->handle(new AppendEnvironmentalContributionsToInvoiceCommand($id, $this->userId()));

        return $this->successResponse($service->invoice($id), $this->message('recalculated'));
    }
}
