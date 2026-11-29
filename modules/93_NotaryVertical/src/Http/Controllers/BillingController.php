<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\NotaryVertical\Application\Services\DossierService;
use Modules\NotaryVertical\Application\Services\NotarialBillingService;
use Modules\NotaryVertical\Http\Controllers\Concerns\InteractsWithNotary;
use Modules\NotaryVertical\Http\Resources\BillingDocumentResource;
use OpenApi\Attributes as OA;

/**
 * Notarial quote (preventivo) and invoice (parcella art. 15) of a dossier.
 */
final class BillingController extends Controller
{
    use ApiResponse;
    use InteractsWithNotary;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Post(path: '/api/v1/notary/dossiers/{id}/billing/quote', operationId: 'notaryBillingQuote', summary: 'Itemised notarial quote of the dossier', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 201, description: 'Quote')])]
    public function quote(string $id, NotarialBillingService $service, DossierService $dossiers): JsonResponse
    {
        Gate::authorize('update', $dossiers->find($id));

        return $this->createdResponse(new BillingDocumentResource($service->quote($id, $this->userId())), $this->message('quote_created'));
    }

    #[OA\Post(path: '/api/v1/notary/dossiers/{id}/billing/invoice', operationId: 'notaryBillingInvoice', summary: 'Notarial invoice (FatturaPA in Italy, QR-bill in Switzerland) of a stipulated dossier', security: self::SECURITY, tags: ['Notary'], responses: [new OA\Response(response: 201, description: 'Invoice')])]
    public function invoice(string $id, NotarialBillingService $service, DossierService $dossiers): JsonResponse
    {
        Gate::authorize('update', $dossiers->find($id));

        return $this->createdResponse(new BillingDocumentResource($service->invoice($id, $this->userId())), $this->message('invoice_created'));
    }
}
