<?php

declare(strict_types=1);

namespace Modules\Associations\Services;

use App\Contracts\PdfGenerator;
use App\Services\Sales\DocumentNumberingService;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\Associations\Enums\NonProfitJurisdiction;
use Modules\Associations\Exceptions\AssociationException;
use Modules\Associations\Models\AssociationSetting;
use Modules\Associations\Models\Donation;
use Modules\Associations\Models\Donor;
use Modules\Associations\Models\DonorTaxCertificate;
use Modules\Associations\Support\JurisdictionResolver;
use Modules\Associations\Support\Money;

/**
 * The cumulative annual certificate of the donations of a donor, one per donor and year: Spendenbescheinigung in Switzerland, ricevuta per erogazione liberale
 * in Italy. Only the donations the tax rule accepts add to the deductible total (cash is never deductible in Italy, art. 83 D.Lgs. 117/2017); the others are
 * listed apart so that the donor sees why. Issuing marks the donations with the certificate, so none can be certified twice. The text states what was received
 * and does not assess the benefit of the donor.
 */
final class DonorCertificateService
{
    private const string Sequence = 'association_donor_certificate';

    public function __construct(
        private readonly DocumentNumberingService $numbering,
        private readonly TenantContext $tenantContext,
        private readonly JurisdictionResolver $jurisdiction,
        private readonly PdfGenerator $pdf,
    ) {}

    /**
     * What each donor would get for the year: deductible and non-deductible totals and the donations still to be certified.
     *
     * @return list<array<string, mixed>>
     */
    public function preview(int $year, ?string $donorId = null): array
    {
        $rows = [];

        foreach ($this->pending($year, $donorId)->groupBy('donor_id') as $donorId => $donations) {
            /** @var Donor $donor */
            $donor = $donations->first()->donor;
            $deductible = $this->total($donations->where('is_tax_deductible', true));
            $other = $this->total($donations->where('is_tax_deductible', false));
            $rows[] = [
                'donor_id' => (string) $donorId,
                'donor_name' => $donor->name,
                'tax_code' => $donor->tax_code,
                'donations_count' => $donations->count(),
                'total_deductible_amount' => $deductible,
                'total_non_deductible_amount' => $other,
                'can_issue' => Money::isPositive($deductible),
                'missing_tax_code' => $this->jurisdiction->current() === NonProfitJurisdiction::Italy && ($donor->tax_code === null || $donor->tax_code === ''),
                'non_deductible_reasons' => $donations->where('is_tax_deductible', false)->pluck('non_deductible_reason')->filter()->unique()->values()->all(),
            ];
        }

        usort($rows, static fn (array $left, array $right): int => strcmp((string) $left['donor_name'], (string) $right['donor_name']));

        return $rows;
    }

    /**
     * Issues the certificates of the year for the donors that have something deductible still uncertified.
     *
     * @param  ?list<string>  $donorIds
     * @return array{issued: list<DonorTaxCertificate>, skipped: list<array{donor_id: string, reason: string}>}
     */
    public function generate(int $year, ?array $donorIds = null, ?CarbonImmutable $issuedOn = null): array
    {
        $issuedOn ??= CarbonImmutable::today();
        $jurisdiction = $this->jurisdiction->current();
        $issued = [];
        $skipped = [];

        foreach ($this->pending($year)->groupBy('donor_id') as $donorId => $donations) {
            if ($donorIds !== null && ! in_array((string) $donorId, $donorIds, true)) {
                continue;
            }

            /** @var Donor $donor */
            $donor = $donations->first()->donor;
            $deductible = $this->total($donations->where('is_tax_deductible', true));

            if (! Money::isPositive($deductible)) {
                $skipped[] = ['donor_id' => (string) $donorId, 'reason' => 'nothing_deductible'];

                continue;
            }

            if ($jurisdiction === NonProfitJurisdiction::Italy && ($donor->tax_code === null || $donor->tax_code === '')) {
                $skipped[] = ['donor_id' => (string) $donorId, 'reason' => 'tax_code_missing'];

                continue;
            }

            $issued[] = $this->issue($year, $donor, $donations, $jurisdiction, $issuedOn);
        }

        return ['issued' => $issued, 'skipped' => $skipped];
    }

    public function cancel(DonorTaxCertificate $certificate, string $reason): DonorTaxCertificate
    {
        if ($certificate->cancelled_at !== null) {
            throw AssociationException::conflict(__('association_nonprofit.certificate_cancelled'));
        }

        return DB::transaction(function () use ($certificate, $reason): DonorTaxCertificate {
            $certificate->update(['cancelled_at' => now(), 'cancellation_reason' => $reason]);
            Donation::query()->where('certificate_id', $certificate->id)->update(['certificate_id' => null, 'tax_receipt_issued_at' => null]);

            return $certificate;
        });
    }

    public function pdf(DonorTaxCertificate $certificate): string
    {
        $view = $certificate->jurisdiction === NonProfitJurisdiction::Switzerland->value ? 'associations::pdf.certificate-ch' : 'associations::pdf.certificate-it';
        $donations = Donation::query()->where('certificate_id', $certificate->id)->orderBy('received_on')->get();

        return $this->pdf->render($view, [
            'tenant' => $this->tenantContext->getTenant(),
            'settings' => AssociationSetting::current(),
            'certificate' => $certificate,
            'donations' => $donations,
            'excluded' => $this->excluded($certificate),
        ]);
    }

    /**
     * The donations of the year that the donor made and that no certificate covers.
     *
     * @return Collection<int, Donation>
     */
    private function pending(int $year, ?string $donorId = null): Collection
    {
        return Donation::query()
            ->with('donor')
            ->where('status', 'recorded')
            ->whereNotNull('donor_id')
            ->whereNull('certificate_id')
            ->whereYear('received_on', $year)
            ->when($donorId !== null, static fn ($query) => $query->where('donor_id', $donorId))
            ->orderBy('received_on')
            ->get()
            ->filter(static fn (Donation $donation): bool => $donation->donor !== null);
    }

    /**
     * @param  Collection<int, Donation>  $donations
     */
    private function issue(int $year, Donor $donor, Collection $donations, NonProfitJurisdiction $jurisdiction, CarbonImmutable $issuedOn): DonorTaxCertificate
    {
        return DB::transaction(function () use ($year, $donor, $donations, $jurisdiction, $issuedOn): DonorTaxCertificate {
            $locked = Donation::query()->whereIn('id', $donations->pluck('id')->all())->whereNull('certificate_id')->lockForUpdate()->get();

            if ($locked->count() !== $donations->count()) {
                throw AssociationException::conflict(__('association_nonprofit.certificate_donations_changed'));
            }

            $sequence = $this->numbering->next(self::Sequence, $year, (string) $this->tenantContext->getTenantId());
            $certificate = DonorTaxCertificate::create([
                'donor_id' => $donor->id,
                'fiscal_year' => $year,
                'certificate_number' => sprintf('%s%d-%04d', AssociationSetting::current()->certificate_prefix ?? 'CERT-', $sequence['fiscal_year'], $sequence['sequential_number']),
                'sequential_number' => $sequence['sequential_number'],
                'jurisdiction' => $jurisdiction->value,
                'total_deductible_amount' => $this->total($donations->where('is_tax_deductible', true)),
                'total_non_deductible_amount' => $this->total($donations->where('is_tax_deductible', false)),
                'donations_count' => $donations->count(),
                'issued_on' => $issuedOn->toDateString(),
                'holder' => ['name' => $donor->name, 'tax_code' => $donor->tax_code, 'address' => $donor->address],
            ]);

            Donation::query()->whereIn('id', $donations->pluck('id')->all())->update(['certificate_id' => $certificate->id, 'tax_receipt_issued_at' => now()]);

            return $certificate;
        });
    }

    /**
     * @param  iterable<Donation>  $donations
     */
    private function total(iterable $donations): string
    {
        return collect($donations)->reduce(static fn (string $total, Donation $donation): string => Money::add($total, Money::normalize((string) $donation->amount)), '0.00');
    }

    /**
     * Reasons that kept donations out of the deductible total, with their amounts.
     *
     * @return array<string, string>
     */
    private function excluded(DonorTaxCertificate $certificate): array
    {
        $reasons = [];

        foreach (Donation::query()->where('certificate_id', $certificate->id)->where('is_tax_deductible', false)->get() as $donation) {
            $reason = (string) ($donation->non_deductible_reason ?? 'other');
            $reasons[$reason] = Money::add($reasons[$reason] ?? '0.00', Money::normalize((string) $donation->amount));
        }

        return $reasons;
    }
}
