<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Application\Services;

use Illuminate\Validation\ValidationException;
use Modules\ArubaEInvoicing\Domain\Exceptions\ArubaApiException;
use Modules\ArubaEInvoicing\Infrastructure\ArubaClient;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;
use Modules\ArubaEInvoicing\Models\ArubaTransmission;

/**
 * Active cycle (chapter 7): checks a FatturaPA file, uploads it to Aruba (unsigned, signed by Aruba with its qualified certificate, or already signed
 * as .p7m / XAdES) and records the transmission. The asynchronous checks of the SDI arrive later as notifications and status updates.
 */
final class ArubaUploadService
{
    public function __construct(
        private readonly ArubaClient $client,
        private readonly ArubaPreflight $preflight,
        private readonly ArubaTransmissionLedger $ledger,
        private readonly ArubaFileStore $files,
    ) {}

    /**
     * Run only the synchronous checks.
     *
     * @return list<array{code: string, detail: string|null}>
     */
    public function preflight(string $content, string $filename, bool $signed): array
    {
        return $this->preflight->check($content, $filename, $signed);
    }

    /**
     * @param  array{dry_run?: bool, skip_extra_schema?: bool, invoice_id?: string|null, user_id?: string|null, sender_vat?: string|null}  $options
     * @return array{transmission: ArubaTransmission|null, upload_file_name: string|null, dry_run: bool}
     *
     * @throws ValidationException when the synchronous checks fail
     * @throws ArubaApiException when Aruba refuses the file
     */
    public function uploadUnsigned(ArubaConfiguration $configuration, string $filename, string $xml, array $options = []): array
    {
        if (! $configuration->auto_sign) {
            throw ValidationException::withMessages(['file' => __('aruba.errors.auto_sign_disabled')]);
        }

        return $this->upload($configuration, $filename, $xml, false, $options);
    }

    /**
     * @param  array{dry_run?: bool, skip_extra_schema?: bool, invoice_id?: string|null, user_id?: string|null, sender_vat?: string|null}  $options
     * @return array{transmission: ArubaTransmission|null, upload_file_name: string|null, dry_run: bool}
     *
     * @throws ValidationException
     * @throws ArubaApiException
     */
    public function uploadSigned(ArubaConfiguration $configuration, string $filename, string $signedContent, array $options = []): array
    {
        return $this->upload($configuration, $filename, $signedContent, true, $options);
    }

    /**
     * @param  array{dry_run?: bool, skip_extra_schema?: bool, invoice_id?: string|null, user_id?: string|null, sender_vat?: string|null}  $options
     * @return array{transmission: ArubaTransmission|null, upload_file_name: string|null, dry_run: bool}
     */
    private function upload(ArubaConfiguration $configuration, string $filename, string $content, bool $signed, array $options): array
    {
        $problems = $this->preflight->check($content, $filename, $signed);

        if ($problems !== []) {
            throw ValidationException::withMessages(['file' => array_map(
                static fn (array $problem): string => $problem['code'].($problem['detail'] !== null ? ': '.$problem['detail'] : ''),
                $problems,
            )])->errorBag('aruba_preflight');
        }

        $dryRun = (bool) ($options['dry_run'] ?? false);
        $payload = [
            'skipExtraSchema' => (bool) ($options['skip_extra_schema'] ?? false),
            'dryRun' => $dryRun,
            'senderPIVA' => $options['sender_vat'] ?? $configuration->sender_vat_code,
        ];

        $answer = $signed
            ? $this->client->uploadSigned($configuration, $content, $payload)
            : $this->client->upload($configuration, $content, $payload);

        $accepted = $answer['errorCode'] === '0000' || $answer['errorCode'] === '';

        if (! $accepted) {
            if (! $dryRun && $answer['uploadFileName'] !== null) {
                $this->ledger->recordUpload($answer['uploadFileName'], [
                    'sync_error_code' => $answer['errorCode'],
                    'sync_error_description' => $answer['errorDescription'],
                    'invoice_id' => $options['invoice_id'] ?? null,
                    'signed' => $signed,
                    'created_by' => $options['user_id'] ?? null,
                ])->forceFill(['status' => 'processing_error', 'status_code' => 2])->save();
            }

            throw new ArubaApiException((string) ($answer['errorDescription'] ?? $answer['errorCode']), ArubaApiException::Validation, 400, $answer['errorCode']);
        }

        if ($dryRun) {
            return ['transmission' => null, 'upload_file_name' => $answer['uploadFileName'], 'dry_run' => true];
        }

        $uploadName = $answer['uploadFileName'] ?? $filename;
        $tenantId = (string) $configuration->tenant_id;

        $transmission = $this->ledger->recordUpload($uploadName, [
            'invoice_id' => $options['invoice_id'] ?? null,
            'signed' => $signed,
            'xml_path' => $this->files->put($tenantId, 'out', $uploadName, $content),
            'created_by' => $options['user_id'] ?? null,
        ]);

        return ['transmission' => $transmission, 'upload_file_name' => $uploadName, 'dry_run' => false];
    }
}
