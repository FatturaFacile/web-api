<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Modules\PoolWellness\Domain\Exceptions\PoolWellnessException;

/**
 * Stores the before / after photos of a visit (base64 data URLs sent by the technician app) on the private disk of the vertical. The content is
 * checked as an image of an admitted type and size; the call happens before the database transaction of the visit.
 */
final class PhotoStore
{
    private const array EXTENSIONS = ['image/jpeg' => 'jpg', 'image/png' => 'png', 'image/webp' => 'webp'];

    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * @param  list<array{kind: string, data_url: string}>  $photos
     * @return list<array{kind: string, path: string, captured_at: string}>
     *
     * @throws PoolWellnessException invalid_photo
     */
    public function store(string $visitId, array $photos): array
    {
        $stored = [];
        $disk = Storage::disk((string) config('pool_wellness.visit.photo_disk'));
        $allowed = (array) config('pool_wellness.visit.photo_mime_types');
        $maxBytes = (int) config('pool_wellness.visit.photo_max_kilobytes') * 1024;

        foreach ($photos as $photo) {
            if (! preg_match('#^data:image/[a-z+]+;base64,#', $photo['data_url'], $match)) {
                throw PoolWellnessException::because('invalid_photo');
            }

            $binary = base64_decode(substr($photo['data_url'], strlen($match[0])), true);
            $info = $binary === false || $binary === '' || strlen($binary) > $maxBytes ? false : getimagesizefromstring($binary);

            if ($binary === false || $info === false || ! in_array($info['mime'], $allowed, true) || ! isset(self::EXTENSIONS[$info['mime']])) {
                throw PoolWellnessException::because('invalid_photo');
            }

            $path = 'pool-wellness/'.$this->tenantContext->getTenantId().'/'.$visitId.'/'.Str::uuid()->toString().'.'.self::EXTENSIONS[$info['mime']];
            $disk->put($path, $binary);
            $stored[] = ['kind' => $photo['kind'], 'path' => $path, 'captured_at' => Carbon::now()->toIso8601String()];
        }

        return $stored;
    }
}
