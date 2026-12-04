<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PrintDesigner\Models\PrintDocumentTemplate;
use Modules\PrintDesigner\Models\TemplateDataBindingField;

/**
 * @mixin PrintDocumentTemplate
 */
final class TemplateDetailResource extends JsonResource
{
    /**
     * @param  array{six_certified: bool, fattura_pa_compliant: bool}  $compliance
     * @param  list<array{key: string, translation_key: string, children: list<TemplateDataBindingField>}>|null  $bindingFields
     */
    public function __construct(mixed $resource, private readonly array $compliance = ['six_certified' => false, 'fattura_pa_compliant' => false], private readonly ?array $bindingFields = null)
    {
        parent::__construct($resource);
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $summary = (new TemplateSummaryResource($this->resource))->toArray($request);
        $versions = $this->versions->values();
        $history = [];

        foreach ($versions as $index => $version) {
            $history[] = new VersionResource($version, $versions[$index + 1]->layout_schema_json ?? null);
        }

        $detail = $summary + [
            'layout_schema_json' => $this->layout_schema_json,
            'css_print_styles' => $this->css_print_styles,
            'created_by' => $this->created_by,
            'updated_by' => $this->updated_by,
            'created_at' => $this->created_at?->toIso8601String(),
            'compliance' => $this->compliance,
            'protected_zones' => ZoneResource::collection($this->zones),
            'versions' => $history,
        ];

        if ($this->bindingFields !== null) {
            $detail['binding_fields'] = array_map(static fn (array $category): array => [
                'key' => $category['key'],
                'translation_key' => $category['translation_key'],
                'children' => BindingFieldResource::collection($category['children']),
            ], $this->bindingFields);
        }

        return $detail;
    }
}
