<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Application\Services;

use Illuminate\Support\Str;
use Illuminate\Validation\ValidationException;
use Modules\ArubaEInvoicing\Domain\Enums\ArubaInvoiceStatus;
use Modules\ArubaEInvoicing\Domain\Exceptions\ArubaApiException;
use Modules\ArubaEInvoicing\Infrastructure\ArubaClient;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;
use Modules\ArubaEInvoicing\Models\ArubaEsitoCommittente;
use Modules\ArubaEInvoicing\Models\ArubaTransmission;

/**
 * Buyer outcome (chapter 11): EC01 accepts and EC02 refuses an invoice received from a public administration or an eligible counterpart. Only for
 * received FatturaPA invoices younger than 15 days; each outcome is sent once and its processing is followed until Aruba and the SDI have answered.
 */
final class ArubaEsitoCommittenteService
{
    private const int DeadlineDays = 15;

    public function __construct(
        private readonly ArubaClient $client,
        private readonly ArubaTransmissionLedger $ledger,
    ) {}

    /**
     * @param  'EC01'|'EC02'  $esito
     *
     * @throws ValidationException when the invoice cannot receive an outcome
     * @throws ArubaApiException when Aruba refuses it
     */
    public function send(ArubaConfiguration $configuration, ArubaTransmission $transmission, string $esito, ?string $description, ?string $userId): ArubaEsitoCommittente
    {
        $this->assertEligible($transmission, $esito, $description);

        $record = ArubaEsitoCommittente::query()->create([
            'aruba_transmission_id' => $transmission->id,
            'filename' => $transmission->filename,
            'sdi_id' => (string) $transmission->sdi_id,
            'esito' => $esito,
            'numero' => $transmission->invoice_number,
            'anno' => $transmission->invoice_date?->year,
            'descrizione' => $description,
            'message_id' => (string) Str::uuid(),
            'status' => ArubaEsitoCommittente::StatusSubmitted,
            'created_by' => $userId,
        ]);

        try {
            $answer = $this->client->sendEsitoCommittente($configuration, [
                'filename' => $record->filename,
                'sdiId' => (int) $record->sdi_id,
                'esito' => $esito,
                'numero' => $record->numero,
                'anno' => $record->anno,
                'descrizione' => $description,
                'messageId' => $record->message_id,
            ]);
        } catch (ArubaApiException $e) {
            // A transient failure leaves the outcome unsent, so the user may try again; Aruba refusing it ends it.
            $record->forceFill($e->isRetryable()
                ? ['status' => ArubaEsitoCommittente::StatusFailed, 'error_description' => mb_substr($e->getMessage(), 0, 500)]
                : ['status' => ArubaEsitoCommittente::StatusFailed, 'error_code' => $e->arubaCode, 'error_description' => mb_substr($e->getMessage(), 0, 500)])->save();

            throw $e;
        }

        $code = (string) ($answer['errorCode'] ?? '');

        if ($code !== '' && $code !== '0000') {
            $record->forceFill([
                'status' => ArubaEsitoCommittente::StatusFailed,
                'error_code' => $code,
                'error_description' => mb_substr((string) ($answer['errorDescription'] ?? ''), 0, 500),
            ])->save();

            throw new ArubaApiException((string) ($answer['errorDescription'] ?? $code), ArubaApiException::Validation, 400, $code);
        }

        $record->forceFill([
            'status' => ArubaEsitoCommittente::StatusProcessing,
            'esito_filename' => $answer['esitoFileName'] ?? null,
            'submitted_at' => now(),
        ])->save();

        return $record;
    }

    /**
     * Ask Aruba how the processing of the outcome is going and keep the invoice in step with it.
     *
     * @throws ArubaApiException
     */
    public function refresh(ArubaConfiguration $configuration, ArubaEsitoCommittente $record): ArubaEsitoCommittente
    {
        if ($record->status === ArubaEsitoCommittente::StatusOk || ($record->status === ArubaEsitoCommittente::StatusFailed && $record->error_code !== null)) {
            return $record;
        }

        $answer = $this->client->esitoCommittenteStatus($configuration, $record->filename);
        $status = $this->statusOf((string) ($answer['status'] ?? ''));

        $record->forceFill([
            'status' => $status,
            'error_description' => isset($answer['errorDescription']) ? mb_substr((string) $answer['errorDescription'], 0, 500) : $record->error_description,
            'last_checked_at' => now(),
        ])->save();

        if ($status === ArubaEsitoCommittente::StatusOk && $record->transmission !== null) {
            // The SDI confirmation arrives as a NE notification; the state shown is the outcome that was sent.
            $this->ledger->applyStatus($record->transmission, $record->esito === 'EC02' ? ArubaInvoiceStatus::Refused : ArubaInvoiceStatus::Accepted);
        }

        return $record;
    }

    /**
     * Aruba states: OK, In elaborazione, Errore Creazione, Errore SDI, Errore Archiviazione, Errore Elaborazione.
     */
    public function statusOf(string $arubaStatus): string
    {
        return match (mb_strtolower(trim($arubaStatus))) {
            'ok' => ArubaEsitoCommittente::StatusOk,
            'in elaborazione', '' => ArubaEsitoCommittente::StatusProcessing,
            default => ArubaEsitoCommittente::StatusFailed,
        };
    }

    /**
     * @throws ValidationException
     */
    private function assertEligible(ArubaTransmission $transmission, string $esito, ?string $description): void
    {
        if ($transmission->direction !== ArubaTransmission::In) {
            throw ValidationException::withMessages(['transmission' => __('aruba.errors.esito_only_received')]);
        }

        if (blank($transmission->sdi_id)) {
            throw ValidationException::withMessages(['transmission' => __('aruba.errors.esito_missing_sdi_id')]);
        }

        if ($transmission->invoice_type !== null && ! str_contains(strtoupper($transmission->invoice_type), 'FPA')) {
            throw ValidationException::withMessages(['transmission' => __('aruba.errors.esito_only_fpa')]);
        }

        $received = $transmission->aruba_created_at ?? $transmission->created_at;

        if ($received !== null && $received->lt(now()->subDays(self::DeadlineDays))) {
            throw ValidationException::withMessages(['transmission' => __('aruba.errors.esito_deadline', ['days' => self::DeadlineDays])]);
        }

        if ($esito === 'EC02' && blank($description)) {
            throw ValidationException::withMessages(['description' => __('aruba.errors.esito_reason_required')]);
        }

        $already = ArubaEsitoCommittente::query()
            ->where('aruba_transmission_id', $transmission->id)
            ->whereIn('status', [ArubaEsitoCommittente::StatusProcessing, ArubaEsitoCommittente::StatusOk])
            ->exists();

        if ($already) {
            throw ValidationException::withMessages(['transmission' => __('aruba.errors.esito_already_sent')]);
        }
    }
}
