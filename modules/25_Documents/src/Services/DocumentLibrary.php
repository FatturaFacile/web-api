<?php

declare(strict_types=1);

namespace Modules\Documents\Services;

use App\Models\Attachment;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Enterprise\AuditLedger\Contracts\AuditLedgerInterface;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Illuminate\Validation\ValidationException;
use Modules\Documents\Exceptions\DuplicateDocumentException;
use Modules\Documents\Exceptions\StorageQuotaExceededException;
use Modules\Documents\Models\DmsBlob;
use Modules\Documents\Models\DmsDocument;
use Modules\Documents\Models\DmsDocumentLink;
use Modules\Documents\Models\DmsDocumentVersion;
use Modules\Documents\Models\DmsRetentionPolicy;
use Symfony\Component\HttpKernel\Exception\ConflictHttpException;

/**
 * Writes to the document library. Files go to the private disk before the transaction, because uploads do not belong
 * inside one, and are removed again if it fails. Versions are never changed: a new file is a new version.
 */
final readonly class DocumentLibrary
{
    private const string ModuleCode = 'MODULE_25_DOCUMENTS';

    /**
     * Inject the collaborators.
     */
    public function __construct(
        private TenantContext $tenantContext,
        private AuditLedgerInterface $auditLedger,
        private DocumentLinkRegistry $links,
        private DocumentVault $vault,
        private DocumentOcrPipeline $ocr,
    ) {}

    /**
     * @param  array<string, mixed>  $attributes
     * @param  list<string>  $tagIds
     * @param  array<string, mixed>  $versionOptions  source, capture_metadata, is_locked, signature_envelope_id, restored_from_version
     *
     * @throws DuplicateDocumentException when the same file is already stored and duplicates were not allowed
     * @throws StorageQuotaExceededException when the vault of the tenant is full
     */
    public function create(array $attributes, UploadedFile $file, ?string $comment, bool $allowDuplicate, array $tagIds, User $user, array $versionOptions = []): DmsDocument
    {
        $hash = (string) hash_file('sha256', (string) $file->getRealPath());

        if (! $allowDuplicate) {
            $this->assertNotDuplicate($hash);
        }

        $blob = $this->vault->put($file, $hash);
        $stored = ['disk' => $blob->disk, 'path' => $blob->path, 'blob_id' => (string) $blob->id];

        try {
            $document = DB::transaction(function () use ($attributes, $file, $stored, $hash, $comment, $tagIds, $user, $versionOptions): DmsDocument {
                $document = DmsDocument::create([
                    ...$attributes,
                    'source' => $versionOptions['source'] ?? $attributes['source'] ?? 'web',
                    'status' => 'active',
                    'created_by' => $user->id,
                ]);

                $this->applyRetention($document);
                $this->addVersionRow($document, $stored, $file->getClientOriginalName(), (string) $file->getMimeType(), (int) $file->getSize(), $hash, $comment, $user, $versionOptions);
                $document->tags()->sync($this->withTenant($tagIds));
                $this->refreshSearchText($document);

                return $document;
            });
        } catch (\Throwable $exception) {
            $this->vault->release($stored['blob_id'], $stored['disk'], $stored['path']);

            throw $exception;
        }

        $this->queueOcr($document, $user);

        return $document;
    }

    /**
     * @param  array<string, mixed>  $versionOptions  source, capture_metadata, is_locked, signature_envelope_id, restored_from_version
     *
     * @throws DuplicateDocumentException when the file equals the current version of the document
     * @throws StorageQuotaExceededException when the vault of the tenant is full
     */
    public function addVersion(DmsDocument $document, UploadedFile $file, ?string $comment, User $user, array $versionOptions = []): DmsDocumentVersion
    {
        $this->assertNotOnHold($document);
        $this->assertNotCheckedOutByOther($document, $user);
        $hash = (string) hash_file('sha256', (string) $file->getRealPath());
        $current = $document->versions()->first();

        if ($current !== null && $current->sha256 === $hash) {
            throw new DuplicateDocumentException((string) $document->id, $hash);
        }

        $blob = $this->vault->put($file, $hash);
        $stored = ['disk' => $blob->disk, 'path' => $blob->path, 'blob_id' => (string) $blob->id];

        try {
            $version = DB::transaction(function () use ($document, $stored, $file, $hash, $comment, $user, $versionOptions): DmsDocumentVersion {
                $locked = DmsDocument::query()->lockForUpdate()->findOrFail($document->id);
                $this->assertNotOnHold($locked);
                $this->assertNotCheckedOutByOther($locked, $user);
                $version = $this->addVersionRow($locked, $stored, $file->getClientOriginalName(), (string) $file->getMimeType(), (int) $file->getSize(), $hash, $comment, $user, $versionOptions);
                $this->refreshSearchText($locked);
                $this->audit('DOCUMENT_VERSION_ADDED', $locked, ['version_number' => $version->version_number, 'sha256' => $hash, 'original_name' => $version->original_name]);

                return $version;
            });
        } catch (\Throwable $exception) {
            $this->vault->release($stored['blob_id'], $stored['disk'], $stored['path']);

            throw $exception;
        }

        $this->queueOcr($document->refresh(), $user);

        return $version;
    }

    /**
     * Rolls a document back to an older version without rewriting history: the old file becomes a new head version that
     * shares the bytes of the old one (the blob only gains a reference), and the audit trail records the restore.
     *
     * @throws ConflictHttpException when the version already is the current content or the document is frozen
     */
    public function restoreVersion(DmsDocument $document, DmsDocumentVersion $source, ?string $comment, User $user): DmsDocumentVersion
    {
        $this->assertNotOnHold($document);
        $this->assertNotCheckedOutByOther($document, $user);
        $current = $document->versions()->first();

        if ($current !== null && $current->sha256 === $source->sha256) {
            throw new ConflictHttpException(__('documents_errors.version.already_current'));
        }

        $blob = $source->blob_id !== null ? DmsBlob::query()->find($source->blob_id) : null;

        if ($blob !== null) {
            $blob = $this->vault->retain($blob);
            $stored = ['disk' => $blob->disk, 'path' => $blob->path, 'blob_id' => (string) $blob->id];
        } else {
            $stored = $this->copyLegacyFile($source);
        }

        try {
            $version = DB::transaction(function () use ($document, $source, $stored, $comment, $user): DmsDocumentVersion {
                $locked = DmsDocument::query()->lockForUpdate()->findOrFail($document->id);
                $this->assertNotOnHold($locked);
                $this->assertNotCheckedOutByOther($locked, $user);
                $note = $comment ?? __('documents_errors.version.restored_comment', ['version' => $source->version_number]);
                $version = $this->addVersionRow($locked, $stored, (string) $source->original_name, (string) $source->mime_type, (int) $source->size, (string) $source->sha256, $note, $user, [
                    'source' => 'restore',
                    'restored_from_version' => (int) $source->version_number,
                ]);
                $this->refreshSearchText($locked);
                $this->audit('DOCUMENT_VERSION_RESTORED', $locked, ['restored_from' => $source->version_number, 'new_version' => $version->version_number, 'sha256' => $source->sha256]);

                return $version;
            });
        } catch (\Throwable $exception) {
            $this->vault->release($stored['blob_id'], $stored['disk'], $stored['path']);

            throw $exception;
        }

        $this->queueOcr($document->refresh(), $user);

        return $version;
    }

    /**
     * What differs between two versions of a document.
     *
     * @return array{from: array<string, mixed>, to: array<string, mixed>, changes: array<string, array{from: mixed, to: mixed}>, identical_content: bool, size_delta: int}
     */
    public function compareVersions(DmsDocumentVersion $from, DmsDocumentVersion $to): array
    {
        $describe = static fn (DmsDocumentVersion $version): array => [
            'version_number' => (int) $version->version_number,
            'original_name' => $version->original_name,
            'mime_type' => $version->mime_type,
            'size' => (int) $version->size,
            'sha256' => $version->sha256,
            'comment' => $version->comment,
            'uploaded_by' => $version->uploaded_by,
            'created_at' => $version->created_at?->toIso8601String(),
        ];
        $left = $describe($from);
        $right = $describe($to);
        $changes = [];

        foreach (['original_name', 'mime_type', 'size', 'sha256', 'uploaded_by'] as $field) {
            if ($left[$field] !== $right[$field]) {
                $changes[$field] = ['from' => $left[$field], 'to' => $right[$field]];
            }
        }

        return [
            'from' => $left,
            'to' => $right,
            'changes' => $changes,
            'identical_content' => $left['sha256'] === $right['sha256'],
            'size_delta' => $right['size'] - $left['size'],
        ];
    }

    /**
     * Queues OCR for the new head version of a document when the pipeline is on and an engine can read the format.
     */
    private function queueOcr(DmsDocument $document, User $user): void
    {
        if (! (bool) config('dms.ocr.auto_queue', true)) {
            return;
        }

        $version = $document->versions()->first();

        if ($version === null || ! $this->ocr->canRead((string) $version->mime_type)) {
            return;
        }

        try {
            $this->ocr->queueVersion($document, $version, $user);
        } catch (\Throwable $exception) {
            report($exception);
        }
    }

    /**
     * Copies a file that is not in the vault (attachment reference or pre-vault upload) into it for a restored version.
     *
     * @return array{disk: string, path: string, blob_id: string}
     *
     * @throws ValidationException when the stored file is gone
     */
    private function copyLegacyFile(DmsDocumentVersion $source): array
    {
        $disk = Storage::disk((string) $source->disk);
        $content = $disk->exists((string) $source->path) ? $disk->get((string) $source->path) : null;

        if ($content === null) {
            throw ValidationException::withMessages(['version_id' => __('documents_errors.attachment.file_missing')]);
        }

        $temporary = (string) tempnam(sys_get_temp_dir(), 'dmsrst');
        file_put_contents($temporary, $content);

        try {
            $blob = $this->vault->put(new UploadedFile($temporary, (string) $source->original_name, (string) $source->mime_type, null, true), (string) $source->sha256);
        } finally {
            @unlink($temporary);
        }

        return ['disk' => $blob->disk, 'path' => $blob->path, 'blob_id' => (string) $blob->id];
    }

    /**
     * Brings an attachment in by reference. The file stays where it is and importing twice returns the same document.
     *
     * @throws ValidationException when the file of the attachment is missing
     */
    public function importAttachment(Attachment $attachment, ?string $folderId, User $user): DmsDocument
    {
        $existing = DmsDocumentVersion::query()->where('attachment_id', $attachment->id)->first();

        if ($existing !== null) {
            return DmsDocument::query()->findOrFail($existing->document_id);
        }

        $disk = $attachment->getStorageDisk();
        $stream = Storage::disk($disk)->readStream((string) $attachment->path);

        if (! is_resource($stream)) {
            throw ValidationException::withMessages(['attachment_id' => __('documents_errors.attachment.file_missing')]);
        }

        $context = hash_init('sha256');
        hash_update_stream($context, $stream);
        fclose($stream);
        $hash = hash_final($context);

        return DB::transaction(function () use ($attachment, $folderId, $user, $disk, $hash): DmsDocument {
            $document = DmsDocument::create([
                'folder_id' => $folderId,
                'title' => $attachment->original_name,
                'status' => 'active',
                'created_by' => $user->id,
            ]);

            $version = $this->addVersionRow(
                $document,
                ['disk' => $disk, 'path' => (string) $attachment->path],
                (string) $attachment->original_name,
                (string) $attachment->mime_type,
                (int) $attachment->size,
                $hash,
                null,
                $user
            );
            $version->update(['attachment_id' => $attachment->id]);

            $alias = $this->links->aliasOf((string) $attachment->attachable_type);

            if ($alias !== null) {
                $this->link($document, $alias, (string) $attachment->attachable_id, $user);
            }

            $this->refreshSearchText($document);

            return $document;
        });
    }

    /**
     * @param  array<string, mixed>  $attributes
     * @param  list<string>|null  $tagIds
     */
    public function update(DmsDocument $document, array $attributes, ?array $tagIds, ?User $user = null): DmsDocument
    {
        $this->assertNotOnHold($document);
        $this->assertNotCheckedOutByOther($document, $user);

        return DB::transaction(function () use ($document, $attributes, $tagIds): DmsDocument {
            $document->update($attributes);

            if (array_key_exists('retention_policy_id', $attributes)) {
                $this->applyRetention($document);
            }

            if ($tagIds !== null) {
                $document->tags()->sync($this->withTenant($tagIds));
            }

            $this->refreshSearchText($document);

            return $document;
        });
    }

    /**
     * @throws ConflictHttpException while a legal hold or the retention period protects the document
     */
    public function delete(DmsDocument $document): void
    {
        $this->assertNotOnHold($document);

        if ($document->isCheckedOut()) {
            throw new ConflictHttpException(__('documents_errors.document.checked_out'));
        }

        if ($document->retention_until !== null && $document->retention_until->isFuture()) {
            throw new ConflictHttpException(__('documents_errors.document.under_retention', ['date' => $document->retention_until->toDateString()]));
        }

        $document->delete();
    }

    /**
     * Place legal hold.
     */
    public function placeLegalHold(DmsDocument $document, string $reason, User $user): DmsDocument
    {
        $before = $document->only(['legal_hold', 'legal_hold_reason']);
        $document->update(['legal_hold' => true, 'legal_hold_reason' => $reason, 'legal_hold_at' => now(), 'legal_hold_by' => $user->id]);
        $this->auditLedger->record('document_legal_hold_placed', $document, $before, $document->only(['legal_hold', 'legal_hold_reason']), self::ModuleCode);

        return $document;
    }

    /**
     * Release legal hold.
     */
    public function releaseLegalHold(DmsDocument $document): DmsDocument
    {
        $before = $document->only(['legal_hold', 'legal_hold_reason']);
        $document->update(['legal_hold' => false, 'legal_hold_reason' => null, 'legal_hold_at' => null, 'legal_hold_by' => null]);
        $this->auditLedger->record('document_legal_hold_released', $document, $before, $document->only(['legal_hold', 'legal_hold_reason']), self::ModuleCode);

        return $document;
    }

    /**
     * @throws ValidationException when the record does not exist in this tenant
     */
    public function link(DmsDocument $document, string $alias, string $recordId, User $user): DmsDocumentLink
    {
        if ($this->links->resolve($alias, $recordId) === null) {
            throw ValidationException::withMessages(['linkable_id' => __('documents_errors.link.record_not_found')]);
        }

        $link = DmsDocumentLink::firstOrCreate(
            ['tenant_id' => $document->tenant_id, 'document_id' => $document->id, 'linkable_type' => $alias, 'linkable_id' => $recordId],
            ['created_by' => $user->id]
        );

        if ($link->wasRecentlyCreated) {
            $this->audit('DOCUMENT_LINKED', $document, ['linkable_type' => $alias, 'linkable_id' => $recordId]);
        }

        return $link;
    }

    /**
     * Removes the link between a document and a business record.
     */
    public function unlink(DmsDocument $document, DmsDocumentLink $link): void
    {
        $this->audit('DOCUMENT_UNLINKED', $document, ['linkable_type' => $link->linkable_type, 'linkable_id' => (string) $link->linkable_id]);
        $link->delete();
    }

    /**
     * Takes the document out for editing: until it is checked in or the check-out is cancelled nobody else can add a
     * version, change it or delete it. Asking again as the holder changes nothing.
     *
     * @throws ConflictHttpException when somebody else holds it or a legal hold freezes it
     */
    public function checkOut(DmsDocument $document, User $user, ?string $note, ?int $expiresInMinutes = null): DmsDocument
    {
        return DB::transaction(function () use ($document, $user, $note, $expiresInMinutes): DmsDocument {
            $locked = DmsDocument::query()->lockForUpdate()->findOrFail($document->id);
            $this->assertNotOnHold($locked);

            if ($locked->isCheckedOut()) {
                $this->assertNotCheckedOutByOther($locked, $user);

                if ($expiresInMinutes !== null) {
                    $locked->update(['lock_expires_at' => now()->addMinutes($expiresInMinutes)]);
                    $this->audit('DOCUMENT_CHECK_OUT_EXTENDED', $locked, ['expires_in_minutes' => $expiresInMinutes]);
                }

                return $locked;
            }

            $locked->update(['checked_out_by' => $user->id, 'checked_out_at' => now(), 'checkout_note' => $note, 'lock_expires_at' => $expiresInMinutes !== null ? now()->addMinutes($expiresInMinutes) : null]);
            $this->audit('DOCUMENT_CHECKED_OUT', $locked, ['note' => $note, 'expires_in_minutes' => $expiresInMinutes]);

            return $locked;
        });
    }

    /**
     * Gives the document back, with the edited file as a new version when there is one. A file equal to the current
     * version is refused, and the document stays checked out so the holder can cancel instead.
     *
     * @throws ConflictHttpException when the document is not checked out by the caller
     * @throws DuplicateDocumentException when the file equals the current version
     */
    public function checkIn(DmsDocument $document, User $user, ?UploadedFile $file, ?string $comment): DmsDocument
    {
        $current = DmsDocument::query()->findOrFail($document->id);

        if (! $current->isCheckedOut()) {
            throw new ConflictHttpException(__('documents_errors.document.not_checked_out'));
        }

        $this->assertNotCheckedOutByOther($current, $user);

        if ($file !== null) {
            $this->addVersion($current, $file, $comment, $user);
        }

        return $this->release($document, 'DOCUMENT_CHECKED_IN', ['new_version' => $file !== null]);
    }

    /**
     * Drops a check-out without a new version. The holder does it, or an owner or administrator when the holder is
     * not available.
     *
     * @throws ConflictHttpException when the document is not checked out, or by somebody else and the caller is no manager
     */
    public function cancelCheckOut(DmsDocument $document, User $user, bool $asManager): DmsDocument
    {
        $current = DmsDocument::query()->findOrFail($document->id);

        if (! $current->isCheckedOut()) {
            throw new ConflictHttpException(__('documents_errors.document.not_checked_out'));
        }

        if (! $asManager) {
            $this->assertNotCheckedOutByOther($current, $user);
        }

        return $this->release($document, 'DOCUMENT_CHECK_OUT_CANCELLED', ['held_by' => (string) $current->checked_out_by, 'forced' => $asManager && (string) $current->checked_out_by !== (string) $user->id]);
    }

    /**
     * Records that the file of a version was downloaded: reading a confidential document is part of the audit trail.
     */
    public function recordDownload(DmsDocument $document, DmsDocumentVersion $version): void
    {
        $this->audit('DOCUMENT_DOWNLOADED', $document, ['version_number' => $version->version_number, 'sha256' => $version->sha256]);
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function release(DmsDocument $document, string $action, array $payload): DmsDocument
    {
        return DB::transaction(function () use ($document, $action, $payload): DmsDocument {
            $locked = DmsDocument::query()->lockForUpdate()->findOrFail($document->id);
            $locked->update(['checked_out_by' => null, 'checked_out_at' => null, 'checkout_note' => null, 'lock_expires_at' => null]);
            $this->audit($action, $locked, $payload);

            return $locked;
        });
    }

    /**
     * @throws ConflictHttpException
     */
    private function assertNotCheckedOutByOther(DmsDocument $document, ?User $user): void
    {
        if ($document->isCheckedOut() && ($user === null || (string) $document->checked_out_by !== (string) $user->id)) {
            throw new ConflictHttpException(__('documents_errors.document.checked_out_by_other'));
        }
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function audit(string $action, DmsDocument $document, array $payload): void
    {
        $this->auditLedger->record($action, $document, null, $payload, self::ModuleCode);
    }

    /**
     * Files stored more than once in the tenant, among the documents the caller can see.
     *
     * @param  Collection<int, string>  $visibleDocumentIds
     * @return list<array{sha256: string, document_ids: list<string>}>
     */
    public function duplicateGroups(Collection $visibleDocumentIds): array
    {
        return DmsDocumentVersion::query()
            ->whereIn('document_id', $visibleDocumentIds)
            ->get(['document_id', 'sha256'])
            ->groupBy('sha256')
            ->map(static fn (Collection $versions, string $hash): array => [
                'sha256' => $hash,
                'document_ids' => $versions->pluck('document_id')->map(static fn (mixed $id): string => (string) $id)->unique()->values()->all(),
            ])
            ->filter(static fn (array $group): bool => count($group['document_ids']) > 1)
            ->values()
            ->all();
    }

    /**
     * @throws DuplicateDocumentException
     */
    private function assertNotDuplicate(string $hash): void
    {
        $existing = DmsDocumentVersion::query()->where('sha256', $hash)->first();

        if ($existing !== null) {
            throw new DuplicateDocumentException((string) $existing->document_id, $hash);
        }
    }

    /**
     * @throws ConflictHttpException
     */
    private function assertNotOnHold(DmsDocument $document): void
    {
        if ($document->legal_hold) {
            throw new ConflictHttpException(__('documents_errors.document.legal_hold'));
        }
    }

    /**
     * @param  array{disk: string, path: string, blob_id?: string|null}  $stored
     * @param  array<string, mixed>  $options  source, capture_metadata, is_locked, signature_envelope_id, restored_from_version
     */
    private function addVersionRow(DmsDocument $document, array $stored, string $name, string $mime, int $size, string $hash, ?string $comment, User $user, array $options = []): DmsDocumentVersion
    {
        $number = $document->current_version + 1;
        $version = DmsDocumentVersion::create([
            'tenant_id' => $document->tenant_id,
            'document_id' => $document->id,
            'version_number' => $number,
            'disk' => $stored['disk'],
            'path' => $stored['path'],
            'original_name' => $name,
            'mime_type' => $mime,
            'size' => $size,
            'sha256' => $hash,
            'comment' => $comment,
            'uploaded_by' => $user->id,
            'blob_id' => $stored['blob_id'] ?? null,
            'source' => $options['source'] ?? 'web',
            'capture_metadata' => $options['capture_metadata'] ?? null,
            'is_locked' => (bool) ($options['is_locked'] ?? false),
            'signature_envelope_id' => $options['signature_envelope_id'] ?? null,
            'restored_from_version' => $options['restored_from_version'] ?? null,
        ]);

        $document->update(['current_version' => $number]);

        return $version;
    }

    /**
     * The retention date starts from the creation of the document. A policy can be picked by hand or by document type.
     */
    private function applyRetention(DmsDocument $document): void
    {
        $policy = $document->retention_policy_id !== null
            ? DmsRetentionPolicy::query()->find($document->retention_policy_id)
            : DmsRetentionPolicy::query()->where('is_active', true)->whereNotNull('document_type')->where('document_type', $document->document_type)->first();

        $document->update([
            'retention_policy_id' => $policy?->id,
            'retention_until' => $policy === null ? null : CarbonImmutable::parse($document->created_at)->addMonthsNoOverflow($policy->retention_months)->toDateString(),
        ]);
    }

    /**
     * @param  list<string>  $tagIds
     * @return array<string, array{tenant_id: string}>
     */
    private function withTenant(array $tagIds): array
    {
        $tenantId = (string) $this->tenantContext->getTenantId();

        return collect($tagIds)->mapWithKeys(static fn (string $id): array => [$id => ['tenant_id' => $tenantId]])->all();
    }

    private function refreshSearchText(DmsDocument $document): void
    {
        $tags = $document->tags()->pluck('name')->all();
        $files = $document->versions()->pluck('original_name')->map(static fn (string $name): string => strtr($name, '._-', '   '))->all();
        $metadata = collect($document->metadata ?? [])->flatten()->filter(static fn (mixed $value): bool => is_scalar($value))->all();

        $document->update(['search_text' => implode(' ', [...$tags, ...$files, ...$metadata])]);
    }
}
