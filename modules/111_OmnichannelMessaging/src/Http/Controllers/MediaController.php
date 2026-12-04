<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Support\Facades\Storage;
use Modules\OmnichannelMessaging\Application\Services\DocumentAttachmentService;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\StreamedResponse;

/**
 * Serves the PDF of a message to the gateway (WhatsApp, Telegram) or the customer (SMS link) through a temporary signed URL; the signature is the only
 * credential and expires with the link.
 */
final class MediaController extends Controller
{
    public function __construct(private readonly DocumentAttachmentService $attachments) {}

    #[OA\Get(path: '/api/webhooks/omnichannel/media/{log}', operationId: 'omnichannelMedia', summary: 'Signed, temporary download of the PDF attached to a message', tags: ['Omnichannel Webhooks'], parameters: [new OA\Parameter(name: 'log', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The PDF'), new OA\Response(response: 403, description: 'Invalid or expired signature'), new OA\Response(response: 404, description: 'No attachment')])]
    public function __invoke(string $log): StreamedResponse
    {
        $message = $this->attachments->locate($log);

        abort_if($message === null || $message->attachment_storage_path === null || ! Storage::disk($this->attachments->disk())->exists($message->attachment_storage_path), 404);

        return Storage::disk($this->attachments->disk())->response($message->attachment_storage_path, basename($message->attachment_storage_path), ['Content-Type' => 'application/pdf']);
    }
}
