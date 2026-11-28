<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Application\Commands;

/**
 * Record a gynecological ultrasound of a mare with the optional ovulation induction, insemination and pregnancy check.
 */
final readonly class RecordMareFollicularExamAndInseminationCommand
{
    /**
     * @param  array{day: int, positive: bool|null, twins: bool|null, twin_reduction: bool|null}|null  $pregnancyCheck
     */
    public function __construct(
        public string $cycleId,
        public string $examinedOn,
        public ?float $leftOvaryFollicleMm = null,
        public ?float $rightOvaryFollicleMm = null,
        public int $uterineEdemaGrade = 0,
        public ?string $ovulationInductionDrug = null,
        public ?string $ovulationInductionAt = null,
        public bool $inseminated = false,
        public ?string $aiType = null,
        public ?string $strawId = null,
        public ?string $inseminationAt = null,
        public ?array $pregnancyCheck = null,
        public ?string $notes = null,
    ) {}

    /**
     * @param  array<string, mixed>  $data  validated request data
     */
    public static function fromArray(string $cycleId, array $data): self
    {
        $check = $data['pregnancy_check'] ?? null;

        return new self(
            cycleId: $cycleId,
            examinedOn: (string) $data['examined_on'],
            leftOvaryFollicleMm: isset($data['left_ovary_follicle_mm']) ? (float) $data['left_ovary_follicle_mm'] : null,
            rightOvaryFollicleMm: isset($data['right_ovary_follicle_mm']) ? (float) $data['right_ovary_follicle_mm'] : null,
            uterineEdemaGrade: (int) ($data['uterine_edema_grade'] ?? 0),
            ovulationInductionDrug: isset($data['ovulation_induction_drug']) ? (string) $data['ovulation_induction_drug'] : null,
            ovulationInductionAt: isset($data['ovulation_induction_at']) ? (string) $data['ovulation_induction_at'] : null,
            inseminated: (bool) ($data['inseminated'] ?? false),
            aiType: isset($data['ai_type']) ? (string) $data['ai_type'] : null,
            strawId: isset($data['straw_id']) ? (string) $data['straw_id'] : null,
            inseminationAt: isset($data['insemination_at']) ? (string) $data['insemination_at'] : null,
            pregnancyCheck: is_array($check) ? [
                'day' => (int) $check['day'],
                'positive' => isset($check['positive']) ? (bool) $check['positive'] : null,
                'twins' => isset($check['twins']) ? (bool) $check['twins'] : null,
                'twin_reduction' => isset($check['twin_reduction']) ? (bool) $check['twin_reduction'] : null,
            ] : null,
            notes: isset($data['notes']) ? (string) $data['notes'] : null,
        );
    }
}
