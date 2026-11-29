<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Arr;
use Illuminate\Support\Str;
use Modules\NutritionPractice\Domain\Enums\PhysiologicalState;
use Modules\NutritionPractice\Domain\Enums\RecordStatus;
use Modules\NutritionPractice\Domain\Exceptions\NutritionException;
use Modules\NutritionPractice\Models\NutritionRecord;

/**
 * Patient clinical and nutritional records: demographics, clinical background, targets, practitioner category, consent and Sistema TS opposition.
 */
final class RecordService
{
    private const array FIELDS = [
        'customer_id', 'patient_user_id', 'patient_name', 'biological_sex', 'birth_date', 'height_cm', 'activity_level_pal', 'clinical_notes', 'allergies_intolerances',
        'pathological_conditions', 'physiological_state', 'target_weight_kg', 'target_kcal', 'macro_split_target', 'practitioner_category', 'professional_register_number',
        'informed_consent_at', 'privacy_policy_version', 'sistema_ts_opt_out',
    ];

    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * @param  array<string, mixed>  $filters  status, practitioner_category, q
     * @return LengthAwarePaginator<int, NutritionRecord>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = NutritionRecord::query()->orderBy('patient_name');

        foreach (['status', 'practitioner_category'] as $field) {
            if (! empty($filters[$field])) {
                $query->where($field, (string) $filters[$field]);
            }
        }

        if (! empty($filters['q'])) {
            $term = '%'.mb_strtolower((string) $filters['q']).'%';
            $query->where(static fn ($inner) => $inner->whereRaw('LOWER(patient_name) LIKE ?', [$term])->orWhereRaw('LOWER(record_code) LIKE ?', [$term]));
        }

        return $query->paginate($perPage);
    }

    /**
     * @throws NutritionException record_not_found
     */
    public function find(string $id): NutritionRecord
    {
        return NutritionRecord::query()->find($id) ?? throw NutritionException::because('record_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): NutritionRecord
    {
        $payload = Arr::only($data, self::FIELDS);
        $payload['physiological_state'] ??= PhysiologicalState::STANDARD->value;

        return NutritionRecord::query()->create($payload + [
            'tenant_id' => (string) $this->tenantContext->getTenantId(),
            'record_code' => (string) ($data['record_code'] ?? $this->nextCode()),
            'status' => RecordStatus::ACTIVE->value,
            'created_by' => $userId,
        ])->refresh();
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws NutritionException record_not_found, record_archived
     */
    public function update(string $id, array $data): NutritionRecord
    {
        $record = $this->find($id);

        if ($record->status === RecordStatus::ARCHIVED) {
            throw NutritionException::because('record_archived');
        }

        $changes = Arr::only($data, self::FIELDS);

        if (isset($data['status'])) {
            $changes['status'] = $data['status'];
        }

        $record->update($changes);

        return $record->refresh();
    }

    /**
     * @throws NutritionException record_not_found
     */
    public function archive(string $id): NutritionRecord
    {
        $record = $this->find($id);
        $record->update(['status' => RecordStatus::ARCHIVED->value]);

        return $record->refresh();
    }

    private function nextCode(): string
    {
        do {
            $code = 'NUT-'.now()->format('Y').'-'.Str::upper(Str::random(5));
        } while (NutritionRecord::query()->where('record_code', $code)->exists());

        return $code;
    }
}
