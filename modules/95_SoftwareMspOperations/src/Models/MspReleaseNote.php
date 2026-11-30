<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;
use Modules\SoftwareMspOperations\Domain\Enums\ReleaseNoteStatus;

/**
 * Release note published by the software house / MSP to its customers.
 *
 * @property ReleaseNoteStatus $status
 * @property Carbon|null $published_at
 * @property array<string, mixed>|null $customer_ids
 */
final class MspReleaseNote extends BaseEnterpriseModel
{
    protected $table = 'msp_release_notes';

    protected function casts(): array
    {
        return [
            'status' => ReleaseNoteStatus::class,
            'published_at' => 'datetime',
            'customer_ids' => 'array',
        ];
    }
}
