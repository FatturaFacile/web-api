<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Facades\DB;
use Modules\FiscalEngine\Engines\FiscalEngineFactory;
use Modules\FiscalEngine\Models\FiscalRule;
use Modules\TaxPaymentCompliance\Domain\Exceptions\TaxPaymentRuleViolation;
use Modules\TaxPaymentCompliance\Domain\Services\VerrechnungssteuerCalculator;
use Modules\TaxPaymentCompliance\Domain\ValueObjects\Cents;
use Modules\TaxPaymentCompliance\Models\VstDeclaration;
use Modules\TaxPaymentCompliance\Models\VstRefundClaim;

/**
 * Swiss Verrechnungssteuer (35%): the declaration of a dividend or similar benefit (ESTV forms 103 and 102) with the tax due and its
 * 30-day payment deadline, the refund claim of the beneficiary (form 25) with its three-year expiry, and the tracking of both deadlines.
 * The rate and the periods come from the effective-dated rule table of the shared fiscal engine by the due date of the benefit
 * (35%, 30 days and 3 years are the fallbacks when the table has no row).
 */
final class VerrechnungssteuerService
{
    private const string FallbackRate = '35.00';

    private const int FallbackPaymentDays = 30;

    private const int FallbackRefundYears = 3;

    public function __construct(
        private readonly VerrechnungssteuerCalculator $calculator,
        private readonly FiscalEngineFactory $engines,
    ) {}

    /**
     * Tax, net amount and deadlines of a benefit without storing anything.
     *
     * @return array{gross: string, rate: string, tax: string, net: string, due_date: string, payment_deadline: string, claim_deadline: string}
     */
    public function preview(string $grossAmount, string $dueDate): array
    {
        $due = CarbonImmutable::parse($dueDate)->startOfDay();

        return $this->calculator->compute($grossAmount, $this->rate($due)) + [
            'due_date' => $due->toDateString(),
            'payment_deadline' => $this->calculator->paymentDeadline($due, $this->paymentDays($due))->toDateString(),
            'claim_deadline' => $this->calculator->claimDeadline($due, $this->refundYears($due))->toDateString(),
        ];
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function createDeclaration(array $data, ?string $userId): VstDeclaration
    {
        $due = CarbonImmutable::parse((string) $data['due_date'])->startOfDay();
        $computed = $this->calculator->compute((string) $data['gross_amount'], $this->rate($due));

        return VstDeclaration::query()->create([
            'form_code' => (string) $data['form_code'],
            'tax_year' => (int) ($data['tax_year'] ?? $due->year),
            'benefit_type' => (string) ($data['benefit_type'] ?? 'dividend'),
            'beneficiary_name' => $data['beneficiary_name'] ?? null,
            'beneficiary_country' => isset($data['beneficiary_country']) ? strtoupper((string) $data['beneficiary_country']) : null,
            'resolution_date' => $data['resolution_date'] ?? null,
            'due_date' => $due->toDateString(),
            'gross_amount' => $computed['gross'],
            'rate_percent' => $computed['rate'],
            'tax_amount' => $computed['tax'],
            'net_amount' => $computed['net'],
            'payment_deadline' => $this->calculator->paymentDeadline($due, $this->paymentDays($due))->toDateString(),
            'status' => VstDeclaration::Draft,
            'form_data' => $data['form_data'] ?? null,
            'notes' => $data['notes'] ?? null,
            'created_by' => $userId,
            'updated_by' => $userId,
        ]);
    }

    public function declare(string $id, ?string $userId): VstDeclaration
    {
        $declaration = $this->declaration($id);

        if ($declaration->status !== VstDeclaration::Draft) {
            throw TaxPaymentRuleViolation::because('VST_ALREADY_DECLARED', [], 409);
        }

        $declaration->forceFill(['status' => VstDeclaration::Declared, 'declared_at' => now(), 'updated_by' => $userId])->save();

        return $declaration;
    }

    /**
     * Records the payment of the tax to the ESTV. A payment below the tax due is refused; a payment after the deadline is accepted
     * (the report shows it as late).
     */
    public function recordPayment(string $id, string $paidOn, string $amount, ?string $reference, ?string $userId): VstDeclaration
    {
        return DB::transaction(function () use ($id, $paidOn, $amount, $reference, $userId): VstDeclaration {
            $declaration = $this->declaration($id);

            if ($declaration->status === VstDeclaration::Paid) {
                throw TaxPaymentRuleViolation::because('VST_ALREADY_PAID', [], 409);
            }

            if ($declaration->status !== VstDeclaration::Declared) {
                throw TaxPaymentRuleViolation::because('VST_NOT_DECLARED', [], 409);
            }

            if (Cents::from($amount) < Cents::from($declaration->tax_amount)) {
                throw TaxPaymentRuleViolation::because('VST_PAYMENT_INSUFFICIENT', ['due' => $declaration->tax_amount]);
            }

            $declaration->forceFill([
                'status' => VstDeclaration::Paid, 'paid_on' => $paidOn, 'paid_amount' => Cents::format(Cents::from($amount)),
                'payment_reference' => $reference, 'updated_by' => $userId,
            ])->save();

            return $declaration;
        });
    }

    public function declaration(string $id): VstDeclaration
    {
        return VstDeclaration::query()->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $filters
     */
    public function declarations(array $filters, int $perPage): LengthAwarePaginator
    {
        return VstDeclaration::query()
            ->when(isset($filters['status']), static fn ($q) => $q->where('status', (string) $filters['status']))
            ->when(isset($filters['tax_year']), static fn ($q) => $q->where('tax_year', (int) $filters['tax_year']))
            ->orderByDesc('due_date')
            ->paginate($perPage);
    }

    /**
     * A refund claim. With a declaration the benefit data (due date, rate, tax withheld) are taken from it; without one the tax withheld
     * is the given amount or, when absent, the rate of the due date on the gross income.
     *
     * @param  array<string, mixed>  $data
     */
    public function createClaim(array $data, ?string $userId): VstRefundClaim
    {
        $declaration = isset($data['declaration_id']) ? $this->declaration((string) $data['declaration_id']) : null;
        $due = CarbonImmutable::parse((string) ($declaration?->due_date->toDateString() ?? $data['due_date']))->startOfDay();
        $gross = (string) ($declaration?->gross_amount ?? $data['gross_income']);
        $computed = $this->calculator->compute($gross, $declaration?->rate_percent ?? $this->rate($due));
        $withheld = $declaration !== null
            ? Cents::format(Cents::from($declaration->tax_amount))
            : (isset($data['withheld_amount']) ? Cents::format(Cents::from((string) $data['withheld_amount'])) : $computed['tax']);

        return VstRefundClaim::query()->create([
            'declaration_id' => $declaration?->id,
            'claimant_name' => $data['claimant_name'] ?? $declaration?->beneficiary_name,
            'claim_year' => (int) ($data['claim_year'] ?? $due->year),
            'due_date' => $due->toDateString(),
            'gross_income' => $computed['gross'],
            'rate_percent' => $computed['rate'],
            'withheld_amount' => $withheld,
            'refund_amount' => $withheld,
            'claim_deadline' => $this->calculator->claimDeadline($due, $this->refundYears($due))->toDateString(),
            'status' => VstRefundClaim::Draft,
            'form_data' => $data['form_data'] ?? null,
            'notes' => $data['notes'] ?? null,
            'created_by' => $userId,
            'updated_by' => $userId,
        ]);
    }

    public function fileClaim(string $id, ?string $userId): VstRefundClaim
    {
        $claim = $this->claim($id);

        if ($claim->status !== VstRefundClaim::Draft) {
            throw TaxPaymentRuleViolation::because('VST_CLAIM_ALREADY_FILED', [], 409);
        }

        if ($claim->claim_deadline->lt(CarbonImmutable::today())) {
            throw TaxPaymentRuleViolation::because('VST_CLAIM_EXPIRED', ['deadline' => $claim->claim_deadline->toDateString()]);
        }

        $claim->forceFill(['status' => VstRefundClaim::Filed, 'filed_at' => now(), 'updated_by' => $userId])->save();

        return $claim;
    }

    public function recordRefund(string $id, string $refundedOn, string $amount, ?string $userId): VstRefundClaim
    {
        $claim = $this->claim($id);

        if ($claim->status === VstRefundClaim::Refunded) {
            throw TaxPaymentRuleViolation::because('VST_CLAIM_ALREADY_REFUNDED', [], 409);
        }

        if ($claim->status !== VstRefundClaim::Filed) {
            throw TaxPaymentRuleViolation::because('VST_CLAIM_NOT_FILED', [], 409);
        }

        $claim->forceFill(['status' => VstRefundClaim::Refunded, 'refunded_on' => $refundedOn, 'refunded_amount' => Cents::format(Cents::from($amount)), 'updated_by' => $userId])->save();

        return $claim;
    }

    public function claim(string $id): VstRefundClaim
    {
        return VstRefundClaim::query()->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $filters
     */
    public function claims(array $filters, int $perPage): LengthAwarePaginator
    {
        return VstRefundClaim::query()
            ->when(isset($filters['status']), static fn ($q) => $q->where('status', (string) $filters['status']))
            ->when(isset($filters['tax_year']), static fn ($q) => $q->where('claim_year', (int) $filters['tax_year']))
            ->orderByDesc('due_date')
            ->paginate($perPage);
    }

    /**
     * The open payment and claim deadlines, the nearest first, with the days left (negative when overdue).
     *
     * @return list<array{kind: string, id: string, deadline: string, days_remaining: int, overdue: bool, amount: string, status: string}>
     */
    public function deadlines(?CarbonImmutable $today = null): array
    {
        $today ??= CarbonImmutable::today();
        $items = [];

        foreach (VstDeclaration::query()->where('status', '!=', VstDeclaration::Paid)->get() as $declaration) {
            $items[] = ['kind' => 'declaration_payment', 'id' => (string) $declaration->id, 'deadline' => $declaration->payment_deadline->toDateString(),
                'amount' => (string) $declaration->tax_amount, 'status' => $declaration->status] + $this->calculator->deadlineState(CarbonImmutable::parse($declaration->payment_deadline), $today);
        }

        foreach (VstRefundClaim::query()->where('status', '!=', VstRefundClaim::Refunded)->get() as $claim) {
            $items[] = ['kind' => 'refund_claim', 'id' => (string) $claim->id, 'deadline' => $claim->claim_deadline->toDateString(),
                'amount' => (string) $claim->refund_amount, 'status' => $claim->status] + $this->calculator->deadlineState(CarbonImmutable::parse($claim->claim_deadline), $today);
        }

        usort($items, static fn (array $a, array $b): int => $a['days_remaining'] <=> $b['days_remaining']);

        return $items;
    }

    private function rate(CarbonImmutable $on): string
    {
        return $this->engines->for('CH')->rule(FiscalRule::TypeWithholdingTax, 'verrechnungssteuer', $on)?->decimal(2) ?? self::FallbackRate;
    }

    private function paymentDays(CarbonImmutable $on): int
    {
        return (int) ($this->engines->for('CH')->rule(FiscalRule::TypeDeadline, 'verrechnungssteuer_declaration_days', $on)?->decimal(0) ?? self::FallbackPaymentDays);
    }

    private function refundYears(CarbonImmutable $on): int
    {
        return (int) ($this->engines->for('CH')->rule(FiscalRule::TypeDeadline, 'verrechnungssteuer_refund_years', $on)?->decimal(0) ?? self::FallbackRefundYears);
    }
}
