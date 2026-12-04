<?php

declare(strict_types=1);

namespace Modules\DigitalPreservation\Infrastructure\Services;

use Modules\DigitalPreservation\Domain\Enums\AuditAction;
use Modules\DigitalPreservation\Domain\Enums\PeriodicCheckType;
use Modules\DigitalPreservation\Infrastructure\Models\PreservationBatch;
use Modules\DigitalPreservation\Infrastructure\Models\PreservationBatchItem;
use Modules\DigitalPreservation\Infrastructure\Models\PreservationPeriodicCheck;

/**
 * Periodic availability, readability and integrity checks of a batch (Swiss GeBüV). Each run appends one result per check
 * type and one entry to the audit log.
 */
final readonly class SwissPeriodicCheckService
{
    public function __construct(
        private PreservationVault $vault,
        private PreservationIntegrityVerifier $verifier,
        private PreservationAuditLogger $audit,
    ) {}

    /**
     * @return list<PreservationPeriodicCheck>
     */
    public function run(PreservationBatch $batch, ?string $actorId): array
    {
        $items = $batch->items()->get()->all();
        $results = [
            PeriodicCheckType::Availability->value => $this->availability($batch, $items),
            PeriodicCheckType::Readability->value => $this->readability($items),
            PeriodicCheckType::Integrity->value => $this->integrity($items),
        ];

        $checks = [];

        foreach ($results as $type => $result) {
            $check = new PreservationPeriodicCheck([
                'preservation_batch_id' => $batch->id, 'check_type' => PeriodicCheckType::from($type), 'passed' => $result['failed'] === [],
                'files_checked' => $result['checked'], 'files_failed' => count($result['failed']),
                'details_json' => ['failed' => array_slice($result['failed'], 0, 100)], 'performed_at' => now()->startOfSecond(), 'performed_by' => $actorId,
            ]);
            $check->tenant_id = $batch->tenant_id;
            $check->save();
            $checks[] = $check;
        }

        $this->audit->record(AuditAction::PeriodicCheckRun, $batch, null, array_map(static fn (array $r): int => count($r['failed']), $results), $batch->pdv_sha256);

        return $checks;
    }

    /**
     * @param  list<PreservationBatchItem>  $items
     * @return array{checked: int, failed: list<string>}
     */
    private function availability(PreservationBatch $batch, array $items): array
    {
        $paths = array_values(array_filter([$batch->pdv_xml_path, $batch->pda_archive_path, $batch->rfc3161_token_path]));
        $failed = [];

        foreach ([...array_map(static fn (PreservationBatchItem $i): string => $i->archive_path, $items), ...$paths] as $path) {
            if (! $this->vault->exists($path)) {
                $failed[] = $path;
            }
        }

        return ['checked' => count($items) + count($paths), 'failed' => $failed];
    }

    /**
     * A record is readable when its content can be opened with the archival format it claims.
     *
     * @param  list<PreservationBatchItem>  $items
     * @return array{checked: int, failed: list<string>}
     */
    private function readability(array $items): array
    {
        $failed = [];

        foreach ($items as $item) {
            $content = $this->vault->get($item->archive_path);

            if ($content === null || $content === '' || ! $this->formatIsReadable($item->mime_type, $content)) {
                $failed[] = $item->archive_path;
            }
        }

        return ['checked' => count($items), 'failed' => $failed];
    }

    private function formatIsReadable(string $mime, string $content): bool
    {
        if ($mime === 'application/pdf') {
            return str_starts_with($content, '%PDF-');
        }

        if (in_array($mime, ['application/xml', 'text/xml'], true)) {
            $previous = libxml_use_internal_errors(true);
            $document = simplexml_load_string($content, 'SimpleXMLElement', LIBXML_NONET);
            libxml_clear_errors();
            libxml_use_internal_errors($previous);

            return $document !== false;
        }

        return true;
    }

    /**
     * @param  list<PreservationBatchItem>  $items
     * @return array{checked: int, failed: list<string>}
     */
    private function integrity(array $items): array
    {
        $failed = [];

        foreach ($items as $item) {
            if (! $this->verifier->verifyItem($item)['ok']) {
                $failed[] = $item->archive_path;
            }
        }

        return ['checked' => count($items), 'failed' => $failed];
    }
}
