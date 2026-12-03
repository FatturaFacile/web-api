<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\BulkOperations\Models\BulkDuplicateReview;

/**
 * @mixin BulkDuplicateReview
 */
final class DuplicateReviewResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        /** @var BulkDuplicateReview $review */
        $review = $this->resource;

        return [
            'id' => $review->id,
            'row_number' => $review->row_number,
            'status' => $review->status,
            'match_key' => $review->match_key,
            'matched_record_id' => $review->matched_record_id,
            'payload' => $review->payload,
            'resolved_at' => $review->resolved_at?->toIso8601String(),
        ];
    }
}
