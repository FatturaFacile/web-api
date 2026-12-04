<?php

declare(strict_types=1);

namespace Modules\Esterometro\Services;

use App\Contracts\SdiProvider;
use App\Models\Tenant;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\Storage;
use Modules\Esterometro\Domain\Enums\SdiTransmissionStatus;
use Modules\Esterometro\Domain\Enums\SelfInvoiceStatus;
use Modules\Esterometro\Exceptions\EsterometroException;
use Modules\Esterometro\Models\SelfInvoice;
use Modules\Esterometro\Models\SelfInvoiceSdiLog;
use Modules\Esterometro\Models\SelfInvoiceSetting;
use Modules\SDI\Models\SdiConfiguration;
use Modules\SDI\Services\DigitalSignatureService;
use Throwable;

/**
 * Signs and transmits TD16–TD28 self-invoice XML via SDI and processes RC/NS notifications.
 */
final class SelfInvoiceSdiDispatcherService
{
    public function __construct(
        private readonly SelfInvoiceGeneratorService $generator,
        private readonly DigitalSignatureService $signatureService,
        private readonly SdiProvider $sdiProvider,
        private readonly SelfInvoiceEnvelopeRecorder $envelopes,
    ) {}

    public function dispatch(SelfInvoice $selfInvoice, ?string $actorUserId = null): SelfInvoice
    {
        if (in_array($selfInvoice->status, [SelfInvoiceStatus::SentToSdi, SelfInvoiceStatus::DeliveredRc, SelfInvoiceStatus::Cancelled], true)) {
            throw EsterometroException::invalidStateTransition($selfInvoice->status->value, SelfInvoiceStatus::SentToSdi->value);
        }

        $selfInvoice = $this->generator->validateAndBuildXml($selfInvoice, $actorUserId, true);
        $tenant = Tenant::query()->find($selfInvoice->tenant_id);
        if ($tenant === null) {
            throw EsterometroException::missingTenantFiscalData('tenant');
        }

        $xml = (string) $selfInvoice->xml_content;
        $vatDigits = preg_replace('/[^A-Z0-9]/i', '', strtoupper((string) ($tenant->vat_number ?? $tenant->tax_id ?? ''))) ?? '';
        if (str_starts_with($vatDigits, 'IT') && strlen($vatDigits) > 2) {
            $vatDigits = substr($vatDigits, 2);
        }
        if ($vatDigits === '') {
            throw EsterometroException::missingTenantFiscalData('vat_number');
        }
        $progressive = $selfInvoice->sdi_progressive ?: str_pad((string) $selfInvoice->sequential_number, 5, '0', STR_PAD_LEFT);
        $fileName = "IT{$vatDigits}_{$progressive}.xml";
        $payloadToSend = $xml;
        $signedPath = null;

        $settings = SelfInvoiceSetting::query()->where('tenant_id', $selfInvoice->tenant_id)->first();
        $signatureFormat = $settings->signature_format ?? 'none';

        if ($signatureFormat !== 'none') {
            $sdiConfig = SdiConfiguration::query()->where('tenant_id', $selfInvoice->tenant_id)->first();
            if ($sdiConfig !== null) {
                $signed = $this->signatureService->sign($sdiConfig, $xml, $fileName, $signatureFormat);
                $fileName = $signed->fileName;
                $payloadToSend = $signed->content;
                $signedPath = "esterometro/{$selfInvoice->tenant_id}/{$fileName}";
                Storage::disk('local')->put($signedPath, $payloadToSend);
            }
        }

        $prevStatus = $selfInvoice->status->value;
        $selfInvoice->forceFill([
            'status' => SelfInvoiceStatus::PendingSend,
            'sdi_status' => SdiTransmissionStatus::PendingSend,
            'sdi_filename' => $fileName,
            'signed_storage_path' => $signedPath,
        ])->save();

        try {
            $result = $this->sdiProvider->send($fileName, $payloadToSend);
            $sdiUuid = $result['uuid'];

            $selfInvoice->forceFill([
                'status' => SelfInvoiceStatus::SentToSdi,
                'sdi_status' => SdiTransmissionStatus::SentToSdi,
                'sdi_identificativo' => $sdiUuid !== '' ? $sdiUuid : $selfInvoice->sdi_identificativo,
                'sent_at' => Carbon::now(),
                'rejected_at' => null,
                'rejection_code' => null,
                'rejection_description' => null,
            ])->save();

            $this->recordEnvelope(fn () => $this->envelopes->recordSent($selfInvoice, $fileName, $xml, $signedPath, $sdiUuid));

            SelfInvoiceSdiLog::create([
                'tenant_id' => $selfInvoice->tenant_id,
                'self_invoice_id' => $selfInvoice->id,
                'event_type' => 'SENT_TO_SDI',
                'from_status' => $prevStatus,
                'to_status' => SelfInvoiceStatus::SentToSdi->value,
                'sdi_identificativo' => $sdiUuid,
                'sdi_filename' => $fileName,
                'raw_payload' => json_encode($result, JSON_THROW_ON_ERROR),
                'created_by' => $actorUserId,
            ]);
        } catch (Throwable $e) {
            $selfInvoice->forceFill([
                'status' => SelfInvoiceStatus::FailedTransmission,
                'sdi_status' => SdiTransmissionStatus::FailedTransmission,
                'rejection_description' => $e->getMessage(),
            ])->save();

            $this->recordEnvelope(fn () => $this->envelopes->recordFailure($selfInvoice, $fileName, $xml, $signedPath, $e->getMessage()));

            SelfInvoiceSdiLog::create([
                'tenant_id' => $selfInvoice->tenant_id,
                'self_invoice_id' => $selfInvoice->id,
                'event_type' => 'TRANSMISSION_FAILED',
                'from_status' => $prevStatus,
                'to_status' => SelfInvoiceStatus::FailedTransmission->value,
                'sdi_filename' => $fileName,
                'error_description' => $e->getMessage(),
                'created_by' => $actorUserId,
            ]);

            throw EsterometroException::sdiDispatchFailed($e->getMessage());
        }

        return $selfInvoice->fresh(['lines', 'sdiLogs']) ?? $selfInvoice;
    }

    /**
     * Process an incoming SDI receipt. Receipts come from the manual endpoint and from the poll and webhook (through the
     * envelope of the self-invoice, see {@see SelfInvoiceEnvelopeRecorder}); the same code handles both.
     *
     * - RC delivered and DT deadline passed (delivered by tacit acceptance): the self-invoice is delivered.
     * - NS discarded by SDI: the self-invoice is rejected and can be corrected and sent again.
     * - MC and AT (not delivered, delivery attested): the file is valid and waits in the area of the company, which is
     *   also the recipient of a self-invoice, so the status stays "sent" and the receipt is kept in the history.
     * - NE, NEC1, NEC2, EC (outcome of the recipient) and MT, SE (metadata, discarded outcome): history only.
     *
     * A receipt of a transmission that is not the current one, a repeated receipt and a receipt that would move a final
     * status (delivered, rejected) are logged and change nothing.
     */
    public function handleNotification(
        SelfInvoice $selfInvoice,
        string $notificationType,
        ?string $sdiIdentificativo = null,
        ?string $errorCode = null,
        ?string $errorDescription = null,
        ?string $rawPayload = null,
    ): SelfInvoice {
        $normalized = strtoupper(trim($notificationType));
        $fromStatus = $selfInvoice->status->value;

        if (
            $sdiIdentificativo !== null && $sdiIdentificativo !== ''
            && $selfInvoice->sdi_identificativo !== null && $selfInvoice->sdi_identificativo !== ''
            && $sdiIdentificativo !== $selfInvoice->sdi_identificativo
        ) {
            $this->logReceipt($selfInvoice, 'RECEIPT_STALE_IGNORED', $fromStatus, $fromStatus, $normalized, $errorCode, $errorDescription, $rawPayload);

            return $selfInvoice->fresh(['lines', 'sdiLogs']) ?? $selfInvoice;
        }

        switch ($normalized) {
            case 'RC':
            case 'DT':
                if ($selfInvoice->status === SelfInvoiceStatus::DeliveredRc) {
                    break;
                }

                if (in_array($selfInvoice->status, [SelfInvoiceStatus::RejectedNs, SelfInvoiceStatus::Cancelled], true)) {
                    $this->logReceipt($selfInvoice, 'RECEIPT_OUT_OF_ORDER', $fromStatus, $fromStatus, $normalized, $errorCode, $errorDescription, $rawPayload);
                    break;
                }

                $selfInvoice->forceFill([
                    'status' => SelfInvoiceStatus::DeliveredRc,
                    'sdi_status' => SdiTransmissionStatus::DeliveredRc,
                    'sdi_identificativo' => $sdiIdentificativo ?: $selfInvoice->sdi_identificativo,
                    'delivered_at' => Carbon::now(),
                    'rejection_code' => null,
                    'rejection_description' => null,
                ])->save();

                $this->logReceipt($selfInvoice, $normalized === 'RC' ? 'RECEIPT_RC' : 'RECEIPT_DT', $fromStatus, SelfInvoiceStatus::DeliveredRc->value, $normalized, null, null, $rawPayload);
                break;

            case 'NS':
                if ($selfInvoice->status === SelfInvoiceStatus::RejectedNs) {
                    break;
                }

                if (in_array($selfInvoice->status, [SelfInvoiceStatus::DeliveredRc, SelfInvoiceStatus::Cancelled], true)) {
                    $this->logReceipt($selfInvoice, 'RECEIPT_OUT_OF_ORDER', $fromStatus, $fromStatus, $normalized, $errorCode, $errorDescription, $rawPayload);
                    break;
                }

                $selfInvoice->forceFill([
                    'status' => SelfInvoiceStatus::RejectedNs,
                    'sdi_status' => SdiTransmissionStatus::RejectedNs,
                    'sdi_identificativo' => $sdiIdentificativo ?: $selfInvoice->sdi_identificativo,
                    'rejected_at' => Carbon::now(),
                    'rejection_code' => $errorCode ?: 'NS',
                    'rejection_description' => $errorDescription ?: 'Notifica di Scarto ricevuta da SDI.',
                ])->save();

                $this->logReceipt($selfInvoice, 'REJECTION_NS', $fromStatus, SelfInvoiceStatus::RejectedNs->value, $normalized, $errorCode ?: 'NS', $errorDescription, $rawPayload);
                break;

            case 'MC':
            case 'AT':
            case 'MT':
            case 'SE':
            case 'NE':
            case 'NEC1':
            case 'NEC2':
            case 'EC':
                $event = match (true) {
                    $normalized === 'MC' => 'RECEIPT_MC',
                    $normalized === 'AT' => 'RECEIPT_AT',
                    $normalized === 'MT' => 'RECEIPT_MT',
                    $normalized === 'SE' => 'RECEIPT_SE',
                    $normalized === 'NEC2' || str_contains((string) $errorDescription, 'EC02') => 'OUTCOME_REFUSED',
                    default => 'OUTCOME_ACCEPTED',
                };

                $this->logReceipt($selfInvoice, $event, $fromStatus, $fromStatus, $normalized, $errorCode, $errorDescription, $rawPayload);
                break;

            default:
                // Unknown receipt codes: nothing to apply and nothing to keep.
                break;
        }

        return $selfInvoice->fresh(['lines', 'sdiLogs']) ?? $selfInvoice;
    }

    /**
     * The envelope is bookkeeping for the receipts: a failure to write it never turns an accepted transmission into a
     * failed one, and is reported instead.
     */
    private function recordEnvelope(callable $record): void
    {
        try {
            $record();
        } catch (Throwable $envelopeError) {
            report($envelopeError);
        }
    }

    private function logReceipt(
        SelfInvoice $selfInvoice,
        string $eventType,
        string $fromStatus,
        string $toStatus,
        string $notificationType,
        ?string $errorCode,
        ?string $errorDescription,
        ?string $rawPayload,
    ): void {
        SelfInvoiceSdiLog::create([
            'tenant_id' => $selfInvoice->tenant_id,
            'self_invoice_id' => $selfInvoice->id,
            'event_type' => $eventType,
            'from_status' => $fromStatus,
            'to_status' => $toStatus,
            'sdi_identificativo' => $selfInvoice->sdi_identificativo,
            'sdi_filename' => $selfInvoice->sdi_filename,
            'error_code' => $errorCode,
            'error_description' => $errorDescription,
            'raw_payload' => $rawPayload ?? $notificationType,
        ]);
    }
}
