<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Validation\ValidationException;
use Modules\ArubaEInvoicing\Domain\Exceptions\ArubaApiException;
use Modules\ArubaEInvoicing\Infrastructure\ArubaClient;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;
use Modules\ArubaEInvoicing\Models\ArubaFinancialCommunication;
use Throwable;

/**
 * Financial communications (chapter 6): LI (periodic VAT settlements, LIPE) and DF (invoice data). The file must be an XML already signed (CAdES, .p7m)
 * and is sent to Aruba, which forwards it to the Agenzia delle Entrate; the outcome (result, notification result, elaboration result, receipt) is read
 * back until Aruba has it, and the PDD receipt can then be downloaded. The codes are kept as Aruba sends them: their meaning is in the translations.
 */
final class ArubaFinancialCommunicationService
{
    public const array Types = ['LI', 'DF'];

    public const string Submitted = 'submitted';

    public const string Completed = 'completed';

    public const string Failed = 'failed';

    public function __construct(
        private readonly ArubaClient $client,
        private readonly ArubaFileStore $files,
    ) {}

    /**
     * @throws ValidationException when the file is empty, too big or the type is unknown
     * @throws ArubaApiException when Aruba refuses the communication
     */
    public function submit(ArubaConfiguration $configuration, string $type, string $fileName, string $signedContent, ?string $arubaUserId, ?string $userId): ArubaFinancialCommunication
    {
        if (! in_array($type, self::Types, true)) {
            throw ValidationException::withMessages(['comunication_type' => __('aruba.errors.invalid_comunication_type')]);
        }

        if ($signedContent === '' || strlen($signedContent) > (int) config('aruba_einvoicing.max_file_bytes')) {
            throw ValidationException::withMessages(['file' => __('aruba.errors.file_too_large', ['mb' => (int) (config('aruba_einvoicing.max_file_bytes') / 1024 / 1024)])]);
        }

        $answer = $this->client->createComfin($configuration, $arubaUserId ?: (string) $configuration->username, $type, $signedContent);
        $requestId = (string) ($answer['requestId'] ?? '');

        if ($requestId === '') {
            throw new ArubaApiException(__('aruba.errors.comfin_no_request_id'), ArubaApiException::Validation);
        }

        return ArubaFinancialCommunication::query()->create([
            'comunication_type' => $type,
            'request_id' => $requestId,
            'file_name' => $fileName,
            'status' => self::Submitted,
            'source_path' => $this->files->put((string) $configuration->tenant_id, 'comfin', $fileName, $signedContent),
            'submitted_at' => now(),
            'created_by' => $userId,
        ]);
    }

    /**
     * Read the state of the request (GetTransmissionInfoRequest).
     *
     * @throws ArubaApiException
     */
    public function refresh(ArubaConfiguration $configuration, ArubaFinancialCommunication $communication): ArubaFinancialCommunication
    {
        $answer = $this->client->comfinStatus($configuration, (string) $communication->request_id);
        $result = $this->nullable($answer['result'] ?? null);

        $communication->forceFill([
            'result' => $result,
            'notify_result' => $this->nullable($answer['notifyResult'] ?? null),
            'elaborated_result' => $this->nullable($answer['elaboratedResult'] ?? null),
            'file_id' => $this->nullable($answer['fileId'] ?? null),
            'file_name' => $this->nullable($answer['fileName'] ?? null) ?? $communication->file_name,
            'receipt_at' => $this->date($answer['receiptTimestamp'] ?? null),
            'pdd_available' => (bool) ($answer['pddAvailable'] ?? false),
            'status' => $result !== null || ($answer['elaboratedResult'] ?? null) !== null ? self::Completed : $communication->status,
            'last_checked_at' => now(),
            'error' => null,
            'payload' => $answer,
        ])->save();

        return $communication;
    }

    /**
     * @return array{content: string, filename: string}
     *
     * @throws ArubaApiException with a 404 when the receipt is not available yet
     */
    public function pdd(ArubaConfiguration $configuration, ArubaFinancialCommunication $communication): array
    {
        $name = $this->files->safeName((string) $communication->request_id).'-pdd.zip';
        $cached = $this->files->get($communication->pdd_path);

        if ($cached !== null) {
            return ['content' => $cached, 'filename' => $name];
        }

        $content = $this->client->comfinPdd($configuration, (string) $communication->request_id);
        $communication->forceFill(['pdd_available' => true, 'pdd_path' => $this->files->put((string) $communication->tenant_id, 'comfin/pdd', $name, $content)])->save();

        return ['content' => $content, 'filename' => $name];
    }

    private function nullable(mixed $value): ?string
    {
        return $value === null || $value === '' ? null : (string) $value;
    }

    private function date(mixed $value): ?CarbonImmutable
    {
        if ($value === null || $value === '') {
            return null;
        }

        try {
            return CarbonImmutable::parse((string) $value);
        } catch (Throwable) {
            return null;
        }
    }
}
