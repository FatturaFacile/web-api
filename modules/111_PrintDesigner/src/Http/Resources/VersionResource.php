<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PrintDesigner\Domain\Services\LayoutDiff;
use Modules\PrintDesigner\Models\PrintDocumentTemplateVersion;

/**
 * A version of the history. The summary carries the element level difference against the previous version; the detail also carries the snapshot.
 *
 * @mixin PrintDocumentTemplateVersion
 */
final class VersionResource extends JsonResource
{
    /**
     * @param  array<string, mixed>|null  $previousLayout  the layout of the previous version (null for the first)
     */
    public function __construct(mixed $resource, private readonly ?array $previousLayout = null, private readonly bool $withLayout = false)
    {
        parent::__construct($resource);
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $data = [
            'id' => $this->id,
            'version_number' => $this->version_number,
            'change_summary' => $this->change_summary,
            'created_by' => $this->created_by,
            'created_at' => $this->created_at?->toIso8601String(),
            'diff' => LayoutDiff::counts($this->previousLayout, $this->layout_schema_json),
        ];

        if ($this->withLayout) {
            $data['layout_schema_json'] = $this->layout_schema_json;
            $data['css_print_styles'] = $this->css_print_styles;
            $data['protected_zones'] = $this->protected_zones_snapshot_json ?? [];
            $data['geometry'] = $this->geometry_snapshot_json;
        }

        return $data;
    }
}
