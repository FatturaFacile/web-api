<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\ConsignmentStock\Domain\Enums\AgreementStatus;
use Modules\ConsignmentStock\Domain\Enums\DeclarationType;
use Modules\ConsignmentStock\Domain\Enums\Direction;
use Modules\ConsignmentStock\Domain\Enums\IntrastatSection;
use Modules\ConsignmentStock\Domain\Enums\LotStatus;
use Modules\ConsignmentStock\Domain\Enums\RegisterMovementType;
use Modules\ConsignmentStock\Domain\Enums\TrafficLight;

/** Filters of the lists and of the register export (agreements, lot positions, declarations, register). */
final class ListFilterRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'agreement_id' => ['nullable', 'uuid'],
            'partner_id' => ['nullable', 'uuid'],
            'product_id' => ['nullable', 'uuid'],
            'direction' => ['nullable', Rule::in(Direction::values())],
            'status' => ['nullable', Rule::in(array_merge(AgreementStatus::values(), LotStatus::values()))],
            'traffic_light' => ['nullable', Rule::in(TrafficLight::values())],
            'declaration_type' => ['nullable', Rule::in(DeclarationType::values())],
            'movement_type' => ['nullable', Rule::in(RegisterMovementType::values())],
            'intrastat_section' => ['nullable', Rule::in(IntrastatSection::values())],
            'from' => ['nullable', 'date'],
            'to' => ['nullable', 'date', 'after_or_equal:from'],
            'format' => ['nullable', Rule::in(['csv', 'pdf'])],
            'page' => ['nullable', 'integer', 'min:1'],
            'per_page' => ['nullable', 'integer', 'min:1', 'max:100'],
        ];
    }
}
