<?php

declare(strict_types=1);

namespace Modules\Documents\Models;

use App\Models\Pivots\AuditedPivot;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\BelongsToMany;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Database\Eloquent\Relations\HasOne;
use Illuminate\Support\Carbon;
use Modules\Documents\Services\DocumentApprovalWorkflowBridge;
use Modules\DocumentTrust\Exceptions\PreservationImmutableException;
use Modules\DocumentTrust\Services\PreservationLock;
use Modules\Workflow\Contracts\ApprovableDocument;
use Modules\Workflow\Enums\ApprovalOutcome;

/**
 * Eloquent model of the dms document (tenant scoped where it has a tenant_id).
 *
 * @property ?Carbon $retention_until
 * @property ?string $checked_out_by
 * @property ?Carbon $checked_out_at
 * @property ?Carbon $lock_expires_at
 * @property ?string $checkout_note
 * @property array<string, mixed>|null $metadata
 */
final class DmsDocument extends BaseEnterpriseModel implements ApprovableDocument
{
    protected $table = 'dms_documents';

    /**
     * The generated full-text column is internal.
     *
     * @var list<string>
     */
    protected $hidden = ['search_vector', 'search_text', 'ocr_text'];

    /**
     * A document that belongs to a closed preservation package is immutable: it cannot be changed, versioned, deleted or
     * purged by retention (module 32, PreservationLock).
     */
    protected static function booted(): void
    {
        self::updating(static function (self $document): void {
            if (PreservationLock::documentIsPreserved((string) $document->id)) {
                throw new PreservationImmutableException('This document is part of a closed preservation package and cannot change.');
            }
        });

        self::deleting(static function (self $document): void {
            if (PreservationLock::documentIsPreserved((string) $document->id)) {
                throw new PreservationImmutableException('This document is part of a closed preservation package and cannot be deleted.');
            }
        });
    }

    /**
     * {@inheritDoc}
     */
    public function approvalSubjectType(): string
    {
        return 'dms_document';
    }

    /**
     * {@inheritDoc}
     *
     * A document has no amount: the matrices of the DMS look at its type and folder.
     */
    public function approvalAttributes(): array
    {
        return array_filter([
            'document_type' => $this->document_type,
            'folder_id' => $this->folder_id,
        ], static fn (mixed $value): bool => $value !== null);
    }

    /**
     * {@inheritDoc}
     */
    public function requesterId(): ?string
    {
        return $this->created_by !== null ? (string) $this->created_by : null;
    }

    /**
     * {@inheritDoc}
     *
     * The request of the document manager mirrors the end of the instance.
     */
    public function onApprovalCompleted(ApprovalOutcome $outcome): void
    {
        app(DocumentApprovalWorkflowBridge::class)->applyOutcome($this, $outcome);
    }

    protected function casts(): array
    {
        return [
            'access_roles' => 'array',
            'metadata' => 'array',
            'retention_until' => 'date',
            'legal_hold' => 'boolean',
            'is_confidential' => 'boolean',
            'legal_hold_at' => 'datetime',
            'checked_out_at' => 'datetime',
            'lock_expires_at' => 'datetime',
            'current_version' => 'integer',
        ];
    }

    /**
     * Whether somebody has the document checked out, which keeps everybody else from changing it.
     */
    public function isCheckedOut(): bool
    {
        return $this->checked_out_by !== null && ($this->lock_expires_at === null || $this->lock_expires_at->isFuture());
    }

    /**
     * @return BelongsTo<DmsFolder, $this>
     */
    public function folder(): BelongsTo
    {
        return $this->belongsTo(DmsFolder::class, 'folder_id');
    }

    /**
     * @return BelongsTo<DmsRetentionPolicy, $this>
     */
    public function retentionPolicy(): BelongsTo
    {
        return $this->belongsTo(DmsRetentionPolicy::class, 'retention_policy_id');
    }

    /**
     * @return HasMany<DmsDocumentVersion, $this>
     */
    public function versions(): HasMany
    {
        return $this->hasMany(DmsDocumentVersion::class, 'document_id')->orderByDesc('version_number');
    }

    /**
     * @return HasOne<DmsDocumentVersion, $this>
     */
    public function latestVersion(): HasOne
    {
        return $this->hasOne(DmsDocumentVersion::class, 'document_id')
            ->whereRaw('dms_document_versions.id = (SELECT v.id FROM dms_document_versions v WHERE v.document_id = dms_document_versions.document_id AND v.deleted_at IS NULL ORDER BY v.version_number DESC, CAST(v.id AS TEXT) DESC LIMIT 1)');
    }

    /**
     * Calculated grid columns as portable SQL: the file name of the newest version.
     *
     * @return array<string, string>
     */
    public function gridColumns(): array
    {
        return [
            'latest_file_name' => '(SELECT v.original_name FROM dms_document_versions v WHERE v.document_id = dms_documents.id ORDER BY v.version_number DESC LIMIT 1)',
        ];
    }

    /**
     * @return HasMany<DmsDocumentLink, $this>
     */
    public function links(): HasMany
    {
        return $this->hasMany(DmsDocumentLink::class, 'document_id');
    }

    /**
     * @return BelongsToMany<DmsTag, $this, AuditedPivot, 'pivot'>
     */
    public function tags(): BelongsToMany
    {
        return $this->belongsToMany(DmsTag::class, 'dms_document_tag', 'document_id', 'tag_id')
            ->using(AuditedPivot::class)
            ->withPivot('tenant_id');
    }
}
