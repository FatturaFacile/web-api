<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Http\Controllers;

use App\Actions\Sdi\SendInvoiceToSdi;
use App\Exceptions\SdiProviderException;
use App\Http\Controllers\Controller;
use App\Models\Invoice;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Response;
use Modules\ArubaEInvoicing\Application\Services\ArubaFileStore;
use Modules\ArubaEInvoicing\Application\Services\ArubaUploadService;
use Modules\ArubaEInvoicing\Http\Controllers\Concerns\InteractsWithAruba;
use Modules\ArubaEInvoicing\Http\Requests\SendInvoiceViaArubaRequest;
use Modules\ArubaEInvoicing\Http\Requests\UploadInvoiceFileRequest;
use Modules\ArubaEInvoicing\Http\Resources\ArubaTransmissionResource;
use Modules\ArubaEInvoicing\Jobs\SendInvoiceViaArubaJob;
use Modules\ArubaEInvoicing\Jobs\UploadArubaInvoiceJob;
use Modules\ArubaEInvoicing\Models\ArubaTransmission;
use Modules\SDI\Enums\SdiChannel;
use Modules\SDI\Services\SdiGatewayManager;

/**
 * Active cycle: send an invoice of the application to the SDI through Aruba, or upload a FatturaPA file (XML to be signed by Aruba, or already signed).
 * The synchronous checks run first; the SDI answers asynchronously with notifications and status updates.
 */
final class ArubaUploadController extends Controller
{
    use InteractsWithAruba;

    public function __construct(
        private readonly ArubaUploadService $uploads,
        private readonly ArubaFileStore $files,
        private readonly SendInvoiceToSdi $sendToSdi,
        private readonly SdiGatewayManager $gateways,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * Synchronous checks only: size, name, XML, schema, transmitter data and self-invoice rules. Nothing is sent.
     */
    public function preflight(UploadInvoiceFileRequest $request, string $kind): JsonResponse
    {
        $problems = $this->uploads->preflight($request->content(), $request->fileName(), $kind === 'signed');

        return $this->successResponse(['valid' => $problems === [], 'problems' => $problems], $this->message($problems === [] ? 'preflight_ok' : 'preflight_failed'));
    }

    public function upload(UploadInvoiceFileRequest $request, string $kind): JsonResponse|Response
    {
        return $this->guard(function () use ($request, $kind): JsonResponse {
            $configuration = $this->configuration();
            $signed = $kind === 'signed';

            if ($request->boolean('queue') && ! $request->boolean('dry_run')) {
                // The preflight still runs now, so a wrong file is refused at once.
                $problems = $this->uploads->preflight($request->content(), $request->fileName(), $signed);

                if ($problems !== []) {
                    return $this->successResponse(['valid' => false, 'problems' => $problems], $this->message('preflight_failed'), Response::HTTP_UNPROCESSABLE_ENTITY);
                }

                $path = $this->files->put((string) $configuration->tenant_id, 'uploads', $request->fileName(), $request->content());
                UploadArubaInvoiceJob::dispatch((string) $configuration->tenant_id, $path, $request->fileName(), $signed, $this->userId());

                return $this->successResponse(null, $this->message('upload_queued'), Response::HTTP_ACCEPTED);
            }

            $options = [
                'dry_run' => $request->boolean('dry_run'),
                'skip_extra_schema' => $request->boolean('skip_extra_schema'),
                'sender_vat' => $request->input('sender_vat'),
                'user_id' => $this->userId(),
            ];

            $result = $signed
                ? $this->uploads->uploadSigned($configuration, $request->fileName(), $request->content(), $options)
                : $this->uploads->uploadUnsigned($configuration, $request->fileName(), $request->content(), $options);

            return $this->successResponse([
                'dry_run' => $result['dry_run'],
                'upload_file_name' => $result['upload_file_name'],
                'transmission' => $result['transmission'] === null ? null : new ArubaTransmissionResource($result['transmission']),
            ], $this->message($result['dry_run'] ? 'dry_run_ok' : 'uploaded'), $result['dry_run'] ? Response::HTTP_OK : Response::HTTP_CREATED);
        });
    }

    /**
     * Send an invoice of the application to the SDI through Aruba. The invoice engine builds the FatturaPA XML, runs its own preflight and keeps the
     * SDI status of the invoice; the transmission is added to the Aruba ledger.
     */
    public function sendInvoice(SendInvoiceViaArubaRequest $request, string $invoice): JsonResponse|Response
    {
        return $this->guard(function () use ($request, $invoice): JsonResponse {
            $configuration = $this->configuration();
            $record = Invoice::query()->findOrFail($invoice);
            $this->authorize('sendSdi', $record);

            if ($this->gateways->channelFor($this->tenantContext->getTenant()) !== SdiChannel::Aruba) {
                return $this->problemDetailsResponse(__('aruba.errors.title.configuration'), __('aruba.errors.channel_not_aruba'), Response::HTTP_UNPROCESSABLE_ENTITY, 'aruba:channel_not_aruba');
            }

            if ($request->boolean('queue')) {
                SendInvoiceViaArubaJob::dispatch((string) $configuration->tenant_id, $record->id);

                return $this->successResponse(null, $this->message('send_queued'), Response::HTTP_ACCEPTED);
            }

            try {
                $metadata = $this->sendToSdi->execute($record);
            } catch (SdiProviderException $e) {
                return $this->problemDetailsResponse(__('sdi.send_failed_title'), $e->getMessage(), Response::HTTP_BAD_GATEWAY);
            }

            $transmission = ArubaTransmission::query()->where('direction', ArubaTransmission::Out)->where('filename', (string) $metadata->sdi_identifier)->first();
            $transmission?->forceFill(['invoice_id' => $record->id, 'created_by' => $this->userId()])->save();

            return $this->successResponse([
                'sdi_status' => $metadata->sdi_status,
                'file_name' => $metadata->file_name,
                'transmission' => $transmission === null ? null : new ArubaTransmissionResource($transmission),
            ], $this->message('sent'), Response::HTTP_CREATED);
        });
    }
}
