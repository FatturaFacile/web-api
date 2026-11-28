<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Storage;
use Modules\ElectronicsRepair\Application\Handlers\PublicTrackingHandler;
use Modules\ElectronicsRepair\Application\Handlers\QuoteHandler;
use Modules\ElectronicsRepair\Http\Controllers\Concerns\InteractsWithRepair;
use Modules\ElectronicsRepair\Http\Requests\PublicQuoteAnswerRequest;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * Public, token-scoped customer pages: the live tracking page behind the QR code of the receipt and the 1-click approval of a microscope
 * quote. No sign-in; the unguessable token selects the company (see ResolvePublicRepair) and the requests are throttled by IP.
 */
final class PublicRepairController extends Controller
{
    use ApiResponse;
    use InteractsWithRepair;

    #[OA\Get(path: '/api/v1/erepair/public/tickets/{token}', operationId: 'erepairPublicTicket', summary: 'Live repair progress for the customer (QR code of the receipt)', tags: ['Electronics repair public'], parameters: [new OA\Parameter(name: 'token', in: 'path', required: true, schema: new OA\Schema(type: 'string'))], responses: [new OA\Response(response: 200, description: 'Progress'), new OA\Response(response: 404, description: 'Unknown ticket')])]
    public function ticket(string $token, PublicTrackingHandler $handler): JsonResponse
    {
        return $this->successResponse($handler->ticket($token), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/erepair/public/quotes/{token}', operationId: 'erepairPublicQuote', summary: 'The microscope finding and extra cost the customer is asked to approve', tags: ['Electronics repair public'], parameters: [new OA\Parameter(name: 'token', in: 'path', required: true, schema: new OA\Schema(type: 'string'))], responses: [new OA\Response(response: 200, description: 'Quote'), new OA\Response(response: 404, description: 'Unknown quote')])]
    public function quote(string $token, PublicTrackingHandler $handler): JsonResponse
    {
        return $this->successResponse($handler->quoteByToken($token), $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/erepair/public/quotes/{token}/photo', operationId: 'erepairPublicQuotePhoto', summary: 'The microscope photo of the quote', tags: ['Electronics repair public'], parameters: [new OA\Parameter(name: 'token', in: 'path', required: true, schema: new OA\Schema(type: 'string'))], responses: [new OA\Response(response: 200, description: 'Image'), new OA\Response(response: 404, description: 'Unknown quote')])]
    public function photo(string $token, PublicTrackingHandler $handler): StreamedResponse
    {
        $path = $handler->photoPath($token);
        abort_unless(Storage::disk('local')->exists($path), 404);

        return Storage::disk('local')->response($path, null, ['Cache-Control' => 'private, max-age=300']);
    }

    #[OA\Post(path: '/api/v1/erepair/public/quotes/{token}/approve', operationId: 'erepairPublicQuoteApprove', summary: '1-click approval of the extra cost', tags: ['Electronics repair public'], parameters: [new OA\Parameter(name: 'token', in: 'path', required: true, schema: new OA\Schema(type: 'string'))], responses: [new OA\Response(response: 200, description: 'Approved'), new OA\Response(response: 409, description: 'Already answered'), new OA\Response(response: 410, description: 'Link expired')])]
    public function approve(string $token, PublicQuoteAnswerRequest $request, QuoteHandler $handler, PublicTrackingHandler $view): JsonResponse
    {
        $handler->respond($token, true, $request->ip());

        return $this->successResponse($view->quoteByToken($token), $this->message('quote_approved'));
    }

    #[OA\Post(path: '/api/v1/erepair/public/quotes/{token}/reject', operationId: 'erepairPublicQuoteReject', summary: '1-click rejection of the extra cost', tags: ['Electronics repair public'], parameters: [new OA\Parameter(name: 'token', in: 'path', required: true, schema: new OA\Schema(type: 'string'))], responses: [new OA\Response(response: 200, description: 'Rejected'), new OA\Response(response: 409, description: 'Already answered'), new OA\Response(response: 410, description: 'Link expired')])]
    public function reject(string $token, PublicQuoteAnswerRequest $request, QuoteHandler $handler, PublicTrackingHandler $view): JsonResponse
    {
        $handler->respond($token, false, $request->ip());

        return $this->successResponse($view->quoteByToken($token), $this->message('quote_rejected'));
    }
}
