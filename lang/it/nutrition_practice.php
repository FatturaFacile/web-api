<?php

declare(strict_types=1);

return [
    'messages' => [
        'listed' => 'Elenco recuperato con successo.',
        'loaded' => 'Dati recuperati con successo.',
        'record_saved' => 'La cartella del paziente è stata salvata.',
        'record_archived' => 'La cartella del paziente è stata archiviata.',
        'package_saved' => 'Il pacchetto di cura è stato salvato.',
        'package_cancelled' => 'Il pacchetto di cura è stato annullato.',
        'package_scheduled' => 'La prossima visita è stata programmata.',
        'reminder_sent' => 'Il promemoria di controllo è stato inviato.',
        'measurement_previewed' => 'I valori sono stati calcolati.',
        'measurement_saved' => 'La visita è stata registrata.',
        'measurement_deleted' => 'La visita è stata eliminata.',
        'plan_saved' => 'Il piano alimentare è stato salvato.',
        'plan_published' => 'Il piano alimentare è stato pubblicato nell’app del paziente.',
        'plan_archived' => 'Il piano alimentare è stato archiviato.',
        'shopping_list_loaded' => 'La lista della spesa è stata recuperata.',
        'shopping_item_checked' => 'La lista della spesa è stata aggiornata.',
        'substitution_calculated' => 'La quantità equivalente è stata calcolata.',
        'diary_logged' => 'Il pasto è stato registrato.',
        'diary_reviewed' => 'La voce del diario è stata revisionata.',
        'profile_saved' => 'Il profilo di fatturazione è stato salvato.',
        'billing_previewed' => 'L’anteprima della fattura è stata calcolata.',
        'invoice_created' => 'La fattura sanitaria è stata creata.',
        'transmission_recorded' => 'L’esito della trasmissione al Sistema TS è stato registrato.',
    ],

    'errors' => [
        'record_not_found' => 'La cartella del paziente non esiste.',
        'record_archived' => 'Una cartella archiviata non può essere modificata.',
        'package_not_found' => 'Il pacchetto di cura non esiste.',
        'package_closed' => 'Il pacchetto di cura non è più attivo.',
        'package_expired' => 'Il pacchetto di cura è scaduto.',
        'package_exhausted' => 'Il pacchetto di cura non ha più visite disponibili.',
        'package_other_patient' => 'Il pacchetto di cura appartiene a un altro paziente.',
        'package_already_invoiced' => 'Il pacchetto di cura è già stato fatturato.',
        'measurement_not_found' => 'La visita non esiste.',
        'plan_not_found' => 'Il piano alimentare non esiste.',
        'plan_archived' => 'Un piano alimentare archiviato non può essere modificato né pubblicato.',
        'plan_empty' => 'Il piano alimentare non ha alimenti da pubblicare.',
        'food_not_found' => 'L’alimento non esiste.',
        'substitution_impossible' => 'L’alimento :food non può sostituire quello previsto su questa base.',
        'shopping_item_not_found' => 'La lista della spesa non contiene questa voce.',
        'entry_not_found' => 'La voce del diario non esiste.',
        'photo_not_found' => 'La foto non esiste.',
        'customer_required' => 'Collega un cliente alla cartella del paziente prima di fatturare.',
        'no_billable_lines' => 'Non c’è nulla da fatturare.',
        'tariff_code_unknown' => 'Il codice del tariffario 590 :code è sconosciuto.',
        'swiss_profile_incomplete' => 'Per fatturare con il tariffario 590 servono i numeri ZSR e GLN.',
        'document_not_found' => 'Il documento di fatturazione non esiste.',
        'document_has_no_xml' => 'Il documento di fatturazione non ha un XML.',
        'transmission_not_applicable' => 'Per questo documento non si può registrare la trasmissione al Sistema TS.',
        'no_reminder_recipient' => 'Il paziente non ha un indirizzo e-mail o un telefono per il canale del promemoria, oppure il canale è disattivato.',
        'macro_split_not_100' => 'La ripartizione dei macronutrienti deve fare 100 percento.',
    ],

    'reminder' => [
        'subject' => 'Promemoria: la tua prossima visita nutrizionale',
        'body' => 'Buongiorno :name, ti ricordiamo la prossima visita del :date. Rispondi a questo messaggio se devi spostare l’appuntamento.',
    ],

    'tariff' => [
        'initial_consultation' => 'Prima consulenza nutrizionale',
        'follow_up_consultation' => 'Consulenza nutrizionale di controllo',
        'bia_measurement' => 'Misurazione con bioimpedenziometria',
        'diet_plan' => 'Elaborazione del piano alimentare',
    ],

    'billing' => [
        'social_security_contribution' => 'Contributo integrativo previdenziale',
    ],
];
