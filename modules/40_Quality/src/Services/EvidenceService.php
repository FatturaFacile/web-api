<?php

declare(strict_types=1);

namespace Modules\Quality\Services;

use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Illuminate\Validation\ValidationException;
use Modules\Quality\Models\QmsCapaAction;
use Modules\Quality\Models\QmsEvidence;
use Modules\Quality\Models\QmsNonconformity;

/**
 * Photographic and documentary evidence of a non-conformity or of the implementation of a CAPA action. Files are kept
 * on a private disk under a tenant folder with a generated name (the original name is only metadata) and are served
 * through the API only. The file is written before the database row, never inside a transaction.
 */
final readonly class EvidenceService
{
    public const string Disk = 'local';

    public function __construct(private NonconformityTimeline $timeline, private QualityLedger $ledger) {}

    public function attachToNonconformity(QmsNonconformity $nonconformity, UploadedFile $file, ?string $caption, ?string $actorId): QmsEvidence
    {
        if (! $nonconformity->isOpen()) {
            throw ValidationException::withMessages(['status' => [__('quality_errors.nonconformity.locked', ['status' => $nonconformity->status])]]);
        }

        $evidence = $this->store((string) $nonconformity->tenant_id, $file, $caption, $actorId, ['nonconformity_id' => $nonconformity->id]);
        $this->timeline->record($nonconformity, 'evidence_added', $actorId, ['evidence_id' => $evidence->id, 'kind' => $evidence->kind]);

        return $evidence;
    }

    public function attachToCapa(QmsCapaAction $action, UploadedFile $file, ?string $caption, ?string $actorId): QmsEvidence
    {
        $evidence = $this->store((string) $action->tenant_id, $file, $caption, $actorId, ['nonconformity_id' => $action->nonconformity_id, 'capa_action_id' => $action->id]);
        $this->timeline->record($action->nonconformity, 'evidence_added', $actorId, ['evidence_id' => $evidence->id, 'capa_action_id' => $action->id, 'kind' => $evidence->kind]);

        return $evidence;
    }

    public function updateCaption(QmsEvidence $evidence, ?string $caption): QmsEvidence
    {
        $evidence->update(['caption' => $caption]);

        return $evidence->refresh();
    }

    /**
     * Removes the evidence from the record; the file is kept on disk for the audit trail (soft delete).
     */
    public function delete(QmsEvidence $evidence, ?string $actorId): void
    {
        $nonconformity = $evidence->nonconformity_id !== null ? QmsNonconformity::query()->find($evidence->nonconformity_id) : null;
        $evidence->delete();
        $this->ledger->record('QMS_EVIDENCE_REMOVED', $evidence, ['kind' => $evidence->kind]);
        $this->timeline->record($nonconformity, 'evidence_removed', $actorId, ['evidence_id' => $evidence->id]);
    }

    /**
     * @param  array<string, string|null>  $owner
     */
    private function store(string $tenantId, UploadedFile $file, ?string $caption, ?string $actorId, array $owner): QmsEvidence
    {
        $extension = strtolower($file->getClientOriginalExtension());
        $mime = (string) ($file->getMimeType() ?? $file->getClientMimeType());
        $path = Storage::disk(self::Disk)->putFileAs(
            "quality/{$tenantId}/evidence",
            $file,
            Str::uuid7()->toString().($extension !== '' ? ".{$extension}" : ''),
        );

        if ($path === false) {
            throw ValidationException::withMessages(['file' => [__('quality_ncr.errors.upload_failed')]]);
        }

        $evidence = QmsEvidence::create($owner + [
            'tenant_id' => $tenantId,
            'kind' => in_array($mime, QmsEvidence::ImageMimeTypes, true) ? QmsEvidence::KindPhoto : QmsEvidence::KindDocument,
            'disk' => self::Disk,
            'path' => $path,
            'original_name' => Str::limit(basename($file->getClientOriginalName()), 250, ''),
            'mime_type' => $mime,
            'size_bytes' => (int) $file->getSize(),
            'caption' => $caption,
            'uploaded_by' => $actorId !== null && Str::isUuid($actorId) ? $actorId : null,
        ]);

        $this->ledger->record('QMS_EVIDENCE_ADDED', $evidence, ['kind' => $evidence->kind, 'size' => $evidence->size_bytes]);

        return $evidence;
    }
}
