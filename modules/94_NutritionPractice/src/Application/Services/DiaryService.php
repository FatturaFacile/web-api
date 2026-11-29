<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Application\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Arr;
use Illuminate\Support\Facades\Storage;
use Modules\NutritionPractice\Domain\Enums\AdherenceStatus;
use Modules\NutritionPractice\Domain\Exceptions\NutritionException;
use Modules\NutritionPractice\Models\FoodDiaryEntry;
use Modules\NutritionPractice\Models\MealPlan;

/**
 * Patient food diary: the patient logs meals (adherence, foods, water, hunger and satiety, mood, photos); the practitioner reviews the entries and
 * answers with feedback. The photos live on a private disk and are served only through the authorised endpoint.
 */
final class DiaryService
{
    private const array FIELDS = [
        'logged_at', 'meal_slot', 'adherence_status', 'actual_foods', 'estimated_kcal', 'water_intake_ml', 'hunger_level_1_5', 'satiety_level_1_5', 'mood_energy_tag', 'patient_comment',
    ];

    public function __construct(private readonly RecordService $records, private readonly MealPlanService $plans) {}

    /**
     * @param  array<string, mixed>  $filters  unreviewed, from, to, meal_slot, adherence_status
     * @return LengthAwarePaginator<int, FoodDiaryEntry>
     */
    public function paginate(string $recordId, array $filters, int $perPage): LengthAwarePaginator
    {
        $this->records->find($recordId);
        $query = FoodDiaryEntry::query()->where('nutrition_record_id', $recordId)->orderByDesc('logged_at');

        if (! empty($filters['unreviewed']) && filter_var($filters['unreviewed'], FILTER_VALIDATE_BOOLEAN)) {
            $query->whereNull('reviewed_at');
        }

        foreach (['meal_slot', 'adherence_status'] as $field) {
            if (! empty($filters[$field])) {
                $query->where($field, (string) $filters[$field]);
            }
        }

        if (! empty($filters['from'])) {
            $query->whereDate('logged_at', '>=', (string) $filters['from']);
        }

        if (! empty($filters['to'])) {
            $query->whereDate('logged_at', '<=', (string) $filters['to']);
        }

        return $query->paginate($perPage);
    }

    /**
     * @throws NutritionException entry_not_found
     */
    public function find(string $id): FoodDiaryEntry
    {
        return FoodDiaryEntry::query()->find($id) ?? throw NutritionException::because('entry_not_found', [], 404);
    }

    /**
     * Logs a meal; it belongs to the plan published to the patient at that moment.
     *
     * @param  array<string, mixed>  $data
     * @param  list<UploadedFile>  $photos
     *
     * @throws NutritionException record_not_found
     */
    public function log(string $recordId, array $data, array $photos): FoodDiaryEntry
    {
        $record = $this->records->find($recordId);
        $plan = $this->plans->published($recordId);
        $foods = (array) ($data['actual_foods'] ?? []);
        $estimated = $data['estimated_kcal'] ?? ($foods === [] ? null : (int) round(array_sum(array_map(static fn (array $food): float => (float) ($food['kcal'] ?? 0), $foods))));

        $entry = FoodDiaryEntry::query()->create(Arr::only($data, self::FIELDS) + [
            'tenant_id' => (string) $record->tenant_id,
            'nutrition_record_id' => (string) $record->id,
            'meal_plan_id' => $plan?->id,
            'logged_at' => $data['logged_at'] ?? now()->toDateTimeString(),
            'adherence_status' => $data['adherence_status'] ?? AdherenceStatus::FOLLOWED->value,
            'water_intake_ml' => (int) ($data['water_intake_ml'] ?? 0),
            'estimated_kcal' => $estimated,
            'photo_storage_paths' => $this->storePhotos($record->tenant_id, (string) $record->id, $photos),
        ]);

        return $entry->refresh();
    }

    /**
     * The practitioner reviews an entry and may leave feedback.
     *
     * @throws NutritionException entry_not_found
     */
    public function review(string $id, ?string $feedback): FoodDiaryEntry
    {
        $entry = $this->find($id);
        $entry->update(['practitioner_feedback' => $feedback ?? $entry->practitioner_feedback, 'reviewed_at' => now()]);

        return $entry->refresh();
    }

    /**
     * Content and mime type of a photo of an entry.
     *
     * @return array{content: string, mime: string, name: string}
     *
     * @throws NutritionException entry_not_found, photo_not_found
     */
    public function photo(string $id, int $index): array
    {
        $entry = $this->find($id);
        $path = ($entry->photo_storage_paths ?? [])[$index] ?? null;
        $disk = Storage::disk((string) config('nutrition_practice.diary.photo_disk'));

        if ($path === null || ! $disk->exists($path)) {
            throw NutritionException::because('photo_not_found', [], 404);
        }

        return ['content' => (string) $disk->get($path), 'mime' => (string) ($disk->mimeType($path) ?: 'application/octet-stream'), 'name' => basename($path)];
    }

    /**
     * Adherence of a period: counts per status, the adherence share (followed or substituted), the daily water average and the hunger and satiety averages.
     *
     * @return array{entries: int, adherence_pct: float|null, by_status: array<string, int>, avg_daily_water_ml: float, avg_hunger: float|null, avg_satiety: float|null, unreviewed: int}
     *
     * @throws NutritionException record_not_found
     */
    public function summary(string $recordId, ?string $from, ?string $to): array
    {
        $this->records->find($recordId);
        $query = FoodDiaryEntry::query()->where('nutrition_record_id', $recordId);

        if ($from !== null) {
            $query->whereDate('logged_at', '>=', $from);
        }

        if ($to !== null) {
            $query->whereDate('logged_at', '<=', $to);
        }

        $entries = $query->get();
        $byStatus = array_fill_keys(AdherenceStatus::values(), 0);

        foreach ($entries as $entry) {
            $byStatus[$entry->adherence_status->value]++;
        }

        $days = $entries->groupBy(static fn (FoodDiaryEntry $entry): string => $entry->logged_at->toDateString());
        $water = $days->isEmpty() ? 0.0 : round($days->map(static fn ($day): int => (int) $day->sum('water_intake_ml'))->avg(), 1);
        $hunger = $entries->whereNotNull('hunger_level_1_5')->avg('hunger_level_1_5');
        $satiety = $entries->whereNotNull('satiety_level_1_5')->avg('satiety_level_1_5');
        $followed = $byStatus[AdherenceStatus::FOLLOWED->value] + $byStatus[AdherenceStatus::SUBSTITUTED->value];

        return [
            'entries' => $entries->count(),
            'adherence_pct' => $entries->isEmpty() ? null : round($followed / $entries->count() * 100, 1),
            'by_status' => $byStatus,
            'avg_daily_water_ml' => (float) $water,
            'avg_hunger' => $hunger === null ? null : round((float) $hunger, 1),
            'avg_satiety' => $satiety === null ? null : round((float) $satiety, 1),
            'unreviewed' => $entries->whereNull('reviewed_at')->count(),
        ];
    }

    /**
     * Water drunk today against the hydration target of the published plan.
     *
     * @return array{target_ml: int|null, intake_ml: int, reminder_interval_min: int|null}
     */
    public function hydrationToday(string $recordId): array
    {
        $plan = $this->plans->published($recordId);
        $intake = (int) FoodDiaryEntry::query()->where('nutrition_record_id', $recordId)->whereDate('logged_at', now()->toDateString())->sum('water_intake_ml');

        return [
            'target_ml' => $plan instanceof MealPlan ? $plan->hydration_target_ml : null,
            'intake_ml' => $intake,
            'reminder_interval_min' => $plan instanceof MealPlan ? $plan->daily_water_reminder_interval_min : null,
        ];
    }

    /**
     * @param  list<UploadedFile>  $photos
     * @return list<string>
     */
    private function storePhotos(?string $tenantId, string $recordId, array $photos): array
    {
        $disk = Storage::disk((string) config('nutrition_practice.diary.photo_disk'));
        $directory = trim((string) config('nutrition_practice.diary.photo_directory'), '/').'/'.($tenantId ?? 'global').'/'.$recordId;
        $paths = [];

        foreach (array_slice($photos, 0, (int) config('nutrition_practice.diary.max_photos')) as $photo) {
            $paths[] = (string) $disk->putFile($directory, $photo);
        }

        return $paths;
    }
}
