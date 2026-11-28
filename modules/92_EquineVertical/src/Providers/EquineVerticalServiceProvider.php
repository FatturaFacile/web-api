<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Providers;

use Illuminate\Support\Facades\Gate;
use Illuminate\Support\ServiceProvider;
use Modules\EquineVertical\Models\BillableExpense;
use Modules\EquineVertical\Models\ClinicalVisit;
use Modules\EquineVertical\Models\CoOwnershipShare;
use Modules\EquineVertical\Models\CryoStraw;
use Modules\EquineVertical\Models\FarrierLog;
use Modules\EquineVertical\Models\FollicularExam;
use Modules\EquineVertical\Models\InvoiceBatch;
use Modules\EquineVertical\Models\MedicationAdministration;
use Modules\EquineVertical\Models\MedicationLot;
use Modules\EquineVertical\Models\PatientDossier;
use Modules\EquineVertical\Models\PpeExam;
use Modules\EquineVertical\Models\ReproductionCycle;
use Modules\EquineVertical\Models\SemenShipment;
use Modules\EquineVertical\Models\StableBox;
use Modules\EquineVertical\Models\StableDiaryEntry;
use Modules\EquineVertical\Models\Substance;
use Modules\EquineVertical\Models\SyndicateInvoice;
use Modules\EquineVertical\Policies\EquinePolicy;

/**
 * Mod 377 — equine veterinary clinics, riding schools and stables: equine dossier with UELN / passport / DPA status, co-ownership syndicate, clinical
 * visits and 5 stage pre-purchase exams, antidoping medication guard, farrier, mare reproduction, cryo tank, stable boxes and the syndicate split
 * billing (Issue #623).
 */
final class EquineVerticalServiceProvider extends ServiceProvider
{
    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        foreach ([
            PatientDossier::class, CoOwnershipShare::class, ClinicalVisit::class, PpeExam::class, Substance::class, MedicationLot::class, MedicationAdministration::class,
            FarrierLog::class, ReproductionCycle::class, FollicularExam::class, CryoStraw::class, SemenShipment::class, StableBox::class, StableDiaryEntry::class,
            BillableExpense::class, InvoiceBatch::class, SyndicateInvoice::class,
        ] as $model) {
            Gate::policy($model, EquinePolicy::class);
        }
    }
}
