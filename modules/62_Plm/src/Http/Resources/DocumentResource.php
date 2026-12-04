<?php

declare(strict_types=1);

namespace Modules\Plm\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Plm\Models\PlmDocument;
use Modules\Plm\Models\PlmDocumentVersion;

/**
 * A technical document with its versions (file metadata and checksum; the storage path is never exposed).
 *
 * @mixin PlmDocument
 */
final class DocumentResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'mfg_item_id' => $this->mfg_item_id,
            'item' => $this->whenLoaded('item', fn (): ?array => $this->item === null ? null : ['id' => $this->item->id, 'item_code' => $this->item->item_code, 'name' => $this->item->name]),
            'revision_id' => $this->revision_id,
            'revision' => $this->whenLoaded('revision', fn (): ?array => $this->revision === null ? null : ['id' => $this->revision->id, 'revision' => $this->revision->revision, 'status' => $this->revision->status]),
            'code' => $this->code,
            'title' => $this->title,
            'category' => $this->category,
            'status' => $this->status,
            'description' => $this->description,
            'current_version' => $this->current_version,
            'decided_by' => $this->decided_by,
            'decided_at' => $this->decided_at?->toIso8601String(),
            'decision_comment' => $this->decision_comment,
            'audit_trail' => $this->audit_trail_json ?? [],
            'versions' => $this->whenLoaded('versions', fn (): array => $this->versions->map(static fn (PlmDocumentVersion $version): array => [
                'version' => $version->version,
                'file_name' => $version->file_name,
                'extension' => $version->extension,
                'mime_type' => $version->mime_type,
                'size_bytes' => $version->size_bytes,
                'checksum_sha256' => $version->checksum_sha256,
                'change_note' => $version->change_note,
                'uploaded_by' => $version->uploaded_by,
                'previewable' => in_array($version->extension, PlmDocument::Previewable, true),
                'created_at' => $version->created_at?->toIso8601String(),
            ])->all()),
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
