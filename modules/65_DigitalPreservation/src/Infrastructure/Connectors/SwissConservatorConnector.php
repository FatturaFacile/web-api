<?php

declare(strict_types=1);

namespace Modules\DigitalPreservation\Infrastructure\Connectors;

use App\Services\Security\OutboundUrlGuard;
use Modules\DigitalPreservation\Domain\Enums\PreservationProvider;
use Modules\DigitalPreservation\Domain\Exceptions\ConnectorException;
use Modules\DigitalPreservation\Infrastructure\Models\PreservationBatch;
use Modules\DigitalPreservation\Infrastructure\Services\SwissGebuevManifestBuilder;

/**
 * Adapter of a Swiss GeBüV/Olico conservator. Authenticates with a bearer token (`api_key`) and sends, next to the PdV and
 * the files, the GeBüV manifest of the batch (integrity anchors, retention, procedure documentation). It refuses a batch
 * of the Italian jurisdiction only. The endpoint profile is an application default: confirm it with the conservator's
 * contract and set the base URL in `digital_preservation.swiss.conservator_base_url` or the tenant's `base_url` credential.
 */
final class SwissConservatorConnector extends AbstractHttpConservatorConnector
{
    public function __construct(OutboundUrlGuard $guard, private readonly SwissGebuevManifestBuilder $manifest)
    {
        parent::__construct($guard);
    }

    public function provider(): PreservationProvider
    {
        return PreservationProvider::SwissConservator;
    }

    protected function defaultBaseUrl(): string
    {
        return (string) config('digital_preservation.swiss.conservator_base_url', '');
    }

    protected function depositPath(): string
    {
        return '/deposits';
    }

    protected function pingPath(): string
    {
        return '/health';
    }

    protected function authHeaders(array $credentials): array
    {
        return ['Authorization' => 'Bearer '.(string) ($credentials['api_key'] ?? '')];
    }

    protected function depositPayload(PreservationBatch $batch, string $pdvXml, array $files, array $credentials): array
    {
        if (! $batch->jurisdiction->appliesSwitzerland()) {
            throw new ConnectorException('The Swiss conservator only accepts batches of the CH or DUAL jurisdiction.');
        }

        return [
            'depositReference' => $batch->batch_number, 'pdv' => base64_encode($pdvXml), 'pdvHash' => hash('sha256', $pdvXml), 'hashAlgorithm' => 'SHA-256',
            'merkleRoot' => $batch->merkle_root_sha256, 'retentionUntil' => $batch->retention_until?->toDateString(),
            'gebuevManifest' => $this->manifest->build($batch),
            'documents' => array_map(static fn (string $path, string $content): array => ['fileName' => basename($path), 'hash' => hash('sha256', $content), 'body' => base64_encode($content)], array_keys($files), array_values($files)),
        ];
    }

    protected function externalId(array $json): ?string
    {
        return isset($json['depositId']) ? (string) $json['depositId'] : null;
    }

    protected function receiptXml(array $json): ?string
    {
        return isset($json['receipt']) ? (string) $json['receipt'] : null;
    }
}
