<?php

declare(strict_types=1);

namespace Modules\Plm\Services;

use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Illuminate\Validation\ValidationException;
use Modules\Plm\Models\PlmDocument;
use Modules\Plm\Models\PlmDocumentVersion;
use Modules\Plm\Models\PlmItemRevision;

/**
 * The technical document vault: drawings, datasheets, certificates and work instructions of an item or of one of its
 * revisions. Every file is an immutable, checksummed version; a document is approved before it may be relied on and a
 * document bound to a released or obsolete revision is frozen (a new revision, through a change order, carries the change).
 */
final class TechnicalDocumentService
{
    public const string Disk = 'local';

    /**
     * @param  array<string, mixed>  $data  mfg_item_id, revision_id, code, title, category, description, change_note
     */
    public function create(string $tenantId, ?string $userId, array $data, UploadedFile $file): PlmDocument
    {
        $revision = $this->revisionOf($data);

        if ($revision !== null) {
            $this->assertRevisionOpen($revision);

            if ((string) $revision->mfg_item_id !== (string) $data['mfg_item_id']) {
                throw ValidationException::withMessages(['revision_id' => [__('plm_errors.document.revision_item_mismatch')]]);
            }
        }

        if (PlmDocument::query()->where('code', (string) $data['code'])->exists()) {
            throw ValidationException::withMessages(['code' => [__('plm_errors.document.code_taken', ['code' => $data['code']])]]);
        }

        return DB::transaction(function () use ($tenantId, $userId, $data, $file): PlmDocument {
            $document = PlmDocument::create([
                'tenant_id' => $tenantId,
                'mfg_item_id' => $data['mfg_item_id'],
                'revision_id' => $data['revision_id'] ?? null,
                'code' => $data['code'],
                'title' => $data['title'],
                'category' => $data['category'] ?? 'drawing',
                'description' => $data['description'] ?? null,
                'status' => PlmDocument::Draft,
                'current_version' => 0,
                'created_by' => $userId,
            ]);

            $this->trail($document, 'created', $userId);
            $this->storeVersion($document, $file, $userId, $data['change_note'] ?? null);

            return $document->refresh()->load('versions');
        });
    }

    /**
     * A new file of the document. An approved document goes back to draft: the new file has to be approved again.
     */
    public function addVersion(PlmDocument $document, ?string $userId, UploadedFile $file, ?string $changeNote): PlmDocument
    {
        return DB::transaction(function () use ($document, $userId, $file, $changeNote): PlmDocument {
            $locked = PlmDocument::query()->whereKey($document->id)->lockForUpdate()->firstOrFail();
            $this->assertEditable($locked);

            if ($locked->status === PlmDocument::InReview) {
                throw ValidationException::withMessages(['status' => [__('plm_errors.document.in_review')]]);
            }

            $this->storeVersion($locked, $file, $userId, $changeNote);

            if ($locked->status === PlmDocument::Approved) {
                $locked->forceFill(['status' => PlmDocument::Draft, 'decided_by' => null, 'decided_at' => null, 'decision_comment' => null])->save();
            }

            return $locked->refresh()->load('versions');
        });
    }

    /**
     * @param  array<string, mixed>  $data  title, category, description
     */
    public function update(PlmDocument $document, ?string $userId, array $data): PlmDocument
    {
        $this->assertEditable($document);

        $document->fill(array_intersect_key($data, array_flip(['title', 'category', 'description'])))->save();
        $this->trail($document, 'updated', $userId);

        return $document->refresh();
    }

    public function delete(PlmDocument $document): void
    {
        $this->assertEditable($document);

        if ($document->status === PlmDocument::Approved) {
            throw ValidationException::withMessages(['status' => [__('plm_errors.document.approved_cannot_delete')]]);
        }

        $document->delete();
    }

    public function submit(PlmDocument $document, ?string $userId): PlmDocument
    {
        $this->assertEditable($document);

        if ($document->status !== PlmDocument::Draft || $document->current_version < 1) {
            throw ValidationException::withMessages(['status' => [__('plm_errors.document.not_draft')]]);
        }

        $document->forceFill(['status' => PlmDocument::InReview])->save();
        $this->trail($document, 'submitted', $userId);

        return $document->refresh();
    }

    public function decide(PlmDocument $document, ?string $userId, bool $approve, ?string $comment): PlmDocument
    {
        if ($document->status !== PlmDocument::InReview) {
            throw ValidationException::withMessages(['status' => [__('plm_errors.document.not_in_review')]]);
        }

        if (! $approve && ($comment === null || trim($comment) === '')) {
            throw ValidationException::withMessages(['comment' => [__('plm_errors.approval.reject_comment_required')]]);
        }

        $document->forceFill([
            'status' => $approve ? PlmDocument::Approved : PlmDocument::Draft,
            'decided_by' => $userId,
            'decided_at' => now(),
            'decision_comment' => $comment,
        ])->save();
        $this->trail($document, $approve ? 'approved' : 'rejected', $userId, $comment);

        return $document->refresh();
    }

    public function obsolete(PlmDocument $document, ?string $userId): PlmDocument
    {
        if ($document->status !== PlmDocument::Approved) {
            throw ValidationException::withMessages(['status' => [__('plm_errors.document.not_approved')]]);
        }

        $document->forceFill(['status' => PlmDocument::Obsolete])->save();
        $this->trail($document, 'obsoleted', $userId);

        return $document->refresh();
    }

    /**
     * A revision is released only when every live document bound to it is approved.
     */
    public function assertRevisionDocumentsApproved(PlmItemRevision $revision): void
    {
        $pending = PlmDocument::query()
            ->where('revision_id', $revision->id)
            ->whereIn('status', [PlmDocument::Draft, PlmDocument::InReview])
            ->pluck('code')
            ->all();

        if ($pending !== []) {
            throw ValidationException::withMessages(['revision' => [__('plm_errors.document.pending_approval', ['codes' => implode(', ', $pending)])]]);
        }
    }

    public function version(PlmDocument $document, ?int $number = null): PlmDocumentVersion
    {
        $query = PlmDocumentVersion::query()->where('document_id', $document->id);

        return ($number === null ? $query->orderByDesc('version') : $query->where('version', $number))->firstOrFail();
    }

    public function contents(PlmDocumentVersion $version): string
    {
        $disk = Storage::disk($version->storage_disk);
        abort_unless($disk->exists($version->storage_path), 404);

        $bytes = (string) $disk->get($version->storage_path);

        if (! hash_equals($version->checksum_sha256, hash('sha256', $bytes))) {
            throw ValidationException::withMessages(['file' => [__('plm_errors.document.checksum_mismatch')]]);
        }

        return $bytes;
    }

    /**
     * Document-by-document comparison of two revisions of the same item, by code and checksum of the current version.
     *
     * @return array{from: string, to: string, added: list<array<string, mixed>>, removed: list<array<string, mixed>>, changed: list<array<string, mixed>>, unchanged: list<array<string, mixed>>}
     */
    public function compare(PlmItemRevision $from, PlmItemRevision $to): array
    {
        $left = $this->currentByCode($from);
        $right = $this->currentByCode($to);
        $result = ['from' => (string) $from->id, 'to' => (string) $to->id, 'added' => [], 'removed' => [], 'changed' => [], 'unchanged' => []];

        foreach ($right as $code => $row) {
            if (! isset($left[$code])) {
                $result['added'][] = $row;
            } elseif ($left[$code]['checksum_sha256'] !== $row['checksum_sha256']) {
                $result['changed'][] = ['code' => $code, 'title' => $row['title'], 'from' => $left[$code], 'to' => $row];
            } else {
                $result['unchanged'][] = $row;
            }
        }

        foreach ($left as $code => $row) {
            if (! isset($right[$code])) {
                $result['removed'][] = $row;
            }
        }

        return $result;
    }

    /**
     * @return array<string, array<string, mixed>>
     */
    private function currentByCode(PlmItemRevision $revision): array
    {
        $rows = [];

        PlmDocument::query()->where('revision_id', $revision->id)->where('status', '!=', PlmDocument::Obsolete)->get()->each(function (PlmDocument $document) use (&$rows): void {
            $version = PlmDocumentVersion::query()->where('document_id', $document->id)->where('version', $document->current_version)->first();

            if ($version !== null) {
                $rows[(string) $document->code] = [
                    'code' => $document->code,
                    'title' => $document->title,
                    'category' => $document->category,
                    'status' => $document->status,
                    'version' => $version->version,
                    'file_name' => $version->file_name,
                    'checksum_sha256' => $version->checksum_sha256,
                ];
            }
        });

        return $rows;
    }

    private function storeVersion(PlmDocument $document, UploadedFile $file, ?string $userId, ?string $changeNote): PlmDocumentVersion
    {
        $extension = strtolower($file->getClientOriginalExtension());

        if (! in_array($extension, PlmDocument::Extensions, true)) {
            throw ValidationException::withMessages(['file' => [__('plm_errors.document.extension_not_allowed', ['extension' => $extension])]]);
        }

        $bytes = (string) file_get_contents($file->getRealPath());
        $checksum = hash('sha256', $bytes);
        $current = PlmDocumentVersion::query()->where('document_id', $document->id)->where('version', $document->current_version)->first();

        if ($current !== null && $current->checksum_sha256 === $checksum) {
            throw ValidationException::withMessages(['file' => [__('plm_errors.document.identical_file')]]);
        }

        $number = $document->current_version + 1;
        $path = 'plm/'.$document->tenant_id.'/documents/'.$document->id.'/v'.$number.'-'.Str::uuid().'.'.$extension;
        Storage::disk(self::Disk)->put($path, $bytes);

        $version = PlmDocumentVersion::create([
            'tenant_id' => $document->tenant_id,
            'document_id' => $document->id,
            'version' => $number,
            'file_name' => mb_substr(basename($file->getClientOriginalName()), 0, 255),
            'extension' => $extension,
            'mime_type' => $file->getClientMimeType(),
            'size_bytes' => strlen($bytes),
            'checksum_sha256' => $checksum,
            'storage_disk' => self::Disk,
            'storage_path' => $path,
            'change_note' => $changeNote,
            'uploaded_by' => $userId,
        ]);

        $document->forceFill(['current_version' => $number])->save();
        $this->trail($document, 'version_added', $userId, $changeNote, ['version' => $number, 'checksum' => $checksum]);

        return $version;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function revisionOf(array $data): ?PlmItemRevision
    {
        $id = $data['revision_id'] ?? null;

        return $id === null ? null : PlmItemRevision::query()->findOrFail($id);
    }

    private function assertRevisionOpen(PlmItemRevision $revision): void
    {
        if ($revision->status !== PlmItemRevision::Draft) {
            throw ValidationException::withMessages(['revision_id' => [__('plm_errors.document.revision_locked')]]);
        }
    }

    private function assertEditable(PlmDocument $document): void
    {
        if ($document->status === PlmDocument::Obsolete) {
            throw ValidationException::withMessages(['status' => [__('plm_errors.document.obsolete')]]);
        }

        if ($document->revision_id !== null) {
            $revision = PlmItemRevision::query()->find($document->revision_id);

            if ($revision !== null) {
                $this->assertRevisionOpen($revision);
            }
        }
    }

    /**
     * @param  array<string, mixed>  $extra
     */
    private function trail(PlmDocument $document, string $event, ?string $userId, ?string $comment = null, array $extra = []): void
    {
        $trail = $document->audit_trail_json ?? [];
        $trail[] = ['event' => $event, 'user_id' => $userId, 'at' => now()->toIso8601String(), 'comment' => $comment] + $extra;
        $document->forceFill(['audit_trail_json' => $trail])->save();
    }
}
