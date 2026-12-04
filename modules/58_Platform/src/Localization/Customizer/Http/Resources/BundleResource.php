<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Platform\Localization\Customizer\Application\Data\BundleData;

/**
 * The merged bundle of a locale: flat entries, or the delta since the version the client holds.
 *
 * @property BundleData $resource
 */
final class BundleResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $bundle = $this->resource;

        $data = [
            'locale' => $bundle->locale,
            'version_hash' => $bundle->versionHash,
            'etag' => $bundle->etag(),
        ];

        if ($bundle->delta !== null) {
            $data += ['mode' => 'delta', 'added' => (object) $bundle->delta['added'], 'updated' => (object) $bundle->delta['updated'], 'deleted' => $bundle->delta['deleted'], 'current_version_hash' => $bundle->versionHash];
        } else {
            $data += ['mode' => 'full', 'full_resync_required' => $bundle->fullResyncRequired, 'entries' => (object) $bundle->entries];
        }

        if ($bundle->metadata !== null) {
            $data['metadata'] = (object) $bundle->metadata;
        }

        return $data;
    }
}
