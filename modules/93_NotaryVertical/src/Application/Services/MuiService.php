<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\NotaryVertical\Domain\Enums\DossierStatus;
use Modules\NotaryVertical\Domain\Enums\EscrowStatus;
use Modules\NotaryVertical\Domain\Enums\Jurisdiction;
use Modules\NotaryVertical\Domain\Enums\MuiStatus;
use Modules\NotaryVertical\Domain\Exceptions\NotaryException;
use Modules\NotaryVertical\Domain\Services\MuiXmlGenerator;
use Modules\NotaryVertical\Models\DeedDossier;
use Modules\NotaryVertical\Models\DossierAsset;
use Modules\NotaryVertical\Models\DossierParty;
use Modules\NotaryVertical\Models\MuiSubmission;

/**
 * Electronic fulfilment of a stipulated deed: tax liquidation, XML payload of the Adempimento Unico (MUI) or of the Grundbuch / ZEFIX notification, and
 * the follow-up of the submission (transmission, registration, transcription with its encumbrance check, rejection, cadastral transfer).
 * A clean transcription moves the dossier forward and verifies the price escrow deposits for their release.
 */
final class MuiService
{
    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly NotarialTaxCalculatorService $calculator,
        private readonly DossierQuoteInput $quoteInput,
    ) {}

    /**
     * @throws NotaryException dossier_not_found, dossier_not_stipulated, mui_locked
     */
    public function generate(string $dossierId): MuiSubmission
    {
        return DB::transaction(function () use ($dossierId): MuiSubmission {
            $dossier = DeedDossier::query()->with(['parties', 'assets', 'repertoryEntry'])->whereKey($dossierId)->lockForUpdate()->first()
                ?? throw NotaryException::because('dossier_not_found', [], 404);

            if (! $dossier->status->isStipulated()) {
                throw NotaryException::because('dossier_not_stipulated');
            }

            $submission = MuiSubmission::query()->where('dossier_id', $dossier->id)->orderByDesc('created_at')->first();

            if ($submission !== null && ! in_array($submission->status, [MuiStatus::PENDING_GENERATION, MuiStatus::GENERATED, MuiStatus::REJECTED], true)) {
                throw NotaryException::because('mui_locked', ['status' => $submission->status->value]);
            }

            $quote = $this->calculator->quote($this->quoteInput->fromDossier($dossier));
            $liquidation = $quote['details']['tax_liquidation'];
            $swiss = $dossier->jurisdiction === Jurisdiction::CH;
            $columns = $swiss
                ? [
                    'taxable_base' => $quote['details']['taxable_base'],
                    'land_registry_fee' => $this->decimal($liquidation['land_registry_fee_cents']),
                    'transfer_duty' => $this->decimal($liquidation['transfer_duty_cents']),
                    'stamp_emolument' => $this->decimal($liquidation['stamp_emolument_cents']),
                    'real_estate_gain_tax' => $this->decimal($liquidation['gain_tax_cents']),
                ]
                : [
                    'taxable_base' => $this->decimal($liquidation['taxable_base_cents']),
                    'registration_tax' => $this->decimal($liquidation['registration_tax_cents']),
                    'mortgage_tax' => $this->decimal($liquidation['mortgage_tax_cents']),
                    'cadastral_tax' => $this->decimal($liquidation['cadastral_tax_cents']),
                    'stamp_duty' => $this->decimal($liquidation['stamp_duty_cents']),
                    'mortgage_fee' => $this->decimal($liquidation['mortgage_fee_cents']),
                    'substitute_tax' => $this->decimal($liquidation['substitute_tax_cents']),
                    'first_home_credit' => $this->decimal($liquidation['first_home_credit_cents']),
                ];

            $now = now();
            $attributes = $columns + [
                'status' => MuiStatus::GENERATED->value,
                'jurisdiction' => $dossier->jurisdiction->value,
                'currency' => $quote['currency'],
                'total_taxes' => $this->decimal($liquidation['total_cents']),
                'calculation' => $quote['details'],
                'xml_payload' => $this->xml($dossier, $liquidation, $swiss),
                'generated_at' => $now,
                'rejection_reason' => null,
            ];

            if ($submission === null) {
                return MuiSubmission::query()->create($attributes + ['tenant_id' => (string) $this->tenantContext->getTenantId(), 'dossier_id' => (string) $dossier->id]);
            }

            $submission->update($attributes);

            return $submission->refresh();
        });
    }

    /**
     * @throws NotaryException mui_not_found, invalid_mui_transition
     */
    public function transmit(string $id): MuiSubmission
    {
        $submission = $this->move($this->find($id), MuiStatus::TRANSMITTED);
        $submission->update(['transmitted_at' => now()]);

        return $submission;
    }

    /**
     * @param  array{registration_number: string, registration_date: string}  $data
     *
     * @throws NotaryException mui_not_found, invalid_mui_transition
     */
    public function register(string $id, array $data): MuiSubmission
    {
        return DB::transaction(function () use ($id, $data): MuiSubmission {
            $submission = $this->move($this->find($id), MuiStatus::REGISTERED);
            $submission->update(['registration_number' => $data['registration_number'], 'registration_date' => $data['registration_date']]);
            DeedDossier::query()->whereKey($submission->dossier_id)->first()?->update(['status' => DossierStatus::REGISTERED_MUI->value]);

            return $submission;
        });
    }

    /**
     * Records the transcription (nota di trascrizione / Conservatoria). Only a transcription free of prejudicial formalities is `transcribed_clean`:
     * it advances the dossier and verifies the price escrow deposits so that they can be released.
     *
     * @param  array{transcription_note_number: string, transcription_date: string, conservatoria?: string|null, clean: bool, cadastral_transfer_reference?: string|null}  $data
     *
     * @throws NotaryException mui_not_found, invalid_mui_transition
     */
    public function transcribe(string $id, array $data): MuiSubmission
    {
        return DB::transaction(function () use ($id, $data): MuiSubmission {
            $submission = $this->find($id);

            if ($submission->status !== MuiStatus::REGISTERED) {
                throw NotaryException::because('invalid_mui_transition', ['from' => $submission->status->value, 'to' => MuiStatus::TRANSCRIBED_CLEAN->value]);
            }

            $submission->update([
                'transcription_note_number' => $data['transcription_note_number'],
                'transcription_date' => $data['transcription_date'],
                'conservatoria' => $data['conservatoria'] ?? null,
                'cadastral_transfer_reference' => $data['cadastral_transfer_reference'] ?? $submission->cadastral_transfer_reference,
                'transcription_clean' => $data['clean'],
            ]);

            if (! $data['clean']) {
                return $submission->refresh();
            }

            $submission->update(['status' => MuiStatus::TRANSCRIBED_CLEAN->value]);
            $dossier = DeedDossier::query()->whereKey($submission->dossier_id)->first();
            $dossier?->update(['status' => DossierStatus::TRANSCRIBED->value]);
            $dossier?->escrowDeposits()->where('status', EscrowStatus::HELD->value)->get()->each(static function ($deposit): void {
                $deposit->update(['clean_transcription_verified_at' => now(), 'status' => EscrowStatus::RELEASE_AUTHORIZED->value]);
            });

            return $submission->refresh();
        });
    }

    /**
     * @throws NotaryException mui_not_found, invalid_mui_transition
     */
    public function reject(string $id, string $reason): MuiSubmission
    {
        $submission = $this->move($this->find($id), MuiStatus::REJECTED);
        $submission->update(['rejection_reason' => $reason]);

        return $submission;
    }

    /**
     * Cadastral transfer (voltura catastale) reference, once the deed is registered.
     *
     * @throws NotaryException mui_not_found, mui_not_registered
     */
    public function voltura(string $id, string $reference): MuiSubmission
    {
        $submission = $this->find($id);

        if (! in_array($submission->status, [MuiStatus::REGISTERED, MuiStatus::TRANSCRIBED_CLEAN], true)) {
            throw NotaryException::because('mui_not_registered');
        }

        $submission->update(['cadastral_transfer_reference' => $reference]);

        return $submission;
    }

    /**
     * @throws NotaryException mui_not_found
     */
    public function find(string $id): MuiSubmission
    {
        return MuiSubmission::query()->find($id) ?? throw NotaryException::because('mui_not_found', [], 404);
    }

    /**
     * @throws NotaryException invalid_mui_transition
     */
    private function move(MuiSubmission $submission, MuiStatus $target): MuiSubmission
    {
        if (! $submission->status->canMoveTo($target)) {
            throw NotaryException::because('invalid_mui_transition', ['from' => $submission->status->value, 'to' => $target->value]);
        }

        $submission->update(['status' => $target->value]);

        return $submission;
    }

    /**
     * @param  array<string, mixed>  $liquidation
     */
    private function xml(DeedDossier $dossier, array $liquidation, bool $swiss): string
    {
        $entry = $dossier->repertoryEntry;
        $taxes = $swiss
            ? [
                'land_registry_fee' => $liquidation['land_registry_fee_cents'], 'transfer_duty' => $liquidation['transfer_duty_cents'], 'stamp_emolument' => $liquidation['stamp_emolument_cents'],
                'real_estate_gain_tax' => $liquidation['gain_tax_cents'], 'total' => $liquidation['total_cents'],
            ]
            : [
                'registration_tax' => $liquidation['registration_tax_cents'], 'mortgage_tax' => $liquidation['mortgage_tax_cents'], 'cadastral_tax' => $liquidation['cadastral_tax_cents'],
                'stamp_duty' => $liquidation['stamp_duty_cents'], 'mortgage_fee' => $liquidation['mortgage_fee_cents'], 'substitute_tax' => $liquidation['substitute_tax_cents'],
                'first_home_credit' => $liquidation['first_home_credit_cents'], 'total' => $liquidation['total_cents'],
            ];

        return (new MuiXmlGenerator((string) config('notary_vertical.mui.xml_namespace')))->generate([
            'dossier_code' => $dossier->dossier_code,
            'jurisdiction' => $dossier->jurisdiction->value,
            'canton' => $dossier->canton,
            'generated_at' => now()->toIso8601String(),
            'category' => $dossier->category->value,
            'stipulation_date' => $dossier->stipulation_at?->toIso8601String(),
            'notary_name' => $dossier->notary_name,
            'notary_registry' => $dossier->notary_code,
            'repertory' => $entry === null ? [] : [
                'series' => $entry->series->value, 'year' => $entry->year, 'number' => $entry->repertory_number, 'collection' => $entry->collection_number,
            ],
            'declared_value_cents' => (int) round((float) $dossier->declared_value * 100),
            'parties' => $dossier->parties->map(static fn (DossierParty $party): array => [
                'role' => $party->role->value, 'name' => $party->name, 'fiscal_code' => $party->fiscal_code ?? $party->uid,
            ])->all(),
            'assets' => $dossier->assets->map(static fn (DossierAsset $asset): array => [
                'asset_type' => $asset->asset_type->value, 'description' => $asset->description, 'foglio' => $asset->foglio, 'particella' => $asset->particella,
                'subalterno' => $asset->subalterno, 'cadastral_category' => $asset->cadastral_category, 'egrid' => $asset->egrid, 'grundbuch_folio' => $asset->grundbuch_folio,
                'zefix_uid' => $asset->zefix_uid, 'declared_price_cents' => (int) round((float) $asset->declared_price * 100),
                'cadastral_value_cents' => (int) round((float) $asset->cadastral_value * 100),
            ])->all(),
            'taxes' => $taxes,
        ]);
    }

    private function decimal(int $cents): string
    {
        return ($cents < 0 ? '-' : '').intdiv(abs($cents), 100).'.'.str_pad((string) (abs($cents) % 100), 2, '0', STR_PAD_LEFT);
    }
}
