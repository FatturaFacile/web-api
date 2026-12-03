<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\SwissFiscal\Domain\Services\PaymentReference;
use Modules\Treasury\Models\PagoPaPaymentNotice;
use Modules\Treasury\Services\PagoPaNoticeService;
use Modules\UniversitySis\Application\Queries\UniversityQueries;
use Modules\UniversitySis\Domain\Enums\FeeComponent;
use Modules\UniversitySis\Domain\Enums\Jurisdiction;
use Modules\UniversitySis\Domain\Enums\PaymentStatus;
use Modules\UniversitySis\Domain\Enums\TuitionRegime;
use Modules\UniversitySis\Domain\Exceptions\UniversitySisException;
use Modules\UniversitySis\Domain\Services\InstallmentPlanner;
use Modules\UniversitySis\Domain\Services\ItalianTuitionCalculator;
use Modules\UniversitySis\Domain\Services\SwissFeeCalculator;
use Modules\UniversitySis\Domain\ValueObjects\FeeAssessment;
use Modules\UniversitySis\Models\DegreeProgram;
use Modules\UniversitySis\Models\StudentCareer;
use Modules\UniversitySis\Models\TuitionFee;

/**
 * Fee assessments and installments. Italy: tuition by ISEE-U with the No-Tax Area, the merit reduction and the DSU scholarship exemption, regional tax and
 * stamp duty, every installment issued as a PagoPA payment notice (Mod 351). Switzerland: semester fees by fiscal domicile, a QR reference for the QR-bill
 * (Mod 023) of every installment, and the intercantonal CIU / FHV contribution recorded against the canton of origin. An overdue installment is the
 * administrative hold (morosita) that blocks the exam bookings.
 */
final class TuitionHandler
{
    public function __construct(
        private readonly UniversityQueries $queries,
        private readonly InstallmentPlanner $planner,
        private readonly PagoPaNoticeService $pagoPa,
        private readonly TenantContext $tenant,
    ) {}

    /**
     * @param  array<string, mixed>  $data  academic_year, study_year, merit_cfu_by_aug10, dsu_scholarship_exempt, installments, isee_u_value, isee_u_protocol_inps
     * @return Collection<int, TuitionFee>
     */
    public function assess(string $careerId, array $data, ?string $userId): Collection
    {
        return DB::transaction(function () use ($careerId, $data, $userId): Collection {
            $career = $this->queries->career($careerId);
            $program = $this->queries->program($career->degree_program_id);
            $year = (string) $data['academic_year'];
            $this->releaseExisting($career, $year);

            if (array_key_exists('isee_u_value', $data) || array_key_exists('isee_u_protocol_inps', $data)) {
                $career->forceFill(array_intersect_key($data, array_flip(['isee_u_value', 'isee_u_protocol_inps'])))->save();
            }

            return $program->jurisdiction === Jurisdiction::It
                ? $this->assessItalian($career, $program, $year, $data, $userId)
                : $this->assessSwiss($career, $program, $year, $data, $userId);
        });
    }

    /**
     * @return Collection<int, TuitionFee>
     */
    public function forCareer(string $careerId): Collection
    {
        return TuitionFee::query()->where('student_career_id', $careerId)->orderByDesc('academic_year')->orderBy('due_date')->orderBy('installment_number')->get();
    }

    public function markPaid(string $feeId, ?CarbonImmutable $paidAt = null): TuitionFee
    {
        return DB::transaction(function () use ($feeId, $paidAt): TuitionFee {
            $fee = $this->queries->fee($feeId);

            if (in_array($fee->payment_status, [PaymentStatus::Paid, PaymentStatus::Cancelled], true)) {
                throw UniversitySisException::because('fee_not_payable');
            }

            $fee->forceFill(['payment_status' => PaymentStatus::Paid, 'paid_at' => $paidAt ?? now()])->save();
            $notice = $fee->pagopa_iuv_reference === null ? null : PagoPaPaymentNotice::query()->where('iuv', $fee->pagopa_iuv_reference)->first();

            if ($notice !== null && $notice->status === PagoPaPaymentNotice::Pending) {
                $this->pagoPa->markPaid($notice);
            }

            return $fee->refresh();
        });
    }

    /**
     * Flags the pending installments past their due date as overdue (administrative hold). Returns how many were flagged.
     */
    public function sweepOverdue(?CarbonImmutable $today = null): int
    {
        return TuitionFee::query()->where('payment_status', PaymentStatus::Pending->value)->where('component', '!=', FeeComponent::CiuContribution->value)
            ->where('due_date', '<', ($today ?? CarbonImmutable::today())->toDateString())->update(['payment_status' => PaymentStatus::Overdue->value]);
    }

    /**
     * Installments of the student that block the exam bookings: flagged overdue or pending past the due date.
     */
    public function overdueCount(string $careerId): int
    {
        return TuitionFee::query()->where('student_career_id', $careerId)->where('component', '!=', FeeComponent::CiuContribution->value)
            ->where(static fn ($q) => $q->where('payment_status', PaymentStatus::Overdue->value)
                ->orWhere(static fn ($inner) => $inner->where('payment_status', PaymentStatus::Pending->value)->where('due_date', '<', CarbonImmutable::today()->toDateString())))
            ->count();
    }

    /**
     * @param  array<string, mixed>  $data
     * @return Collection<int, TuitionFee>
     */
    private function assessItalian(StudentCareer $career, DegreeProgram $program, string $year, array $data, ?string $userId): Collection
    {
        $config = array_replace((array) config('university_sis.tuition.it'), (array) $program->tuition_config);

        if ($program->creditor_fiscal_code === null || preg_match('/^\d{11}$/', $program->creditor_fiscal_code) !== 1) {
            throw UniversitySisException::because('creditor_fiscal_code_missing');
        }

        $merit = isset($data['merit_cfu_by_aug10']) ? (int) $data['merit_cfu_by_aug10'] : null;
        $dsu = (bool) ($data['dsu_scholarship_exempt'] ?? false);
        $studyYear = (int) ($data['study_year'] ?? max(1, (int) explode('/', $year)[0] - $career->cohort_year + 1));
        $assessment = (new ItalianTuitionCalculator($config))->assess($career->isee_u_value === null ? null : (float) $career->isee_u_value, $studyYear, $merit, $dsu);
        $count = max(1, (int) ($data['installments'] ?? $config['installments']));
        $first = $this->planner->firstDue($year, (string) $config['first_due']);
        $dates = $this->planner->dueDates($first, $count, (int) $config['interval_months']);
        $assessmentId = (string) Str::uuid7();
        $rows = [];

        $parts = $this->planner->split($assessment->componentsCents[FeeComponent::Tuition->value], $count);

        foreach ($parts as $index => $cents) {
            $rows[] = $this->row($career, $assessmentId, $year, TuitionRegime::ItIseeU, FeeComponent::Tuition, $index + 1, $count, $cents, 'EUR', $dates[$index], $assessment, $merit, $dsu, $userId);
        }

        foreach ([FeeComponent::RegionalTax, FeeComponent::StampDuty] as $component) {
            $rows[] = $this->row($career, $assessmentId, $year, TuitionRegime::ItIseeU, $component, 1, 1, $assessment->componentsCents[$component->value], 'EUR', $dates[0], $assessment, $merit, $dsu, $userId);
        }

        $created = new Collection;

        foreach ($rows as $attributes) {
            if ((int) round(((float) $attributes['amount']) * 100) <= 0) {
                continue;
            }

            $fee = TuitionFee::query()->create($attributes);
            $notice = $this->pagoPa->create((string) $this->tenant->getTenantId(), [
                'reference_type' => 'uni_tuition_isee_ciu_fees',
                'reference_id' => $fee->id,
                'debtor_name' => trim($career->first_name.' '.$career->last_name),
                'debtor_fiscal_code' => $career->fiscal_code,
                'amount' => $attributes['amount'],
                'currency' => 'EUR',
                'due_date' => $attributes['due_date'],
                'causale' => Str::limit(__('university_sis.payment.causale', ['component' => __('university_sis.fee_components.'.$fee->component->value, [], 'it'), 'year' => $year, 'matricola' => $career->matricola_number ?? $career->id], 'it'), 140, ''),
                'creditor_fiscal_code' => $program->creditor_fiscal_code,
            ]);
            $fee->forceFill(['pagopa_iuv_reference' => $notice->iuv])->save();
            $created->push($fee);
        }

        return $created;
    }

    /**
     * @param  array<string, mixed>  $data
     * @return Collection<int, TuitionFee>
     */
    private function assessSwiss(StudentCareer $career, DegreeProgram $program, string $year, array $data, ?string $userId): Collection
    {
        $config = array_replace((array) config('university_sis.tuition.ch'), (array) $program->tuition_config);
        $count = max(1, (int) ($data['installments'] ?? $config['installments']));
        $config['installments'] = $count;
        $assessment = (new SwissFeeCalculator($config))->assess($career->tax_domicile_country, $career->swiss_canton_of_origin, $program->host_canton, $program->field_group);
        $assessmentId = (string) Str::uuid7();
        $autumn = $this->planner->firstDue($year, (string) $config['first_due_autumn']);
        $dates = $this->planner->dueDates($autumn, $count, (int) $config['interval_months']);
        $rows = [];

        foreach ($this->planner->split($assessment->componentsCents[FeeComponent::SemesterFee->value], $count) as $index => $cents) {
            $rows[] = $this->row($career, $assessmentId, $year, TuitionRegime::ChCiuFhv, FeeComponent::SemesterFee, $index + 1, $count, $cents, 'CHF', $dates[$index], $assessment, null, false, $userId);
        }

        $rows[] = $this->row($career, $assessmentId, $year, TuitionRegime::ChCiuFhv, FeeComponent::AdminFee, 1, 1, $assessment->componentsCents[FeeComponent::AdminFee->value], 'CHF', $dates[0], $assessment, null, false, $userId);

        if ($assessment->ciuContributionCents > 0) {
            $rows[] = $this->row($career, $assessmentId, $year, TuitionRegime::ChCiuFhv, FeeComponent::CiuContribution, 1, 1, 0, 'CHF', $dates[0], $assessment, null, false, $userId);
        }

        $sequence = $this->nextQrSequence();
        $created = new Collection;

        foreach ($rows as $attributes) {
            if ($attributes['component'] !== FeeComponent::CiuContribution && (int) round(((float) $attributes['amount']) * 100) <= 0) {
                continue;
            }

            if ($attributes['component'] !== FeeComponent::CiuContribution) {
                $attributes['qr_bill_reference'] = PaymentReference::qrReference((string) $sequence++);
            }

            $created->push(TuitionFee::query()->create($attributes));
        }

        return $created;
    }

    /**
     * @return array<string, mixed>
     */
    private function row(StudentCareer $career, string $assessmentId, string $year, TuitionRegime $regime, FeeComponent $component, int $number, int $total, int $cents, string $currency, CarbonImmutable $due, FeeAssessment $assessment, ?int $merit, bool $dsu, ?string $userId): array
    {
        $isCiu = $component === FeeComponent::CiuContribution;

        return [
            'student_career_id' => $career->id,
            'assessment_id' => $assessmentId,
            'academic_year' => $year,
            'regime' => $regime,
            'component' => $component,
            'no_tax_area_applied' => $assessment->noTaxAreaApplied,
            'merit_cfu_by_aug10' => $merit,
            'merit_reduction_amount' => number_format($assessment->meritReductionCents / 100, 2, '.', ''),
            'dsu_scholarship_exempt' => $dsu,
            'intercantonal_ciu_contribution_amount' => $isCiu ? number_format($assessment->ciuContributionCents / 100, 2, '.', '') : null,
            'intercantonal_debtor_canton' => $isCiu ? $assessment->ciuDebtorCanton : null,
            'installment_number' => $number,
            'installments_total' => $total,
            'amount' => number_format($cents / 100, 2, '.', ''),
            'currency' => $currency,
            'due_date' => $due->toDateString(),
            'payment_status' => PaymentStatus::Pending,
            'created_by' => $userId,
        ];
    }

    /**
     * Withdraws the open assessment of the year before a new one replaces it; a paid installment makes the assessment final.
     */
    private function releaseExisting(StudentCareer $career, string $year): void
    {
        $existing = TuitionFee::query()->where('student_career_id', $career->id)->where('academic_year', $year)->get();

        if ($existing->contains(static fn (TuitionFee $f): bool => $f->payment_status === PaymentStatus::Paid)) {
            throw UniversitySisException::because('assessment_has_payments', ['year' => $year]);
        }

        foreach ($existing as $fee) {
            $notice = $fee->pagopa_iuv_reference === null ? null : PagoPaPaymentNotice::query()->where('iuv', $fee->pagopa_iuv_reference)->first();

            if ($notice !== null && $notice->status === PagoPaPaymentNotice::Pending) {
                $this->pagoPa->cancel($notice);
            }

            $fee->delete();
        }
    }

    private function nextQrSequence(): int
    {
        $last = TuitionFee::query()->withTrashed()->whereNotNull('qr_bill_reference')->max('qr_bill_reference');

        return $last === null ? 1 : ((int) ltrim(substr((string) $last, 0, 26), '0')) + 1;
    }
}
