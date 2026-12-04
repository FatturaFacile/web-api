<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierPortal\Models\OrderAttachmentShare;

/**
 * A technical file shared with the supplier. The storage path never leaves the server: the file is fetched through the
 * download endpoint of the share.
 *
 * @mixin OrderAttachmentShare
 */
final class OrderAttachmentShareResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'purchase_order_id' => $this->purchase_order_id,
            'purchase_order_line_id' => $this->purchase_order_line_id,
            'kind' => $this->kind,
            'title' => $this->title,
            'file_name' => $this->attachment?->original_name,
            'mime_type' => $this->attachment?->mime_type,
            'size' => $this->attachment?->size,
            'attachment_id' => $this->when(! $request->attributes->has('portalSupplier'), $this->attachment_id),
            'shared_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
