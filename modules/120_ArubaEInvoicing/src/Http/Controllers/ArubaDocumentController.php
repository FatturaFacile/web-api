<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Modules\ArubaEInvoicing\Application\Services\ArubaDocumentService;
use Modules\ArubaEInvoicing\Http\Controllers\Concerns\InteractsWithAruba;
use Modules\ArubaEInvoicing\Http\Requests\RequestDownloadRequest;
use Modules\ArubaEInvoicing\Http\Resources\ArubaDownloadResource;
use Modules\ArubaEInvoicing\Jobs\PollArubaDownloadJob;
use Modules\ArubaEInvoicing\Models\ArubaDownload;
use Modules\ArubaEInvoicing\Models\ArubaTransmission;

/**
 * Files of the invoices (original XML / P7M, ZIP, PDD for the legal preservation, readable preview) and the asynchronous bulk archives of Aruba.
 */
final class ArubaDocumentController extends Controller
{
    use InteractsWithAruba;

    public function __construct(private readonly ArubaDocumentService $documents) {}

    public function xml(string $direction, string $id): JsonResponse|Response
    {
        return $this->guard(function () use ($direction, $id): Response {
            $file = $this->documents->xml($this->configuration(), $this->transmission($direction, $id));
            $isP7m = str_ends_with(strtolower($file['filename']), '.p7m');

            return $this->download($file, $isP7m ? 'application/pkcs7-mime' : 'application/xml');
        });
    }

    /**
     * Readable rendering of the invoice (official stylesheet), as HTML to show in a sandboxed frame.
     */
    public function preview(string $direction, string $id): JsonResponse|Response
    {
        return $this->guard(fn (): JsonResponse => $this->successResponse(
            ['html' => $this->documents->preview($this->configuration(), $this->transmission($direction, $id))],
            $this->message('shown'),
        ));
    }

    public function zip(string $direction, string $id): JsonResponse|Response
    {
        return $this->guard(fn (): Response => $this->download($this->documents->zip($this->configuration(), $this->transmission($direction, $id)), 'application/zip'));
    }

    /**
     * Distribution package for the legal preservation. While Aruba does not have it yet the answer is 404.
     */
    public function pdd(string $direction, string $id): JsonResponse|Response
    {
        return $this->guard(fn (): Response => $this->download($this->documents->pdd($this->configuration(), $this->transmission($direction, $id)), 'application/zip'));
    }

    public function downloads(): JsonResponse
    {
        return $this->paged(ArubaDownload::query()->orderByDesc('requested_at')->paginate($this->perPage()), ArubaDownloadResource::class);
    }

    public function requestDownload(RequestDownloadRequest $request): JsonResponse|Response
    {
        return $this->guard(function () use ($request): JsonResponse {
            $configuration = $this->configuration();
            $download = $this->documents->requestDownload($configuration, (string) $request->validated('direction'), (array) $request->validated('ids'), (array) $request->validated('types'), $this->userId());
            PollArubaDownloadJob::dispatch((string) $configuration->tenant_id, $download->id)->delay(now()->addSeconds(10));

            return $this->successResponse(new ArubaDownloadResource($download), $this->message('download_requested'), Response::HTTP_ACCEPTED);
        });
    }

    /**
     * Status of an archive; each call also asks Aruba, so the client can poll it.
     */
    public function showDownload(string $id): JsonResponse|Response
    {
        return $this->guard(function () use ($id): JsonResponse {
            $download = ArubaDownload::query()->findOrFail($id);
            $download = $this->documents->pollDownload($this->configuration(), $download);

            return $this->successResponse(new ArubaDownloadResource($download), $this->message('shown'));
        });
    }

    public function downloadFile(string $id): JsonResponse|Response
    {
        $download = ArubaDownload::query()->findOrFail($id);
        $file = $this->documents->archive($download);

        if ($file === null) {
            return $this->problemDetailsResponse(__('aruba.errors.title.not_found'), __('aruba.errors.download_not_ready'), Response::HTTP_NOT_FOUND, 'aruba:download_not_ready');
        }

        return $this->download($file, 'application/zip');
    }

    private function transmission(string $direction, string $id): ArubaTransmission
    {
        return ArubaTransmission::query()->where('direction', $direction)->findOrFail($id);
    }
}
