<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Every text of the dock scheduling module (Mod 237, issue 483): API errors (DOCK_SCHEDULING.ERR) and messages (DOCK_SCHEDULING.MSG), the notifications to the
 * driver (DOCK_SCHEDULING.NOTIFY), merged with the labels of the Angular screens (DockSchedulingUiTranslations: it / en / de / fr) and of the carrier portal
 * and gate kiosk (DockSchedulingPublicTranslations: it / en / de / fr / pl / ro). Each backend entry is [it, en, de, fr, pl, ro]. Legal and technical acronyms
 * (D.Lgs., SUVA, DPI, QR, PO, DDT) stay untranslated. Placeholders are written {name}.
 */
final class DockSchedulingTranslations
{
    public const array Languages = ['it' => 0, 'en' => 1, 'de' => 2, 'fr' => 3, 'pl' => 4, 'ro' => 5];

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string, 4: string, 5: string}> backend texts, in the six languages
     */
    public static function backend(): array
    {
        return array_merge(self::errors(), self::messages(), self::notifications());
    }

    /**
     * Every key of the module with its texts [it, en, de, fr, pl?, ro?]: the Angular labels exist in four languages only.
     *
     * @return array<string, list<string>>
     */
    public static function definitions(): array
    {
        return array_merge(DockSchedulingUiTranslations::definitions(), DockSchedulingPublicTranslations::definitions(), self::backend());
    }

    /**
     * Dictionary of the authenticated Angular screens (it / en / de / fr): the labels, NAV.* and PAGE_TITLE.* keys.
     *
     * @return array<string, string>
     */
    public static function all(string $locale): array
    {
        if (! in_array($locale, ['it', 'en', 'de', 'fr'], true)) {
            throw new InvalidArgumentException("Unsupported locale [{$locale}].");
        }

        $index = self::Languages[$locale];

        return array_map(static fn (array $texts): string => $texts[$index], DockSchedulingUiTranslations::definitions());
    }

    /**
     * Every text of one language for the translation group DOCK_SCHEDULING (the keys that exist in that language); Polish and Romanian only cover the public
     * pages and the backend texts.
     *
     * @return array<string, string>
     */
    public static function forLocale(string $locale): array
    {
        $index = self::Languages[$locale] ?? throw new InvalidArgumentException("Unsupported locale [{$locale}].");
        $texts = [];

        foreach (self::definitions() as $key => $entry) {
            if (str_starts_with($key, 'DOCK_SCHEDULING.') && isset($entry[$index])) {
                $texts[$key] = $entry[$index];
            }
        }

        return $texts;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string, 4: string, 5: string}>
     */
    private static function errors(): array
    {
        return [
            'DOCK_SCHEDULING.ERR.link_invalid' => ['Il link di prenotazione non è valido.', 'The booking link is not valid.', 'Der Buchungslink ist ungültig.', 'Le lien de réservation n\'est pas valide.', 'Link rezerwacji jest nieprawidłowy.', 'Linkul de rezervare nu este valid.'],
            'DOCK_SCHEDULING.ERR.link_expired' => ['Il link di prenotazione è scaduto.', 'The booking link has expired.', 'Der Buchungslink ist abgelaufen.', 'Le lien de réservation a expiré.', 'Link rezerwacji wygasł.', 'Linkul de rezervare a expirat.'],
            'DOCK_SCHEDULING.ERR.booking_not_found' => ['Nessuna prenotazione corrisponde al codice o al riferimento e alla targa.', 'No booking matches the code or the reference and plate.', 'Keine Buchung passt zum Code oder zur Referenz und zum Kennzeichen.', 'Aucune réservation ne correspond au code ou à la référence et à la plaque.', 'Żadna rezerwacja nie pasuje do kodu ani do numeru referencyjnego i tablicy.', 'Nicio rezervare nu corespunde codului sau referinței și plăcuței.'],
            'DOCK_SCHEDULING.ERR.booking_cancelled' => ['Questa prenotazione è stata annullata.', 'This booking has been cancelled.', 'Diese Buchung wurde storniert.', 'Cette réservation a été annulée.', 'Ta rezerwacja została anulowana.', 'Această rezervare a fost anulată.'],
            'DOCK_SCHEDULING.ERR.booking_not_confirmed' => ['La prenotazione non è ancora confermata: scegli prima uno slot.', 'The booking is not confirmed yet: choose a slot first.', 'Die Buchung ist noch nicht bestätigt: Wählen Sie zuerst einen Slot.', 'La réservation n\'est pas encore confirmée : choisissez d\'abord un créneau.', 'Rezerwacja nie jest jeszcze potwierdzona: najpierw wybierz termin.', 'Rezervarea nu este încă confirmată: alegeți mai întâi un interval.'],
            'DOCK_SCHEDULING.ERR.already_checked_in' => ['Il mezzo ha già effettuato il check-in.', 'The truck has already checked in.', 'Das Fahrzeug hat bereits eingecheckt.', 'Le camion a déjà effectué son enregistrement.', 'Pojazd jest już zameldowany.', 'Vehiculul a făcut deja check-in.'],
            'DOCK_SCHEDULING.ERR.appointment_locked' => ['Il mezzo è già al cancello: l\'appuntamento non può essere modificato.', 'The truck is already at the gate: the appointment cannot be changed.', 'Das Fahrzeug ist bereits am Tor: Der Termin kann nicht geändert werden.', 'Le camion est déjà à l\'entrée : le rendez-vous ne peut plus être modifié.', 'Pojazd jest już przy bramie: termin nie może być zmieniony.', 'Vehiculul este deja la poartă: programarea nu mai poate fi modificată.'],
            'DOCK_SCHEDULING.ERR.cannot_cancel' => ['Si può annullare solo un appuntamento che non è ancora arrivato al cancello.', 'Only an appointment that has not reached the gate can be cancelled.', 'Nur ein Termin, der das Tor noch nicht erreicht hat, kann storniert werden.', 'Seul un rendez-vous qui n\'est pas encore arrivé à l\'entrée peut être annulé.', 'Można anulować tylko termin, który nie dotarł jeszcze do bramy.', 'Poate fi anulată doar o programare care nu a ajuns încă la poartă.'],
            'DOCK_SCHEDULING.ERR.slot_unavailable' => ['Lo slot è appena stato occupato: scegline un altro.', 'The slot has just been taken: choose another one.', 'Der Slot wurde soeben vergeben: Wählen Sie einen anderen.', 'Le créneau vient d\'être pris : choisissez-en un autre.', 'Termin został właśnie zajęty: wybierz inny.', 'Intervalul tocmai a fost ocupat: alegeți altul.'],
            'DOCK_SCHEDULING.ERR.outside_operating_hours' => ['Lo slot è fuori dall\'orario operativo della baia {dock}.', 'The slot is outside the operating hours of dock {dock}.', 'Der Slot liegt außerhalb der Betriebszeiten von Rampe {dock}.', 'Le créneau est en dehors des horaires d\'ouverture du quai {dock}.', 'Termin wykracza poza godziny pracy doku {dock}.', 'Intervalul este în afara programului rampei {dock}.'],
            'DOCK_SCHEDULING.ERR.dock_incompatible' => ['La baia {dock} non può gestire questo carico (catena del freddo o attrezzature).', 'Dock {dock} cannot take this cargo (cold chain or equipment).', 'Rampe {dock} kann diese Ladung nicht abfertigen (Kühlkette oder Ausrüstung).', 'Le quai {dock} ne peut pas traiter cette marchandise (chaîne du froid ou équipement).', 'Dok {dock} nie obsłuży tego ładunku (łańcuch chłodniczy lub wyposażenie).', 'Rampa {dock} nu poate prelua această marfă (lanț frigorific sau echipamente).'],
            'DOCK_SCHEDULING.ERR.dock_has_open_appointments' => ['La baia {code} ha appuntamenti non ancora completati.', 'Dock {code} has appointments that are not completed yet.', 'Rampe {code} hat noch nicht abgeschlossene Termine.', 'Le quai {code} a des rendez-vous non terminés.', 'Dok {code} ma niezakończone terminy.', 'Rampa {code} are programări neîncheiate.'],
            'DOCK_SCHEDULING.ERR.dock_code_taken' => ['Esiste già una baia con il codice {code} in questo magazzino.', 'A dock with code {code} already exists in this warehouse.', 'In diesem Lager existiert bereits eine Rampe mit dem Code {code}.', 'Un quai avec le code {code} existe déjà dans cet entrepôt.', 'W tym magazynie istnieje już dok o kodzie {code}.', 'Există deja o rampă cu codul {code} în acest depozit.'],
            'DOCK_SCHEDULING.ERR.warehouse_required' => ['Indica un magazzino o una baia.', 'A warehouse or a dock is required.', 'Ein Lager oder eine Rampe ist erforderlich.', 'Un entrepôt ou un quai est requis.', 'Wymagany jest magazyn lub dok.', 'Este necesar un depozit sau o rampă.'],
            'DOCK_SCHEDULING.ERR.dock_required' => ['Scegli una baia attiva.', 'Choose an active dock.', 'Wählen Sie eine aktive Rampe.', 'Choisissez un quai actif.', 'Wybierz aktywny dok.', 'Alegeți o rampă activă.'],
            'DOCK_SCHEDULING.ERR.not_waiting_in_yard' => ['Solo un mezzo in attesa nel piazzale può essere chiamato alla ribalta.', 'Only a truck waiting in the yard can be called to a dock.', 'Nur ein im Hof wartendes Fahrzeug kann zur Rampe gerufen werden.', 'Seul un camion en attente dans la cour peut être appelé à un quai.', 'Tylko pojazd oczekujący na placu może zostać wezwany do doku.', 'Doar un vehicul care așteaptă în curte poate fi chemat la rampă.'],
            'DOCK_SCHEDULING.ERR.dock_busy' => ['Un altro mezzo è già chiamato o in lavorazione alla baia {dock}.', 'Another truck is already called to or working at dock {dock}.', 'Ein anderes Fahrzeug ist bereits zu Rampe {dock} gerufen oder dort in Arbeit.', 'Un autre camion est déjà appelé ou en cours de traitement au quai {dock}.', 'Inny pojazd jest już wezwany do doku {dock} lub tam pracuje.', 'Alt vehicul este deja chemat sau lucrează la rampa {dock}.'],
            'DOCK_SCHEDULING.ERR.not_called_to_dock' => ['Il mezzo deve essere chiamato alla ribalta prima dell\'inizio delle operazioni.', 'The truck has to be called to a dock before the operations start.', 'Das Fahrzeug muss vor Beginn der Arbeiten zur Rampe gerufen werden.', 'Le camion doit être appelé à un quai avant le début des opérations.', 'Pojazd musi zostać wezwany do doku przed rozpoczęciem operacji.', 'Vehiculul trebuie chemat la rampă înainte de începerea operațiunilor.'],
            'DOCK_SCHEDULING.ERR.operations_not_started' => ['Il carico / scarico non è ancora iniziato.', 'The loading / unloading has not started.', 'Das Be- / Entladen hat noch nicht begonnen.', 'Le chargement / déchargement n\'a pas commencé.', 'Załadunek / rozładunek się nie rozpoczął.', 'Încărcarea / descărcarea nu a început.'],
            'DOCK_SCHEDULING.ERR.operations_not_completed' => ['Le operazioni devono essere concluse prima dell\'uscita del mezzo.', 'The operations have to be completed before the truck leaves.', 'Die Arbeiten müssen vor der Ausfahrt abgeschlossen sein.', 'Les opérations doivent être terminées avant la sortie du camion.', 'Operacje muszą zostać zakończone przed wyjazdem pojazdu.', 'Operațiunile trebuie încheiate înainte ca vehiculul să iasă.'],
            'DOCK_SCHEDULING.ERR.ppe_incomplete' => ['Tutti i dispositivi di protezione individuale (DPI) devono essere confermati.', 'Every personal protective equipment (PPE) item must be confirmed.', 'Alle persönlichen Schutzausrüstungen (PSA) müssen bestätigt werden.', 'Tous les équipements de protection individuelle (EPI) doivent être confirmés.', 'Wszystkie środki ochrony indywidualnej (ŚOI) muszą zostać potwierdzone.', 'Toate echipamentele individuale de protecție (EIP) trebuie confirmate.'],
            'DOCK_SCHEDULING.ERR.signature_required' => ['La firma delle norme di sicurezza è obbligatoria.', 'The signature of the safety rules is required.', 'Die Unterschrift unter die Sicherheitsregeln ist erforderlich.', 'La signature des règles de sécurité est obligatoire.', 'Podpis pod zasadami bezpieczeństwa jest wymagany.', 'Semnătura regulilor de siguranță este obligatorie.'],
            'DOCK_SCHEDULING.ERR.safety_rules_outdated' => ['Le norme di sicurezza mostrate non sono la versione corrente.', 'The safety rules shown are not the current version.', 'Die angezeigten Sicherheitsregeln sind nicht die aktuelle Version.', 'Les règles de sécurité affichées ne sont pas la version actuelle.', 'Wyświetlone zasady bezpieczeństwa nie są w aktualnej wersji.', 'Regulile de siguranță afișate nu sunt versiunea curentă.'],
            'DOCK_SCHEDULING.ERR.milestone_immutable' => ['I traguardi dei tempi di sosta sono in sola aggiunta e non si modificano.', 'Dwell time milestones are append-only.', 'Meilensteine der Standzeit werden nur angehängt und nie geändert.', 'Les jalons du temps de stationnement sont en ajout seul et ne se modifient pas.', 'Znaczniki czasu postoju są tylko dopisywane i nie podlegają zmianom.', 'Reperele timpului de staționare sunt doar adăugate și nu se modifică.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string, 4: string, 5: string}>
     */
    private static function messages(): array
    {
        return [
            'DOCK_SCHEDULING.MSG.SAVED' => ['Salvato.', 'Saved.', 'Gespeichert.', 'Enregistré.', 'Zapisano.', 'Salvat.'],
            'DOCK_SCHEDULING.MSG.DELETED' => ['Eliminato.', 'Deleted.', 'Gelöscht.', 'Supprimé.', 'Usunięto.', 'Șters.'],
            'DOCK_SCHEDULING.MSG.RESCHEDULED' => ['Appuntamento spostato.', 'Appointment rescheduled.', 'Termin verschoben.', 'Rendez-vous déplacé.', 'Termin przesunięty.', 'Programare mutată.'],
            'DOCK_SCHEDULING.MSG.CANCELLED' => ['Appuntamento annullato.', 'Appointment cancelled.', 'Termin storniert.', 'Rendez-vous annulé.', 'Termin anulowany.', 'Programare anulată.'],
            'DOCK_SCHEDULING.MSG.LINK_CREATED' => ['Nuovo link di prenotazione creato: il precedente non funziona più.', 'New booking link created: the previous one no longer works.', 'Neuer Buchungslink erstellt: der vorherige funktioniert nicht mehr.', 'Nouveau lien de réservation créé : le précédent ne fonctionne plus.', 'Utworzono nowy link rezerwacji: poprzedni nie działa.', 'Link nou de rezervare creat: cel anterior nu mai funcționează.'],
            'DOCK_SCHEDULING.MSG.CALLED' => ['Mezzo chiamato alla ribalta.', 'Truck called to the dock.', 'Fahrzeug zur Rampe gerufen.', 'Camion appelé au quai.', 'Pojazd wezwany do doku.', 'Vehicul chemat la rampă.'],
            'DOCK_SCHEDULING.MSG.OPERATIONS_STARTED' => ['Operazioni avviate.', 'Operations started.', 'Arbeiten gestartet.', 'Opérations démarrées.', 'Operacje rozpoczęte.', 'Operațiuni începute.'],
            'DOCK_SCHEDULING.MSG.OPERATIONS_COMPLETED' => ['Operazioni concluse.', 'Operations completed.', 'Arbeiten abgeschlossen.', 'Opérations terminées.', 'Operacje zakończone.', 'Operațiuni încheiate.'],
            'DOCK_SCHEDULING.MSG.GATE_EXIT' => ['Uscita dal cancello registrata.', 'Gate exit recorded.', 'Ausfahrt am Tor erfasst.', 'Sortie de l\'entrée enregistrée.', 'Wyjazd przez bramę zarejestrowany.', 'Ieșirea pe poartă a fost înregistrată.'],
            'DOCK_SCHEDULING.MSG.BOOKING_CONFIRMED' => ['Prenotazione confermata: ecco il tuo pass di accesso.', 'Booking confirmed: here is your access pass.', 'Buchung bestätigt: hier ist Ihr Zugangspass.', 'Réservation confirmée : voici votre pass d\'accès.', 'Rezerwacja potwierdzona: oto Twoja przepustka.', 'Rezervare confirmată: iată permisul dumneavoastră de acces.'],
            'DOCK_SCHEDULING.MSG.CHECK_IN_DONE' => ['Check-in completato. Parcheggia nella piazzola {bay} e attendi la chiamata.', 'Check-in complete. Park in waiting bay {bay} and wait for the call.', 'Check-in abgeschlossen. Parken Sie auf Wartefläche {bay} und warten Sie auf den Aufruf.', 'Enregistrement terminé. Garez-vous sur l\'emplacement d\'attente {bay} et attendez l\'appel.', 'Zameldowanie zakończone. Zaparkuj na stanowisku oczekiwania {bay} i czekaj na wezwanie.', 'Check-in finalizat. Parcați în locul de așteptare {bay} și așteptați apelul.'],
            'DOCK_SCHEDULING.MSG.PASS_INSTRUCTION_1' => ['Mostra questo QR code al chiosco o alla portineria all\'arrivo.', 'Show this QR code at the kiosk or the gatehouse on arrival.', 'Zeigen Sie diesen QR-Code bei der Ankunft am Kiosk oder an der Pforte.', 'Présentez ce QR code à la borne ou à la loge à l\'arrivée.', 'Pokaż ten kod QR w kiosku lub na portierni po przyjeździe.', 'Arătați acest cod QR la chioșc sau la poartă la sosire.'],
            'DOCK_SCHEDULING.MSG.PASS_INSTRUCTION_2' => ['Indossa giubbotto alta visibilità, scarpe antinfortunistiche ed elmetto (DPI).', 'Wear a hi-vis vest, safety shoes and a helmet (PPE).', 'Tragen Sie Warnweste, Sicherheitsschuhe und Helm (PSA).', 'Portez un gilet haute visibilité, des chaussures de sécurité et un casque (EPI).', 'Załóż kamizelkę odblaskową, obuwie ochronne i kask (ŚOI).', 'Purtați vestă reflectorizantă, încălțăminte de protecție și cască (EIP).'],
            'DOCK_SCHEDULING.MSG.PASS_INSTRUCTION_3' => ['Arriva nella finestra prenotata: dopo il ritardo consentito il tempo di sosta non è a carico del magazzino.', 'Arrive within the booked window: after the allowed delay the waiting time is not charged to the warehouse.', 'Kommen Sie im gebuchten Zeitfenster an: nach der erlaubten Verspätung geht die Wartezeit nicht zulasten des Lagers.', 'Arrivez dans la fenêtre réservée : après le retard toléré, le temps d\'attente n\'est pas imputable à l\'entrepôt.', 'Przyjedź w zarezerwowanym oknie: po dozwolonym opóźnieniu czas oczekiwania nie obciąża magazynu.', 'Sosiți în intervalul rezervat: după întârzierea admisă, timpul de așteptare nu este în sarcina depozitului.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string, 4: string, 5: string}>
     */
    private static function notifications(): array
    {
        return [
            'DOCK_SCHEDULING.NOTIFY.CALL_TO_DOCK' => ['Mezzo {plate}: vai alla ribalta {dock} (prenotazione {reference}).', 'Truck {plate}: proceed to dock {dock} (booking {reference}).', 'Fahrzeug {plate}: bitte zu Rampe {dock} fahren (Buchung {reference}).', 'Camion {plate} : rendez-vous au quai {dock} (réservation {reference}).', 'Pojazd {plate}: proszę podjechać do doku {dock} (rezerwacja {reference}).', 'Vehicul {plate}: mergeți la rampa {dock} (rezervare {reference}).'],
            'DOCK_SCHEDULING.NOTIFY.BOOKING_LINK_SUBJECT' => ['Prenota la tua baia di carico ({reference})', 'Book your loading dock ({reference})', 'Buchen Sie Ihre Laderampe ({reference})', 'Réservez votre quai de chargement ({reference})', 'Zarezerwuj swój dok załadunkowy ({reference})', 'Rezervați rampa de încărcare ({reference})'],
            'DOCK_SCHEDULING.NOTIFY.BOOKING_LINK' => ['Scegli lo slot per la consegna {reference} e inserisci targhe e dati dell\'autista: {link}', 'Choose the slot for delivery {reference} and enter the plates and the driver data: {link}', 'Wählen Sie den Slot für die Lieferung {reference} und geben Sie Kennzeichen und Fahrerdaten ein: {link}', 'Choisissez le créneau pour la livraison {reference} et saisissez les plaques et les données du chauffeur : {link}', 'Wybierz termin dostawy {reference} i podaj tablice rejestracyjne oraz dane kierowcy: {link}', 'Alegeți intervalul pentru livrarea {reference} și introduceți numerele de înmatriculare și datele șoferului: {link}'],
        ];
    }
}
